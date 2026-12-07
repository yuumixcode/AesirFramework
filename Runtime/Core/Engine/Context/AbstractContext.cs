using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 上下文基类。纯 C# 实现，不依赖 MonoBehaviour。
    /// <para>子类在 <see cref="Configure" /> 中注册 Model 和 Service，通过 <see cref="Instance" /> 获取全局单例。</para>
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     CRTP 自引用：<c>where T : AbstractContext&lt;T&gt;, new()</c> 让子类把自身作为类型参数传入
    ///     （<c>class MyContext : AbstractContext&lt;MyContext&gt;</c>），<see cref="Instance" /> 因此能在编译期
    ///     确定具体类型，省掉反射或运行时类型查找。
    ///     </para>
    ///     <para>
    ///     <b>域加载安全</b>：静态构造函数通过 <see cref="ResetStaticsAssistant.Register(Action)" />
    ///     注册"释放并置空单例"的重置回调。当 Unity 关闭 Domain Reload（Enter Play Mode Settings）
    ///     时，静态字段不会被运行时自动清零，该回调确保下次进入 Play 模式时单例被正确重建。
    ///     之所以经助手注册而非类内声明 <c>[RuntimeInitializeOnLoadMethod]</c>：泛型类中的该方法特性
    ///     会被 Unity 静默跳过（不执行也不报错），只能由非泛型的中心位置代为触发。
    ///     </para>
    /// </remarks>
    [Serializable]
    public abstract class AbstractContext<T> : IContext where T : AbstractContext<T>, new()
    {
        static T _instance;

        // 初始化重入守卫：仅在 Instance 同步创建 → 初始化期间为 true，try/finally 保证退出即复位（含抛异常路径），
        // 故静止态恒为 false、无跨域残留，无需列入 ResetStaticsAssistant 重置回调。
        static bool _initializing;

        // 依赖 IGenericLocator{T} 抽象而非具体实现（DIP）：容器行为契约由接口定义，具体实现可替换而不影响 Context 逻辑。
        IGenericLocator<IModel> _modelLocator = new GenericLocator<IModel>();

        IGenericLocator<IService> _serviceLocator = new GenericLocator<IService>();

        static AbstractContext()
        {
            ResetStaticsAssistant.Register(() =>
            {
                // 先摘除单例字段再释放：释放链路可能抛异常（如模块 OnDispose 访问已被上一局销毁的 MonoBehaviour），
                // 先置空可保证下次访问 Instance 必定重建全新上下文，不会拿到已释放的空壳实例。
                // 回调内不吞异常——ResetStaticsAssistant 已按回调逐个隔离异常并继续重置其余静态状态。
                var instance = _instance;
                _instance = null;
                instance?.Dispose();
            });
        }

        /// <summary>
        /// 获取当前上下文类型的单例实例。
        /// </summary>
        /// <remarks>
        /// 懒加载：首次访问时 <c>new T()</c> 并 <see cref="Initialize" />，成功后写入 <c>_instance</c>。
        /// 初始化失败则不缓存——每次访问重新创建、根因异常每次照抛，已建到一半的模块不回滚（启动期编程错误，修根因）。
        /// <para>
        /// <b>禁止在 <see cref="Configure" /> 与各模块初始化方法中访问 Instance</b>：单例在 <see cref="Initialize" />
        /// 完成后才发布，期间访问会无限递归直至栈溢出（不可捕获、直接崩进程）。故设重入守卫，把这种情况转为带修复提示的
        /// <see cref="InvalidOperationException" /> 快速失败。
        /// </para>
        /// </remarks>
        public static T Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                if (_initializing)
                {
                    throw new InvalidOperationException(
                        $"{typeof(T).Name} 初始化期间检测到对 Instance 的重入访问。Configure 与各模块初始化方法内" +
                        "禁止访问 Instance——单例尚未发布，重入会无限递归直至栈溢出。请改为经构造/方法参数传递依赖，" +
                        "或把对 Instance 的访问推迟到初始化完成之后。");
                }

                _initializing = true;
                try
                {
                    var context = new T();
                    context.Initialize();
                    _instance = context;
                    return context;
                }
                finally
                {
                    _initializing = false;
                }
            }
        }

        public bool Initialized { get; private set; }

        /// <summary>
        /// 注册 Model 并绑定上下文。上下文已完成统一初始化时，立即初始化该实例。
        /// </summary>
        /// <remarks>
        /// 同一类型重复注册视为动态替换：旧实例先 <see cref="Dispose" /> 再被覆盖，并输出一条 Warning（首次注册不输出）。
        /// 替换属测试 / 调试用途，旧实例上的订阅不会迁移——已订阅的 View 需自行重新订阅。
        /// </remarks>
        public void RegisterModel<TModel>(TModel model) where TModel : class, IModel
        {
            // 与 GenericLocator{T}.Register 的 null 校验对称：此处先于 SetContext 拦下，
            // 否则 null 会先在 SetContext 上炸成裸 NullReferenceException，定位不到真实原因。
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "注册的 Model 实例不可为 null");
            }

            if (_modelLocator.TryGet<TModel>(out var existing))
            {
                LogReplacementWarning("Model", typeof(TModel).Name);
                existing.Dispose();
            }

            model.SetContext(this);
            _modelLocator.Register(model);

            // 集体初始化尚未开始（Configure 阶段）：只登记，交由 Initialize() 按注册顺序统一初始化。
            // 集体初始化完成后（运行时注册）：立即初始化，使新模块与既有模块状态一致。
            if (!Initialized)
            {
                return;
            }

            model.Initialize();
        }

        /// <summary>
        /// 注册 Service 并绑定上下文。上下文已完成统一初始化时，立即初始化该实例。
        /// </summary>
        /// <remarks>
        /// 同一类型重复注册视为动态替换：旧实例先 <see cref="Dispose" /> 再被覆盖，并输出一条 Warning（首次注册不输出）。
        /// 替换属测试 / 调试用途，旧实例上的订阅不会迁移——已订阅方需自行重新订阅。
        /// </remarks>
        public void RegisterService<TService>(TService service) where TService : class, IService
        {
            // 与 RegisterModel / GenericLocator{T}.Register 同款：先于 SetContext 拦下 null。
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service), "注册的 Service 实例不可为 null");
            }

            if (_serviceLocator.TryGet<TService>(out var existing))
            {
                LogReplacementWarning("Service", typeof(TService).Name);
                existing.Dispose();
            }

            service.SetContext(this);
            _serviceLocator.Register(service);

            // 与 RegisterModel 同款：Configure 阶段只登记、运行时注册立即初始化。
            if (!Initialized)
            {
                return;
            }

            service.Initialize();
        }

        /// <summary>
        /// 获取已注册的 Model。
        /// </summary>
        /// <remarks>未注册时抛 <see cref="InvalidOperationException"/>；"已注册但未初始化"的次级防护由 <see cref="CapabilityExtensions.GetModel{T}(ICanGetModel)" /> 补充。</remarks>
        public TModel GetModel<TModel>() where TModel : class, IModel
        {
            if (_modelLocator.TryGet<TModel>(out var model))
            {
                return model;
            }

            throw new InvalidOperationException(
                $"{AesirArchitectureDebug.ErrorTag} [Context] 尝试获取 Model [{typeof(TModel).Name}]，" +
                $"但该 Model 未在 Context 中注册，需要提前调用 RegisterModel<{typeof(TModel).Name}>() 注册到 Context 中。" +
                BuildNearMissHint<TModel, IModel>(_modelLocator));
        }

        /// <summary>
        /// 获取已注册的 Service。
        /// </summary>
        /// <remarks>未注册时抛 <see cref="InvalidOperationException"/>；"已注册但未初始化"的次级防护由 <see cref="CapabilityExtensions.GetService{T}(ICanGetService)" /> 补充。</remarks>
        public TService GetService<TService>() where TService : class, IService
        {
            if (_serviceLocator.TryGet<TService>(out var service))
            {
                return service;
            }

            throw new InvalidOperationException(
                $"{AesirArchitectureDebug.ErrorTag} [Context] 尝试获取 Service [{typeof(TService).Name}]，" +
                $"但该 Service 未在 Context 中注册，需要提前调用 RegisterService<{typeof(TService).Name}>() 注册到 Context 中。" +
                BuildNearMissHint<TService, IService>(_serviceLocator));
        }

        /// <summary>
        /// 释放资源：逆序销毁 Service 与 Model，清空容器并解除单例缓存。
        /// </summary>
        /// <remarks>
        /// 各容器内部按注册的逆序销毁（后注册的先销毁），与"按注册顺序初始化"严格镜像。
        /// <para>
        /// 先 Service 后 Model 的原因：Service 通常依赖 Model 完成自身逻辑，
        /// 在 Service 释放时仍可能需要读取 Model 状态，因此 Model 必须晚于 Service 销毁。
        /// </para>
        /// <para>若上下文尚未初始化，此方法直接返回不做任何操作。</para>
        /// <para>释放后解除 <see cref="Instance" /> 的单例缓存——再次访问 <see cref="Instance" /> 将重建并重新初始化全新上下文，而非返回已释放的空壳实例。</para>
        /// <para><c>Reverse()</c> 在关停路径产生一次枚举分配，属可接受的一次性开销。</para>
        /// <para>
        /// <b>不可覆写</b>：本方法刻意非 <c>virtual</c>（模板方法），以保证"解除单例缓存 + 清空容器"这段
        /// 框架级收尾永远被执行到底，不会被子类的部分实现跳过。自定义的释放逻辑请写入
        /// <see cref="OnDispose" />——它是本类唯一的释放定制点。
        /// </para>
        /// <para>
        /// <b>异常安全</b>：释放链路逐模块隔离异常——任一模块的 <c>Dispose</c>（或本类的 <see cref="OnDispose" />）
        /// 抛出都不中断其余模块的释放：全部 Service 与 Model 都被尝试释放、两个容器都被清空，
        /// 随后经 <see cref="ExceptionDispatchInfo" /> 重抛首个异常（保留原始堆栈与异常类型，fail-fast 不吞异常）。
        /// 收尾不变量放在 <c>finally</c> 中执行——置 <c>Initialized</c> 为 <c>false</c> 并解除单例缓存。
        /// 否则异常会让 <see cref="Instance" /> 长期指向半释放的上下文，且 <see cref="Initialize" />
        /// 因 <c>Initialized</c> 早退而永不重建（与静态重置回调"先摘单例再释放"的硬化同构）。
        /// </para>
        /// </remarks>
        public void Dispose()
        {
            if (!Initialized)
            {
                return;
            }

            try
            {
                // 逐模块隔离异常：每个模块的释放结果独立记账——失败被单独记录（含模块类型名），
                // 首个异常在全部模块都尝试释放之后重抛（fail-fast 不吞异常）
                Exception firstException = null;

                try
                {
                    OnDispose();
                }
                catch (Exception e)
                {
                    firstException = e;
                    LogDisposeFailure(GetType().Name, "Context", e);
                }

                foreach (var service in _serviceLocator.GetAll().Reverse())
                {
                    try
                    {
                        service.Dispose();
                    }
                    catch (Exception e)
                    {
                        firstException ??= e;
                        LogDisposeFailure(service.GetType().Name, "Service", e);
                    }
                }

                foreach (var model in _modelLocator.GetAll().Reverse())
                {
                    try
                    {
                        model.Dispose();
                    }
                    catch (Exception e)
                    {
                        firstException ??= e;
                        LogDisposeFailure(model.GetType().Name, "Model", e);
                    }
                }

                // 经 IDisposable 契约清空容器（实现内为 Clear，语义见 IGenericLocator{T}）
                _serviceLocator.Dispose();
                _modelLocator.Dispose();

                if (firstException != null)
                {
                    // 保留原始堆栈与异常类型，调用方按具体类型 catch 不受影响
                    ExceptionDispatchInfo.Capture(firstException).Throw();
                }
            }
            finally
            {
                // 收尾不变量：无论释放链路是否抛异常都必须执行（语义见 remarks 的"异常安全"）
                Initialized = false;

                if (ReferenceEquals(_instance, this))
                {
                    _instance = null;
                }
            }
        }

        // 注销 Model：按类型键摘除注册并 Dispose 被摘除的实例（测试 / 调试用途，故收窄为 internal）。
        // 摘除后其上的订阅（MiniEvent / ObservableValue 等）不会迁移，已订阅方需自行重新订阅；
        // 未注册时静默无操作（幂等），注销后再次注册按新插入语义追加到注册顺序末尾。
        internal void UnregisterModel<TModel>() where TModel : class, IModel
        {
            if (_modelLocator.TryGet<TModel>(out var existing))
            {
                existing.Dispose();
                _modelLocator.Unregister<TModel>();
            }
        }

        // 注销 Service：语义与 UnregisterModel 一致（摘除即 Dispose、订阅不迁移、未注册时幂等无操作）。
        internal void UnregisterService<TService>() where TService : class, IService
        {
            if (_serviceLocator.TryGet<TService>(out var existing))
            {
                existing.Dispose();
                _serviceLocator.Unregister<TService>();
            }
        }

        internal IEnumerable<IModel> GetAllModels() => _modelLocator.GetAll();

        internal IEnumerable<IService> GetAllServices() => _serviceLocator.GetAll();

        // 记录单个模块的释放失败：把模块类型名写入异常 Data（随异常实例传播，不改类型与堆栈）供 catch 方识别，
        // 并输出含模块名的 Error 日志。用不带 [Conditional] 的 LogError——模块释放失败意味着资源清理未完整执行，
        // 属正式构建也需可见的真实故障。本方法只负责记账，异常本身仍由 Dispose 在全部模块释放完成后重抛。
        static void LogDisposeFailure(string moduleTypeName, string moduleKind, Exception exception)
        {
            // 异常对象上打标记：日志之外，catch 到异常的调用方也能识别是哪个模块失败
            // （Data 字典随异常实例一起传播，不改变异常类型与原始堆栈）
            exception.Data[AbstractSubmodule.DisposeFailureModuleKey] = moduleTypeName;

            AesirArchitectureDebug.LogError(
                $"[Context] 释放 {moduleKind} [{moduleTypeName}] 失败：" +
                $"{exception.GetType().Name}: {exception.Message}。" +
                "其余模块继续释放，该异常将在全部模块释放完成后重新抛出。");
        }

        // 动态替换已注册模块时输出 Warning：替换本身是合法操作（测试 / 调试用途），仅提示旧实例被 Dispose 后
        // 其上的订阅（MiniEvent / ObservableValue 等）仍指向旧实例，调用方需自查是否要重新订阅。
        static void LogReplacementWarning(string moduleKind, string keyName)
        {
            AesirArchitectureDebug.LogWarning(
                $"[Context] 检测到动态替换 {moduleKind} [{keyName}]：旧实例将被 Dispose 并被新实例覆盖。" +
                $"这只是一条警告，不影响正常运行。请确认是否有代码订阅了原 {moduleKind} 的事件（MiniEvent / ObservableValue 等）；" +
                "若有，请在新实例上重新订阅，若没有则可忽略此警告。");
        }

        // 近失识别：仅在未注册的异常路径执行，正常路径零开销。典型触发——按实现类注册、按接口查询（或反之），
        // 键精确匹配失败但实例实际兼容，因此提示 Register 与 Get 必须使用相同类型参数。
        static string BuildNearMissHint<TQuery, TBase>(IGenericLocator<TBase> locator)
            where TQuery : class where TBase : class
        {
            foreach (var entry in locator.GetAllEntries())
            {
                if (entry.Value is TQuery)
                {
                    return $" 检测到已注册实例（注册键 {entry.Key.Name}）可赋值给查询类型 {typeof(TQuery).Name}——" +
                           "Register 与 Get 必须使用相同类型参数。";
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// 统一初始化：先调用 <see cref="Configure" /> 注册模块，再按注册顺序先初始化全部 Model、后全部 Service。
        /// </summary>
        /// <remarks>
        /// 由 <see cref="Instance" /> 首次访问时自动调用，通常不需要手动调用；已初始化则直接返回（幂等）。
        /// <para>
        /// <see cref="Configure" /> 阶段只登记不初始化（<c>Initialized</c> 尚未置位）。开发者需保证注册顺序满足依赖关系——
        /// 被依赖的模块先注册，否则运行时经 <c>GetModel</c> / <c>GetService</c> 获取未注册模块会抛出异常。
        /// </para>
        /// <para>
        /// <b>初始化期注册</b>：模块的 <c>OnInitialize</c> 中注册新模块时，<c>GetAll()</c> 的快照已经取定，
        /// 新模块不在本轮快照内；此时 <c>Initialized</c> 仍为 <c>false</c>，故注册不会触发即时初始化。
        /// 每个容器以「重复取快照直到没有未初始化模块」补齐；外层循环每轮跑两个容器（先 Model 后 Service）
        /// 直到两者都没有新初始化——覆盖跨容器注册（如 Service 阶段注册 Model），保证新增模块在本次
        /// <see cref="Initialize" /> 返回前完成初始化且不重复初始化。
        /// </para>
        /// <para>
        /// 初始化过程中抛出的异常直接向上传播，不做回滚——初始化失败属启动期编程错误，应修复根因（见 <see cref="Instance" /> 备注）。
        /// </para>
        /// </remarks>
        public void Initialize()
        {
            if (Initialized)
            {
                return;
            }

            Configure();

            // 先全部 Model、后全部 Service 的两阶段顺序；各阶段内部按注册顺序初始化。
            // 外层跨容器收敛：OnInitialize 中注册的新模块可能落在另一容器（如 Service 阶段注册 Model），
            // 单容器自身的补齐循环覆盖不到，故每轮两个容器都跑、直到都没有新初始化为止。
            // 两个容器必须都执行，不得短路（|| 会跳过 Service 初始化）。
            while (true)
            {
                var modelsInitialized = InitializePendingModules(_modelLocator);
                var servicesInitialized = InitializePendingModules(_serviceLocator);
                if (!modelsInitialized && !servicesInitialized)
                {
                    break;
                }
            }

            Initialized = true;
        }

        /// <summary>
        /// 初始化容器内所有尚未初始化的模块，按注册顺序；补齐轮次语义见 <see cref="Initialize" /> 的「初始化期注册」。
        /// </summary>
        /// <typeparam name="TBase">容器元素类型，须具备初始化契约</typeparam>
        /// <param name="locator">目标容器（Model 容器或 Service 容器）</param>
        /// <returns>本次调用是否初始化过任何模块（供外层跨容器收敛循环判定）</returns>
        static bool InitializePendingModules<TBase>(IGenericLocator<TBase> locator)
            where TBase : class, ICanInitialize
        {
            var initializedAny = false;
            while (true)
            {
                var roundAny = false;
                foreach (var module in locator.GetAll())
                {
                    if (module.Initialized)
                    {
                        continue;
                    }

                    module.Initialize();
                    roundAny = true;
                }

                if (!roundAny)
                {
                    return initializedAny;
                }

                initializedAny = true;
            }
        }

        /// <summary>
        /// 配置上下文模块，子类在此注册 Model 和 Service。
        /// </summary>
        protected abstract void Configure();

        /// <summary>
        /// 子类可选覆写，在释放前执行自定义清理。
        /// <para>这是本类唯一的释放定制点——<see cref="Dispose" /> 非 <c>virtual</c>，不可覆写。</para>
        /// </summary>
        protected virtual void OnDispose() { }
    }
}

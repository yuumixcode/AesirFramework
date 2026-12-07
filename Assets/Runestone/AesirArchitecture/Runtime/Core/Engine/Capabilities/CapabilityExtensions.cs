using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 能力扩展方法集合。
    /// </summary>
    /// <remarks>
    /// 角色类型（Model、Service、Command、Query 等）通过组合细粒度能力接口
    /// （<see cref="ICanGetModel" />、<see cref="ICanGetService" />、<see cref="ICanExecuteCommand" />、
    /// <see cref="ICanExecuteQuery" />）声明自己可执行的操作，而非继承庞大的基类获得全部权限。
    /// <para>
    /// 扩展方法以接口约束（<c>where T : ICanXxx</c>）把访问控制前置到编译期。
    /// <c>ExecuteCommand</c> / <c>ExecuteQuery</c> 在执行前统一经 <see cref="ICanSetContext.SetContext" />
    /// 注入当前上下文，使命令与查询在 <c>Execute</c> 内部具备 <c>GetModel</c> / <c>GetService</c> 能力。
    /// </para>
    /// </remarks>
    public static class CapabilityExtensions
    {
        /// <summary>
        /// 获取已注册的 Model。
        /// </summary>
        /// <typeparam name="T">要获取的 Model 类型，必须实现 <see cref="IModel" /></typeparam>
        /// <returns>已注册且已初始化完成的 Model 实例</returns>
        /// <exception cref="InvalidOperationException">
        /// 未注册时由 <see cref="IContext.GetModel{T}" /> 抛出；已注册但尚未初始化时抛出——注册顺序错误或循环依赖，
        /// 被依赖的 Model 应先注册。详见异常消息。
        /// </exception>
        public static T GetModel<T>(this ICanGetModel self) where T : class, IModel
        {
            var model = self.Context.GetModel<T>();

            if (!model.Initialized)
            {
                throw new InvalidOperationException(
                    $"{AesirArchitectureDebug.ErrorTag} [{self.GetType().Name}] 尝试获取 Model [{typeof(T).Name}]，" +
                    "但该 Model 尚未初始化。这通常表示注册顺序错误或存在循环依赖——" +
                    $"被依赖的 Model 应先注册。请检查 Configure() 中 RegisterModel<{typeof(T).Name}>() 的调用顺序。");
            }

            return model;
        }

        /// <summary>
        /// 获取已注册的 Service。
        /// </summary>
        /// <typeparam name="T">要获取的 Service 类型，必须实现 <see cref="IService" /></typeparam>
        /// <returns>已注册且已初始化完成的 Service 实例</returns>
        /// <exception cref="InvalidOperationException">
        /// 未注册时由 <see cref="IContext.GetService{T}" /> 抛出；已注册但尚未初始化时抛出——
        /// Service 间依赖的注册顺序问题（被依赖者应先注册），或手动实现 <see cref="ICanGetService" /> 的 Model
        /// 在其 <c>OnInitialize</c> 中获取（Model 阶段所有 Service 均未初始化，属两阶段初始化的必然约束）。
        /// 两种原因的修复方式见异常消息。
        /// </exception>
        public static T GetService<T>(this ICanGetService self) where T : class, IService
        {
            var service = self.Context.GetService<T>();

            if (!service.Initialized)
            {
                throw new InvalidOperationException(
                    $"{AesirArchitectureDebug.ErrorTag} [{self.GetType().Name}] 尝试获取 Service [{typeof(T).Name}]，" +
                    "但该 Service 尚未初始化。可能原因与修复方式：\n" + "① Service 间依赖注册顺序靠后——被依赖的 Service 应先注册，" +
                    $"请检查 Configure() 中 RegisterService<{typeof(T).Name}>() 的调用顺序；\n" +
                    "② 调用方是自行实现 ICanGetService 的 Model（IModel 本身不含该能力）且获取发生在其 OnInitialize 中——" +
                    "Context 按「先全部 Model、后全部 Service」两阶段初始化，Model 阶段所有 Service 均未初始化（与注册顺序无关），" +
                    "请改为延迟到运行期方法调用中再获取。");
            }

            return service;
        }

        /// <typeparam name="T">命令类型，必须实现 <see cref="ICommand" /></typeparam>
        public static void ExecuteCommand<T>(this ICanExecuteCommand self, T command) where T : ICommand
        {
            command.SetContext(self.Context);
            command.Execute();
        }

        /// <typeparam name="T">命令类型，必须实现 <see cref="ICommand" /> 并有无参构造函数</typeparam>
        public static void ExecuteCommand<T>(this ICanExecuteCommand self) where T : ICommand, new()
        {
            var command = new T();
            command.SetContext(self.Context);
            command.Execute();
        }

        public static TResult ExecuteQuery<TResult>(this ICanExecuteQuery self, IQuery<TResult> query)
        {
            query.SetContext(self.Context);
            return query.Execute();
        }

        /// <typeparam name="TQuery">查询类型，必须实现 <see cref="IQuery{TResult}" /> 并有无参构造函数</typeparam>
        public static TResult ExecuteQuery<TQuery, TResult>(this ICanExecuteQuery self)
            where TQuery : IQuery<TResult>, new()
        {
            var query = new TQuery();
            query.SetContext(self.Context);
            return query.Execute();
        }
    }
}

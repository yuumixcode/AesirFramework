using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Runestone.AesirArchitecture;
using UnityEngine;
using UnityEngine.SceneManagement;
#if AESIR_MODULES_UNITASK
using System.Threading;
using Cysharp.Threading.Tasks;
#endif
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Runestone.AesirModules
{
    /// <summary>
    /// 场景加载与叠加管理模块（MonoBehaviour 单例）—— 公开 API 全部为静态成员，经 <see cref="Instance" /> 单例转发。
    /// <para>
    /// 语义对齐 Unity 原生 LoadSceneMode：Single 卸载全部场景并重设激活场景；
    /// Additive 纯叠加、不改变激活场景，叠加场景统一记入追踪列表（UnloadScene 卸载时自动移出）。
    /// 具体加载/卸载动作由 <see cref="ISceneLoadHandler" /> 承担：默认是纯 SceneManager 实现；
    /// 工程安装 Addressables 包时，<c>Runestone.AesirModules.Addressables</c> 程序集在加载时自行注册实现，
    /// 本模块即可按同一套 API 加载 Addressable 场景（含路径入参）。注册可在任意时刻进行，
    /// 未注册时 Addressable 场景仍按既有语义记录错误并走失败回调。
    /// </para>
    /// <para>
    /// 加载/卸载完成会同步广播 <see cref="SceneLoadedEvent" /> / <see cref="SceneUnloadedEvent" />
    /// （参数为场景路径），供多个系统订阅场景生命周期。
    /// </para>
    /// <para>
    /// 异步驱动：游戏工程包含 UniTask 时（宏 <c>AESIR_MODULES_UNITASK</c> 由编辑器自动维护），
    /// 内部加载/卸载流程改由 UniTask 驱动，<c>SceneModuleUniTask</c> 适配程序集额外提供可 await 的
    /// UniTask 返回 API；未包含 UniTask 时回退为协程驱动，公开 API 与回调语义完全一致。
    /// </para>
    /// </summary>
    public class SceneModule : AesirMonoBehaviour
    {
        /// <summary>
        /// 预设的启动场景名称（运行时 BootstrapSceneHelper 共用的单一事实来源）。
        /// 仅供编辑器 BootstrapSceneHelper 按名称搜集启动场景使用，本模块运行时不做自动搜索。
        /// </summary>
        public static readonly IReadOnlyList<string> PresetBootstrapSceneNames = new[]
        {
            "Bootstrap", "BootstrapScene", "Bootstrapper", "BootstrapperScene", "bootstrap_scene",
            "bootstrap", "bootstrapper_scene", "bootstrapper"
        };

        /// <summary>
        /// 场景加载完成事件（Single 与 Additive 均触发；参数为场景路径）。在 onCompleted 回调之前广播。
        /// <para>
        /// 静态共享：无论模块实例被重建多少次（宿主被卸载后 <see cref="Instance" /> 懒创建新实例），
        /// 始终是同一个事件对象——DDOL 常驻系统持有的监听句柄不会因实例更替而静默失效。
        /// </para>
        /// </summary>
        static readonly MiniEvent<string> _sceneLoadedEvent = new MiniEvent<string>();

        /// <summary>
        /// 场景卸载完成事件（参数为场景路径）。在 onUnloaded / onAllUnloaded 回调之前广播。
        /// 静态共享的理由同 <see cref="_sceneLoadedEvent" />。
        /// </summary>
        static readonly MiniEvent<string> _sceneUnloadedEvent = new MiniEvent<string>();

        /// <summary>
        /// 当前场景加载实现。null 表示走默认 <see cref="SceneManagerSceneLoadHandler.Instance" />。
        /// 静态字段：注册、注销与读取都不依赖模块实例，也不要求在任何「首次使用」之前完成。
        /// </summary>
        static ISceneLoadHandler s_sceneLoadHandler;

        /// <summary>
        /// 是否将本物体加入 DontDestroyOnLoad 场景。仅在本物体为根物体（场景预放置）时生效；
        /// 运行时自动创建于 <see cref="AesirModules" /> 宿主下时跟随宿主的 DDOL 决策，本字段不参与判断。
        /// </summary>
        [SerializeField]
        bool dontDestroyOnLoad = true;

#if ODIN_INSPECTOR
        [DetailedInfoBox("预放置须知",
            "建议保持 Dont Destroy On Load 开启：Single 加载会卸载所有旧场景，关闭 DDOL 的本模块实例将随场景销毁，进行中的加载回调会随流程一并中断。")]
        [LabelText("自定义启动场景")]
#endif
        [SerializeField]
        SceneAssetWrapper bootstrapScene;

        /// <summary>
        /// 叠加场景路径列表，追踪所有经本模块 Additive 加载、尚未卸载的场景
        /// </summary>
        readonly List<string> _addedScenePaths = new List<string>();

        /// <summary>
        /// 进行中的 Single 加载会卸掉的场景键快照。在 <see cref="BeginLoad" /> 发起加载前采集：
        /// Single 的卸载由引擎在加载内部完成，加载期间 <see cref="ReconcileUnloadedScene" /> 就会把
        /// 叠加追踪移空，完成时再读 <see cref="_addedScenePaths" /> 已经拿不到这些键。
        /// </summary>
        readonly List<string> _pendingSingleDiscardKeys = new List<string>();

        /// <summary>
        /// UnloadAll 迭代快照缓冲区（复用，Clear 保留容量）。
        /// 广播期间监听者嵌套加载/卸载只改 <see cref="_addedScenePaths" />，不干扰本趟快照迭代；
        /// 每个场景卸载成功即同步移出追踪，批量卸载期间 <see cref="AddedScenePaths" /> 始终反映真实状态。
        /// </summary>
        readonly List<string> _unloadSnapshotBuffer = new List<string>();

        /// <summary>
        /// 当前 Single 场景的标识键（null = 尚未经本模块加载过 Single 场景）。
        /// Addressables 场景的 <see cref="Scene.path" /> 可能为空（Bundle 内场景），无法从
        /// <see cref="_lastLoadedScene" /> 反查键，故单独保存；Single 加载完成后用它通知实现丢弃旧句柄。
        /// </summary>
        string _currentSingleSceneKey;

        /// <summary>
        /// 最后一个已经加载的场景。MonoBehaviour 运行状态一律使用显式非序列化字段（自动属性 backing field
        /// 会被场景序列化残留，跨 Play 污染状态）。
        /// </summary>
        Scene _lastLoadedScene;

        /// <summary>
        /// 进行中的 Single 加载路径（null = 无）。<see cref="BeginLoad" /> 据此拒绝并发的第二个 Single 请求：
        /// 两个 Single 各自记账会让先完成者取回已被后者卸掉的场景（伪错误 + 事件双广播）。
        /// </summary>
        string _pendingSingleLoadPath;

        /// <summary>
        /// 批量卸载重入深度。<see cref="SceneUnloadedEvent" /> 的监听者回调内再调 UnloadAllAddedScenes 时，
        /// 内层改用局部快照迭代——复用缓冲是单实例资源，两层流程共用同一 List 会让内层 finally Clear
        /// 清空外层正在迭代的列表（外层提前退出、剩余场景漏卸而 onAllUnloaded 仍误报完成）。
        /// </summary>
        int _unloadDepth;

        #region 公开 API — 加载实现注册

        /// <summary>
        /// 注册场景加载实现，接管后续所有加载/卸载动作（含 Addressable 场景）。
        /// <para>
        /// 可在任意时刻调用：注册前的加载走默认 SceneManager 实现，注册后的加载自动走新实现；
        /// 不存在「必须在首次使用前注册」的顺序约束。重复注册覆盖前一个实现。
        /// </para>
        /// 通常由可选程序集 <c>Runestone.AesirModules.Addressables</c> 在加载时自行调用，业务代码无需关心。
        /// </summary>
        public static void RegisterSceneLoadHandler(ISceneLoadHandler handler)
        {
            s_sceneLoadHandler = handler;
        }

        /// <summary>
        /// 注销场景加载实现，恢复到默认 SceneManager 实现。用于测试隔离与可选程序集卸载场景。
        /// </summary>
        public static void UnregisterSceneLoadHandler()
        {
            s_sceneLoadHandler = null;
        }

        /// <summary>当前生效的加载实现（未注册时为默认 SceneManager 实现）。</summary>
        static ISceneLoadHandler ActiveSceneLoadHandler =>
            s_sceneLoadHandler ?? SceneManagerSceneLoadHandler.Instance;

        #endregion

        #region 公开 API — 场景加载与卸载

        /// <summary>
        /// 加载场景（静态门面）。Single 模式：卸载全部场景、重设激活场景、加载成功后清空叠加追踪（失败时保留）。
        /// 可传入完成/失败回调与逐帧进度回调（0-1，已按激活上限归一化——上限配置于 <see cref="SceneModuleConfigSO" />，默认 0.9）。
        /// </summary>
        public static void LoadSceneSingle(string scenePath,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null)
        {
            Instance.LoadScene(scenePath, null, onCompleted, onFailed, onProgress, LoadSceneMode.Single);
        }

        /// <summary>
        /// 加载场景（静态门面）。Single 模式。通过 <see cref="SceneAssetWrapper" /> 指定场景。
        /// 引用无效（空/不在 BuildSettings）走失败回调；Addressable 场景在注册了加载实现时按地址加载，
        /// 未注册时保持既有语义（记录错误并走失败回调）。
        /// </summary>
        public static void LoadSceneSingle(SceneAssetWrapper sceneRef,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null)
        {
            if (sceneRef != null && sceneRef.State == SceneAssetWrapperState.Addressable)
            {
                LoadAddressable(sceneRef, onCompleted, onFailed, onProgress, LoadSceneMode.Single);
                return;
            }

            if (!TryGetLoadablePath(sceneRef, onFailed, out var path))
            {
                return;
            }

            LoadSceneSingle(path, onCompleted, onFailed, onProgress);
        }

        /// <summary>
        /// 加载场景（静态门面）。Additive 模式：纯叠加、不改变激活场景（对齐 Unity 原生语义），并记入叠加追踪。
        /// 可传入完成/失败回调与逐帧进度回调（0-1，已按激活上限归一化——上限配置于 <see cref="SceneModuleConfigSO" />，默认 0.9）。
        /// <para>
        /// 约定：请勿对同一路径重复叠加加载——Unity 会加载两个场景实例，而追踪列表按路径粒度只记录一次，
        /// <see cref="UnloadScene(string, Action, Action)" /> 按路径卸载时只卸载其中一个实例，剩余实例将脱离追踪。
        /// </para>
        /// </summary>
        public static void LoadSceneAdditive(string scenePath,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null)
        {
            Instance.LoadScene(scenePath, null, onCompleted, onFailed, onProgress, LoadSceneMode.Additive);
        }

        /// <summary>
        /// 加载场景（静态门面）。Additive 模式。通过 <see cref="SceneAssetWrapper" /> 指定场景。
        /// 引用无效（空/不在 BuildSettings）走失败回调；Addressable 场景在注册了加载实现时按地址加载，
        /// 未注册时保持既有语义（记录错误并走失败回调）。
        /// </summary>
        public static void LoadSceneAdditive(SceneAssetWrapper sceneRef,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null)
        {
            if (sceneRef != null && sceneRef.State == SceneAssetWrapperState.Addressable)
            {
                LoadAddressable(sceneRef, onCompleted, onFailed, onProgress, LoadSceneMode.Additive);
                return;
            }

            if (!TryGetLoadablePath(sceneRef, onFailed, out var path))
            {
                return;
            }

            LoadSceneAdditive(path, onCompleted, onFailed, onProgress);
        }

        /// <summary>
        /// 卸载场景（静态门面）。若该场景在叠加追踪列表中则自动移出。可传入卸载完成/失败回调。
        /// </summary>
        public static void UnloadScene(string scenePath, Action onUnloaded = null, Action onFailed = null)
        {
            Instance.UnloadSceneCore(scenePath, null, onUnloaded, onFailed);
        }

        /// <summary>
        /// 卸载场景（静态门面）。通过 <see cref="SceneAssetWrapper" /> 指定场景。
        /// </summary>
        public static void UnloadScene(SceneAssetWrapper sceneRef,
            Action onUnloaded = null,
            Action onFailed = null)
        {
            if (sceneRef == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, "场景引用为空，无法卸载。");
                onFailed?.Invoke();
                return;
            }

            if (sceneRef.State == SceneAssetWrapperState.Addressable)
            {
                if (s_sceneLoadHandler == null)
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                        $"场景 {sceneRef} 为 Addressable 场景，未注册加载实现，无法卸载。");
                    onFailed?.Invoke();
                    return;
                }

                sceneRef.TryGetScenePath(out var addressablePath);
                Instance.UnloadSceneCore(addressablePath, sceneRef, onUnloaded, onFailed);
                return;
            }

            if (!sceneRef.TryGetScenePath(out var path))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, "场景引用为空，无法卸载。");
                onFailed?.Invoke();
                return;
            }

            UnloadScene(path, onUnloaded, onFailed);
        }

        /// <summary>
        /// 把已加载的指定场景设为激活场景（静态门面，纯静态操作，不会创建模块实例）。
        /// 多场景叠加工作流的高频操作，决定光照设置来源与 Instantiate 默认落点。
        /// 对齐 Unity 原生 SetActiveScene 语义，返回是否成功；场景未加载或引用无效时输出错误并返回 false。
        /// </summary>
        public static bool SetActiveScene(string scenePath)
        {
            var scene = SceneManager.GetSceneByPath(scenePath);
            if (!scene.IsValid())
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, $"场景未加载，无法设为激活场景: {scenePath}");
                return false;
            }

            SceneManager.SetActiveScene(scene);
            return true;
        }

        /// <summary>
        /// 把已加载的指定场景设为激活场景（静态门面）。通过 <see cref="SceneAssetWrapper" /> 指定场景。
        /// </summary>
        public static bool SetActiveScene(SceneAssetWrapper sceneRef)
        {
            if (sceneRef == null || !sceneRef.TryGetLoadedScene(out var scene))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    $"场景引用无效或场景未加载，无法设为激活场景: {sceneRef}");
                return false;
            }

            SceneManager.SetActiveScene(scene);
            return true;
        }

        /// <summary>
        /// 重新加载当前激活场景（静态门面）。异步 Single 模式，加载成功后清空叠加场景追踪。
        /// 编辑器中激活场景尚未保存（无有效路径）时走失败回调。
        /// </summary>
        public static void ReloadScene(Action onCompleted = null, Action onFailed = null)
        {
            var path = SceneManager.GetActiveScene().path;
            if (string.IsNullOrEmpty(path))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, "当前激活场景未保存（无有效路径），无法重载。");
                onFailed?.Invoke();
                return;
            }

            LoadSceneSingle(path, onCompleted, onFailed);
        }

        /// <summary>
        /// 卸载所有经本模块叠加加载的场景（静态门面）。单个场景卸载失败（场景已被外部卸载）时跳过并告警，不影响其余场景。
        /// 可传入全部卸载完成回调。
        /// </summary>
        public static void UnloadAllAddedScenes(Action onAllUnloaded = null)
        {
            Instance.UnloadAllAddedScenesCore(onAllUnloaded);
        }

        #endregion

        #region 公开 API — 状态与事件

        /// <summary>
        /// 最后一个已经加载的场景，Scene 结构体（静态门面，经单例转发）。
        /// </summary>
        /// <remarks>
        /// 只读查询，<b>不创建模块实例</b>：无实例时返回 <c>default</c>（等价于"本模块尚未加载过任何场景"）。
        /// </remarks>
        public static Scene LastLoadedScene
        {
            get
            {
                TryGetExisting(out var module);
                return module != null ? module._lastLoadedScene : default;
            }
        }

        /// <summary>
        /// 叠加场景路径（只读快照，静态门面）。含所有经本模块 Additive 加载、尚未卸载的场景。
        /// <para>
        /// 返回 <see cref="_addedScenePaths" /> 的副本：调用方既无法回转 <c>List&lt;string&gt;</c> 修改模块状态，
        /// 也不会在监听者于广播回调里触发 CompleteLoad / CompleteUnload 时被抛
        /// <see cref="InvalidOperationException" />。本属性不在逐帧路径上（仅状态查询与测试断言使用），无需缓存。
        /// </para>
        /// </summary>
        /// <remarks>
        /// 只读查询，<b>不创建模块实例</b>：无实例时返回空列表（等价于"没有本模块加载的叠加场景"）。
        /// </remarks>
        public static IReadOnlyList<string> AddedScenePaths
        {
            get
            {
                TryGetExisting(out var module);
                return module != null
                    ? (IReadOnlyList<string>)module._addedScenePaths.ToArray()
                    : Array.Empty<string>();
            }
        }

        /// <summary>
        /// 场景加载完成事件（静态门面）。Single 与 Additive 均触发；参数为场景路径。
        /// 在 onCompleted 回调之前广播。事件对象为静态共享，访问不创建模块实例。
        /// </summary>
        public static MiniEvent<string> SceneLoadedEvent => _sceneLoadedEvent;

        /// <summary>
        /// 场景卸载完成事件（静态门面）。参数为场景路径。在 onUnloaded / onAllUnloaded 回调之前广播。
        /// 事件对象为静态共享，访问不创建模块实例。
        /// </summary>
        public static MiniEvent<string> SceneUnloadedEvent => _sceneUnloadedEvent;

        /// <summary>
        /// 启动场景引用（静态门面，经单例转发）。编辑器 BootstrapSceneHelper 的工作流之外，
        /// 供用户代码读取路径/名称自行编排启动流程。预放置实例的序列化字段非 null 时优先返回；
        /// 未赋值时回退 <see cref="SceneModuleConfigSO" /> 的全局启动场景（无需预放置即可在 Project 窗口配置），
        /// 两者均未配置时返回 null。
        /// </summary>
        public static SceneAssetWrapper BootstrapSceneAssetWrapper
        {
            get
            {
                // 只读查询，不创建模块实例：无实例时直接回退配置资产的全局启动场景
                TryGetExisting(out var module);
                var instanceScene = module != null ? module.bootstrapScene : null;
                return instanceScene != null ? instanceScene : SceneModuleConfigSO.Instance.bootstrapScene;
            }
        }

        #endregion

        #region 单例 & 生命周期

        static SceneModule _instance;

        /// <summary>
        /// 全局单例入口。
        /// 优先在已加载场景中查找预放置的实例；未找到时在 <see cref="AesirModules" />（DDOL）下创建子物体。
        /// </summary>
        public static SceneModule Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // 尝试在已加载的场景中查找预放置的实例（只采纳激活状态下的实例——失活物体无法启动协程）
                _instance = FindUsableExisting();
                if (_instance != null)
                {
                    return _instance;
                }

                // 未找到预放置实例 → 在 AesirModules 下创建（跟随父级 DDOL）
                _instance = AesirModules.GetOrAddChild<SceneModule>();
                return _instance;
            }
        }

        /// <summary>
        /// 非创建式单例获取：实例不存在时返回 <c>false</c>，<b>不触发懒创建</b>
        /// （与 <see cref="UIModule.TryGetExisting" /> 同款）。
        /// </summary>
        /// <remarks>
        /// 供"只读状态查询"使用：读 <see cref="LastLoadedScene" /> / <see cref="AddedScenePaths" /> /
        /// <see cref="BootstrapSceneAssetWrapper" /> 这类纯状态时不应凭空造出 <c>[Aesir Modules]</c> 宿主——
        /// 旧行为在场景卸载、编辑器工具或"启动即查询"的调用点会留下一个跟着 DDOL 走的空壳模块
        /// （其 Inspector 配置与运行状态全为默认值，却看起来像已就绪）。
        /// 写操作（加载 / 卸载 / 设置激活场景）仍走 <see cref="Instance" />：它们本就需要一个模块宿主。
        /// </remarks>
        /// <param name="module">找到时输出现有实例；否则输出 <c>null</c></param>
        /// <returns>存在可用实例则返回 <c>true</c></returns>
        internal static bool TryGetExisting(out SceneModule module)
        {
            if (_instance == null)
            {
                _instance = FindUsableExisting();
            }

            module = _instance;
            return _instance != null;
        }

        /// <summary>
        /// 在已加载场景中查找可用的预放置实例（含未激活搜索，但只采纳激活状态下的实例）。
        /// </summary>
        /// <remarks>
        /// 含未激活对象搜索的原因：未激活的预放置实例不会被 Awake 赋值到 <see cref="_instance" />，
        /// Exclude 搜索会让它被判为不存在而重复创建。但失活物体无法启动协程
        /// （<c>StartCoroutine</c> 对未激活物体抛 UnityException），采纳失活实例会让首次加载直接崩溃，
        /// 故找到的全部失活时跳过并提示，仍走运行时新建路径。
        /// </remarks>
        static SceneModule FindUsableExisting()
        {
            // 使用 FindObjectsByType 而非 FindAnyObjectByType：需遍历挑出激活实例（后者依赖 InstanceID 排序，Unity 6 已废弃其近亲 FindFirstObjectByType）
            var found = FindObjectsByType<SceneModule>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < found.Length; i++)
            {
                if (found[i].gameObject.activeInHierarchy)
                {
                    return found[i];
                }
            }

            if (found.Length > 0)
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                    "检测到失活状态下的 SceneModule 预放置实例，已跳过（失活物体无法启动加载协程）——请激活该物体或移除该预放置组件，模块已改为运行时新建。");
            }

            return null;
        }

        /// <summary>
        /// 兼容 Enter Play Mode（跳过域重载）的静态状态重置。
        /// </summary>
        /// <remarks>
        /// 共享事件只清空监听者、不重建对象——保持「同一次 Play 内事件对象恒定」不变，
        /// 同时避免上一轮 Play 的监听者泄漏到本轮（对齐重建实例时的清零效果）。
        /// <para>
        /// 注册的实现也是静态字段，关闭域重载时不会回落到初始值，必须在此显式清空；
        /// 注册程序集在 <c>RuntimeInitializeOnLoadMethod(BeforeSceneLoad)</c> 阶段重新注册，
        /// 该阶段晚于本方法的 <c>SubsystemRegistration</c>，因此每次进入运行时都先重置再注册。
        /// </para>
        /// </remarks>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
            s_sceneLoadHandler = null;
            _sceneLoadedEvent.Dispose();
            _sceneUnloadedEvent.Dispose();
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 对齐 RAA 先例：只销毁本组件，不连带销毁用户同物体上的其他组件
                Destroy(this);
                return;
            }

            _instance = this;

            // 非根物体（运行时自动创建于 [Aesir Modules] 宿主下）时 DDOL 跟随宿主，本字段不参与判断
            if (dontDestroyOnLoad && transform.root == transform)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        void OnEnable()
        {
            // 外部（原生 SceneManager API）卸载场景时的记账对账：本模块自己的卸载流程先经 CompleteUnload
            // 移出追踪（此处的 RemoveAll 幂等），只有绕过本模块的卸载会在这里真正移除并告警。
            SceneManager.sceneUnloaded += ReconcileUnloadedScene;
        }

        void OnDisable()
        {
            SceneManager.sceneUnloaded -= ReconcileUnloadedScene;

            // 物体失活/销毁会中断所有协程且协程 finally 不保证执行——在此配平瞬态操作状态，
            // 防止宿主被杀后残留（UniTask 分支有语言级 finally 保证，此处兜底协程分支）。
            // 挂起的 Single 加载路径与 _unloadDepth 同属瞬态操作态：不清空会让后续 Single 加载被永久拒绝。
            _unloadDepth = 0;
            _unloadSnapshotBuffer.Clear();
            _pendingSingleLoadPath = null;
            _pendingSingleDiscardKeys.Clear();
        }

        /// <summary>
        /// 引擎场景卸载对账：从叠加追踪列表移出被卸载场景的路径。
        /// 覆盖两条路径——外部原生 <c>SceneManager.UnloadSceneAsync</c> 卸掉追踪中的场景（防 <see cref="AddedScenePaths" /> 虚报）、
        /// 外部 Single 加载杀掉全部追踪场景（引擎对每个被卸场景都会广播一次，逐一对账即全部清干净）。
        /// </summary>
        internal void ReconcileUnloadedScene(Scene scene)
        {
            var path = scene.path;
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            if (_addedScenePaths.RemoveAll(p => p == path) > 0)
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                    $"检测到经外部 API 卸载的追踪场景，已自动移出叠加追踪: {path}（请统一经 SceneModule 卸载，避免记账失真）");
            }
        }

        void OnDestroy()
        {
            if (_instance != null && _instance == this)
            {
                _instance = null;
            }
        }

        #endregion

        #region 内部实现

        /// <summary>
        /// 校验 <see cref="SceneAssetWrapper" /> 能否经 BuildSettings 途径加载：
        /// 空引用、不安全引用（不在 BuildSettings）、Addressable 场景都会被拒绝并触发失败回调。
        /// </summary>
        static bool TryGetLoadablePath(SceneAssetWrapper sceneRef, Action onFailed, out string path)
        {
            path = null;
            if (sceneRef == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    "场景引用为空（SceneAssetWrapper == null）。");
                onFailed?.Invoke();
                return false;
            }

            var state = sceneRef.State;
            if (state == SceneAssetWrapperState.Addressable)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    $"场景 {sceneRef} 为 Addressable 场景，SceneModule 无法加载，请通过 Addressables API 加载。");
                onFailed?.Invoke();
                return false;
            }

            if (!sceneRef.TryGetScenePath(out path) || state == SceneAssetWrapperState.Unsafe)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    $"场景引用无效（不在 BuildSettings）：{sceneRef}");
                onFailed?.Invoke();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Addressable 场景的加载路由。未注册实现时保持既有语义（错误 + 失败回调）；
        /// 已注册时把场景引用交给实现解析地址并启动加载，记账仍由本模块的加载流程统一完成。
        /// </summary>
        static void LoadAddressable(SceneAssetWrapper sceneRef,
            Action onCompleted,
            Action onFailed,
            Action<float> onProgress,
            LoadSceneMode mode)
        {
            if (s_sceneLoadHandler == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    $"场景 {sceneRef} 为 Addressable 场景，SceneModule 无法加载，请通过 Addressables API 加载。");
                onFailed?.Invoke();
                return;
            }

            sceneRef.TryGetScenePath(out var path);
            Instance.LoadScene(path, sceneRef, onCompleted, onFailed, onProgress, mode);
        }

        /// <summary>
        /// 校验加载入参并取得异步操作，加载流程的公共入口。
        /// 游戏工程包含 UniTask 时（<c>AESIR_MODULES_UNITASK</c>）由 UniTask 驱动逐帧等待与完成回调，
        /// 否则回退为协程驱动——两者共享校验与完成记账，公开 API 与回调语义完全一致。
        /// </summary>
        void LoadScene(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onCompleted,
            Action onFailed,
            Action<float> onProgress,
            LoadSceneMode mode)
        {
#if AESIR_MODULES_UNITASK
            LoadSceneAsyncInternal(scenePath, sceneRef, onCompleted, onFailed, onProgress, mode).Forget();
#else
            StartCoroutine(LoadSceneInternal(scenePath, sceneRef, onCompleted, onFailed, onProgress, mode));
#endif
        }

        /// <summary>
        /// 卸载场景流程的公共入口（异步驱动的选择同 <see cref="LoadScene" />）。
        /// </summary>
        void UnloadSceneCore(string scenePath, SceneAssetWrapper sceneRef, Action onUnloaded, Action onFailed)
        {
#if AESIR_MODULES_UNITASK
            UnloadSceneAsyncInternal(scenePath, sceneRef, onUnloaded, onFailed).Forget();
#else
            StartCoroutine(UnloadSceneInternal(scenePath, sceneRef, onUnloaded, onFailed));
#endif
        }

        /// <summary>
        /// 批量卸载叠加场景流程的公共入口（异步驱动的选择同 <see cref="LoadScene" />）。
        /// </summary>
        void UnloadAllAddedScenesCore(Action onAllUnloaded)
        {
#if AESIR_MODULES_UNITASK
            UnloadAllAddedScenesAsyncInternal(onAllUnloaded).Forget();
#else
            StartCoroutine(UnloadAllAddedScenesInternal(onAllUnloaded));
#endif
        }

        /// <summary>
        /// 加载进度归一化上限：取自模块配置 <see cref="SceneModuleConfigSO" />（默认 0.9），
        /// 每次加载时读取（协程与 UniTask 两条驱动路径共用）；钳制到 (0, 1] 防止误配置造成除零或反向进度。
        /// </summary>
        static float ProgressCap => Mathf.Clamp(SceneModuleConfigSO.Instance.progressCap, 0.01f, 1f);

        /// <summary>
        /// 校验加载入参并取得 <see cref="ISceneLoadOperation" />（协程与 UniTask 两条驱动路径共用）。
        /// 具体动作交给 <see cref="ActiveSceneLoadHandler" />；Single 模式带并发互斥：
        /// 进行中时同路径请求幂等忽略（回调交给进行中的那次）、异路径请求拒绝并走失败回调。
        /// </summary>
        bool BeginLoad(string scenePath,
            SceneAssetWrapper sceneRef,
            LoadSceneMode mode,
            Action onFailed,
            out ISceneLoadOperation operation,
            out string resolvedKey)
        {
            resolvedKey = scenePath;
            if (string.IsNullOrEmpty(scenePath) && sceneRef == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, $"无效场景路径: {scenePath}");
                onFailed?.Invoke();
                operation = null;
                return false;
            }

            if (mode == LoadSceneMode.Single && _pendingSingleLoadPath != null)
            {
                if (string.Equals(_pendingSingleLoadPath, scenePath, StringComparison.Ordinal))
                {
                    // 幂等忽略：进行中的那次加载会广播事件并触发回调，重复请求直接丢弃
                    AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                        $"Single 场景加载进行中，忽略重复请求: {scenePath}");
                }
                else
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                        $"Single 场景加载进行中，拒绝新的 Single 加载: {scenePath}（进行中: {_pendingSingleLoadPath}）。请在完成回调后再发起下一次切换。");
                    onFailed?.Invoke();
                }

                operation = null;
                return false;
            }

            operation = ActiveSceneLoadHandler.BeginLoad(scenePath, sceneRef, mode, out resolvedKey);
            if (operation == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                    $"无法加载场景: {resolvedKey ?? scenePath}");
                onFailed?.Invoke();
                return false;
            }

            if (mode == LoadSceneMode.Single)
            {
                _pendingSingleLoadPath = resolvedKey;
                CaptureSingleLoadDiscardKeys(resolvedKey);
            }

            return true;
        }

        /// <summary>
        /// 校验卸载入参并取得 <see cref="ISceneLoadOperation" />（协程与 UniTask 两条驱动路径共用）。
        /// 具体动作交给 <see cref="ActiveSceneLoadHandler" />。
        /// </summary>
        bool BeginUnload(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onFailed,
            out ISceneLoadOperation operation,
            out string resolvedKey)
        {
            resolvedKey = scenePath;
            if (string.IsNullOrEmpty(scenePath) && sceneRef == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, $"无效场景路径: {scenePath}");
                onFailed?.Invoke();
                operation = null;
                return false;
            }

            // 仅剩一个"真实"场景时（Single 加载后叠加追踪被清空）卸载会由引擎直接报原始错误，
            // 此处提前拦截并给出模块自身可操作的失败反馈。
            // 注意不能直接用 SceneManager.sceneCount：它把 DontDestroyOnLoad 伪场景计入，
            // 而本框架默认 DDOL 常驻（AesirModules / EventModule / AudioModule 均在 DDOL），
            // 真实场景只剩一个时 sceneCount 通常为 2，直接比较会漏判。
            // Addressable 场景卸载走实现自己的句柄，不受 SceneManager「至少保留一个场景」限制。
            if (sceneRef == null && CountLoadedRealScenes() <= 1)
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                    $"当前仅剩一个已加载场景，无法卸载: {scenePath}（请改用 Single 模式加载目标场景完成切换）");
                onFailed?.Invoke();
                operation = null;
                return false;
            }

            operation = ActiveSceneLoadHandler.BeginUnload(scenePath, sceneRef, out resolvedKey);
            if (operation == null)
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                    $"场景卸载失败或场景不存在: {resolvedKey ?? scenePath}");
                onFailed?.Invoke();
                return false;
            }

            return true;
        }

        /// <summary>Unity 的 DontDestroyOnLoad 伪场景名——它不承载关卡内容，不计入"可卸载的真实场景"。</summary>
        const string DontDestroyOnLoadSceneName = "DontDestroyOnLoad";

        /// <summary>
        /// 统计已加载的真实场景数量（排除 <see cref="DontDestroyOnLoadSceneName" /> 伪场景）。
        /// </summary>
        /// <remarks>
        /// 直接用 <c>SceneManager.sceneCount</c> 会因 DDOL 常驻而虚高（见调用点的说明），
        /// 故按场景逐个判定。
        /// </remarks>
        /// <returns>已加载且非 DDOL 伪场景的场景数量</returns>
        static int CountLoadedRealScenes()
        {
            var count = 0;
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.name != DontDestroyOnLoadSceneName)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 采集本次 Single 加载会卸掉的场景键：先前的叠加追踪场景 + 当前 Single 场景，
        /// 排除本次正在加载的键（同路径重载时实现会为该键存入新句柄）。
        /// 必须在发起加载前采集——引擎在 Single 加载内部卸旧场景时，场景卸载回调会先把追踪列表清空。
        /// </summary>
        void CaptureSingleLoadDiscardKeys(string loadedKey)
        {
            _pendingSingleDiscardKeys.Clear();

            for (var i = 0; i < _addedScenePaths.Count; i++)
            {
                AddStaleKey(_addedScenePaths[i]);
            }

            AddStaleKey(_currentSingleSceneKey);

            void AddStaleKey(string key)
            {
                if (string.IsNullOrEmpty(key) ||
                    string.Equals(key, loadedKey, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                // 与实现侧句柄表的键比较口径一致（OrdinalIgnoreCase），避免大小写差异导致重复或误删
                for (var i = 0; i < _pendingSingleDiscardKeys.Count; i++)
                {
                    if (string.Equals(_pendingSingleDiscardKeys[i], key, StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                _pendingSingleDiscardKeys.Add(key);
            }
        }

        /// <summary>
        /// 把已失效的场景键交给支持清理的实现。只有额外实现 <see cref="ISceneLoadHandlerDiscardListener" />
        /// 的实现会收到通知；无状态实现（含默认 SceneManager 实现）不承担该职责。
        /// </summary>
        void NotifyHandlerDiscardUnloadedScenes()
        {
            if (_pendingSingleDiscardKeys.Count > 0 &&
                ActiveSceneLoadHandler is ISceneLoadHandlerDiscardListener listener)
            {
                listener.DiscardUnloadedScenes(_pendingSingleDiscardKeys);
            }
        }

        /// <summary>
        /// 加载完成后的统一记账：进度收尾到 1.0、LastLoadedScene 更新、Single 清空叠加追踪并重设激活场景
        /// / Additive 登记追踪、广播 SceneLoadedEvent、触发 onCompleted。
        /// </summary>
        void CompleteLoad(string scenePath,
            LoadSceneMode mode,
            Action<float> onProgress,
            Action onCompleted,
            Scene loadedScene)
        {
            onProgress?.Invoke(1f);

            if (mode == LoadSceneMode.Single)
            {
                // Single 加载已卸载全部旧场景，叠加追踪随之失效——加载成功后才清空（失败时保留旧追踪）；
                // 带缓存的实现在此之前收到丢弃通知（旧句柄已随场景卸载失效，不能再对它发起卸载）。
                NotifyHandlerDiscardUnloadedScenes();
                _currentSingleSceneKey = scenePath;
                _addedScenePaths.Clear();
                _pendingSingleLoadPath = null;
                _pendingSingleDiscardKeys.Clear();
            }

            // Addressables 实现可直接给出真实 Scene（Bundle 内场景按路径查不回来），此处优先采纳；
            // 默认 SceneManager 实现给回的场景无效时保留既有路径/名称回退逻辑。
            _lastLoadedScene = loadedScene.IsValid() ? loadedScene : ResolveLoadedScene(scenePath);
            if (mode == LoadSceneMode.Single)
            {
                if (_lastLoadedScene.IsValid())
                {
                    SceneManager.SetActiveScene(_lastLoadedScene);
                }
                else
                {
                    // 路径大小写/归一化差异或按名重名时两个查找都取不回——记录错误而非抛异常
                    AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag,
                        $"场景加载完成但未能按路径或名称取回有效场景，跳过激活: {scenePath}");
                }
            }
            else if (!_addedScenePaths.Contains(scenePath))
            {
                // 重复叠加同一路径时按路径粒度只追踪一次
                _addedScenePaths.Add(scenePath);
            }

            _sceneLoadedEvent.Invoke(scenePath);
            onCompleted?.Invoke();
        }

        /// <summary>
        /// 按入参取回已加载的场景：<c>LoadSceneAsync</c> 同时接受完整资产路径（<c>Assets/.../Xxx.unity</c>）与裸场景名，
        /// 记账取回时先按路径查、失败再按名称回退——保证两种传参下 <see cref="LastLoadedScene" />、
        /// 激活场景设置与事件广播全部正常（推荐完整路径：BuildSettings 粒度即路径，含目录防重名歧义）。
        /// </summary>
        internal static Scene ResolveLoadedScene(string scenePath)
        {
            var scene = SceneManager.GetSceneByPath(scenePath);
            if (!scene.IsValid())
            {
                // 裸名（仅场景名）加载时 GetSceneByPath 取不回——按名回退（名字从入参提取，裸名入参本身就是名字）
                var sceneName = scenePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase)
                    ? Path.GetFileNameWithoutExtension(scenePath)
                    : scenePath;
                scene = SceneManager.GetSceneByName(sceneName);
            }

            return scene;
        }

        /// <summary>
        /// 卸载完成后的统一记账：移出叠加追踪、广播 SceneUnloadedEvent、触发 onUnloaded。
        /// </summary>
        void CompleteUnload(string scenePath, Action onUnloaded)
        {
            _addedScenePaths.RemoveAll(p => p == scenePath);
            _sceneUnloadedEvent.Invoke(scenePath);
            onUnloaded?.Invoke();
        }

        /// <summary>
        /// 取批量卸载的迭代快照：重入（嵌套调用）时改用局部快照，顶层复用共享缓冲（Clear 保留容量）。
        /// </summary>
        List<string> AcquireUnloadSnapshot() => _unloadDepth > 0 ? new List<string>() : _unloadSnapshotBuffer;

        #region 协程驱动（默认实现）

        IEnumerator LoadSceneInternal(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onCompleted,
            Action onFailed,
            Action<float> onProgress,
            LoadSceneMode mode)
        {
            if (!BeginLoad(scenePath, sceneRef, mode, onFailed, out var operation, out var resolvedKey))
            {
                yield break;
            }

            // BeginLoad 成功后才进入 try：Single 挂起态已置位，须保证异常退出时配平。
            // 逐帧轮询而非 yield return op：onProgress 需要每帧报告归一化进度
            try
            {
                while (!operation.IsDone)
                {
                    onProgress?.Invoke(Mathf.Min(operation.Progress / ProgressCap, 1f));
                    yield return null;
                }

                if (!operation.Succeeded)
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, $"场景加载失败: {resolvedKey}");
                    onFailed?.Invoke();
                    yield break;
                }

                CompleteLoad(resolvedKey, mode, onProgress, onCompleted, operation.LoadedScene);
            }
            finally
            {
                // onProgress 抛异常等中断路径清空挂起态（成功路径 CompleteLoad 已清空，此处幂等）；
                // 宿主失活/销毁路径协程 finally 不保证执行，由 OnDisable 兜底。
                if (mode == LoadSceneMode.Single)
                {
                    _pendingSingleLoadPath = null;
                    _pendingSingleDiscardKeys.Clear();
                }
            }
        }

        IEnumerator UnloadSceneInternal(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onUnloaded,
            Action onFailed)
        {
            if (!BeginUnload(scenePath, sceneRef, onFailed, out var operation, out var resolvedKey))
            {
                yield break;
            }

            while (!operation.IsDone)
            {
                yield return null;
            }

            CompleteUnload(resolvedKey, onUnloaded);
        }

        IEnumerator UnloadAllAddedScenesInternal(Action onAllUnloaded)
        {
            var snapshot = AcquireUnloadSnapshot();
            _unloadDepth++;
            try
            {
                // 遍历快照：广播期间监听者可能嵌套加载/卸载（修改 _addedScenePaths），
                // 基于快照迭代不被干扰；广播期间新叠加的场景不在本趟卸载范围内
                snapshot.AddRange(_addedScenePaths);
                for (var i = 0; i < snapshot.Count; i++)
                {
                    var scenePath = snapshot[i];
                    var operation = ActiveSceneLoadHandler.BeginUnload(scenePath, null, out var unloadedKey);
                    if (operation == null)
                    {
                        // 单个场景已被外部卸载（或不存在）时跳过，不影响其余场景；
                        // 不存在的场景同步移出追踪（追踪残留属陈旧状态）
                        AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                            $"场景卸载失败或场景不存在，已跳过: {scenePath}");
                        _addedScenePaths.RemoveAll(p => p == scenePath);
                        continue;
                    }

                    while (!operation.IsDone)
                    {
                        yield return null;
                    }

                    // 每卸一个即移出追踪：批量卸载期间 AddedScenePaths 始终反映真实状态
                    CompleteUnload(unloadedKey ?? scenePath, null);
                }
            }
            finally
            {
                snapshot.Clear();
                _unloadDepth--;
            }

            onAllUnloaded?.Invoke();
        }

        #endregion

#if AESIR_MODULES_UNITASK

        #region UniTask 驱动（工程包含 UniTask 时替代协程实现）

        /// <summary>
        /// 宿主销毁的取消令牌：对齐协程随宿主销毁而终止的语义——宿主被销毁（如关闭 DDOL 后的 Single 加载）
        /// 时流程静默中止，进行中的回调不再触发。
        /// </summary>
        CancellationToken HostDestroyToken => destroyCancellationToken;

        async UniTaskVoid LoadSceneAsyncInternal(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onCompleted,
            Action onFailed,
            Action<float> onProgress,
            LoadSceneMode mode)
        {
            if (!BeginLoad(scenePath, sceneRef, mode, onFailed, out var operation, out var resolvedKey))
            {
                return;
            }

            // BeginLoad 成功后才进入 try：Single 挂起态已置位，须保证取消/异常退出时配平
            try
            {
                // 逐帧轮询：onProgress 需要每帧报告归一化进度（与协程实现逐帧等价）
                while (!operation.IsDone)
                {
                    onProgress?.Invoke(Mathf.Min(operation.Progress / ProgressCap, 1f));
                    await UniTask.NextFrame(HostDestroyToken);
                }

                if (!operation.Succeeded)
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.SceneModuleTag, $"场景加载失败: {resolvedKey}");
                    onFailed?.Invoke();
                    return;
                }

                CompleteLoad(resolvedKey, mode, onProgress, onCompleted, operation.LoadedScene);
            }
            catch (OperationCanceledException)
            {
                // 宿主销毁：静默中止（回调链随宿主消亡，对齐协程被停止的语义）
            }
            finally
            {
                // 取消/异常路径清空挂起态（成功路径 CompleteLoad 已清空，此处幂等），
                // 对齐 UnloadAllAddedScenesAsyncInternal 的 finally 保证，不依赖 OnDisable 兜底。
                if (mode == LoadSceneMode.Single)
                {
                    _pendingSingleLoadPath = null;
                    _pendingSingleDiscardKeys.Clear();
                }
            }
        }

        async UniTaskVoid UnloadSceneAsyncInternal(string scenePath,
            SceneAssetWrapper sceneRef,
            Action onUnloaded,
            Action onFailed)
        {
            try
            {
                if (!BeginUnload(scenePath, sceneRef, onFailed, out var operation, out var resolvedKey))
                {
                    return;
                }

                while (!operation.IsDone)
                {
                    await UniTask.NextFrame(HostDestroyToken);
                }

                CompleteUnload(resolvedKey, onUnloaded);
            }
            catch (OperationCanceledException)
            {
                // 宿主销毁：静默中止（对齐协程被停止的语义）
            }
        }

        async UniTaskVoid UnloadAllAddedScenesAsyncInternal(Action onAllUnloaded)
        {
            try
            {
                var snapshot = AcquireUnloadSnapshot();
                _unloadDepth++;
                try
                {
                    // 遍历快照：广播期间监听者可能嵌套加载/卸载（修改 _addedScenePaths），
                    // 基于快照迭代不被干扰；广播期间新叠加的场景不在本趟卸载范围内
                    snapshot.AddRange(_addedScenePaths);
                    for (var i = 0; i < snapshot.Count; i++)
                    {
                        var scenePath = snapshot[i];
                        var operation =
                            ActiveSceneLoadHandler.BeginUnload(scenePath, null, out var unloadedKey);
                        if (operation == null)
                        {
                            // 单个场景已被外部卸载（或不存在）时跳过，不影响其余场景；
                            // 不存在的场景同步移出追踪（追踪残留属陈旧状态）
                            AesirModulesDebug.LogWarning(AesirModulesDebug.SceneModuleTag,
                                $"场景卸载失败或场景不存在，已跳过: {scenePath}");
                            _addedScenePaths.RemoveAll(p => p == scenePath);
                            continue;
                        }

                        while (!operation.IsDone)
                        {
                            await UniTask.NextFrame(HostDestroyToken);
                        }

                        // 每卸一个即移出追踪：批量卸载期间 AddedScenePaths 始终反映真实状态
                        CompleteUnload(unloadedKey ?? scenePath, null);
                    }
                }
                finally
                {
                    snapshot.Clear();
                    _unloadDepth--;
                }

                onAllUnloaded?.Invoke();
            }
            catch (OperationCanceledException)
            {
                // 宿主销毁：静默中止（finally 已保证快照清理与重入深度配平）
            }
        }

        #endregion

#endif

        #endregion
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Runestone.AesirArchitecture;
using UnityEngine;

namespace Runestone.AesirModules
{
    /// <summary>
    /// UI 管理器（MonoBehaviour 单例）。Panel 与 Window 生命周期分别由对应 partial 文件实现，
    /// 本文件持有共享单例、预制体、资源加载器与 UIRoot 状态。
    /// </summary>
    /// <remarks>
    /// 是否加入 DontDestroyOnLoad 场景由序列化字段 <see cref="dontDestroyOnLoad" /> 控制，
    /// 仅在本物体为根物体（场景预放置）时生效；运行时自动创建的实例挂载在 <see cref="AesirModules" /> 宿主下，
    /// 实际是否 DDOL 跟随宿主的 <c>dontDestroyOnLoad</c> 决策。
    /// </remarks>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-999)]
    public partial class UIModule : AesirMonoBehaviour
    {
        /// <summary>
        /// 是否将本物体加入 DontDestroyOnLoad 场景。仅在本物体为根物体（场景预放置）时生效。
        /// </summary>
        /// <remarks>
        /// 默认 true（跨场景持久）。设为 false 时实例保留在所在场景、随场景卸载销毁，
        /// 必须自行处理多场景叠加（Additive）加载下的生命周期管理。
        /// 运行时自动创建的实例挂载在 [Aesir Modules] 宿主下（非根物体），
        /// DDOL 跟随宿主决策，本字段不参与判断。
        /// <para>
        /// Inspector 呈现（字段说明 InfoBox 与关闭警告 InfoBox）由
        /// <c>UIModuleAttributeProcessor</c> 动态注入，运行时代码不持有任何 Inspector 样式特性。
        /// </para>
        /// </remarks>
        [SerializeField]
        bool dontDestroyOnLoad = true;

        internal const string DontDestroyOnLoadFieldName = nameof(dontDestroyOnLoad);
        static UIModule _instance;

        #region 服务替换

        static IUIService _service;
        static bool _serviceUsed;

        /// <summary>
        /// 当前 UI 服务实例。未替换时为 Aesir 默认实现（本模块）。
        /// 访问本属性即视为首次使用，此后 <see cref="SetService" /> 抛异常。
        /// </summary>
        public static IUIService Service
        {
            get
            {
                _serviceUsed = true;
                return _service ?? DefaultService;
            }
        }

        /// <summary>
        /// 替换 UI 服务实现。<b>只允许在首次使用之前调用</b>，否则抛 <see cref="InvalidOperationException" />。
        /// 替换后 <see cref="UIModule" /> 的全部公开静态快捷 API 转发到新实现。
        /// </summary>
        /// <param name="service">自定义 UI 服务实现（非 null）。</param>
        public static void SetService(IUIService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            if (_serviceUsed || _service != null)
            {
                throw new InvalidOperationException(
                    "UI 服务已使用或已替换，不允许再替换；请改为实现 IUIService 并在首次使用前调用 SetService。");
            }

            _service = service;
        }

        static readonly IUIService DefaultService = new DefaultUIService();

        /// <summary>返回自定义服务；读取即标记"已使用"。未替换时为 null。</summary>
        static IUIService CustomService
        {
            get
            {
                _serviceUsed = true;
                return _service;
            }
        }

        sealed class DefaultUIService : IUIService
        {
            public bool HasInstance => UIModule.HasInstance;

            public int HideAll(params Type[] exceptTypes) => UIModule.HideAll(exceptTypes);

            public void RegisterPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIPanel =>
                UIModule.RegisterPrefab<T>(prefab);

            public void RegisterPrefab<T>(T prefab) where T : MonoBehaviour, IUIPanel =>
                UIModule.RegisterPrefab<T>(prefab);

            public T Show<T>(object payload = null, string path = null) where T : MonoBehaviour, IUIPanel =>
                UIModule.Show<T>(payload, path);

            public T Show<T>(string path) where T : MonoBehaviour, IUIPanel => UIModule.Show<T>(path);

            public TPanel Show<TPanel, TPayload>(TPayload payload, string path = null)
                where TPanel : MonoBehaviour, IUIPanel => UIModule.Show<TPanel, TPayload>(payload, path);

            public void Hide<T>() where T : MonoBehaviour, IUIPanel => UIModule.Hide<T>();

            public T Get<T>() where T : MonoBehaviour, IUIPanel => UIModule.Get<T>();

            public bool ContainPrefab<T>() where T : MonoBehaviour, IUIPanel => UIModule.ContainPrefab<T>();

            public bool Prewarm<T>(string path = null) where T : MonoBehaviour, IUIPanel =>
                UIModule.Prewarm<T>(path);

            public int CloseAll(params Type[] exceptTypes) => UIModule.CloseAll(exceptTypes);

            public T Open<T>(object payload = null, string path = null) where T : MonoBehaviour, IUIWindow =>
                UIModule.Open<T>(payload, path);

            public T Open<T>(string path) where T : MonoBehaviour, IUIWindow => UIModule.Open<T>(path);

            public void Close<T>() where T : MonoBehaviour, IUIWindow => UIModule.Close<T>();

            public T GetWindow<T>() where T : MonoBehaviour, IUIWindow => UIModule.GetWindow<T>();

            public bool PrewarmWindow<T>(string path = null) where T : MonoBehaviour, IUIWindow =>
                UIModule.PrewarmWindow<T>(path);

            public void RegisterWindowPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIWindow =>
                UIModule.RegisterWindowPrefab<T>(prefab);

            public bool ContainWindowPrefab<T>() where T : MonoBehaviour, IUIWindow =>
                UIModule.ContainWindowPrefab<T>();
        }

        #endregion

        /// <summary>面板与窗口共用的预制体注册表，键 = 注册时声明的类型。</summary>
        readonly Dictionary<Type, GameObject> _prefabDict = new Dictionary<Type, GameObject>();

        /// <summary>经 path 加载的来源路径记录（仅 path 加载的条目），用于换路径诊断与只读查询。</summary>
        readonly Dictionary<Type, string> _prefabSourcePaths = new Dictionary<Type, string>();

        IUIAssetLoader _loader;
        UIRoot _uiRoot;

        /// <summary>序列化的 DDOL 配置。只读访问不会修改场景或配置资产。</summary>
        public bool DontDestroyOnLoadEnabled => dontDestroyOnLoad;

        /// <summary>当前模块使用的 UIRoot；首次访问时按既有规则发现或创建。</summary>
        public UIRoot Root
        {
            get
            {
                EnsureReady();
                return _uiRoot;
            }
        }

        /// <summary>当前资源加载器；未显式注册时为默认 Resources 加载器。</summary>
        public IUIAssetLoader AssetLoader => _loader ??= new ResourcesUILoader();

        /// <summary>
        /// 面板与窗口共用的预制体注册快照，键 = 注册时声明的类型。
        /// </summary>
        /// <remarks>
        /// 返回独立副本的只读包装，而非内部字典：直接暴露 Dictionary 即使声明为 IReadOnlyDictionary，
        /// 调用方仍可强转回 Dictionary 绕过 UIModule 写注册表；实时字典在枚举期间发生 Show/Hide/销毁回调
        /// 还会因集合被修改而抛 InvalidOperationException。快照固定观察时点并隔离写操作，
        /// 代价是每次读取 O(n) 分配，适用于场景清理与诊断冷路径，不应用于逐帧轮询。
        /// 快照中的 GameObject 仍是 Unity 活对象，只读仅指注册关系不可经本属性修改。
        /// </remarks>
        public IReadOnlyDictionary<Type, GameObject> RegisteredPrefabs => SnapshotRegistry(_prefabDict);

        /// <summary>
        /// path 加载的预制体来源路径快照；直接引用注册的预制体不在此表中。
        /// 快照语义与 <see cref="RegisteredPrefabs" /> 一致。
        /// </summary>
        public IReadOnlyDictionary<Type, string> PrefabSourcePaths => SnapshotRegistry(_prefabSourcePaths);

        /// <summary>是否已存在可用的 UIModule；本查询不会创建模块或宿主。</summary>
        public static bool HasInstance
        {
            get
            {
                if (CustomService != null)
                {
                    return true;
                }

                return TryGetExisting(out _);
            }
        }

        /// <summary>
        /// 全局单例入口。
        /// 优先在已加载场景中查找预放置的实例；未找到时在 <see cref="AesirModules" />（DDOL）下创建子物体。
        /// </summary>
        public static UIModule Instance
        {
            get
            {
                _serviceUsed = true;
                if (_instance != null)
                {
                    return _instance;
                }

                // 含未激活对象：未激活的预放置实例不被 Awake 赋值，Exclude 会重复创建并使 Inspector 配置失效
                _instance = FindAnyObjectByType<UIModule>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                _instance = AesirModules.GetOrAddChild<UIModule>();
                return _instance;
            }
        }

        /// <summary>
        /// UI 专用相机。正交、depth=1、cullingMask=含 UI 层 (5) 和 TransparentFX 层 (1)。
        /// </summary>
        /// <remarks>
        /// UIRoot 缺失或已销毁时返回 null：显式 <c>== null</c> 走 Unity 假 null 语义，
        /// 避免 <c>?.</c> 绕过 <see cref="UnityEngine.Object" /> 的重载 <c>==</c> 而返回已销毁对象的相机。
        /// </remarks>
        public Camera UICamera => _uiRoot == null ? null : _uiRoot.UICamera;

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 重复实例只销毁自身组件，避免连带销毁用户业务物体或 [Aesir Modules] 宿主整树
                Destroy(this);
                return;
            }

            _instance = this;
            _loader ??= new ResourcesUILoader();

            if (dontDestroyOnLoad && transform.root == transform)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        void OnDestroy()
        {
            if (_instance != null && _instance == this)
            {
                _instance = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
            _service = null;
            _serviceUsed = false;
        }

        /// <summary>
        /// 非创建式单例获取：实例不存在时返回 <c>false</c>，<b>不触发懒创建</b>。
        /// 适用于只读诊断及场景卸载/销毁阶段的关闭操作。
        /// </summary>
        /// <param name="module">找到时输出现有实例；否则输出 <c>null</c></param>
        /// <returns>存在可用实例则返回 <c>true</c></returns>
        public static bool TryGetExisting(out UIModule module)
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<UIModule>(FindObjectsInactive.Include);
            }

            module = _instance;
            return _instance != null;
        }

        /// <summary>替换默认的面板/窗口资源加载器。</summary>
        /// <param name="loader">同步资源加载器；为空时记录错误并保留现有加载器。</param>
        public void RegisterAssetLoader(IUIAssetLoader loader)
        {
            if (loader == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    "注册资源加载器到 [UIModule] 中失败：loader 为空");
                return;
            }

            _loader = loader;
        }

        /// <summary>获取面板或窗口类型对应的已注册预制体；未注册或类型为空时返回 null。</summary>
        public GameObject GetPrefab(Type uiType) =>
            uiType != null && _prefabDict.TryGetValue(uiType, out var prefab) ? prefab : null;

        /// <summary>尝试获取面板或窗口类型对应的已注册预制体，不输出键语义诊断。</summary>
        public bool TryGetPrefab(Type uiType, out GameObject prefab)
        {
            prefab = null;
            return uiType != null && _prefabDict.TryGetValue(uiType, out prefab);
        }

        /// <summary>尝试获取 path 加载条目的来源路径；引用注册、未注册或类型为空时返回 false。</summary>
        public bool TryGetPrefabSourcePath(Type uiType, out string sourcePath)
        {
            sourcePath = null;
            return uiType != null && _prefabSourcePaths.TryGetValue(uiType, out sourcePath);
        }

        /// <summary>预热所有已注册的面板与窗口，逐帧实例化以分摊性能开销。</summary>
        /// <param name="onComplete">全部预热完成后的回调（可为空）。</param>
        public void PrewarmAll(Action onComplete = null)
        {
            EnsureReady();
            StartCoroutine(PrewarmAllInternal(onComplete));
        }

        static IReadOnlyDictionary<Type, TValue> SnapshotRegistry<TValue>(Dictionary<Type, TValue> registry)
        {
            return new ReadOnlyDictionary<Type, TValue>(new Dictionary<Type, TValue>(registry));
        }

        static IReadOnlyDictionary<Type, TValue> SnapshotInstanceRegistry<TValue>(Dictionary<Type, TValue> registry)
        {
            var snapshot = new Dictionary<Type, TValue>(registry.Count);
            foreach (var pair in registry)
            {
                if (!IsDestroyedRecord(pair.Value))
                {
                    snapshot.Add(pair.Key, pair.Value);
                }
            }

            return new ReadOnlyDictionary<Type, TValue>(snapshot);
        }

        static bool IsExcepted(Type actualType, Type[] exceptTypes)
        {
            if (exceptTypes == null)
            {
                return false;
            }

            for (var i = 0; i < exceptTypes.Length; i++)
            {
                var exceptType = exceptTypes[i];
                if (exceptType != null && exceptType.IsAssignableFrom(actualType))
                {
                    return true;
                }
            }

            return false;
        }

        static Type FindRegisteredRelatedKey<TValue>(Dictionary<Type, TValue> dict, Type type)
        {
            foreach (var key in dict.Keys)
            {
                if (key != type && type.IsAssignableFrom(key))
                {
                    return key;
                }
            }

            return null;
        }

        static bool IsDestroyedRecord(object record) =>
            record is MonoBehaviour mono && mono == null;

        GameObject InstantiateInactive(GameObject prefab)
        {
            var instance = Instantiate(prefab);
            instance.SetActive(false);
            instance.name = prefab.name;
            return instance;
        }

        void EnsureReady()
        {
            if (_uiRoot == null)
            {
                _uiRoot = UIRoot.Instance;
            }
        }

        GameObject ResolvePrefab(Type panelType, string path, bool isWindow)
        {
            var kindName = isWindow ? "窗口" : "面板";
            if (_prefabDict.TryGetValue(panelType, out var prefab))
            {
                if (path != null)
                {
                    if (_prefabSourcePaths.TryGetValue(panelType, out var usedPath))
                    {
                        if (usedPath != path)
                        {
                            AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                                $"{kindName} {panelType.Name} 的预制体已按 path（{usedPath}）加载并缓存，" +
                                $"本次传入的 path（{path}）被忽略");
                        }
                    }
                    else
                    {
                        AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                            $"{kindName} {panelType.Name} 的预制体经引用注册，本次传入的 path 被忽略");
                    }
                }

                return prefab;
            }

            if (path != null)
            {
                prefab = AssetLoader.Load(path);
                if (prefab != null)
                {
                    _prefabDict[panelType] = prefab;
                    _prefabSourcePaths[panelType] = path;
                    return prefab;
                }
            }

            AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                $"{kindName} {panelType.Name} 未注册预制体且未提供 path");
            return null;
        }

        void WarnIfOrphanExists(Type uiType)
        {
            var uiRoot = _uiRoot != null ? _uiRoot : UIRoot.Instance;
            if (uiRoot == null)
            {
                return;
            }

            var orphans = uiRoot.transform.GetComponentsInChildren(uiType, true);
            if (orphans is { Length: > 0 })
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                    $"检测到 UIRoot 下存在未受本实例管理的 {uiType.Name} 实例（{orphans[0].name}）——" +
                    "它可能来自已卸载场景的旧模块实例（或场景手工摆放），本次新建后两者将共存，" +
                    "Hide/Close 无法作用于该实例；请经 FindObjectsByType 排查并自行处理。");
            }
        }

        IEnumerator PrewarmAllInternal(Action onComplete)
        {
            var prefabTypes = new List<Type>(_prefabDict.Keys);
            for (var i = 0; i < prefabTypes.Count; i++)
            {
                var prefabType = prefabTypes[i];
                if (typeof(IUIWindow).IsAssignableFrom(prefabType) &&
                    !typeof(IUIPanel).IsAssignableFrom(prefabType))
                {
                    if (!PrewarmWindow(prefabType))
                    {
                        AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                            $"窗口 {prefabType.Name} 预热失败，已跳过");
                    }
                }
                else if (!PrewarmPanel(prefabType))
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                        $"面板 {prefabType.Name} 预热失败，已跳过");
                }

                yield return null;
            }

            onComplete?.Invoke();
        }
    }
}

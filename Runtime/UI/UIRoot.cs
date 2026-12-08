using System;
using System.Collections.Generic;
using System.IO;
using Runestone.AesirArchitecture;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Runestone.AesirModules
{
    /// <summary>
    /// UI 根节点组件。
    /// 负责创建 UICamera、EventSystem、分层 Canvas 以及应用 Canvas 统一配置。
    /// </summary>
    /// <remarks>
    /// 是否加入 DontDestroyOnLoad 场景由序列化字段 <see cref="dontDestroyOnLoad" /> 统一控制，
    /// 场景预放置与运行时创建两种来源共用同一份决策（默认勾选，跨场景持久；预放置为子物体时本字段不参与判断，DDOL 跟随宿主）。
    /// 取消勾选时实例保留在所在场景、随场景卸载销毁——必须自行处理多场景叠加（Additive）加载下的生命周期管理。
    /// </remarks>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-999)]
    public class UIRoot : AesirMonoBehaviour
    {
        internal const int UILayerIndex = 5;
        const int TransparentFXLayerIndex = 1;
        const int UILayerMask = (1 << UILayerIndex) | (1 << TransparentFXLayerIndex);
        internal const string LayerCanvasesFieldName = nameof(layerCanvases);
        internal const string UICanvasConfigFieldName = nameof(uiCanvasConfigSO);
        internal const string WorldSpaceCanvasConfigFieldName = nameof(worldSpaceCanvasConfig);
        internal const string DontDestroyOnLoadFieldName = nameof(dontDestroyOnLoad);

        static UIRoot _instance;
        static UICanvasConfigSO _defaultCanvasConfig;
        static UICanvasConfigSO _defaultWorldSpaceCanvasConfig;

        /// <summary>
        /// 是否将本物体加入 DontDestroyOnLoad 场景（仅根物体生效；预放置为子物体时本字段不参与判断，DDOL 跟随宿主）。
        /// </summary>
        /// <remarks>
        /// 默认 true（跨场景持久）。设为 false 时实例保留在所在场景、随场景卸载销毁，
        /// 必须自行处理多场景叠加（Additive）加载下的生命周期管理；
        /// 运行时自动创建的实例恒以默认值 true 创建（AddComponent 同步触发 Awake，无法在创建后修改）。
        /// <para>
        /// Inspector 呈现（字段说明 InfoBox 与关闭警告 InfoBox）由
        /// <c>UIRootAttributeProcessor</c> 动态注入，运行时代码不持有任何 Inspector 样式特性。
        /// </para>
        /// </remarks>
        [SerializeField]
        bool dontDestroyOnLoad = true;

        [SerializeField]
        UICanvasConfigSO uiCanvasConfigSO;

        [SerializeField]
        UICanvasConfigSO worldSpaceCanvasConfig;

        /// <summary>
        /// UI 专用相机引用。首次构建时赋值并随场景序列化持久，后续初始化引用非空即跳过，不按物体名查找。
        /// </summary>
        [SerializeField]
        [HideInInspector]
        Camera uiCamera;

        /// <summary>
        /// 自建 EventSystem 引用。非空即跳过全场景存在性扫描；
        /// 宿主场景已有外来 EventSystem 时不持有引用（不归本组件管理）。
        /// </summary>
        [SerializeField]
        [HideInInspector]
        EventSystem eventSystem;

        /// <summary>
        /// 层级 Canvas 引用表。首次构建时赋值并随场景序列化持久；
        /// 存在性判定只依赖引用非空（Unity 假 null 即子物体已销毁、需重建），不按物体名查找。
        /// </summary>
        /// <remarks>
        /// Inspector 呈现（仅运行时显示）由 <c>UIRootAttributeProcessor</c> 注入；
        /// <see cref="HideInInspector" /> 兜底非 Odin 环境的默认 Inspector，运行时代码不持有 Inspector 样式特性。
        /// </remarks>
        [SerializeField]
        [HideInInspector]
        List<LayerCanvasEntry> layerCanvases = new List<LayerCanvasEntry>();

        /// <summary>
        /// 自定义输入模块创建回调。
        /// 由 Runestone.AesirModules.InputSystem 程序集在 InputSystem 启用时注册，
        /// 使用 InputSystemUIInputModule 替代默认的 StandaloneInputModule。
        /// 为 null 时使用 StandaloneInputModule。
        /// </summary>
        public static Action<GameObject> CreateInputModule { get; set; }

        public static UIRoot Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // 尝试在已加载的场景中查找预放置的实例
                // 使用 FindAnyObjectByType 而非 FindFirstObjectByType，后者因依赖 InstanceID 排序在 Unity 6 中已废弃
                // 含未激活对象：未激活的预放置实例不被 Awake 赋值，Exclude 会让它被判为不存在而重复创建（Inspector 配置随之失效）
                _instance = FindAnyObjectByType<UIRoot>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                // 未找到预放置实例 → 运行时创建；AddComponent 同步触发 Awake，
                // 由 dontDestroyOnLoad 默认值（true）决定自动加入 DDOL 场景
                var go = new GameObject("[UIRoot]");
                _instance = go.AddComponent<UIRoot>();
                return _instance;
            }
        }

        /// <summary>UI 专用正交相机（由 <see cref="EnsureUICamera" /> 构建）。</summary>
        public Camera UICamera => uiCamera;

        /// <summary>
        /// 运行时默认配置（仅内存实例）。静态缓存避免编辑器下反复调用 <see cref="Build" /> 时重复 CreateInstance 造成泄漏。
        /// </summary>
        static UICanvasConfigSO DefaultCanvasConfig
        {
            get
            {
                if (_defaultCanvasConfig == null)
                {
                    _defaultCanvasConfig = UICanvasConfigSO.CreateDefault();
                }

                return _defaultCanvasConfig;
            }
        }

        /// <summary>
        /// 世界空间预设的运行时默认配置（仅内存实例）。静态缓存避免反复构建时重复 CreateInstance。
        /// </summary>
        static UICanvasConfigSO DefaultWorldSpaceCanvasConfig
        {
            get
            {
                if (_defaultWorldSpaceCanvasConfig == null)
                {
                    _defaultWorldSpaceCanvasConfig = UICanvasConfigSO.CreateWorldSpaceDefault();
                }

                return _defaultWorldSpaceCanvasConfig;
            }
        }

        /// <summary>
        /// 世界空间 Canvas 的统一配置（<see cref="WorldSpaceUICanvas" /> 接线共用）。
        /// 未设置时回退 <see cref="UICanvasConfigSO.CreateWorldSpaceDefault" /> 的内存预设。
        /// 与 <see cref="CanvasConfig" />（仅管屏幕空间层 Canvas 与窗口根 Canvas）分属两条独立配置链。
        /// </summary>
        public UICanvasConfigSO WorldSpaceCanvasConfig => worldSpaceCanvasConfig;

        /// <summary>
        /// 统一 Canvas 配置（层 Canvas 与窗口接线共用）。未设置时回退默认配置。
        /// </summary>
        internal UICanvasConfigSO CanvasConfig
        {
            get
            {
                if (uiCanvasConfigSO == null)
                {
                    EnsureCanvasConfig();
                }

                return uiCanvasConfigSO;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 对齐 RAA 与 RAM 其余模块的销毁粒度（AesirArchitecture / MonoLifecycleProxy / UIModule /
                // AudioModule / EventModule / SceneModule）：只销毁本组件，不连带销毁用户物体上的其它组件，
                // 也不连带销毁已按约定搭好的预设 Canvas 层级
                Destroy(this);
                return;
            }

            _instance = this;

            if (dontDestroyOnLoad && transform.root == transform)
            {
                // 仅根物体可加入 DDOL 场景；预放置为子物体时本字段不参与判断，DDOL 跟随宿主，与 UIModule 范式同形
                DontDestroyOnLoad(gameObject);
            }

            // UIModule 不在此处反向注册（推方向）：
            // UIModule.EnsureReady 在每次面板操作时经 UIRoot.Instance 惰性发现本实例（拉方向，已可自愈），
            // 推注册会在编辑器菜单创建 UIRoot 时连带触发 UIModule → [Aesir Modules] 宿主的运行时懒创建链，
            // 使运行时创建路径的物体被意外固化进场景。
            Initialize();
        }

        void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        /// <summary>
        /// 非创建式获取已存在的 UIRoot 实例：场景中无预放置实例时返回 <c>null</c>，
        /// 不经 <see cref="Instance" /> 懒创建宿主树。
        /// <para>
        /// 供世界空间 UI 等在场景卸载 / 编辑器探测阶段取相机与配置的对象使用——
        /// 这类调用若走 <see cref="Instance" /> 会在"本来没有 UIRoot"时凭空造出 [UIRoot] 物体。
        /// </para>
        /// </summary>
        public static UIRoot TryGetExisting()
        {
            if (_instance != null)
            {
                return _instance;
            }

            _instance = FindAnyObjectByType<UIRoot>(FindObjectsInactive.Include);
            return _instance;
        }

        /// <summary>
        /// 域加载时重置静态单例，兼容关闭 Domain Reload 的 Play 模式设置。
        /// </summary>
        /// <remarks>
        /// 非泛型类按框架铁律在类内声明 <c>[RuntimeInitializeOnLoadMethod]</c> 自重置，
        /// 而非经 <see cref="ResetStaticsAssistant" />（该助手仅服务泛型类——泛型类中的 RIOLM 会被 Unity 静默跳过）。
        /// <c>_defaultCanvasConfig</c> 是运行时按需创建的默认配置资产（见 <c>CreateDefault</c>），
        /// 非场景引用：解除引用后交由 GC 回收（无强引用），下次访问 <c>DefaultCanvasConfig</c> 时重建。
        /// <c>CreateInputModule</c> 由 Runestone.AesirModules.InputSystem 程序集注册（<c>InputSystemModuleHook</c>：
        /// 编辑器 <c>[InitializeOnLoad]</c> 静态构造 + 运行时 <c>BeforeSceneLoad</c> 两级注册），
        /// 此处清空不会丢注册——本重置跑在 <c>SubsystemRegistration</c>，早于 <c>BeforeSceneLoad</c>。
        /// 仅清空静态引用：既有物体仍留在场景中，下次 <see cref="Instance" /> 访问经
        /// <c>FindAnyObjectByType</c> 兜底重发现。
        /// </remarks>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
            _defaultCanvasConfig = null;
            _defaultWorldSpaceCanvasConfig = null;
            CreateInputModule = null;
        }

        void Initialize()
        {
            EnsureUIComponents();
            EnsureCanvasConfig();
            EnsureWorldSpaceCanvasConfig();
            ApplyCanvasConfig();
        }

        /// <summary>
        /// 运行时创建一个挂在 <paramref name="worldTarget" /> 下的世界空间 UI Canvas 预设。
        /// <para>
        /// 在目标物体下新建子节点并挂 <see cref="WorldSpaceUICanvas" />——Canvas 随目标的世界变换移动。
        /// 需要相对目标的偏移或面向相机时，取返回组件设置 <see cref="WorldSpaceUICanvas.PositionOffset" /> /
        /// <see cref="WorldSpaceUICanvas.FaceCamera" />（或手动调用 <see cref="WorldSpaceUICanvas.Build" /> 重建）。
        /// </para>
        /// <para>
        /// 本方法与 <see cref="Build" /> 走同一套配置路径：优先使用显式传入的 <paramref name="config" />，
        /// 其次 UIRoot 的 <see cref="WorldSpaceCanvasConfig" />，最后内存默认世界空间预设。
        /// </para>
        /// </summary>
        /// <param name="worldTarget">世界空间跟随目标（场景中的任意 Transform）。</param>
        /// <param name="canvasName">新建 Canvas 节点的名称，默认 "WorldSpaceCanvas"。</param>
        /// <param name="config">可选的世界空间 Canvas 配置；为 null 时按上述回退链解析。</param>
        /// <returns>新建的 <see cref="WorldSpaceUICanvas" /> 组件；目标为空时返回 null。</returns>
        public WorldSpaceUICanvas CreateWorldSpaceCanvas(Transform worldTarget,
            string canvasName = "WorldSpaceCanvas",
            UICanvasConfigSO config = null)
        {
            if (worldTarget == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    "UIRoot.CreateWorldSpaceCanvas 失败：worldTarget 为空");
                return null;
            }

            EnsureWorldSpaceCanvasConfig();

            var go = new GameObject(canvasName);
            go.transform.SetParent(worldTarget, false);
            var worldCanvas = go.AddComponent<WorldSpaceUICanvas>();
            worldCanvas.Build(config);
            return worldCanvas;
        }

        void EnsureWorldSpaceCanvasConfig()
        {
            if (worldSpaceCanvasConfig == null)
            {
                worldSpaceCanvasConfig = DefaultWorldSpaceCanvasConfig;
            }
        }

        /// <summary>
        /// 构建 UI 层级结构。幂等调用：引用非空的物体直接跳过（子物体重命名不受影响），
        /// 引用缺失时按约定名回收旧版已搭建的子物体，不会重复创建。
        /// 与运行时 <see cref="Initialize" /> 走同一套配置路径：
        /// 优先应用 Inspector 已序列化的 <see cref="uiCanvasConfigSO" />，未设置时使用静态缓存的默认配置。
        /// </summary>
        public void Build()
        {
            EnsureUIComponents();
            EnsureCanvasConfig();
            EnsureWorldSpaceCanvasConfig();
            ApplyCanvasConfig();
        }

        /// <summary>
        /// 获取指定 sortingOrder 的层根 Transform。层 Canvas 引用缺失时记录错误并返回 null；
        /// 需要自动创建或修复层时使用 <see cref="EnsureLayer" />。
        /// </summary>
        public Transform GetLayerRoot(int sortingOrder)
        {
            var canvas = FindLayerCanvas(sortingOrder);
            if (canvas == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"UIRoot 缺少 sortingOrder={sortingOrder} 的层 Canvas（层引用缺失或对应子物体被删除）");
                return null;
            }

            return canvas.transform;
        }

        /// <summary>
        /// 确保指定 sortingOrder 的层 Canvas 存在并完成接线。重复调用返回同一层，不重复创建物体。
        /// </summary>
        /// <remarks>
        /// 新建层复用统一 Canvas 配置，指定 UI 相机并递归归入 GameObject 的 UI 层；
        /// 已序列化的动态层在后续 <see cref="Build" /> 中保留。
        /// </remarks>
        public Transform EnsureLayer(int sortingOrder)
        {
            var canvas = FindLayerCanvas(sortingOrder);
            if (canvas != null)
            {
                return canvas.transform;
            }

            EnsureUICamera();
            EnsureCanvasConfig();

            var layerName = GetLayerName(sortingOrder);
            var layerTransform = FindChild(layerName);
            if (layerTransform == null)
            {
                var layerGo = new GameObject(layerName);
                layerTransform = layerGo.transform;
                layerTransform.SetParent(transform, false);
            }

            canvas = BuildLayerCanvas(layerTransform, sortingOrder);
            SetLayerCanvas(sortingOrder, canvas);
            uiCanvasConfigSO.ApplyToCanvas(canvas);
            canvas.sortingOrder = sortingOrder;
            // 添加 RectTransform 会替换原 Transform，后续必须使用 Canvas 上的当前引用
            SetLayerRecursively(canvas.transform, UILayerIndex);
            return canvas.transform;
        }

        static string GetLayerName(int sortingOrder) => sortingOrder switch
        {
            UILayers.Background => "BackgroundLayer",
            UILayers.Normal => "NormalLayer",
            UILayers.Popup => "PopupLayer",
            UILayers.Top => "TopLayer",
            _ => $"CustomLayer_{sortingOrder}"
        };

        void EnsureUIComponents()
        {
            EnsureUICamera();
            EnsureEventSystem();
            EnsurePresetLayers();
            SetLayerRecursively(transform, UILayerIndex);
        }

        void EnsureCanvasConfig()
        {
            if (uiCanvasConfigSO != null)
            {
                return;
            }

            uiCanvasConfigSO = DefaultCanvasConfig;
        }

        void ApplyCanvasConfig()
        {
            if (uiCanvasConfigSO == null)
            {
                return;
            }

            foreach (var entry in layerCanvases)
            {
                if (entry.canvas == null)
                {
                    continue;
                }

                uiCanvasConfigSO.ApplyToCanvas(entry.canvas);
                entry.canvas.sortingOrder = entry.layer;
            }
        }

        void EnsureUICamera()
        {
            if (uiCamera != null)
            {
                return;
            }

            // 兼容旧版已搭建层级：引用缺失时按约定名一次性回收既有子物体（保存场景后引用持久化，此后不再按名查找）
            var existing = FindChild("UICamera");
            if (existing != null)
            {
                uiCamera = existing.GetComponent<Camera>();
                return;
            }

            var camGo = new GameObject("UICamera");
            camGo.transform.SetParent(transform, false);
            uiCamera = camGo.AddComponent<Camera>();
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.orthographic = true;
            uiCamera.cullingMask = UILayerMask;
            uiCamera.depth = 1;
        }

        void EnsureEventSystem()
        {
            if (eventSystem != null)
            {
                return;
            }

            // 全场景检查而非仅检查 UIRoot 自身子物体，避免宿主场景已有 EventSystem 时重复创建导致输入事件行为未定义
            // 含未激活对象：被禁用的既有 EventSystem 同样属于"已存在"，Exclude 会让人误判缺失而再造一个
            if (FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var esGo = new GameObject("EventSystem");
            esGo.transform.SetParent(transform, false);
            eventSystem = esGo.AddComponent<EventSystem>();
            if (CreateInputModule != null)
            {
                CreateInputModule(esGo);
            }
            else
            {
                esGo.AddComponent<StandaloneInputModule>();
            }
        }

        void EnsurePresetLayers()
        {
            foreach (var layer in UILayers.Preset)
            {
                EnsureLayer(layer);
            }
        }

        /// <summary>
        /// 在指定层物体上补齐并配置层 Canvas（新建层与"同名子物体缺少 Canvas"的修复路径共用，
        /// 避免两条路径行为漂移）。已具备的组件不重复添加。
        /// </summary>
        Canvas BuildLayerCanvas(Transform layerTransform, int sortingOrder)
        {
            var layerGo = layerTransform.gameObject;

            // 层根须为 RectTransform：新建层由普通 GameObject 转换，已是 RectTransform 的既有层跳过
            if (!(layerTransform is RectTransform))
            {
                layerGo.AddComponent<RectTransform>();
            }

            var canvas = layerGo.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = layerGo.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;
            canvas.sortingOrder = sortingOrder;

            if (layerGo.GetComponent<CanvasScaler>() == null)
            {
                layerGo.AddComponent<CanvasScaler>();
            }

            if (layerGo.GetComponent<GraphicRaycaster>() == null)
            {
                layerGo.AddComponent<GraphicRaycaster>();
            }

            return canvas;
        }

        internal static void SetLayerRecursively(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (var i = 0; i < root.childCount; i++)
            {
                SetLayerRecursively(root.GetChild(i), layer);
            }
        }

        /// <summary>
        /// 从序列化引用表中查找指定层的 Canvas。引用已销毁时返回 Unity 假 null，由调用方按"层缺失"处理。
        /// </summary>
        Canvas FindLayerCanvas(int sortingOrder)
        {
            foreach (var entry in layerCanvases)
            {
                if (entry.layer == sortingOrder)
                {
                    return entry.canvas;
                }
            }

            return null;
        }

        /// <summary>
        /// 写入或替换指定层的 Canvas 引用。子物体被删除重建时覆盖同层的失效引用，避免残留重复条目。
        /// </summary>
        void SetLayerCanvas(int sortingOrder, Canvas canvas)
        {
            for (var i = 0; i < layerCanvases.Count; i++)
            {
                if (layerCanvases[i].layer == sortingOrder)
                {
                    layerCanvases[i] = new LayerCanvasEntry(sortingOrder, canvas);
                    return;
                }
            }

            layerCanvases.Add(new LayerCanvasEntry(sortingOrder, canvas));
        }

        /// <summary>
        /// 引用缺失时按约定名找回既有子物体；引用就绪后不再调用。
        /// </summary>
        Transform FindChild(string childName)
        {
            for (var i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                if (child != null && child.name == childName)
                {
                    return child;
                }
            }

            return null;
        }

        /// <summary>
        /// 层级 Canvas 的序列化引用条目。Unity 无法序列化字典，改以列表存储（条目数恒等于层数，运行时线性查找即可）。
        /// </summary>
        [Serializable]
        struct LayerCanvasEntry
        {
            // C# 包含类无法访问嵌套类型的 private 成员，序列化数据载体字段以 internal 暴露给 UIRoot
            [SerializeField]
            internal int layer;

            [SerializeField]
            internal Canvas canvas;

            public LayerCanvasEntry(int layer, Canvas canvas)
            {
                this.layer = layer;
                this.canvas = canvas;
            }
        }

#if UNITY_EDITOR
        public const string DefaultCanvasConfigPath =
            "Assets/Resources/UIConfig_Default/Default_UICanvasConfig.asset";

        internal const string CreateCanvasConfigAssetMethodName = nameof(CreateAndLoadCanvasConfigAsset);

        /// <summary>
        /// 确保默认 UICanvasConfig 资产存在：已存在则直接加载返回，不存在则创建目录与资产。
        /// 幂等操作，供 Inspector 按钮（<see cref="CreateAndLoadCanvasConfigAsset" />）与
        /// Assets/Create 菜单（UIModuleMenuItems）共用，避免两份等价实现产生行为漂移。
        /// </summary>
        public static UICanvasConfigSO EnsureDefaultCanvasConfigAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<UICanvasConfigSO>(DefaultCanvasConfigPath);
            if (existing != null)
            {
                return existing;
            }

            var dir = Path.GetDirectoryName(DefaultCanvasConfigPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }

            var config = ScriptableObject.CreateInstance<UICanvasConfigSO>();
            AssetDatabase.CreateAsset(config, DefaultCanvasConfigPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return config;
        }

        /// <summary>
        /// Inspector 按钮（Odin）：确保默认资产存在并加载到 [UIRoot]（幂等）。
        /// </summary>
        public void CreateAndLoadCanvasConfigAsset()
        {
            uiCanvasConfigSO = EnsureDefaultCanvasConfigAsset();
            EditorUtility.SetDirty(this);
            AesirModulesDebug.Log(AesirModulesDebug.UIModuleTag,
                "成功加载默认的 UICanvasConfig 资产到 [UIRoot]，资产路径为：" + DefaultCanvasConfigPath);
        }
#endif
    }
}

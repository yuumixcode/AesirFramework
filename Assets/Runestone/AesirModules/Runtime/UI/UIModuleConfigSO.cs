using System;
using System.Collections.Generic;
using Runestone.AesirArchitecture;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Runestone.AesirModules
{
    /// <summary>
    /// UI 模块唯一全局配置资产（单例）。同时承载模块级配置（窗口蒙版调度模式）与 Canvas 配置
    /// （屏幕空间层 / 窗口根 Canvas 与世界空间 Canvas），不再需要第二份 Canvas 配置资产。
    /// </summary>
    /// <remarks>
    /// 单例 <see cref="Instance" /> 的解析顺序：
    /// <list type="number">
    ///     <item>
    ///     <see cref="RegisterConfigLoader" /> 注册的加载器——注册后 Resources 兜底不再执行，
    ///     用于彻底放弃 Resources 的项目（如 Addressables 或代码内构造配置）；
    ///     </item>
    ///     <item>
    ///     Resources 兜底（<see cref="ResourcePath" />）；可在 Project 窗口自建资产，或经菜单
    ///     <c>Tools/Aesir/Modules/Create Module Config Assets</c> 显式创建（包导入时不写用户工程）；
    ///     </item>
    ///     <item>内存默认实例——前两级均未命中时以代码默认值创建，仅存在于内存、不持久化。</item>
    /// </list>
    /// 回退到内存默认时 <see cref="IsRuntimeDefault" /> 为 <c>true</c>，调用方可据此显式区分"配置资产缺失"。
    /// 运行时经 <see cref="UIModule.MaskMode" /> 的切换只覆盖 UIModule 的内存值，不改写本资产。
    /// </remarks>
    public class UIModuleConfigSO : AesirScriptableObject
    {
        /// <summary>Resources 兜底路径（相对任意 Resources 根，不含扩展名）。</summary>
        public const string ResourcePath = "UIModuleConfig/UIModuleConfig";

        /// <summary>资产固定路径（相对项目根）。编辑器创建入口与资源兜底共用此路径。</summary>
        public const string AssetPath = "Assets/Resources/UIModuleConfig/UIModuleConfig.asset";

        static UIModuleConfigSO _instance;
        static Func<UIModuleConfigSO> _configLoader;

        /// <summary>
        /// 当前实例是否为「加载器 / Resources 未命中 → 内存默认」回退产物。
        /// <c>true</c> 表示配置来自代码默认值（未落盘资产），便于调用方显式区分并提示用户创建配置资产。
        /// </summary>
        public bool IsRuntimeDefault { get; private set; }

        [Tooltip("窗口蒙版调度模式：单遮 = 仅最高层可见窗口的蒙版生效；叠遮 = 各窗口蒙版独立生效。运行时可经 UIModule.MaskMode 临时切换")]
        [SerializeField]
        internal UIMaskMode maskMode = UIMaskMode.Single;

        [Tooltip("渲染模式 — 默认 ScreenSpaceCamera，所有 UI Canvas 以相机投影方式渲染")]
        [SerializeField]
        internal RenderMode renderMode = RenderMode.ScreenSpaceCamera;

        [Tooltip("像素完美 — 启用后 UI 元素自动对齐像素边界，避免边缘模糊")]
        [SerializeField]
        internal bool pixelPerfect;

        [Tooltip("平面距离 — Canvas 与相机的距离，仅在 Screen Space - Camera 模式下生效")]
        [SerializeField]
        internal float planeDistance = 100f;

        [Tooltip("排序层名称 — 决定 Canvas 与其他渲染器之间的前后绘制顺序")]
        [SerializeField]
        internal string sortingLayerName = "Default";

        [Tooltip("附加着色器通道 — 默认启用 TexCoord1、Normal、Tangent，供自定义 Lit UI Shader 使用")]
        [SerializeField]
        internal AdditionalCanvasShaderChannels additionalShaderChannels =
            AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal |
            AdditionalCanvasShaderChannels.Tangent;

        [Tooltip("顶点颜色 Gamma 空间 — 启用后顶点颜色始终在 Gamma 色彩空间解释，不受项目 Linear/Gamma 设置影响")]
        [SerializeField]
        internal bool vertexColorAlwaysGammaSpace;

        [Tooltip("缩放模式 — 默认为 ScaleWithScreenSize，UI 按参考分辨率随屏幕尺寸等比缩放")]
        [SerializeField]
        internal CanvasScaler.ScaleMode scaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        [Tooltip("参考分辨率 — UI 设计的基准尺寸，默认 1920×1080，应设置为美术出图分辨率")]
        [SerializeField]
        internal Vector2 referenceResolution = new Vector2(1920, 1080);

        [Tooltip("屏幕匹配模式 — 宽高不一致时的匹配策略，可选匹配宽度、高度或两者加权")]
        [SerializeField]
        internal CanvasScaler.ScreenMatchMode screenMatchMode =
            CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        [Tooltip("缩放因子 — 恒定像素大小模式下的全局缩放倍数，值越大 UI 元素显示越大")]
        [SerializeField]
        internal float scaleFactor = 1f;

        [Tooltip("宽高匹配权重 — 默认 0.5 即宽高等权插值，0 纯匹配宽度，1 纯匹配高度")]
        [Range(0f, 1f)]
        [SerializeField]
        internal float matchWidthOrHeight = 0.5f;

        [Tooltip("参考像素/单位 — 默认 100，即世界空间 1 单位 = 100 像素，影响 UI 在世界空间中的物理大小")]
        [SerializeField]
        internal float referencePixelsPerUnit = 100f;

        [Tooltip("物理单位 — 恒定物理尺寸模式下的度量单位，如厘米、毫米、英寸等")]
        [SerializeField]
        internal CanvasScaler.Unit physicalUnit = CanvasScaler.Unit.Points;

        [Tooltip("回退屏幕 DPI — 无法获取真实屏幕 DPI 时使用的默认值，影响物理尺寸的像素换算精度")]
        [SerializeField]
        internal float fallbackScreenDPI = 96f;

        [Tooltip("默认精灵 DPI — 精灵未设置 PPU 时的回退值，用于物理尺寸缩放计算")]
        [SerializeField]
        internal float defaultSpriteDPI = 96f;

        [Tooltip("忽略反转图形 — 默认启用，背面朝向摄像机的 UI 不参与射线检测，避免误触")]
        [SerializeField]
        internal bool ignoreReversedGraphics = true;

        [Tooltip("阻挡对象 — 指定哪些类型的 2D/3D 物体会阻挡 UI 射线，被遮挡的 UI 不可点击")]
        [SerializeField]
        internal GraphicRaycaster.BlockingObjects blockingObjects = GraphicRaycaster.BlockingObjects.None;

        [Tooltip("阻挡遮罩 — 通过 LayerMask 精确控制哪些层的物体参与阻挡 UI 射线检测")]
        [SerializeField]
        internal LayerMask blockingMask = -1;

        [Tooltip("世界空间预设：Dynamic Pixels Per Unit — 世界空间下每 Unity 单位对应的像素数，越大 UI 在世界中的物理尺寸越小")]
        [SerializeField]
        internal float worldSpaceDynamicPixelsPerUnit = 100f;

        [Tooltip("世界空间预设：参考像素每单位 — 世界空间 CanvasScaler 的参考像素密度，影响字体与精灵的基准尺寸")]
        [SerializeField]
        internal float worldSpaceReferencePixelsPerUnit = 100f;

        internal bool ScaleModeIsConstantPixelSize => scaleMode == CanvasScaler.ScaleMode.ConstantPixelSize;

        internal bool ScaleModeIsScaleWithScreenSize =>
            scaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize;

        internal bool ScaleModeIsConstantPhysicalSize =>
            scaleMode == CanvasScaler.ScaleMode.ConstantPhysicalSize;

        internal bool ScaleModeIsScaleWithScreenSizeAndScreenMatchModeIsMatchWidthOrHeight =>
            scaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
            screenMatchMode == CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        /// <summary>
        /// 全局单例。按类 remarks 声明的顺序解析并缓存；缓存失效（资产被销毁的 Unity 假 null）时自动重新解析。
        /// </summary>
        public static UIModuleConfigSO Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                if (_configLoader != null)
                {
                    _instance = _configLoader();
                }
                else
                {
                    _instance = Resources.Load<UIModuleConfigSO>(ResourcePath);
                }

                if (_instance == null)
                {
                    _instance = CreateInstance<UIModuleConfigSO>();
                    _instance.IsRuntimeDefault = true;
                }

                return _instance;
            }
        }

        /// <summary>
        /// 注册配置加载器，替代 Resources 兜底（注册后 <see cref="Instance" /> 只经加载器解析）。
        /// 须在 <see cref="UIModule" /> 首次消费配置（读取 <c>MaskMode</c>，其惰性解析首次访问）之前调用。
        /// </summary>
        public static void RegisterConfigLoader(Func<UIModuleConfigSO> loader)
        {
            if (loader == null)
            {
                throw new ArgumentNullException(nameof(loader), "配置加载器不可为空");
            }

            if (_configLoader != null)
            {
                throw new InvalidOperationException("配置加载器已注册，重复注册视为初始化错误；如需替换请先 UnregisterConfigLoader");
            }

            _configLoader = loader;
        }

        /// <summary>注销配置加载器（幂等）。注销后 <see cref="Instance" /> 重新按 Resources 兜底解析。</summary>
        public static void UnregisterConfigLoader()
        {
            _configLoader = null;
            _instance = null;
        }

        /// <summary>创建一份运行时默认配置实例（不持久化为资产）。</summary>
        public static UIModuleConfigSO CreateDefault()
        {
            var config = CreateInstance<UIModuleConfigSO>();
            config.IsRuntimeDefault = true;
            return config;
        }

        /// <summary>
        /// 创建一份用于世界空间 UI 的内存预设（不持久化为资产）：渲染模式为 <see cref="RenderMode.WorldSpace" />，
        /// 缩放模式为 <see cref="CanvasScaler.ScaleMode.ConstantPixelSize" />，其余字段沿用默认值。
        /// 仅在既无组件配置、也无 <see cref="UIRoot.WorldSpaceCanvasConfig" /> 时兜底。
        /// </summary>
        public static UIModuleConfigSO CreateWorldSpaceDefault()
        {
            var config = CreateInstance<UIModuleConfigSO>();
            config.IsRuntimeDefault = true;
            config.renderMode = RenderMode.WorldSpace;
            config.scaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            return config;
        }

        /// <summary>
        /// 将本资产的配置统一应用到目标 Canvas 及其关联的 CanvasScaler 和 GraphicRaycaster。
        /// 世界空间渲染模式下由 Canvas 自身驱动缩放，跳过 CanvasScaler 的 uiScaleMode 写入。
        /// </summary>
        public void ApplyToCanvas(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            canvas.renderMode = renderMode;
            canvas.planeDistance = planeDistance;
            canvas.pixelPerfect = pixelPerfect;
            canvas.sortingLayerName = sortingLayerName;
            canvas.additionalShaderChannels = additionalShaderChannels;
            canvas.vertexColorAlwaysGammaSpace = vertexColorAlwaysGammaSpace;

            if (renderMode == RenderMode.WorldSpace)
            {
                return;
            }

            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = scaleMode;
                if (scaleMode == CanvasScaler.ScaleMode.ConstantPixelSize)
                {
                    scaler.scaleFactor = scaleFactor;
                }

                if (scaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                {
                    scaler.referenceResolution = referenceResolution;
                    scaler.screenMatchMode = screenMatchMode;
                    if (screenMatchMode == CanvasScaler.ScreenMatchMode.MatchWidthOrHeight)
                    {
                        scaler.matchWidthOrHeight = matchWidthOrHeight;
                    }
                }

                if (scaleMode == CanvasScaler.ScaleMode.ConstantPhysicalSize)
                {
                    scaler.physicalUnit = physicalUnit;
                    scaler.fallbackScreenDPI = fallbackScreenDPI;
                    scaler.defaultSpriteDPI = defaultSpriteDPI;
                }

                scaler.referencePixelsPerUnit = referencePixelsPerUnit;
            }

            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                raycaster.ignoreReversedGraphics = ignoreReversedGraphics;
                raycaster.blockingObjects = blockingObjects;
                raycaster.blockingMask = blockingMask;
            }
        }

        /// <summary>
        /// 将本资产的世界空间预设应用到目标 Canvas：强制 WorldSpace 渲染、等比例像素网格与世界空间密度，
        /// 射线检测字段沿用本资产。不做世界空间定位与朝向——由 <see cref="WorldSpaceUICanvas" /> 负责。
        /// </summary>
        public void ApplyToWorldSpaceCanvas(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            canvas.renderMode = RenderMode.WorldSpace;
            canvas.pixelPerfect = pixelPerfect;
            canvas.sortingLayerName = sortingLayerName;
            canvas.additionalShaderChannels = additionalShaderChannels;
            canvas.vertexColorAlwaysGammaSpace = vertexColorAlwaysGammaSpace;

            var rect = canvas.transform as RectTransform;
            if (rect != null)
            {
                rect.localScale = Vector3.one / worldSpaceDynamicPixelsPerUnit;
                rect.sizeDelta = new Vector2(worldSpaceReferencePixelsPerUnit,
                    worldSpaceReferencePixelsPerUnit);
            }

            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.referencePixelsPerUnit = worldSpaceReferencePixelsPerUnit;
                scaler.dynamicPixelsPerUnit = worldSpaceDynamicPixelsPerUnit;
            }

            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                raycaster.ignoreReversedGraphics = ignoreReversedGraphics;
                raycaster.blockingObjects = blockingObjects;
                raycaster.blockingMask = blockingMask;
            }
        }

        /// <summary>获取项目中所有可用的 Sorting Layer 名称，供 Inspector 下拉选择。</summary>
        internal static IEnumerable<string> GetSortingLayerNames()
        {
            foreach (var layer in SortingLayer.layers)
            {
                yield return layer.name;
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// 确保唯一配置资产在固定路径存在（幂等）。供 UIRoot Inspector 按钮与编辑器菜单共用。
        /// </summary>
        public static UIModuleConfigSO EnsureAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<UIModuleConfigSO>(AssetPath);
            if (existing != null)
            {
                return existing;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            if (!AssetDatabase.IsValidFolder("Assets/Resources/UIModuleConfig"))
            {
                AssetDatabase.CreateFolder("Assets/Resources", "UIModuleConfig");
            }

            var config = CreateInstance<UIModuleConfigSO>();
            AssetDatabase.CreateAsset(config, AssetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return config;
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
            _configLoader = null;
        }
    }
}

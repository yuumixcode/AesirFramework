// Odin 只在编辑器侧使用：本程序集是全平台程序集，Player 构建不应依赖 Odin 运行时程序集
using System;
using System.Collections.Generic;
using Runestone.AesirArchitecture;
using UnityEngine;
#if UNITY_EDITOR && ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Runestone.AesirModules
{
    /// <summary>
    /// Binder 脚本生成模式。
    /// </summary>
    public enum BinderScriptMode
    {
        /// <summary>
        /// partial 分部类: 生成自动维护文件（后缀可选，默认 <c>.designer.cs</c>，整体覆盖）+
        /// 手写 partial <c>*.cs</c>（仅首次生成）。
        /// </summary>
#if UNITY_EDITOR && ODIN_INSPECTOR
        [InspectorName("Partial 分部类")]
#endif
        PartialClass,

        /// <summary>
        /// 同一脚本增量: 只替换目标脚本内「绑定字段（自动生成）」region 的内容（含 BindComponents 方法），
        /// region 外的内容归开发者所有。
        /// </summary>
#if UNITY_EDITOR && ODIN_INSPECTOR
        [InspectorName("同一脚本增量")]
#endif
        SameScriptIncrement
    }

    /// <summary>
    /// Object Binder 核心组件。挂载在根 UI 物体（面板或 Canvas 根窗口）上，统一配置所有要绑定的子组件并一键生成绑定脚本。
    /// <para>
    /// 工作流程：
    /// 1. 在需要绑定引用的子物体上添加 <see cref="BinderTag" /> 组件标记（默认绑定 1 个组件），用数量声明要绑定的组件个数。
    /// 2. 在本组件上点击「构建绑定单元」——按标记<b>增量</b>更新 <see cref="BinderInfo" /> 列表；
    /// 3. 点击「生成脚本」，按 <see cref="BinderScriptMode" /> 产出代码；
    /// 4. 编译完成后自动把生成脚本挂载到当前 GameObject 并执行一次绑定。
    /// </para>
    /// <para>
    /// 本组件只保留运行时骨架（序列化配置 + 层级路径）。Odin Inspector 的按钮、下拉、校验与脚本生成
    /// 全部位于编辑器程序集 <c>Runestone.AesirModules.Editor.OdinInspector</c>，经 AttributeProcessor
    /// 注入字段特性、经 Drawer 绘制操作按钮；需要访问骨架状态的流程通过 <see cref="BinderEditorHooks" /> 委托桥接。
    /// </para>
    /// </summary>
#if UNITY_EDITOR && ODIN_INSPECTOR
    [DetailedInfoBox("Binder 使用说明（工作流 / 自动检查时机）",
        "【工作流】\n" +
        "① 在需要绑定引用的子物体上挂 BinderTag 标记（可通过层级右键菜单「GameObject/Aesir/添加 BinderTag 标记」快速添加），默认绑定 1 个组件，用「绑定组件数量」声明要绑定的组件个数；\n" +
        "② 选中根面板上的 BinderAssistant，点击「构建绑定单元」——按标记增量更新绑定列表（新增缺失单元、刷新已有单元路径、移除失效单元），每个单元记录组件类型、字段名、绑定路径；\n" +
        "③ 点击「生成脚本」——「同一脚本增量」模式（默认）只替换目标脚本内「绑定字段（自动生成）」region 的内容（字段 + BindComponents 方法），region 外归开发者所有，文件不存在时先创建脚手架；「Partial 分部类」模式生成自动维护文件（后缀可选，默认 .designer.cs）与手写 partial 文件（仅首次生成，不会被覆盖）；\n" +
        "④ 编译完成后自动把生成脚本挂载到当前物体并执行一次绑定。\n" + "\n【自动检查时机】\n" + "「开启自动检查」在以下时机执行：\n" +
        "① 脚本重编译完成后（每次进入 Play、修改脚本触发编译等都会重编译）；\n" + "② 点击「构建绑定单元」或「检查绑定」按钮时。\n" +
        "注意：在编辑器内移动物体层级不会实时触发检查——路径漂移会在下次重编译或手动点击「检查绑定」时提示。")]
#endif
    [DisallowMultipleComponent]
    public class BinderAssistant : AesirMonoBehaviour
    {
#if UNITY_EDITOR && ODIN_INSPECTOR
        [PropertyOrder(-10)]
        [HorizontalGroup("状态")]
        [ToggleLeft]
        [LabelText("开启自动检查")]
#endif
        public bool OpenAutoValidate = true;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("生成模式")]
#endif
        public BinderScriptMode ScriptMode = BinderScriptMode.SameScriptIncrement;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("命名空间: ")]
        [InlineButton(nameof(DefaultNamespace), "默认")]
#endif
        public string TargetNamespace;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("脚本名: ")]
        [InlineButton(nameof(DefaultScriptName), "默认")]
#endif
        public string ScriptName;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("基类: ")]
#endif
        public string BaseType;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("Context 类型: ")]
#endif
        public string ContextTypeName;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("泛型参数: ")]
#endif
        public string BaseTypeArguments;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("生成文件后缀: ")]
        [Tooltip("Rider 中 .designer.cs 是默认折叠的，Rider 用户推荐使用")]
#endif
        public string PartialSuffix = ".designer.cs";

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("目标文件夹: ")]
        [InlineButton(nameof(DefaultFolderPath), "默认")]
        [FolderPath]
#endif
        public string FolderPath;

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("生成配置")]
        [LabelText("附加 using 命名空间")]
#endif
        public List<string> CustomNamespaces = new List<string>();

#if UNITY_EDITOR && ODIN_INSPECTOR
        [Title("绑定单元列表")]
        [TableList(AlwaysExpanded = true, IsReadOnly = true)]
#endif
        public List<BinderInfo> Units = new List<BinderInfo>();

#if UNITY_EDITOR && ODIN_INSPECTOR
        /// <summary>最近一次校验的错误明细，供 Inspector 错误提示框展示（编辑器程序集写入）。</summary>
        internal List<string> LastValidationErrors;
#endif

#if UNITY_EDITOR && ODIN_INSPECTOR
        [PropertyOrder(-9)]
        [HorizontalGroup("状态")]
        [ShowInInspector]
        [ReadOnly]
        [LabelText("当前绑定信息有错误")]
#endif
        public bool HasError { get; internal set; }

        /// <summary>当前物体在场景层级中的绝对路径。</summary>
        public string HierarchyPath => BinderHierarchyUtility.GetAbsolutePath(transform);

        /// <summary>
        /// 编辑器程序集向运行时骨架注入流程钩子的委托桥。
        /// <para>
        /// 两个程序集都受 <c>ODIN_INSPECTOR</c> 门控且编辑器程序集单向引用运行时程序集，
        /// 故运行时侧只声明委托、编辑器侧在 <c>[InitializeOnLoad]</c> 时赋值。
        /// </para>
        /// </summary>
        internal static class BinderEditorHooks
        {
            internal static Action<BinderAssistant> ApplyPersistedDefaults;
            internal static Action<BinderAssistant> ApplyDefaultNamespace;
            internal static Action<BinderAssistant> SaveDefaultPartialSuffix;
            internal static Action SavePartialSuffixes;
            internal static Func<List<string>> GetPartialSuffixes;
            internal static Action<BinderInfo> ComposeDefaultFieldName;
        }

#if UNITY_EDITOR && ODIN_INSPECTOR
        /// <summary>当前是否为 partial 分部类模式（纯配置判断，编辑器侧共用）。</summary>
        internal bool IsPartialMode => ScriptMode == BinderScriptMode.PartialClass;

        /// <summary>
        /// 基类候选是否为 Aesir 泛型 UI 基类（AesirBasePanelView&lt;T&gt; / AesirBasePanelViewController&lt;T&gt; /
        /// AesirBaseWindowView&lt;T&gt; / AesirBaseWindowViewController&lt;T&gt;），决定「Context 类型」下拉的显示。
        /// </summary>
        internal bool IsAesirGenericUiBase =>
            BaseType != null && (BaseType.StartsWith("Runestone.AesirModules.AesirBasePanelView<") ||
                                 BaseType.StartsWith(
                                     "Runestone.AesirModules.AesirBasePanelViewController<") ||
                                 BaseType.StartsWith("Runestone.AesirModules.AesirBaseWindowView<") ||
                                 BaseType.StartsWith(
                                     "Runestone.AesirModules.AesirBaseWindowViewController<"));

        /// <summary>基类候选是否为用户自定义泛型基类（非 Aesir 面板 / 窗口家族的泛型占位）。</summary>
        internal bool IsUserGenericBase =>
            BaseType != null && BaseType.Contains('<') && !IsAesirGenericUiBase;

        /// <summary>生成时实际使用的泛型类型参数。</summary>
        internal string EffectiveBaseTypeArguments =>
            IsAesirGenericUiBase ? ContextTypeName : BaseTypeArguments;

        /// <summary>项目中未找到 Context 派生类时的提示文案。</summary>
        internal string NoContextHint =>
            "项目中未找到 AbstractContext 派生类。请先创建 Context 类型，例如:\n" +
            "public class HUDContext : AbstractContext<HUDContext> { protected override void Configure() { } }";

        /// <summary>校验错误提示文案。</summary>
        internal string ErrorHint => LastValidationErrors != null && LastValidationErrors.Count > 0
            ? $"绑定信息存在 {LastValidationErrors.Count} 处错误，点击「检查绑定」在 Console 查看明细。"
            : null;

        /// <summary>可选后缀列表（编辑器持久化），经委托桥读取；Odin 在其 Inspector 中直接编辑该列表。</summary>
        [FoldoutGroup("生成配置")]
        [LabelText("可选后缀列表（编辑器持久化）")]
        [ShowInInspector]
        [OnValueChanged(nameof(SavePartialSuffixes))]
        public List<string> PartialSuffixList =>
            BinderEditorHooks.GetPartialSuffixes?.Invoke() ?? new List<string>();

        void Reset()
        {
            ScriptMode = BinderScriptMode.SameScriptIncrement;
            DefaultScriptName();
            // 根节点为 Canvas（Canvas 根窗口）时默认基类直指 Aesir 窗口基类，面板根保持 MonoBehaviour
            BaseType = GetComponent<Canvas>() != null
                ? typeof(AesirBaseWindow).FullName
                : typeof(MonoBehaviour).FullName;
            DefaultFolderPath();
            BinderEditorHooks.ApplyPersistedDefaults?.Invoke(this);
        }

        void DefaultNamespace() => BinderEditorHooks.ApplyDefaultNamespace?.Invoke(this);

        void DefaultScriptName()
        {
            // 根节点为 Canvas（Canvas 根窗口）时默认 Window 后缀，否则 Panel 后缀；
            // 物体名已以对应后缀结尾（忽略大小写）时不再重复拼接
            var suffix = GetComponent<Canvas>() != null ? "Window" : "Panel";
            ScriptName = gameObject.name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
                ? gameObject.name
                : gameObject.name + suffix;
        }

        void DefaultFolderPath() => FolderPath = "Assets/Scripts";

        /// <summary>生成文件后缀下拉的数据源（编辑器程序集提供实际列表）。</summary>
        public ValueDropdownList<string> GetPartialSuffixOptions()
        {
            var list = new ValueDropdownList<string>();
            foreach (var suffix in BinderEditorHooks.GetPartialSuffixes?.Invoke() ?? new List<string>())
            {
                list.Add(suffix, suffix);
            }

            return list;
        }

        void SaveDefaultPartialSuffix() => BinderEditorHooks.SaveDefaultPartialSuffix?.Invoke(this);

        void SavePartialSuffixes() => BinderEditorHooks.SavePartialSuffixes?.Invoke();
#endif
    }
}

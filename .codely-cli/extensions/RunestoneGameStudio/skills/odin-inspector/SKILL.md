---
name: odin-inspector
description: 通用 Odin Inspector（Sirenix）编码指南，含 Aesir 实战推荐用法。特性速查、Drawer、EditorWindow、PropertyTree、OdinSerializer、跨程序集与性能坑位。触发词：Odin、OdinInspector、Sirenix、ValueDropdown、ShowIf、Drawer、EditorWindow、PropertyTree、Odin 序列化。
---

# Odin Inspector 编码指南（通用技能）

**不依赖 AesirFramework**：任意装了 Odin Inspector 的 Unity／团结引擎工程都可用。文末「Aesir 实战」一段只在装了框架的项目适用。

> **前置门禁**：Odin 是第三方付费插件。工程里没有 `Sirenix.*` 程序集 / `ODIN_INSPECTOR` 宏时不要硬写 Odin API——先确认是否已装；没装就退回原生 `[SerializeField]` / `CustomEditor` / `PropertyDrawer`，不要为了用特性而引入付费依赖。

## 用不用 Odin

- **用**：给 Inspector 加分组／条件／下拉／校验／按钮而不写 CustomEditor；做带 PropertyTree 的编辑器窗口；需要 Dictionary／多态／私有字段／属性的序列化；给第三方或基类成员批量注入特性。
- **不用**：纯运行时数据类（原生 `[SerializeField]` 够了）；玩家构建里要用的反射分析工具（Odin 反射 API 是编辑器能力，见文末程序集边界）。

## 特性速查（结论）

| 目的 | 特性 | 必须知道的坑 |
|---|---|---|
| 显示非序列化成员 | `[ShowInInspector]` | 只读展示成员加 `[EnableGUI]`，否则 `InspectorProperty.Draw` 会 `PushGUIEnabled(false)`，值看得见改不了 |
| 分组／折叠 | `[FoldoutGroup]` `[TabGroup]` `[BoxGroup]` | 类级 `[DetailedInfoBox]` 只能一个 |
| 条件显示 | `[ShowIf]` `[HideIf]` `[EnableIf]` | **多个 `ShowIf` 是 OR 语义**；要 AND 就合成一个成员；跨程序集别写「命名空间.成员」字符串，用 `@` 表达式 |
| 动态下拉 | `[ValueDropdown]` | 数据源**可以**用「命名空间.类型.静态成员」字符串；条件特性**不行** |
| 值变更回调 | `[OnValueChanged]` | 编辑器里改值也会触发，里面别改场景／发事件 |
| 校验 | `[Required]` `[MinValue]` `[ValidateInput]` | 只提示不阻止运行，运行时仍需自己校验 |
| 按钮 | `[Button]` `[ResponsiveButtonGroup]` | 私有方法也能挂按钮 |
| 内联编辑 | `[InlineEditor]` | 只支持 `UnityEngine.Object` 引用 |

完整特性表与可复制示例见 [references/odin-attributes.md](references/odin-attributes.md)。

## 默认写法

```csharp
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class EnemyConfig
{
    [Title("基础属性"), MinValue(0), MaxValue(100)]
    public int health = 50;

    [FoldoutGroup("掉落")]
    [ValueDropdown(nameof(ItemIds))]          // 数据源可用成员名字符串
    public string dropId;

    [ShowIf("@health > 0")]                   // 条件用 @ 表达式，别写成员名字符串
    public bool aggressive;

    [Button("重置")]
    private void Reset() => health = 50;

    private IEnumerable<string> ItemIds => new[] { "potion", "coin" };
}
```

## 编辑器工具链（默认路径）

| 需求 | 做法 | 骨架 |
|---|---|---|
| 给已有类型批量注入特性（不改源码） | 继承 `CustomAttributeProcessor<T>`，在 `OnPopulateAttributesForMember` 里 `attributes.Add(...)`；非密封类 + 与特性同文件定义 | 见 references |
| 自定义某个特性的绘制 | 继承 `OdinAttributeDrawer<TAttribute>`，重写 `DrawPropertyLayout` | 见 references |
| 带树形属性与搜索的编辑器窗口 | `OdinEditorWindow`；自建 `PropertyTree.Create(target)` 时**必须**在 `OnDisable` 里 `Dispose()` | 见 references |
| 运行时安全的序列化 | `SerializationUtility.SerializeValue` / `DeserializeValue<T>`（`DataFormat.JSON`／`Binary`），不依赖 Editor | 见 references |

最小窗口骨架（`PropertyTree` 的生命周期是硬要求）：

```csharp
using Sirenix.OdinInspector.Editor;
using UnityEditor;

public class ConfigWindow : OdinEditorWindow
{
    [MenuItem("Tools/Config Window")]
    private static void Open() => GetWindow<ConfigWindow>();

    [ShowInInspector] private EnemyConfig config = new EnemyConfig();
}
```

完整代码（AttributeProcessor / Drawer / PropertyTree / SerializationUtility）见 [references/odin-editor-tooling.md](references/odin-editor-tooling.md)。

## 坑位（结论）

- **跨程序集条件特性静默失效**：`ShowIf` / `InfoBox` 的 `visibleIf` 写「命名空间.类型.静态成员」时不生效——特性在场、条件恒真、无报错日志。改用 `@Ns.Type.Predicate((Ns.Type)$property.Tree.WeakTargets[0])` 显式传目标对象。数据源（ValueDropdown 等）不受此限。
- **绘制回调禁止解析资产库单例**：在 `DrawPropertyLayout` / 特性回调里 `AssetDatabase.FindAssets` 或 `Resources.Load` 单例会触发全项目重扫并报 `GUIStateObj is deleted`。单例在 `OnEnable` 按域缓存，绘制只读缓存。
- **`PropertyTree` 必须 Dispose**：窗口 `OnDisable` 里释放，否则编辑器域重载后残留。
- **测试程序集要补 Sirenix 引用**：Odin 环境下部分基类链指向 `SerializedMonoBehaviour`，测试 asmdef 缺 `Sirenix.*.dll` 会报 CS0012。
- **多个 ShowIf 是 OR**：不是 AND；写成两个特性会"任一满足即显示"。
- **`[EnableGUI]` 只用于展示**：给真正不可编辑的成员加它不会让序列化值改写生效。

## Aesir 项目实战推荐（仅装了 AesirFramework 时适用）

1. **运行时零 Odin 依赖是底线**：核心程序集不引用 Odin；标注特性（如 `[Summary]`）放全平台 Odin 程序集（带 `ODIN_INSPECTOR` 门控），编辑器工具链放编辑器 Odin 程序集。
2. **Binder 家族按类型切分**：`BinderTag` / `BinderAssistant` 等用户挂预制体的组件骨架留运行时（否则玩家构建 Missing Script），代码生成器 / AttributeProcessor / Drawer / 编译后回调进编辑器程序集。
3. **SDG 反射分析层仅编辑器**：「反射 → 文档签名文本」渲染层零运行时消费者，放编辑器 Odin 程序集；标注特性必须留全平台，否则用户无条件标注会让玩家构建失败。
4. **条件注入一律用 `@` 表达式**（见坑位 1），这是跨程序集实际踩过的静默失效。
5. **无 Odin 时功能要能退化**：核心能力不依赖 Odin，Drawer / 窗口 / Binder / SDG 在未装 Odin 时编译剔除或用原生兜底。

## 程序集边界

- 编辑器代码放带 `defineConstraints: ODIN_INSPECTOR` 的编辑器 asmdef，经 asmref 汇入散落目录；运行时标注特性放全平台 asmdef，同样带门控。
- `ODIN_INSPECTOR` / `ODIN_INSPECTOR_3*` 由 Sirenix 定义，不要手写。
- Odin 反射分析 API 不要放进玩家构建程序集（IL2CPP stripping 下不可靠）。

## 设计边界

不覆盖：Odin 序列化器实现细节、Odin 3 全量特性清单（查官方文档）、性能分析器用法——这些不是"用 Odin"的常规需求。

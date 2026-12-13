# Odin 编辑器工具链：完整骨架与 Aesir 实战

> `../SKILL.md` 的展开参考：正文只留结论，本文放可复制的 AttributeProcessor / Drawer / 窗口 / 序列化代码，以及从 Aesir 项目实战总结的推荐用法。

## 1. CustomAttributeProcessor：给已有成员批量注入特性

用途：类型在别的程序集／第三方包里，不能改源码，但要给它的成员加下拉、条件、提示。

```csharp
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;

// 非密封 + 与目标特性同文件定义（成员匹配用 nameof，勿改被匹配成员的字段/属性形式）
internal sealed class LayerDropdownProcessor : OdinAttributeProcessor<AesirBasePanel>
{
    public override void ProcessChildMemberAttributes(
        InspectorProperty parentProperty, MemberInfo member)
    {
        if (member.Name != "layer") return;

        var dropdown = new ValueDropdownAttribute(nameof(PanelLayers.All))
        {
            AppendNextDrawer = true,   // 预设收成小按钮，右侧留可编辑整数抽屉
        };
        parentProperty.Attributes.Add(dropdown);
    }
}
```

- `ProcessSelfAttributes` 处理类型本身，`ProcessChildMemberAttributes` 处理成员。
- 条件特性跨程序集时用 `@` 表达式 + 显式传目标（`@Ns.Type.Predicate((Ns.Type)$property.Tree.WeakTargets[0])`），不要用「命名空间.成员」字符串——后者静默恒真。
- `AppendNextDrawer` 是「预设 + 自定义值」场景的关键开关：Aesir 面板层就是靠它让 100/200/300/400 四个预设之外还能直接键入 450。

## 2. OdinAttributeDrawer：自定义一个特性的绘制

```csharp
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEngine;

public class FilePathAttribute : Attribute { }

public class FilePathDrawer : OdinAttributeDrawer<FilePathAttribute, string>
{
    protected override void DrawPropertyLayout(GUIContent label)
    {
        var rect = EditorGUILayout.GetControlRect(label != null);
        var path = EditorGUI.TextField(rect, label, ValueEntry.SmartValue);
        ValueEntry.SmartValue = path;

        if (GUILayout.Button("浏览…"))
        {
            var picked = EditorUtility.OpenFilePanel("选择文件", Application.dataPath, "json");
            if (!string.IsNullOrEmpty(picked)) ValueEntry.SmartValue = picked;
        }
    }
}
```

- `ValueEntry.SmartValue` 是绑定值，直接赋值即写回。
- **绘制回调禁止解析资产库单例**：`AssetDatabase.FindAssets` / `Resources.Load<T>` 单例会触发全项目重扫并报 `GUIStateObj is deleted`。把单例收敛到 `OnEnable` 按域缓存，绘制只读缓存。
- 只读展示属性若需要可选中／复制，加 `[EnableGUI]`，否则 `Draw` 内部会禁用 GUI。

## 3. OdinEditorWindow 与 PropertyTree

最小窗口（`OdinEditorWindow` 自带树，不需要自己管 `PropertyTree`）：

```csharp
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;

public class ConfigWindow : OdinEditorWindow
{
    [MenuItem("Tools/Config Window")]
    private static void Open() => GetWindow<ConfigWindow>();

    [ShowInInspector] private EnemyConfig config = new EnemyConfig();
}
```

自建 `PropertyTree`（需要多对象编辑、搜索或自定义根时）：

```csharp
public class MultiConfigWindow : EditorWindow
{
    private PropertyTree tree;

    private void OnEnable()
    {
        tree = PropertyTree.Create(new[] { /* targets */ });
        tree.BeginDraw(); // 需要重建时调用 tree.Update()
    }

    private void OnGUI() => tree?.Draw(false);

    private void OnDisable()
    {
        tree?.Dispose();   // 硬要求：不释放会在域重载后残留
        tree = null;
    }
}
```

- `PropertyTree` 没有 `Update()` 之外的重绘刷新入口；域缓存失效时显式 `Update()`。
- 窗口 `PropertyTree` 必须在 `OnDisable` 里 `Dispose()`；这是实测能触发异常生命周期的点。
- 用 Odin 属性树验证条件特性是否生效：`PropertyTree.Create(target)` + `UpdateTree()` + 递归 `Children` 断言 `State.Visible`（注意是 `UpdateTree()`，不是 `Update()`）。

## 4. OdinSerializer：运行时可用的强序列化

```csharp
using System.Collections.Generic;
using Sirenix.Serialization;

[Serializable]
public class SaveData
{
    [OdinSerialize] private Dictionary<string, int> counters = new Dictionary<string, int>();
}

var bytes = SerializationUtility.SerializeValue(data, DataFormat.JSON);
var restored = SerializationUtility.DeserializeValue<SaveData>(bytes, DataFormat.JSON);
```

- `Sirenix.Serialization` 属于运行时程序集，`OdinSerialize` / `SerializationUtility` 不需要 Editor。
- 版本演进别依赖 Odin 二进制布局；长期存档用显式 DTO + 版本号。
- IL2CPP 下 Odin 反射序列化有 stripping 风险；关键数据用代码生成的 DTO 或原生格式更稳。

## 5. Aesir 项目实战总结的推荐用法

> 这一段是本项目踩坑后的归纳，**只有装了 AesirFramework 的工程适用**；通用 Odin 工程跳过。

### 5.1 程序集按职责切分（运行时零 Odin）

| 内容 | 放哪 | 为什么 |
|---|---|---|
| 标注特性（`[Summary]` / `[ReferenceLinkURL]`） | 全平台程序集 + `ODIN_INSPECTOR` 门控 | 用户运行时代码无条件标注，切到编辑器程序集会让玩家构建失败 |
| 组件骨架（`BinderTag` / `BinderAssistant` / 路径工具） | 运行时程序集 | 用户挂预制体的组件，移走会 Missing Script |
| 反射分析层（TypeData / 文档签名渲染） | 仅编辑器 Odin 程序集 | 零运行时消费者；IL2CPP stripping 下也不可靠 |
| 编辑器工具链（代码生成器、设置、AttributeProcessor、Drawer、编译后回调） | 仅编辑器 Odin 程序集 | 纯编辑器职责，不进玩家包 |

`asmdef` 用 **name 引用**（不用 GUID）；`versionDefines` 产生的宏只对声明它的程序集可见，以该宏作 `defineConstraints` 的程序集必须各自再声明一份，否则被 Unity 静默排除（零报错、代码凭空消失）。

### 5.2 条件特性跨程序集一律用 `@`

`ShowIf` / `InfoBox` 的 `visibleIf` 写「命名空间.类型.静态成员」字符串时不生效——特性对象在场、条件恒真、无解析错误日志。修法：

```csharp
new ShowIfAttribute(
    "@Runestone.AesirModules.Editor.OdinInspector.BinderAssistantPredicates.IsContextBound" +
    "((Runestone.AesirModules.BinderAssistant)$property.Tree.WeakTargets[0])")
```

数据源（`ValueDropdown` 的静态成员路径）用字符串可以正常解析，两者不要混为一谈。

### 5.3 面板层 Inspector 的「预设 + 自定义整数」

`AesirBasePanelAttributeProcessor` 给 `layer` 字段注入 `ValueDropdownAttribute`（预设 100/200/300/400），并把 `AppendNextDrawer = true`——宽下拉收成小按钮，右侧保留可编辑整数抽屉，450 这类自定义层可直接在 Inspector 键入。配套提示说明自定义区间 401–999；运行时 `UIRoot.EnsureLayer(int)` 幂等创建对应层。

### 5.4 测试程序集补 Sirenix 引用

Odin 环境下部分框架基类链指向 `SerializedMonoBehaviour`，测试 asmdef 缺 `Sirenix.*.dll` 会报 `CS0012`。测试只在本仓开发用、不随包分发，不受"运行时零 Odin 依赖"约束。

### 5.5 未装 Odin 时的退化

核心能力不依赖 Odin；Odin 窗口 / Drawer / Binder / SDG 在 `ODIN_INSPECTOR` 未定义时编译剔除，或用原生 `CustomEditor` / IMGUI 兜底。不要让用户因为没装付费插件就编译不过。

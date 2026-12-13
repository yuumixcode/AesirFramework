# Odin 特性速查与完整示例

> `../SKILL.md` 的展开参考：正文只留结论与坑位，本文放特性清单、可复制代码与选型理由。

## 命名空间与前置

```csharp
using Sirenix.OdinInspector;      // 所有 Inspector 特性
using Sirenix.OdinInspector.Editor; // AttributeProcessor / Drawer / OdinEditorWindow（仅编辑器）
```

`ODIN_INSPECTOR` 由 Sirenix 自动定义。工程没装 Odin 时这些代码整个编译剔除；不要为了用特性引入付费插件。

## 显示与序列化取舍

| 写法 | 值进序列化吗 | 何时用 |
|---|---|---|
| `[SerializeField] private int hp;` | 进（Unity 原生） | 需要持久化／场景／预制体上配置的数据 |
| `[ShowInInspector] public int Hp => hp;` | 不进 | 运行时派生值、只读状态、调试展示 |
| `[OdinSerialize] private Dictionary<string, int> table;` | 进（Odin 序列化器） | Dictionary／多态／私有字段等 JsonUtility 不支持的形状 |
| `[ShowInInspector, EnableGUI] private int debugValue;` | 不进 | 想展示且允许临时改值做调试（不会写回序列化数据） |

`[EnableGUI]` 的必要性：`InspectorProperty.Draw` 对只读属性内部会 `PushGUIEnabled(false)`，不加它抽屉里的输入框是灰的。它只解除 GUI 禁用，不会让非序列化成员被持久化。

## 特性清单（按用途）

### 分组与布局

| 特性 | 作用 |
|---|---|
| `[Title("标题")]` / `[Title("标题", SubTitle)]` | 段落标题 |
| `[FoldoutGroup("组名")]` | 可折叠分组，同组字符串相同即归入同组 |
| `[BoxGroup("组名")]` / `[TabGroup("页签")]` | 盒式分组／页签 |
| `[HorizontalGroup]` / `[VerticalGroup]` | 横纵排布 |
| `[PropertyOrder(n)]` | 显式排序 |
| `[DetailedInfoBox("折叠标题", "展开正文")]` | 类级说明框——**一个类只能有一个** |
| `[InfoBox("文本", InfoMessageType.Warning)]` | 提示框；`visibleIf` 跨程序集时用 `@` 表达式 |

### 条件显示

```csharp
[ShowIf("IsAlive")]              public int health;      // 同程序集成员名可用
[ShowIf("@health > 0")]          public bool aggressive; // @ 表达式最稳
[HideIf("@health <= 0")]         public string deadReason;
[EnableIf("@isEditor")]          public int debugOffset; // 可见但禁用
[ShowIf("@Mode == ModeType.Advanced")] public int advancedValue;
```

- **多个 `ShowIf` 是 OR**，任一为真即显示；要 AND 用一个表达式 `[ShowIf("@a && b")]`。
- 跨程序集（条件方法在别的 asmdef）时，「命名空间.类型.静态成员」字符串**不生效且无报错**——特性对象在场，条件恒真。用 `@` 表达式并显式传目标对象（见 `odin-editor-tooling.md` 的 Aesir 实战）。
- `ValueDropdown` 等**数据源**的字符串成员路径则能跨程序集解析（数据源与条件的解析路径不同）。

### 下拉与选择器

```csharp
[ValueDropdown(nameof(GetItemIds))]
public string itemId;

private IEnumerable<string> GetItemIds() => new[] { "potion", "coin", "key" };

[ValueDropdown(nameof(GetAllEnemies))]
public EnemyConfig preferredEnemy;

[AssetSelector] public UnityEngine.Object reference;   // 按类型过滤的资产选择
[EnumToggleButtons] public ModeType mode;              // 枚举改按钮组
```

`ValueDropdown` 的 `AppendNextDrawer = true` 可把宽下拉收成小按钮、右侧接一个可编辑抽屉——给预设值 + 自定义值并存的字段用（Aesir 的面板层 Inspector 就是这么让 450 这类自定义整数可直接键入的）。

### 校验与按钮

```csharp
[Required] public UnityEngine.GameObject target;
[MinValue(0), MaxValue(100)] public int percent;
[ValidateInput("MustBeEven", "必须是偶数")]
public int count;

[Button("生成")]
private void Generate() { }

[Button, ResponsiveButtonGroup("操作")]
private void Reset() { }

private bool MustBeEven(int value) => value % 2 == 0;
```

校验只给 Inspector 提示，不阻止运行；运行时该校验的还得自己校验。

### 值变更与内联

```csharp
[OnValueChanged(nameof(OnhealthChanged))] public int health;
private void OnhealthChanged() { }

[InlineEditor] public EnemyConfig config;      // 只支持 UnityEngine.Object
[PreviewField(60)] public UnityEngine.Sprite icon;
```

`OnValueChanged` 在编辑器改值也会触发，回调里不要改场景或发事件（会造成脏场景与误触发）。

## 与 JsonUtility 的边界

`JsonUtility` 不支持 Dictionary、多态、private 字段、属性，且 null 集合反序列化后是空实例。需要这些形状时：

- 仅在编辑器／运行时内存里用 → `[OdinSerialize]` + `SerializationUtility`（见 `odin-editor-tooling.md`）。
- 要落盘且希望跨版本稳定 → 用显式 DTO（纯 `[Serializable]` 公开字段），别依赖序列化器的私有实现细节。

Odin 序列化器版本升级可能改变二进制布局；长期存档用带版本号的 JSON DTO，不要直接存 Odin 二进制。

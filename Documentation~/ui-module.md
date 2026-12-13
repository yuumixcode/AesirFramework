# UI 模块详细文档

UI 框架（单门面 + 多注册表）：`UIModule` 单例管理面板与窗口的生命周期，`UIRoot` 负责预设与自定义屏幕空间 Canvas
层级构建及 **世界空间 UI Canvas 预设**的统一配置。UI 有三种并列形态——**Panel（面板）** 以 `AesirBasePanel`
家族为根节点，挂载于共享层
Canvas；**Window（窗口，Canvas 根 UI）** 以 `AesirBaseWindow` 家族为根节点，预制体自带 Canvas、直接挂载于 UIRoot；
**World Space Canvas（世界空间 UI）** 以 `WorldSpaceUICanvas`
为渲染根组件，挂在场景物体上随世界空间对象移动（血条、名字牌、交互提示等）。本文覆盖快速开始之外的实现细节与设计边界；基础用法见包 [README](../README.md#ui-模块)。

## 架构总览

```
[Aesir Modules]（宿主，DDOL）
└── UIModule                     # 面板/窗口注册表 + 生命周期驱动 + 蒙版调度（单例）
UIRoot（预放置或运行时创建）
├── UICamera                     # 正交、depth=1、cullingMask=UI|TransparentFX
├── EventSystem                  # 自建时挂 StandaloneInputModule 或 InputSystemUIInputModule
├── BackgroundLayer              # Canvas，sortingOrder 100
├── NormalLayer                  # Canvas，sortingOrder 200
├── PopupLayer                   # Canvas，sortingOrder 300
├── TopLayer                     # Canvas，sortingOrder 400
│       ↑ 面板实例挂载于所属层的 Canvas 下
├── CustomLayer_450               # 可选自定义层，sortingOrder 450，由 EnsureLayer / Show 自动创建
├── SettingWindow / LoadingWindow …  # 窗口实例（根节点自带 Canvas，默认 sortingOrder 2000）
│       ↑ 窗口实例直接挂载于 UIRoot 下，默认高于面板推荐自定义区间
└── worldSpaceCanvasConfig       # 世界空间 Canvas 配置引用（可空，回退内存默认预设）
场景中的角色 / 交互物（世界空间跟随目标）
└── WorldSpaceCanvas             # WorldSpaceUICanvas：RenderMode.WorldSpace，sortingOrder 默认 1000
        ↑ 挂载于目标节点下或由 FollowTarget 每帧同步位置 + 面向相机
```

依赖方向为单向拉取：`UIModule.EnsureReady` 在每次面板/窗口操作时经 `UIRoot.Instance` 惰性发现 UI
根节点（未预放置时自动创建全层级）；`UIRoot` 不反向注册 UIModule——这保证编辑器菜单 `Create UIRoot`
只创建层级本身，不会连带触发运行时单例的创建链。世界空间 Canvas 的跟随组件经 `UIRoot.TryGetExisting()`
（非创建式）读取相机与配置，不会凭空造出 `[UIRoot]`。

## 整数层与动态建层

`AesirBasePanel.layer` / `IUIPanel.Layer` 是所属层 Canvas 的 `sortingOrder`。`UILayers` 提供 Background
100、Normal 200、Popup 300、Top 400 四个预设常量，`UIRoot.Build()` 默认只补齐这四个预设层并保留已有动态层。

业务可在面板 Inspector 填任意整数（推荐 401–999）——Odin 下「UI 层 Sorting Order」渲染为**预设下拉按钮 +
右侧整数输入框**：下拉从四个预设里选，输入框可直接键入 450 这类自定义值，两者同步同一字段。之后照常 `Show` /
`Prewarm`，框架会通过 `UIRoot.EnsureLayer(int)` 自动创建并接线层 Canvas；已注册面板再次 `Show` 时也会按当前
`Layer` 确保目标层并重新挂载。重复调用 `EnsureLayer` 返回同一层，子物体被删除后再次调用会修复。也可提前执行：

```csharp
UIRoot.Instance.EnsureLayer(450);
```

401–999 只是推荐约定，不是运行时限制。WorldSpace 默认 1000、Window 默认 2000；使用区间外的值时由业务自行保证排序关系。

**从旧版升级**：枚举字段改成整数后，旧序列化值 0/1/2/3 不会自动变成 100/200/300/400。先备份工程并执行一次
`Tools → Aesir → Modules → Migrate UI Layers to Sorting Orders`，同时迁移面板和 `UIRoot.layerCanvases`
，再开始使用自定义整数层。由 Builder 生成的预制体还应把 Builder 改为写 `UILayers.*` 或目标整数后重建，不要手改生成物。

## 面板生命周期

### 驱动顺序

新面板首次 `ShowPanel` 的完整时序：

```
ResolvePrefab → InstantiateInactive（停用克隆，不触发 Awake/OnEnable）
→ 挂载到所属层 Canvas → 子树递归归入 UI 层（对齐窗口侧；layer 不随父级继承，
   预制体内非 UGUI 渲染器缺这步会被 UICamera 的 cullingMask 挡掉）
→ Initialize（OnInit，此时组件仍停用） → Show（OnShow → 默认 SetActive(true) → 此刻 Awake/OnEnable 才触发）
```

该顺序保证：`OnEnable` 可以安全访问 `OnInit` 之后才有值的引用（基类成员、绑定数据等在组件激活前已就绪）。代价是
`OnInit` 语义上**取代**了 Awake 的初始化角色——子类应把传统 Awake 逻辑放进 `OnInit`，覆写 `Awake` 的执行时机会晚于
`OnInit`。

再次 Show（激活或停用面板）不会重走 Initialize，会按当前 Layer 确保目标层、必要时重新挂载，再做置顶（
`SetAsLastSibling`）+ 重新 `OnShow(payload)`。

> 为什么现在直接 `Instantiate → SetActive(false)`
>
> 、以及曾经"克隆停用模板"机制为何被移除（一次防御性编程过头的复盘），见 [ui-instantiation-mechanism.md](ui-instantiation-mechanism.md)。

### OnClose 与 OnDestroy 的职责分界

| 路径                                  | 触发的回调                                     |
|---------------------------------------|------------------------------------------------|
| `HidePanel` 且 `DestroyOnHide=true`   | `OnHide` → `OnClose` → `Destroy` → `OnDestroy` |
| `HidePanel` 且 `DestroyOnHide=false`  | `OnHide`（实例缓存复用）                       |
| 场景卸载 / 外部 `Destroy(gameObject)` | 仅 `OnDestroy`                                 |

`DestroyOnHide` 是面板/窗口实例的公开属性，可在运行时切换（例如高负载时改为隐藏复用、低负载时改为销毁回收）：
下一次 `HidePanel` / `CloseWindow` 按当时的取值决定分叉，赋值只改当前实例，不写回预制体资产。

**事件解绑、订阅释放必须放在 `OnDestroy`（或 `OnClose` + `OnDestroy` 两处）**。`OnClose` 只在受控销毁路径调用，仅写
`OnClose` 的清理逻辑会在场景切换时泄漏（MiniEvent / ObservableValue 的订阅没有死引用清理兜底）。

### 注册键语义

面板实例注册表以**实例的实际类型**为键（`uiPanel.GetType()`）。当预制体根节点挂载的脚本恰好是注册类型的派生类时（如
`RegisterPrefab<BasePanel>` 但预制体挂的是 `DerivedPanel`）：

- 再次以基类类型 `ShowPanel`：**报错拒绝**，不会重复实例化；
- 以基类类型 `HidePanel` / `GetPanel`：**警告提示**键语义后静默返回 null；
- 以实际类型操作一切正常。

最佳实践：注册、显示、关闭、获取统一使用同一类型。面板内部 `HideSelf()` 始终以 `GetType()`（实际类型）调用，永远安全。类型不匹配的调用配合
Odin 与否均会得到 Console 诊断日志。

## 窗口（Canvas 根 UI）

与 Panel 并列的第二种 UI 形态：预制体根节点自带 `Canvas + CanvasScaler + GraphicRaycaster`（独立渲染根），
`UIModule` 实例化后直接挂载到 UIRoot 下。适合模态弹窗、全屏流转页（设置 / 暂停 / 结算 / 加载）与需要独立
sortingOrder 或渲染隔离的浮层。

### 预制体结构约定

```
XxxWindow（根：Canvas + CanvasScaler + GraphicRaycaster + 窗口脚本；类名 = 脚本名 = 预制体名，以 Window 结尾）
├── Mask        蒙版：Image 全屏拉伸（raycastTarget 拦截其下一切 UI 的射线）+ 可选 Button（承接点击）
└── Content     实际 UI 元素容器（框架不触碰，仅作为结构约定）
```

命名后缀取 `Window` 而非 `Canvas`：按 .NET 命名惯例（派生类以基类名结尾是阅读预期，`ArgumentOutOfRangeException`
is a kind of `Exception` 式），`XxxCanvas` 会被误读为 `UnityEngine.Canvas` 派生类，而 Unity 运行时不存在 `Window`
类型，零误导。

### 基类与生命周期

`AesirBaseWindow`（+ MVP / MVC 变体 `AesirBaseWindowView<T>` / `AesirBaseWindowViewController<T>`）与
`AesirBasePanel` 同构：`OnInit → OnShow(payload) → OnHide → OnClose`，Awake/OnEnable 推迟到首次激活，
`DestroyOnHide` 决定关闭销毁或隐藏复用，`CloseSelf()` 便捷关闭自身。与面板的差异点：

- **层级自声明**：`[SerializeField] int sortingOrder = 2000`——挂载时应用到根
  Canvas，默认高于面板推荐自定义区间（401–999）；多窗口按此值自治排序，同值时后开者居上（sibling 位置）；
- **挂载接线**（`UIModule` 在实例化时统一执行）：挂载 UIRoot 直下 → 应用 `UIModuleConfigSO`（渲染模式
  ScreenSpaceCamera / CanvasScaler / GraphicRaycaster）→ 接线 `UICamera` → 应用窗口声明的 sortingOrder → 递归设置
  UI 层（layer 5，保证从零新建、默认 layer 0 的预制体内容能被 UICamera 渲染）。根节点缺 Canvas 组件时报错中止，不保留半挂载实例。

### API（静态快捷为用户主入口）

```csharp
UIModule.Open<SettingWindow>(payload);       // 打开窗口（已存在则置顶并重新 OnShow）
UIModule.Close<SettingWindow>();              // 关闭窗口（按 DestroyOnHide 销毁或隐藏）
UIModule.GetWindow<SettingWindow>();          // 获取窗口实例
UIModule.PrewarmWindow<SettingWindow>(path);  // 预热（实例化并隐藏，首次 Open 直接复用）
UIModule.RegisterWindowPrefab<SettingWindow>(prefab);
```

实例侧对应 `OpenWindow` / `CloseWindow` / `GetWindow` / `PrewarmWindow` / `RegisterWindowPrefab`（Type
签名长名）。注册表语义与面板一致：实例实际类型为键、键语义诊断同款；窗口与面板
**共用同一份预制体注册表与资源加载器**（类型系统天然分桶），但两套入口跨契约互斥——Panel
类型误入窗口入口（或反之）会报错并指向正确入口，不会误报「未挂载组件」或产生歧义实例。

### 批量关闭、白名单与只读状态 {#batch-close-readonly}

场景切换、Loading 过场或退出玩法时，直接关闭调用开始时的受管实例，并保留本次需要继续显示的 UI：

```csharp
// 关闭全部旧场景面板/窗口，但保留 Loading；返回实际关闭的开放实例数
var hiddenPanels = UIModule.HideAll(typeof(LoadingPanel));
var closedWindows = UIModule.CloseAll(typeof(LoadingWindow));

// 实例侧长名等价；白名单也支持基类和接口
var closed = UIModule.Instance.CloseAllWindows(typeof(ModalWindowBase));
```

实例侧为 `HideAllPanels` / `CloseAllWindows`，静态短门面为 `HideAll` / `CloseAll`（C#
不允许同名同参的静态与实例方法并存）。无参数、空数组或 null 数组表示无豁免，null
元素忽略。只统计实际发起关闭的开放实例，已隐藏、仅预热、已销毁和豁免实例不计数。静态入口在无模块时返回 0，不创建模块、宿主或
UIRoot。

批次使用“类型 + 实例”调用时快照：关闭回调移除注册记录不会使字典枚举失效；回调中重建的同类型新实例不属于本批次，不会被误关。每个实例仍按自身
`DestroyOnHide` 销毁或隐藏，注册表外孤儿不由批量 API 兜底。业务生命周期异常 fail-fast；窗口路径在 `finally`
中完成最终蒙版结算，整批不逐项产生蒙版中间态，受控销毁后的帧末 `OnDestroy` 不重复刷新。

模块数据经以下只读成员观察，无需反射私有字段：

| 数据                    | 只读 API                                                                                            |
|-------------------------|-----------------------------------------------------------------------------------------------------|
| Panel / Window 实例注册 | `RegisteredPanels` / `RegisteredWindows`                                                            |
| 预制体与 path 来源      | `RegisteredPrefabs` / `PrefabSourcePaths` / `GetPrefab` / `TryGetPrefab` / `TryGetPrefabSourcePath` |
| 单实例精确/静默查询     | `GetPanel(Type)` / `GetWindow(Type)` / `TryGetPanel` / `TryGetWindow`                               |
| 加载与根节点            | `AssetLoader` / `Root` / `UICamera`                                                                 |
| DDOL 与单例             | `DontDestroyOnLoadEnabled` / `HasInstance` / `TryGetExisting`                                       |

**集合属性是独立只读快照，不是内部字典视图。** 直接把 `Dictionary` 以 `IReadOnlyDictionary` 返回，调用方仍可强转回可写字典绕过
UIModule 改注册关系；而且调用方枚举实时字典时，Show/Hide/销毁回调修改字典会导致 `InvalidOperationException`
。独立副本加 `ReadOnlyDictionary` 固定观察时点、隔离写尝试并保证旧快照可继续枚举。每次读取需 O(n)
复制和分配，适合诊断与场景清理冷路径；逐帧读取单个实例应使用 Get/TryGet。快照值仍是 Unity
活对象，“只读”指不能经集合修改注册关系，生命周期仍由 UIModule 驱动。

### path 传参与查询语义

- **资源路径传参**：`Show<T>()` / `Open<T>()` 均有 `path:` 双参版与 **`Show<T>(string path)` 单参重载**
  ——位置参数直接传路径（`Show<T>("UI/Xxx")`）即可命中 path 形参；此前的陷阱是字符串会被第一形参 `object payload`
  吞掉、随后报"未注册且未提供 path"且不揭示真因，新重载已消除。`path` 经加载器加载后自动注册，后续同类型直接
  `Show<T>()` 不必再传。
- **经引用注册后带 path 调用**：输出"path 被忽略"警告（引用注册条目不走 path 加载）。
- **查询类静态 API 为纯查询**：`Get<T>()` / `ContainPrefab<T>()` / `GetWindow<T>()` /
  `ContainWindowPrefab<T>()` 无模块实例时返回 `null` / `false`，**不创建** `[Aesir Modules]`
  宿主树——编辑器期探测"面板是否在场"可放心调用。
- **生命周期错配告警**：UIRoot 常驻（默认 DDOL）而模块实例可能随场景卸载被重建——新建同类型面板/窗口时若 UIRoot
  子树存在不在本实例注册表中的同类实例（上一场景遗留），输出警告提示共存风险。告警文本中的实例名已复位为来源预制体名（无
  `(Clone)` / `(Clone)(Clone)` 后缀），可直接与预制体对照。采用下方"UI 独立场景 + 叠加加载"方案时 UIModule/UIRoot
  一同随 UI 场景卸载重建，不会出现此类孤儿。

### 蒙版机制（单遮 / 叠遮）

蒙版不是独立物体，而是每个窗口预制体内的 `Mask` 子物体：位于自身 Canvas 内、`Content` 之下、其余一切 UI
之上——天然挡住本窗口以下的面板与其他窗口的射线与视觉。`UIModule` 按 `UIModuleConfigSO`（单例配置资产）的
`maskMode` 统一调度，每次窗口 Open / Close / 销毁后重算：

| 模式         | 语义                                                                                        |
|--------------|---------------------------------------------------------------------------------------------|
| 单遮（默认） | 全局仅最高层可见窗口的蒙版生效（sortingOrder 最大者，同值取后开者），多窗口叠加透明度不叠加 |
| 叠遮         | 每个窗口的蒙版独立跟随自身打开状态，透明度逐层叠加                                          |

蒙版点击：`Mask` 子物体挂 `Button` 时由基类在 `OnInit` 自动接线，回调虚方法 `OnMaskClicked()`——默认按
`closeOnMaskClick`（默认 false）决定是否关闭本窗口，子类可覆写自定义行为（如提示「先完成当前操作」）。无 `Mask`
子物体的窗口（如全屏不透明加载页）对蒙版调度为无操作，天然不参与遮挡。

蒙版模式的初始值配置于 **`UIModuleConfigSO`**（单例配置资产）：在 Project 窗口显式创建于
`Assets/Resources/UIModuleConfig/UIModuleConfig.asset`，或点菜单
`Tools/Aesir/Modules/Create Module Config Assets` 一键生成（**包导入时不会写用户工程**），之后直接编辑资产即可生效，不要求预放置
`[UIModule]`。运行时解析顺序：①`UIModuleConfigSO.RegisterConfigLoader` 注册的加载器（注册后 Resources
兜底不再执行，供彻底放弃 Resources 的项目；重复注册 fail-fast，`UnregisterConfigLoader` 幂等注销）；②Resources 兜底（
`Resources/UIModuleConfig/UIModuleConfig`）；③内存默认实例（前两级都没命中时，缺资产也能跑）。运行时经
`UIModule.Instance.MaskMode` 切换只覆盖内存值，不改写配置资产。

## 世界空间 UI Canvas 预设

世界空间 UI（角色头顶血条 / 名字牌、场景交互提示、VR / AR 标记）需要 Canvas 随**世界空间对象**移动，属于 UGUI 的
`RenderMode.WorldSpace`。框架此前只有 Screen Space - Camera 的层 Canvas 与窗口根 Canvas，未提供世界空间预设；现在补齐为
**第三种并列形态**。

### 组件与接线

`WorldSpaceUICanvas`（`Runtime/UI/WorldSpaceUICanvas.cs`，菜单
`Add Component → Aesir Modules → UI → World Space UI Canvas`）：挂在场景物体上即可获得世界空间渲染根。组件在
`Awake` 自动补齐并接线：

- `Canvas`（`RenderMode.WorldSpace`）+ `RectTransform` + `CanvasScaler`（`ConstantPixelSize`）+
  `GraphicRaycaster`；
- RectTransform 为正方形像素网格（默认 100×100 单位、`localScale = 1 / DynamicPixelsPerUnit`），避免非等比宽高拉伸
  UI；
- `sortingOrder` 默认 **1000**（高于面板推荐自定义区间 401–999、低于窗口默认值 2000），可序列化修改；
- 子树递归归入 UI 层（layer 5），使 UIRoot 的 UICamera 能渲染（主游戏相机需自行排除 UI 层）。

配置来源优先级：`WorldSpaceUICanvas` 组件上显式指定的配置 → `UIRoot.WorldSpaceCanvasConfig` → 内存默认预设
`UIModuleConfigSO.CreateWorldSpaceDefault()`。二者同为 `UIModuleConfigSO` 类型，但屏幕空间（层 Canvas / 窗口根）
与世界空间各走**一条独立配置链，互不覆盖**：组件持各自的配置引用，世界空间另经 `UIRoot.WorldSpaceCanvasConfig`
回落。

### 跟随目标与朝向

两种跟随方式，按预制体摆放位置自动选择：

- **作为目标子节点**：Canvas 挂在角色 / 交互物下（`FollowTarget` 留空），直接随父级世界变换移动——最常见形态；
- **显式指定目标**：设置 `FollowTarget` 为场景中的 `Transform`，组件在 `LateUpdate` 每帧把自身挂到该目标下并同步位置。

`PositionOffset`（局部偏移，默认零）在两种形态下都生效；`FaceCamera`（默认 true）+ `Billboard` 枚举控制朝向：`None` /
`CameraFacingYLocked`（默认，Y 轴竖直，适合头顶信息牌）/ `CameraFacingFull`（完整广告牌）。朝向默认使 UI 正面朝向相机（
`FlipFacing = true`）；关闭时采用 Unity 广告牌惯例（Canvas +Z 指向远离相机一侧）。

### 运行时创建

```csharp
// 在角色头顶创建一个世界空间 Canvas（挂到目标节点下，随目标移动）
var canvas = UIRoot.Instance.CreateWorldSpaceCanvas(character.transform, "Nameplate");

// 显式配置 + 局部偏移 + 广告牌朝向
var config = UIModuleConfigSO.CreateWorldSpaceDefault();
var popup = UIRoot.Instance.CreateWorldSpaceCanvas(interactable.transform, "InteractHint", config);
popup.PositionOffset = new Vector3(0f, 2f, 0f);
popup.FaceCamera = true;
popup.Billboard = WorldSpaceUICanvas.WorldSpaceBillboardMode.CameraFacingFull;
```

`CreateWorldSpaceCanvas(Transform worldTarget, string canvasName = "WorldSpaceCanvas", UIModuleConfigSO config = null)`
：目标为空时记录错误并返回 null；创建时带 `config` 执行一次 `Build(config)` 接线。跟随目标 / `PositionOffset` /
`FaceCamera` / `Billboard` / `FlipFacing` 由 `LateUpdate` 每帧读取，运行时改动即时生效；**配置与 `sortingOrder`
属于接线期参数**——换配置后需再调用 `Build(overrideConfig)` 才会重新应用到 Canvas，而 `sortingOrder`
是序列化字段（运行时仅可读，`SortingOrder` 属性无 setter），在 Inspector 中改动同样要调用 `Build()` 才会刷新
Canvas。

### 生命周期边界

`WorldSpaceUICanvas` 只提供渲染根，**不进入 `UIModule` 的面板 / 窗口注册表**，也不参与蒙版调度。世界空间 UI
的生命周期随宿主场景物体（挂载目标的销毁 / 场景卸载），内容由业务代码直接驱动子节点；需要面板 / 窗口那种 Show/Hide
生命周期与注册表管理时，请按 Panel 或 Window 形态接入。

## Panel 与 Window 的选型对比

一个项目通常只选一种主形态；两种形态的 API 与生命周期完全对称，按需混用也成立：

| 维度   | Panel（面板）                              | Window（窗口）                                   |
|--------|--------------------------------------------|--------------------------------------------------|
| 根节点 | RectTransform（无 Canvas）                 | Canvas（独立渲染根）                             |
| 挂载   | 预设或自定义层 Canvas 之下（由整数层决定） | UIRoot 直下（默认 2000）                         |
| 渲染   | 同层共享层 Canvas，同图集合批友好          | 独立 Canvas，打断合批但隔离重绘                  |
| 排序   | 层内由 Show 顺序决定                       | sortingOrder 自治（声明任意值）                  |
| 蒙版   | 无                                         | Mask 子物体 + 单遮/叠遮调度                      |
| API    | `Show` / `Hide` / `Get` / `Prewarm`        | `Open` / `Close` / `GetWindow` / `PrewarmWindow` |

- **推荐 Panel 的场景**：常驻 HUD、非模态并存的信息/列表面板、同层批量渲染优先的界面——教学与中小项目的默认主形态。
- **推荐 Window 的场景**：模态弹窗（需要挡住下面一切的输入）、全屏流转页（设置 / 暂停 / 结算 / 加载）、需要独立
  sortingOrder 或希望把高频变动 UI 从层 Canvas 的重绘中隔离出来的浮层。
- 全 Window 化（每个界面一个独立 Canvas）也成立，代价是放弃共享层 Canvas 的合批友好——适合弹窗密集的模态化项目。

## 加载器

`IUIAssetLoader` 契约为**同步语义**：

```csharp
public interface IUIAssetLoader
{
    GameObject Load(string path);
}
```

- 默认实现 `ResourcesUILoader` 从 Resources 目录加载；
- 自定义实现适用于同步缓存、Addressables 预加载查表等同步可达管线；
- 异步管线（Addressables 直接 `LoadAssetAsync`）无法经本接口表达等待——`Handle.Result` 同步等待在 WebGL
  会死锁、在其他平台阻塞主线程，接入前请评估。预加载完成后经自定义 loader 同步返回缓存是推荐做法。

预制体引用由 `UIModule` 注册表持有（生命周期与模块一致），契约不设释放方法。面板与窗口共用同一份注册表与加载器。

## Canvas 配置

`UIModuleConfigSO` 有两条独立配置链：

**屏幕空间链**（`ApplyToCanvas`，渲染模式为 ScreenSpaceCamera）：统一配置所有**层 Canvas** 与**窗口根 Canvas**：

- 创建：`Assets → Create → Aesir Modules → UI → UIModule Config`（与 UIRoot Inspector
  的"创建配置资产"按钮共用同一幂等实现）；
- 未创建资产时使用内存默认值（字段默认值与资产一致）；
- 每次初始化（Awake / `Build`）重新应用全量配置，层 sortingOrder 直接取层条目声明的整数；
  要调整层序应修改面板层字段或对应层条目，而不是单独手调 Canvas；
- 窗口挂载时同样应用全量配置（渲染模式 / CanvasScaler / GraphicRaycaster），但**窗口 sortingOrder 不被覆盖**
  ——取窗口声明的序列化值（默认 2000）；
- 若资产渲染模式被设为 WorldSpace，`ApplyToCanvas` 会写入渲染模式后跳过 CanvasScaler
  的缩放配置（世界空间下屏幕缩放模式无意义），世界空间缩放字段由 `ApplyToWorldSpaceCanvas` 管；
- 配置不管理预制体内自行添加的子 Canvas。

**世界空间链**（`ApplyToWorldSpaceCanvas`）：`UIRoot.WorldSpaceCanvasConfig` 引用一份世界空间配置（未在 Inspector
赋值时回退内存默认 `UIModuleConfigSO.CreateWorldSpaceDefault()`），由 `WorldSpaceUICanvas` 在 `Build()`
时应用。世界空间专用字段：`Dynamic Pixels Per Unit`（默认 100，决定 UI 在世界中的物理大小）、
`Reference Pixels Per Unit`（默认 100，影响字体 / 精灵基准尺寸）；屏幕缩放字段（`ScaleMode` / `ReferenceResolution`
等）不参与世界空间配置。

## UI 场景生命周期（推荐方案，非默认）

框架所有模块的 `dontDestroyOnLoad` **默认均为 true**——零配置即可跨场景常驻，开箱即用。中大型项目若希望 UI
随场景回收，采用如下**主动配置**的推荐结构：

| 类别     | 典型类型                                                                             | DDOL                                                     | 理由                                                     |
|----------|--------------------------------------------------------------------------------------|----------------------------------------------------------|----------------------------------------------------------|
| 全局物体 | `AesirArchitecture` / `AesirModules` / `AudioModule` / `SceneModule` / `EventModule` | 保持默认 true                                            | 进程级单例（配置、事件、音频、场景调度），本就跨场景常驻 |
| UI 宿主  | `UIModule` + `UIRoot`                                                                | 预放置为独立 UI 场景根物体，关掉各自 `dontDestroyOnLoad` | UI 场景可 `UnloadScene` 卸载，UI 子树一次性回收          |

- 建独立 `UIScene.unity`，只放 UIModule / UIRoot（均为根物体）及其层级 Canvas，两个组件的 `dontDestroyOnLoad`
  取消勾选；用 `LoadSceneAdditive` 叠加载入，`UnloadScene` 卸载即整套 UI 回收。
- `dontDestroyOnLoad` 字段**仅在预放置为根物体时生效**；运行时自动创建的 UIModule 挂在 `[Aesir Modules]`
  宿主下跟随宿主 DDOL，UIRoot 运行时创建同理。因此"UI 场景可卸载"要求主动预放置并关字段，不是改框架默认。
- 面板/窗口实例挂在 UIRoot 层 Canvas 下，随 UI 场景卸载一并销毁；注册表随 UIModule 重建清零，天然规避旧场景孤儿面板。需跨
  UI 场景保留的数据放 DDOL 的 Model（`AbstractContext` 纯 C# 单例），不要放面板字段。

## 设计边界

- **层排序由业务规划**：预设常量只有四个，整数层本身开放；框架不限制取值、不检测 Window / WorldSpace 排序冲突。
- **无 per-panel Canvas**：同层多面板共享层 Canvas（同图集合批友好）；代价是同层穿插打断 batch、无独立
  sortingOrder。需要动画隔离/独立渲染请在面板预制体内加子 Canvas。同层内顺序仅由 Show 顺序决定。需要独立
  Canvas、独立排序或蒙版挡输入的界面请升格为**窗口形态**——窗口是与面板并列的概念，不是 per-panel 选项。
- **世界空间 UI 不进注册表**：`WorldSpaceUICanvas` 只提供随世界对象移动的渲染根，生命周期随宿主场景物体，不经
  `UIModule` 的 Show / Hide / 蒙版调度。需要面板 / 窗口生命周期时请按对应形态接入。
- **窗口蒙版只服务窗口**：单遮/叠遮调度只作用于窗口的 `Mask` 子物体；面板不提供蒙版（需要遮挡输入的面板应改为窗口形态）。
- **主相机需自行排除 UI 层**：UICamera 只渲染 UI(5)+TransparentFX(1)，主游戏相机若含 UI 层会重复渲染。
- **Binder 仅服务编辑期构建**：绑定在「生成脚本 → 编译后自动挂载」时经 `BindComponents()` 完成并写入 prefab
  序列化数据；运行时 `AddComponent` 动态创建的面板/窗口不做自动绑定（无运行时重绑兜底）。
- **Binder 生成产物使用 Odin 特性**：生成字段的分组展示（`TitleGroup`）与 `IComponentBinder` 接口位于 Odin
  程序集——使用 Binder 的前提是项目已安装 Odin Inspector（与 UI 模块核心「Odin 可选」的边界不同）。Binder 的组件骨架（
  `BinderAssistant` / `BinderTag` / `BinderInfo`）在全平台的 `Runestone.AesirModules.OdinInspector`
  ，随玩家包编译；代码生成、校验与 Inspector 工具链在仅编辑器的 `Runestone.AesirModules.Editor.OdinInspector`
  ，不进玩家包。
- **不做**：面板/窗口导航栈与返回、SmartShowHide 伪隐藏（下期候选，见 CHANGELOG「Planned」节）、异步加载接口、层注销
  API、per-panel
  Canvas 选项。

## 测试与维护

- 面板生命周期状态机由 `Tests/Editor/UI/UIModuleTests.cs` 锁定（17 用例：三路 Show、Hide 双分叉、Prewarm
  幂等、键语义诊断、RemovePanelRecord 反清理、缺层中止、生命周期顺序、注册时序（OnShow 内递归 Show 不重复实例化、OnShow
  抛异常不泄漏）、Awake/OnEnable 推迟到 Show 激活的生命周期契约）；
- 窗口生命周期与蒙版机制由 `Tests/Editor/UI/UIModuleWindowTests.cs` 锁定（17 用例：挂载接线、sortingOrder 应用、UI
  层递归、生命周期契约、Close 双分叉、键语义、Panel↔Window 跨契约互斥、根缺 Canvas 中止、反清理，蒙版单遮重算 / 同序
  tie / 叠遮独立 / 点击蒙版 / 无 Mask 子物体无操作）；Binder 窗口感知由
  `Tests/Editor/OdinInspector/BinderAssistantWindowTests.cs` 锁定（5 用例：默认脚本名后缀、默认基类、后缀去重、基类下拉窗口家族、Context
  下拉触发）；
- 批量关闭与只读状态由 `Tests/Editor/UI/UIModuleBatchTests.cs` 及
  `Tests/Runtime/UIModuleWindowPlayModeTests.cs` 的新增用例锁定（白名单/返回计数、重入替换实例保护、快照独立与元数据、无模块不创建、真实
  Destroy 后蒙版一致）；
- 单例配置资产由 `Tests/Editor/UI/UIModuleConfigSOTests.cs` 锁定（10 用例：Resources 解析与缓存、加载器优先于
  Resources、重复注册 fail-fast、注销恢复兜底、加载器返回 null 落内存默认、CreateDefault 默认值、UIModule
  蒙版初值取自配置、运行时切换不改写资产）；
- Binder 代码生成器另有 20 用例（`BinderCodeGeneratorTests` 14 + `BinderContextSelectorTests` 1 +
  `BinderHierarchyUtilityTests` 5）；
- 世界空间 Canvas 预设由 `Tests/Editor/UI/WorldSpaceUICanvasTests.cs` 锁定（7 用例：世界空间默认配置、Canvas
  接线、世界空间配置跳过屏幕 Scaler、sortingOrder / UI 层、显式跟随目标与偏移、运行时创建入口与配置传递、空目标防呆）；
- 修改 UIModule 状态机、UIRoot 层级构建逻辑或世界空间 Canvas 接线时，先跑对应 EditMode 测试。

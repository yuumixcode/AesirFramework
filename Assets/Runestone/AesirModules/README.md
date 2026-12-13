# Aesir Modules

Aesir Architecture (RAA) 的功能模块包。当前提供 UI 框架（单门面 + 多注册表）、事件模块、音频管理、场景管理、保存模块与脚本文档生成工具。

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.38.1-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![Install via Git URL](https://img.shields.io/badge/UPM-Git%20URL-blueviolet.svg)](#安装)
[![English](https://img.shields.io/badge/README-English-blue.svg)](./README_EN.md)

> 📦 **本包是 [AesirFramework](https://github.com/yuumixcode/AesirFramework) monorepo 的一部分**。本包**依赖**：
> - **[Aesir Architecture](https://github.com/yuumixcode/AesirFramework)**（`>= 0.38.1`）

## 模块总览

| 模块               | 状态              | 说明                                                                                                                                                                                                                                                                                                         |
|--------------------|-------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| UI                 | 已实现            | `UIModule` 单例（Panel/Window partial 门面 + 多注册表）+ `UIRoot` 预设与自定义整数 Canvas 层 + 面板/窗口生命周期 + 批量关闭白名单 + 完整只读状态快照 + 蒙版单遮/叠遮 + 可插拔资源加载 |
| Event              | 已实现            | `EventModule` Script 订阅（句柄精确退订）+ 4 档优先级稳定排序 + 快照与重入安全分发 + 委托直调无反射 + 订阅者过滤器（精确投递）+ 死引用清理 + SO 资产化 + 取消传播 + 公开诊断 API（`AesirEventDiagnostics`）+ Monitor/Log/Tester 三个调试窗口（UI Toolkit / Odin 双轨）                                       |
| Audio              | 已实现            | `AudioModule` 单例（2D 音频极简门面）+ SFX 独占音源轮询 + BGM 淡入淡出 + 三通道音量/静音持久化                                                                                                                                                                                                               |
| Scene              | 已实现            | `SceneModule` 静态门面（加载/叠加/卸载/激活场景切换 + 场景事件广播，直接 `SceneModule.xxx` 调用）+ UniTask 适配程序集（可选，宏自动维护，含 UniTask 时协程实现自动替换为 UniTask 驱动并提供可 await API）+ `SceneAssetWrapper` 可序列化场景引用 + 编辑器工具（BootstrapSceneHelper / Scene Module Settings） |
| Save               | 已实现            | `SaveModule` 静态门面（存档槽 Save/Load + 事务式写入崩溃不丢档 + CRC32 校验与备份回退）+ 批量原子会话（一组条目一次事务提交）+ 默认值加载 + 存档时间戳 + 三轨序列化（JsonUtility 默认 / Odin / Newtonsoft 可选）+ 四扩展点（序列化器 / 存储 / 保存管理器 / 变换链，实现 `ISaveManager` 可整体接入云存档等自定义方案）+ 版本迁移 + 自动保存（周期 + 切后台/退出钩子） |
| ScriptDocGenerator | 已实现（需 Odin） | 反射分析 C# 类型生成结构化 API 文档（增量保留手写内容）+ Summary 工具（XML `<summary>` 与 `[Summary]` 特性同步，特性优先）                                                                                                                                                                                   |

> 另有两项可选能力：**Binder 组件绑定**（组件骨架在 `Runtime/UI/OdinInspector/Binder/`，编辑器工具链在
> `Editor/UI/OdinInspector/Binder/`，需 Odin Inspector）与 **Input System
> 输入模块适配**（`Runtime/Integration/InputSystem/`，独立程序集，启用 Input System 时自动生效）。

## 依赖

- **Aesir Architecture (RAA)** `cn.runestone.aesir.architecture` >= 0.38.1（必需）
- **Odin Inspector**（可选）：仅通过 `#if ODIN_INSPECTOR` 条件编译参与，未导入时自动排除。Odin 只负责面板样式增强：
  **Scene 模块的 `SceneAssetWrapper` 拖拽赋值、着色与一键修复按钮**，装 Odin 时由 Processor 面板提供，未装时由原生
  PropertyDrawer 兜底（等价信息量）；`SceneModuleConfigSO` 的配置项在两种环境下都可编辑（未装 Odin 走原生
  CustomEditor）。纯代码路径（`FromScenePath` 构造 / `SceneAsset` 代码赋值 / TryGet 家族）始终可用。

## 目录组织

包采用标准 Unity 自定义包根结构：`Runtime/` 与 `Editor/` 为包根两级目录，功能模块以子目录形式存在于对应层级（如
`Runtime/UI/` 与 `Editor/UI/`）；共享基础位于 `Runtime/Common/`，第三方集成（Odin Inspector、Addressables）位于
`Integration/`。

程序集组织：

- **核心程序集**锚点在层根（`Runtime/Runestone.AesirModules.asmdef`、
  `Editor/Runestone.AesirModules.Editor.asmdef`）——层内模块主代码默认汇入对应核心程序集，无需 asmref
- **细分程序集**为第三方适配/集成，锚点在 `Integration/` 下（Odin 运行时 `Runtime/Integration/OdinInspector/`
  、Odin 编辑器 `Editor/Integration/OdinInspector/`、Addressables 胶水 `Editor/Integration/Addressables/`
  ）；模块的对应专属代码放在自己的 `OdinInspector/`、`Addressables/` 子目录，经 **Assembly Definition
  Reference（asmref）** 汇入
- **删除模块** = 删除 `Runtime/<模块>/` 与 `Editor/<模块>/`（如存在），不会影响其余模块编译

## 安装

### UPM（Git URL，推荐）

在 Unity Package Manager 窗口 `+` → `Add package from git URL...`，两个包各添加一条：

```
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

或编辑 `Packages/manifest.json`：

```json
{
  "dependencies": {
    "cn.runestone.aesir.architecture": "https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest",
    "cn.runestone.aesir.modules": "https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest"
  }
}
```

跟踪 main 最新开发版：把两条 URL 分别换成
`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture`
与 `https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirModules`。

> **两个包需要分别添加**：Unity Package Manager 不支持在包的 `package.json` 中声明 Git URL 依赖（只能在项目
> manifest.json 中声明，Unity 官方限制），因此本包不携带对 Aesir Architecture 的依赖声明。只添加本包也能安装成功，但核心程序集会因缺少
> Aesir Architecture 而编译失败——此时菜单 `Tools → Aesir → Modules → Install Dependencies` 会出现，可一键补装
> Aesir Architecture（详见下文）。

以此方式安装的包由 Package Manager 管理：`latest` 分支常驻滚动更新、URL 永不改变，更新时**移除后用同一 URL 重新
Add** 即可，不经过 `Tools → Aesir → Check for Updates` 包内更新器——纯 UPM 安装形态下该菜单不显示（更新器只管辖
Assets 形态的安装副本）。

### unitypackage 导入

从 [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) 下载
`AesirModules-v<版本>.unitypackage`（或两包合并的 `AesirFramework-v<版本>.unitypackage`）导入。以此方式安装在
`Assets/Runestone/` 下的包，可通过 Unity 菜单 `Tools → Aesir → Check for Updates`（随 Aesir Architecture
分发）一键检查并更新。

> **Runestone 目录可整体移动到项目任意文件夹**：各包包根的 `AesirPathLookup.asset` 锚点资产负责带路（定位机制由
> Aesir Architecture 提供，参照 Odin Inspector 的同款资产），更新器、Getting Started
> 窗口与示例场景的构建剔除都能定位移动后的安装。锚点资产是内部文件、勿删除。注意：更新器经 unitypackage 导入始终装回默认位置
> `Assets/Runestone`，曾移动过的旧位置副本需自行清理。

> **缺依赖时的一键补装**：本包安装后 Aesir Architecture 缺失时（unitypackage 只导入本包、或 UPM
> 单独添加本包），本包核心程序集无法编译（Console 报 `Runestone.AesirArchitecture` 程序集缺失）。此时菜单
> `Tools → Aesir → Modules → Install Dependencies` 会出现（该菜单所在程序集零依赖，其余程序集编译失败时仍可用），点击后经确认窗口（列明将安装的包名与
> Git URL）以 Git URL 自动安装 Aesir Architecture（常驻 `latest` 分支最新版，与本包同号发版）——安装至 `Packages/` 下由
> Package Manager 管理，本包核心程序集随即恢复编译；该依赖包的后续更新 = Package Manager 移除后用同一 URL 重新
> Add。安装了 Aesir Architecture 后此菜单自动隐藏。

## UI 模块

### 核心类型

| 类型                                   | 层        | 说明                                                                                                                                                                                                                 |
|----------------------------------------|-----------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `UIModule`                             | Component | UI 管理器单例：Panel/Window 分部类、注册/显示/隐藏/预热、批量关闭白名单、完整只读状态与静态快捷 API |
| `UIRoot`                               | Component | UI 根节点：构建四个预设 Canvas 层（100 / 200 / 300 / 400）+ UICamera + EventSystem；`EnsureLayer(int)` 幂等创建自定义排序层；提供世界空间 Canvas 创建入口与配置引用 |
| `WorldSpaceUICanvas`                   | Component | 世界空间 UI Canvas 预设组件：挂在场景物体上即获得 `RenderMode.WorldSpace` 渲染根，随世界对象移动 / 可面向相机；不进 UIModule 注册表                                                                                  |
| `IUIPanel`                             | Engine    | 面板契约：生命周期 `Initialize → Show(payload) → Hide → DestroyPanel`；属性 `Layer` / `IsOpen`（只读）、`DestroyOnHide`（运行时可读写）                                                                                                     |
| `AesirBasePanel`                       | Component | 面板抽象基类：虚方法 `OnInit` / `OnShow` / `OnHide` / `OnClose`，序列化字段 `layer` / `destroyOnHide`，便捷方法 `HideSelf()`                                                                                         |
| `AesirBasePanelView<T>`                | Component | MVP 模式面板视图基类：继承 `AesirBasePanel` 并按 Context 类型绑定（`IView`），经 Context 访问 Model / Service                                                                                                        |
| `AesirBasePanelViewController<T>`      | Component | MVC 模式面板控制器基类：继承 `AesirBasePanel` 并按 Context 类型绑定（`IController`），经 Context 访问 Model / Service 并可执行 Command / Query                                                                       |
| `IUIWindow`                            | Engine    | Canvas 根窗口契约：生命周期与面板同构（`Initialize → Show(payload) → Hide → DestroyWindow`），属性 `SortingOrder` / `IsOpen`（只读）、`DestroyOnHide`（运行时可读写）+ 蒙版调度 `SetMaskVisible`                                           |
| `AesirBaseWindow`                      | Component | 窗口抽象基类：与 `AesirBasePanel` 同构的生命周期虚方法，序列化字段 `sortingOrder`（默认 2000，高于面板推荐自定义区间）/ `destroyOnHide` / `closeOnMaskClick`，蒙版点击虚方法 `OnMaskClicked()`，便捷方法 `CloseSelf()`       |
| `AesirBaseWindowView<T>`               | Component | MVP 模式窗口视图基类：继承 `AesirBaseWindow` 并按 Context 类型绑定（`IView`）                                                                                                                                        |
| `AesirBaseWindowViewController<T>`     | Component | MVC 模式窗口控制器基类：继承 `AesirBaseWindow` 并按 Context 类型绑定（`IController`），可执行 Command / Query                                                                                                        |
| `UIMaskMode`                           | Engine    | 窗口蒙版调度模式：单遮（仅最高层可见窗口的蒙版生效）/ 叠遮（各窗口蒙版独立生效），初始值配置于 `UIModuleConfigSO`、运行时可切换                                                                                      |
| `IUIAssetLoader` / `ResourcesUILoader` | Engine    | 可插拔资源加载契约与默认实现（Resources 目录）。加载契约为**同步语义**：适用于 Resources、同步缓存等管线；Addressables 等异步管线需自行预加载后同步返回                                                              |
| `UICanvasConfigSO`                     | Asset     | Canvas 配置资产：`ApplyToCanvas` 配置屏幕空间层 / 窗口根 Canvas，`ApplyToWorldSpaceCanvas` 配置世界空间 Canvas；`CreateWorldSpaceDefault()` 生成世界空间内存预设（可经 Create 菜单创建默认资产）                     |
| `UIModuleConfigSO`                     | Asset     | UI 模块全局配置资产（单例）：蒙版调度模式等模块级配置，可显式创建于 Resources（`UIModuleConfig/UIModuleConfig`，菜单 `Tools/Aesir/Modules/Create Module Config Assets`），可注册自定义加载器；缺资产时用内存默认配置 |
| `UILayers`                             | Engine    | 预设层 sortingOrder 常量：Background 100 / Normal 200 / Popup 300 / Top 400；面板层字段接受任意整数                                                                                                                                                                          |

### 快速开始

> 以下第 1 步是**可选的**。`UIRoot` 与 `UIModule` 在首次调用静态 API 时会自动创建（宿主 `[Aesir Modules]`
> 不存在亦会自建），手动创建仅用于想预先指定层级结构、`UICanvasConfigSO` 配置或相机参数的场景。示例
> `Samples~/UI/01_BasicUsage` 即为"零预放置"用法。

1. （可选）菜单 `GameObject → Aesir Modules → Create UIRoot` 创建带完整层级结构的 UI 根节点（或在场景中预放置挂载
   `UIRoot` 的物体）。
2. 创建面板预制体，根节点挂脚本继承 `AesirBasePanel`（MVP 模式继承 `AesirBasePanelView<TContext>`）。
3. 注册预制体并显示面板：

```csharp
// 注册面板预制体
UIModule.RegisterPrefab<MainMenuPanel>(prefab);

// 显示面板
UIModule.Show<MainMenuPanel>();

// 带参数显示（强类型 payload）
UIModule.Show<ConfirmDialogPanel, ConfirmData>(new ConfirmData { message = "确定？" });

// 运行时切换关闭策略（只改当前实例，不写回预制体资产）
var panel = UIModule.Get<ConfirmDialogPanel>();
if (panel != null) panel.DestroyOnHide = false;

// 关闭面板（按面板的 DestroyOnHide 决定销毁或缓存复用）
UIModule.Hide<ConfirmDialogPanel>();

// 预热：预实例化并隐藏，首次 Show 直接复用，避免卡顿
UIModule.Prewarm<MainMenuPanel>();
```

面板的 `layer` 字段就是所属层 Canvas 的 `sortingOrder`。可直接使用 `UILayers.Normal` 等预设常量，或在 Inspector 填自定义整数（推荐 401–999）——Odin 下是「预设下拉按钮 + 右侧整数输入框」，下拉选预设、输入框直接键入，两者绑定同一个字段；`Show` / `Prewarm` 会自动建层，无需注册。也可提前调用 `UIRoot.Instance.EnsureLayer(450)`。从旧版升级时，先执行一次 `Tools → Aesir → Modules → Migrate UI Layers to Sorting Orders`，再开始使用自定义整数层。

需要自定义资源加载时替换默认加载器：

```csharp
UIModule.Instance.RegisterAssetLoader(new MyAddressablesLoader());
```

> **加载契约**：`IUIAssetLoader.Load` 为同步语义，适用于 Resources、同步缓存等管线。Addressables
> 等异步管线无法在接口内表达等待——需自行预加载后同步返回（`Handle.Result` 存在 WebGL 死锁与主线程阻塞风险，请自行评估）。

4. 面板生命周期（全部由 `UIModule` 驱动）：

```csharp
public class MainMenuPanel : AesirBasePanel
{
    protected override void OnInit() { }               // 首次实例化后调用一次
    protected override void OnShow(object payload) { } // 每次显示时调用（含首次）
    protected override void OnHide() { }               // 隐藏时调用（默认 SetActive(false)）
    protected override void OnClose() { }              // 受控销毁（HidePanel + DestroyOnHide=true）前调用
}
```

> **生命周期细节**：面板以停用状态实例化（Awake / OnEnable 推迟到 Show 激活时才触发，保证 OnEnable 可安全访问
> OnInit 之后才有值的引用），按 挂层 → `Initialize` → `Show` 顺序驱动；面板注册以实例的**实际类型**
> 为键——预制体上挂载的脚本是注册类型的派生类时，以基类类型操作会命中键语义诊断（重复 Show 报错拒绝、Hide/Get 警告提示），
> **注册、显示、关闭、获取请统一使用同一类型**（面板内 `HideSelf()` 始终使用实际类型，安全）。`OnClose` 仅在受控销毁路径（
> `HidePanel` 且 `DestroyOnHide=true`）调用；**场景卸载、外部 `Destroy` 等非受控销毁只触发 `OnDestroy`**
> ，事件解绑与订阅释放请放在 `OnDestroy`（或两处都写），仅写在 `OnClose` 会在场景切换时泄漏。

5. 窗口（Canvas 根 UI）与蒙版——需要独立 Canvas、独立 sortingOrder 或挡住下面一切输入的界面（模态弹窗、全屏流转页），使用与面板并列的窗口形态：

```csharp
// 注册窗口预制体（与面板共用注册表，类型系统天然分桶）
UIModule.RegisterWindowPrefab<SettingWindow>(prefab);

// 打开窗口（已存在则置顶并重新 OnShow；带 payload 传数据）
UIModule.Open<SettingWindow>("设置");

// 关闭窗口（按窗口的 DestroyOnHide 决定销毁或缓存复用）
UIModule.Close<SettingWindow>();

// 获取窗口实例 / 预热
UIModule.GetWindow<SettingWindow>();
UIModule.PrewarmWindow<SettingWindow>();
```

窗口生命周期与面板完全同构（`AesirBaseWindow` 虚方法 `OnInit / OnShow / OnHide / OnClose` + `CloseSelf()`
），差异仅在根节点与挂载：窗口预制体**根节点自带 Canvas**（独立渲染根），打开时直接挂到 **UIRoot 下**（不经面板层
Canvas），按声明的 `sortingOrder`（默认 2000）排序——高于面板推荐自定义区间（401–999）。预制体内部结构约定：

```
SettingWindow（根：Canvas + CanvasScaler + GraphicRaycaster + 窗口脚本）
├── Mask        蒙版：Image 全屏拉伸（拦截其下一切 UI 的射线）+ 可选 Button（承接点击）
└── Content     实际 UI 元素容器（框架不触碰）
```

蒙版由 `UIModule` 统一调度（初始值配置于 `UIModuleConfigSO` 单例资产，可在 Project 窗口显式创建于
`Assets/Resources/UIModuleConfig/` 或点菜单 `Tools/Aesir/Modules/Create Module Config Assets` 一键生成——
**包导入时不会写用户工程**，不要求预放置 `[UIModule]`；彻底放弃 Resources 时可经
`UIModuleConfigSO.RegisterConfigLoader` 注册自定义加载器；两者都没有时用内存默认配置；运行时经
`UIModule.Instance.MaskMode` 切换）：**单遮**（默认）= 全局仅最高层可见窗口的蒙版生效，多窗口叠加透明度不叠加；
**叠遮** = 各窗口蒙版独立跟随自身打开状态。蒙版点击经 Button 自动接线回调 `OnMaskClicked()`，默认按
`closeOnMaskClick`（默认 false）决定是否关闭本窗口。无 `Mask` 子物体的窗口（如全屏不透明加载页）不参与遮挡。

场景切换或 Loading 过场可批量收起旧 UI、动态保留指定类型：

```csharp
var hidden = UIModule.HideAll(typeof(LoadingPanel));
var closed = UIModule.CloseAll(typeof(LoadingWindow));

var module = UIModule.Instance;
var panels = module.RegisteredPanels;         // 独立只读快照
var windows = module.RegisteredWindows;
var prefabs = module.RegisteredPrefabs;
var paths = module.PrefabSourcePaths;
```

实例侧长名为 `HideAllPanels` / `CloseAllWindows`。白名单支持基类/接口；返回实际关闭的开放实例数，仅预热或已隐藏实例不计数。批次固定调用时“类型 + 实例”快照，回调中重建的新实例不被误关；窗口蒙版整批统一结算。无模块时静态入口返回 0 且不创建宿主。

只读数据还包括 `AssetLoader`、`Root`、`DontDestroyOnLoadEnabled`、`HasInstance`、`TryGetExisting` 及完整 Get/TryGet 查询。集合不直接暴露内部字典：避免调用方强转后写回，也避免枚举期间 UI 回调改字典导致 `InvalidOperationException`。快照读取为 O(n) 冷路径，逐帧单实例查询用 Get/TryGet；详见 [UI 模块详细文档](./Documentation~/ui-module.md#batch-close-readonly)。

**Panel 与 Window 的选型**：常驻 HUD、非模态并存的信息/列表面板用 **Panel**（共享层
Canvas，同图集合批友好，项目默认主形态）；模态弹窗、全屏流转页（设置/暂停/结算/加载）、需要独立排序或渲染隔离的浮层用
**Window**。两种形态 API
与生命周期对称，按需混用成立；一个项目通常只选一种主形态。完整对比见 [Documentation~/ui-module.md](./Documentation~/ui-module.md)。

6. 世界空间 UI（血条 / 名字牌 / 交互提示）——需要 Canvas 跟随场景中的世界对象时，使用 `WorldSpaceUICanvas` 预设（
   **第三种并列形态，不进 UIModule 注册表**）：

```csharp
// 在角色头顶创建一个世界空间 Canvas（挂在目标下，随其世界变换移动）
var nameplate = UIRoot.Instance.CreateWorldSpaceCanvas(character.transform, "Nameplate");
nameplate.PositionOffset = new Vector3(0f, 2f, 0f);  // 局部偏移
nameplate.FaceCamera = true;                         // 面向 UI 相机（默认开启）
nameplate.Billboard = WorldSpaceUICanvas.WorldSpaceBillboardMode.CameraFacingYLocked;

// 也可在场景中给物体直接 Add Component → Aesir Modules → UI → World Space UI Canvas，
// FollowTarget 留空即表示跟随父级；组件在 Awake 自动补齐 Canvas / RectTransform / Scaler / Raycaster。
```

世界空间配置走独立链：组件上的配置 → `UIRoot.WorldSpaceCanvasConfig` → 内存默认
`UICanvasConfigSO.CreateWorldSpaceDefault()`；世界空间 UI 的生命周期随宿主场景物体，Show / Hide 与蒙版调度请走
Panel / Window 形态。详见 [Documentation~/ui-module.md](./Documentation~/ui-module.md#世界空间-ui-canvas-预设)。

### 目录结构

```
Runtime/UI/                        # 汇入核心运行时程序集（层根锚点）
├── UIModule.cs                    # UI 管理器共享核心（单例、预制体、加载器）
├── UIModule.Panel.cs              # Panel 注册表、生命周期、批量关闭与只读快照
├── UIModule.Window.cs             # Window 注册表、生命周期、批量关闭与蒙版调度
├── UIRoot.cs                      # UI 根节点（预设/自定义层构建 + 世界空间 Canvas 创建入口/配置）
├── IUIPanel.cs                    # 面板契约
├── AesirBasePanel.cs              # 面板基类
├── AesirBasePanelView.cs          # MVP 面板视图基类（绑定 Context）
├── AesirBasePanelViewController.cs # MVC 面板控制器基类（绑定 Context + Command/Query 能力）
├── IUIWindow.cs                   # Canvas 根窗口契约
├── AesirBaseWindow.cs             # 窗口基类（蒙版点击接线 + CloseSelf）
├── AesirBaseWindowView.cs         # MVP 窗口视图基类（绑定 Context）
├── AesirBaseWindowViewController.cs # MVC 窗口控制器基类（绑定 Context + Command/Query 能力）
├── UIMaskMode.cs                  # 蒙版调度模式枚举（单遮/叠遮）
├── UILayers.cs                    # 预设层 sortingOrder 常量
├── UICanvasConfigSO.cs            # Canvas 配置资产（屏幕空间 / 世界空间两条应用路径）
├── WorldSpaceUICanvas.cs          # 世界空间 UI Canvas 预设组件（跟随 / 朝向 / 接线）
├── UIModuleConfigSO.cs            # UI 模块全局配置资产（单例：蒙版模式等，Resources 兜底 + 可注册加载器）
├── UIAssetLoader/                 # IUIAssetLoader + ResourcesUILoader
└── OdinInspector/Binder/          # Binder 组件骨架（经 asmref 汇入全平台 Odin 程序集，随玩家包编译）
Runtime/Integration/InputSystem/   # Input System 输入模块适配（独立可选程序集）
Editor/UI/                         # 汇入核心编辑器程序集（层根锚点）
├── UIModuleMenuItems.cs           # Create UIRoot / Default UICanvasConfig 菜单项
├── UILayerMigrationMenuItems.cs   # 旧枚举层序列化数据一次性迁移菜单
├── UIModuleConfigAssetInitializer.cs # UIModuleConfig 资产显式创建入口（幂等；导入时不自动执行，菜单见 Editor/Common/ModuleConfigAssetsMenuItem.cs）
└── OdinInspector/                 # Odin AttributeProcessors + Binder 编辑器工具链（经 asmref 汇入仅编辑器 Odin 程序集）
```

> **设计边界**：
> - **层标识就是 sortingOrder** — 默认构建 Background / Normal / Popup / Top 四个预设层（100 / 200 / 300 / 400）；
>   面板可声明任意整数层并由 Show / Prewarm 自动创建。401–999 是推荐自定义区间而非硬限制，业务需自行规划与 Window / WorldSpace 的排序关系。
> - **面板根节点直接挂层 Canvas 下（无独立 Canvas）** — 同层多面板共享层 Canvas：同图集合批友好，代价是同层穿插打断
>   batch、无 per-panel Canvas / 独立 sortingOrder 配置位。需要独立 Canvas（动画隔离、渲染特效）请在面板预制体内自行添加子
>   Canvas（不归 UICanvasConfigSO 统一配置管理）；需要独立 Canvas、独立排序或蒙版挡输入的**完整界面**
>   请升格为窗口形态（Canvas 根 UI，默认 sortingOrder 2000）。同层内渲染顺序仅由 Show 顺序（`SetAsLastSibling`）决定。
> - **世界空间 UI 不进注册表** — `WorldSpaceUICanvas` 只提供随世界对象移动的渲染根，生命周期随宿主场景物体，不经
>   UIModule 的 Show / Hide / 蒙版调度；需要完整生命周期请按 Panel / Window 形态接入。
> - **蒙版只服务窗口形态** — 单遮/叠遮调度只作用于窗口的 `Mask` 子物体；面板不提供蒙版，需要遮挡输入的面板应改为窗口。窗口导航栈/返回与
>   SmartShowHide 伪隐藏（下期候选）不做。
> - **加载契约为同步语义** — 见上方"加载契约"说明；不做 async 接口。
> - **`OnClose` 仅受控销毁路径调用** — 见上方生命周期细节；非受控销毁（场景卸载 / 外部 Destroy）只触发
>   `OnDestroy`。
> - **主相机需自行排除 UI 层** — UICamera 的 cullingMask 只含 UI(5) 与 TransparentFX(1) 层，但主游戏相机若也包含
>   UI 层会重复渲染，请在项目相机配置中自行排除。

详细文档见 [Documentation~/ui-module.md](./Documentation~/ui-module.md)。

## 事件模块

基于 Script 订阅的事件系统：通过 `AddListener<T>(subscriber, callback)` 注册委托、返回
`AutoRemoveListenerHandle` 精确退订，按 4 档优先级稳定排序执行（同档按注册顺序）。曾提供的 `[AesirListener]`
特性反射订阅已移除（理由见 `Documentation~/event-module.md`）。

分发基于注册表快照迭代——回调内退订/注册只影响后续分发；回调内同步发布**其他参数实例**（重入）使用按深度复用的独立缓冲区；
**同一参数实例的重入发布被拒绝**（fail-fast），事件链请用新实例或经 `AesirTimer.NextFrame`
延后。内置订阅者过滤器（精确投递：Tag / 优先级 / 同场景 / Collider2D 范围 / 同家族）、死引用自动清理与可选的耗时告警；支持
SO 资产化（`AesirEventArgsSO`）与 UnityEvent 桥接组件，非程序员可在 Inspector 配置事件。

事件支持**取消传播**（`Cancel`）——`First`/`Last` 档始终收到（前置校验/收尾清理），`High`/`Medium` 档遇取消跳过，
`NonCancellable()` 可免疫取消。可观测性由公开门面 `AesirEventDiagnostics` 提供：订阅树查询 + 链路快照（环形缓冲 +
`TraceProduced` 推送），零 Odin 依赖，未装 Odin 也能据此自建监视面板。编辑器带三个调试窗口（Event Monitor / Event
Log / Event Tester），UI Toolkit 与 Odin 双轨、菜单自动路由。

### 核心类型

| 类型                     | 说明                                                                                                                                                                 |
|--------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `AesirEventArgs`         | 事件参数抽象基类。所有自定义事件参数继承此类，作为数据载体在 EventModule 中传递；支持 `WithFilter` 链式声明投递过滤器、`Cancel` 取消传播与 `NonCancellable` 免疫取消 |
| `EventModule`            | MonoBehaviour 单例，管理订阅注册表与事件分发；分发期自动清理已销毁订阅者，可选 `executionMsLimit` 耗时告警                                                           |
| `ISubscriberFilter`      | 订阅者过滤器策略接口；内建 `WithTag` / `WithPriority` / `SameSceneAsEmitter` / `OnlySelf` / `InsideCollider2D`                                                       |
| `SubscriberPriority`     | 订阅优先级枚举（4 档：First/High/Medium/Last）                                                                                                                       |
| `AesirEventArgsSO`       | 事件参数的 ScriptableObject 包装，事件可保存为 .asset 资源并在 Inspector 配置/触发                                                                                   |
| `UnityEventOnAesirEvent` | UnityEvent 桥接组件，非程序员在 Inspector 串联事件回调                                                                                                               |
| `SubclassSelector`       | `[SerializeReference]` 字段的子类下拉 PropertyDrawer（UI Toolkit）                                                                                                   |
| `AesirEventUtility`      | Unity null 检测与 GameObject 解析（供自定义过滤器使用）                                                                                                              |
| `AesirEventDiagnostics`  | 诊断公开门面：订阅树查询 + 链路快照（`TraceProduced` 推送 / 环形缓冲 / 容量与开关控制），零 Odin 依赖，供自建监视面板                                                |

### 快速开始

1. 定义事件参数：

```csharp
using Runestone.AesirModules;

public class OnPlayerScored : AesirEventArgs
{
    public int points;
    public string playerName;
}
```

2. Script 订阅（唯一订阅形态）：

```csharp
using UnityEngine;
using Runestone.AesirArchitecture;
using Runestone.AesirModules;

public class ScoreController : MonoBehaviour
{
    AutoRemoveListenerHandle _handle;

    void OnEnable() =>
        _handle = EventModule.AddListener<OnPlayerScored>(this, e =>
            Debug.Log($"Score: {e.points}"));

    void OnDisable() => _handle.Dispose();
}
```

3. 发布事件：

```csharp
new OnPlayerScored { points = 10, playerName = "Player1" }.Invoke(this);
```

4. 订阅者过滤器（精确投递，发布时链式声明）：

```csharp
// 只有 Tag 为 "Enemy" 的订阅者收到
new OnExplosion().WithFilter(new WithTag("Enemy")).Invoke(this);

// 组合过滤：爆炸半径内的敌人
new OnExplosion()
    .WithFilter(new InsideCollider2D())
    .WithFilter(new WithTag("Enemy"))
    .Invoke(this);
```

内建过滤器：`WithTag` / `WithPriority` / `SameSceneAsEmitter`（多场景叠加加载）/ `OnlySelf`（自身/子树/父级链）/
`InsideCollider2D`（空间局域广播）。实现 `ISubscriberFilter` 即可自定义。

5. SO 资产化（非程序员在 Inspector 配置事件）：

- Project 右键 `Create → Aesir → Event Module → AesirEventArgsSO` 创建事件资产，经 `SubclassSelector`
  下拉选择参数子类并配置载荷；运行时在 Inspector 点击「触发事件（Raise）」或代码调用 `asset.Raise()`
- 挂载 `UnityEventOnAesirEvent` 组件选择监听的事件类型，在 On Raised 中绑定 UnityEvent 回调

### API 速查

```csharp
// Script 订阅（返回 AutoRemoveListenerHandle）
var handle = EventModule.AddListener<MyEventArgs>(this, e => { ... });
handle.Dispose();  // 退订（首选，精确 O(1)）

// 无句柄退订（外部解绑）：精确退某事件 / 批量退全部
EventModule.RemoveListener<MyEventArgs>(subscriber);
EventModule.RemoveListener(subscriber);

// 指定优先级
EventModule.AddListener<MyEventArgs>(this, e => { ... }, SubscriberPriority.First);

// 发布
new MyEventArgs().Invoke(this);              // 链式调用
EventModule.InvokeEvent(sender, eventArgs);   // 直接调用

// 取消传播：First/Last 档不受影响，High/Medium 遇取消跳过
new MyEventArgs().Invoke(this);  // 订阅者内 e.Cancel(this)

// 订阅者过滤器（链式叠加，全部通过才投递）
new MyEventArgs().WithFilter(new WithTag("Enemy")).Invoke(this);

// SO 资产触发（发布者 = SO 资产本身）
myEventArgsSO.Raise();

// 诊断：订阅状态查询 + 链路快照（公开 API，可自建监视面板）
AesirEventSubscriptionSnapshot[] subs = AesirEventDiagnostics.GetSubscriptions();
AesirEventDiagnostics.TraceProduced += snap => { ... };
```

> **设计边界**
> ：分发基于注册表快照迭代，支持跨实例重入（回调内同步发布其他参数实例）；同一参数实例的重入发布被拒绝（fail-fast），事件链用新实例或延后一帧。遗漏退订的已销毁订阅者由分发期死引用清理自动兜底；诊断数据全部经公开门面
> `AesirEventDiagnostics` 提供，零 Odin 依赖。`[AesirListener]`
> 特性反射订阅已移除，详见 [Documentation~/event-module.md](./Documentation~/event-module.md)。

### 目录结构

```
Runtime/Events/                    # 汇入核心运行时程序集（层根锚点）
├── AesirEventArgs.cs              # 事件参数基类（Sender + WithFilter 链式 API）
├── AesirEventArgsSO.cs            # SO 资产包装（CreateAssetMenu + Raise）
├── AesirEventDiagnostics.cs       # 诊断公开门面（订阅查询 + 链路快照 + 环形缓冲）
├── AesirEventUtility.cs           # 静态工具
├── BindingInfo.cs                 # 绑定信息（internal）：基类 + ScriptBindingInfo<T>
├── ISubscriberFilter.cs           # 过滤器策略接口
├── SubscriberFilters.cs          # 内建过滤器（WithTag/WithPriority/SameSceneAsEmitter/OnlySelf/InsideCollider2D）
├── SubclassSelectorAttribute.cs   # [SerializeReference] 子类下拉特性
├── Component/
│   ├── EventModule.cs             # 事件模块单例（死引用清理 + 过滤器检查 + 性能监控）
│   └── UnityEventOnAesirEvent.cs  # UnityEvent 桥接组件
└── SubscriberPriority.cs          # 优先级枚举（4 档）
```

详细文档见 [Documentation~/event-module.md](./Documentation~/event-module.md)。

## 音频模块

2D 音频极简门面（`AudioModule` 单例，公开 API 全为静态成员，调用即用）：

- **SFX** — 固定数量独占音源轮询（默认 8，可配）：无每播实例化开销，每次播放的局部音量/音调独立生效，源全忙时抢占最旧；
  `pitchJitter` 音调随机抖动防止机械感
- **BGM** — 专用循环音源；同曲在播幂等返回（跨场景重复触发不打断音乐）；切换支持协程淡入淡出（`unscaledDeltaTime`
  ，slow motion 不变调）
- **音量与静音** — Master / BGM / SFX 三通道乘法链 + 三通道静音（Master 总闸），设置即时生效并经 PlayerPrefs
  持久化（重启自动恢复，键前缀可配）
- **暂停** — `PauseAll` / `ResumeAll` 一对，适合暂停菜单与切后台
- **配置** — 零配置可用；可选 `AudioConfigSO` 管默认音量、持久化开关与 PlayerPrefs 键前缀

```csharp
using Runestone.AesirModules;

// SFX：一击即走，音调 ±0.1 抖动
AudioModule.PlaySfx(clickClip, pitchJitter: 0.1f);

// BGM：立即播放；同曲在播时幂等返回
AudioModule.PlayBgm(bgmClip);

// 切歌：淡出旧曲 1.5 秒 → 淡入新曲 1.5 秒
AudioModule.PlayBgm(sceneB, fadeSeconds: 1.5f);

// 音量：设置即生效、即持久化
AudioModule.SfxVolume = 0.5f;
AudioModule.MasterMute = true;
```

> **设计边界**：仅负责 2D 音频——3D 空间音效用原生 `AudioSource.PlayClipAtPoint`；不集成 AudioMixer；`PlaySfx` 为
> fire-and-forget，无每音效停止与播完回调（回调需求用
> MiniEvent）。详见 [Documentation~/audio-module.md](./Documentation~/audio-module.md)。

### 目录结构

```
Runtime/Audio/                    # 汇入核心运行时程序集（层根锚点）
├── AudioModule.cs                # 音频管理器单例（SFX 轮询 / BGM 淡入淡出 / 音量持久化）
└── AudioConfigSO.cs              # 配置资产（默认音量 / 持久化开关 / PlayerPrefs 键前缀）
Editor/Audio/                     # 汇入核心编辑器程序集（层根锚点）
├── AudioModuleMenuItems.cs       # GameObject 预放置菜单
└── OdinInspector/                # AudioModule Processor（经 asmref 汇入 Odin 编辑器程序集）
```

## 场景模块

`SceneModule`（MonoBehaviour 单例）负责场景加载、叠加追踪与卸载回收，语义对齐 Unity 原生 LoadSceneMode：

### 核心类型

| 类型                                                       | 说明                                                                                                                                                                                                                                                                                                                                                      |
|------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SceneModule`                                              | 场景管理单例：Single/Additive 加载（完成/失败/进度回调）、卸载、重载、激活场景切换、`SceneLoadedEvent` / `SceneUnloadedEvent` 场景事件广播、DDOL 序列化配置                                                                                                                                                                                               |
| `SceneModuleConfigSO`                                      | 模块全局配置资产（单例）：全局启动场景兜底 + 加载进度归一化上限；可显式创建于 Resources（`SceneModuleConfig/SceneModuleConfig`，菜单 `Tools/Aesir/Modules/Create Module Config Assets`），可注册自定义加载器替代 Resources 兜底；缺资产时用内存默认配置                                                                                                   |
| `SceneAssetWrapper`                                        | 可序列化场景引用：GUID 锚点自愈（移动/重命名免疫、断链自恢复）、状态机校验（`State` / `UnsafeReason`）、`TryGet` 安全读取家族；安装 Addressables 时自动扩展地址查询能力。Inspector 面板效果（拖拽/着色/一键修复）需 Odin Inspector，未安装时仅保证 API 可用。功能设计参考 [Eflatun.SceneReference](https://github.com/starikcetin/Eflatun.SceneReference) |
| `SceneAssetWrapperState` / `SceneAssetWrapperUnsafeReason` | 引用状态（Regular/Addressable/Unsafe）与不安全原因枚举                                                                                                                                                                                                                                                                                                    |
| `SceneAssetWrapperAddressablesBridge`                      | Addressables 编辑器能力静态桥（核心程序集零 Addressables 依赖，未装包自动隐藏）                                                                                                                                                                                                                                                                           |
| `SceneAssetWrapperException` 异常族                        | 空引用 / 创建失败 / 未装包 / 不可寻址四类专用异常，消息均带"修复 / 规避"双指引                                                                                                                                                                                                                                                                            |

`SceneModule` 主要 API（公开 API 全部为静态成员，直接 `SceneModule.xxx` 调用，无需写 `Instance`）：

```csharp
// 加载（path 与 SceneAssetWrapper 双重重载；onProgress 为逐帧 0-1 进度，
// 已按配置的激活上限归一化——SceneModuleConfigSO.progressCap，默认 0.9，进度条可平滑走到 100%）
SceneModule.LoadSceneSingle(scenePath,
    onCompleted: () => { },
    onFailed:    () => { },
    onProgress:  p => { });
SceneModule.LoadSceneAdditive(scenePath);

// 卸载（经本模块叠加加载的场景自动移出追踪；批量卸载单个失败跳过并告警）
SceneModule.UnloadScene(scenePath);
SceneModule.UnloadAllAddedScenes();

// 激活场景切换（多场景叠加工作流：决定光照设置来源与 Instantiate 默认落点）；纯静态操作，不会创建模块实例
SceneModule.SetActiveScene(scenePath);

// 重载当前激活场景（异步 Single 语义）
SceneModule.ReloadScene();

// 场景生命周期广播（MiniEvent，参数为场景路径；AddListener 返回句柄自动清理）
SceneModule.SceneLoadedEvent.AddListener(path => Debug.Log($"已加载 {path}"));
SceneModule.SceneUnloadedEvent.AddListener(path => Debug.Log($"已卸载 {path}"));

// 查询：AddedScenePaths（叠加追踪）/ LastLoadedScene / BootstrapSceneAssetWrapper（实例字段优先，未赋值回退配置资产的全局启动场景）
```

### UniTask 适配（可选，自动生效）

游戏工程包含 UniTask 时（UPM 包 `com.cysharp.unitask` 经 versionDefines 生效；unitypackage / DLL 安装由编辑器宏维护器
`AesirUniTaskDefineKeeper` 自动增删 `AESIR_MODULES_UNITASK` 宏）：加载/卸载内部流程自动改由 UniTask
驱动（语义与协程完全一致），适配程序集 `Runestone.AesirModules.UniTask` 参与编译并提供可 await 的 API；未包含
UniTask 时适配程序集整体不编译、回退协程驱动。

```csharp
// 失败抛 InvalidOperationException（原因见 Console）；CancellationToken 取消仅中止等待，底层流程继续完成
await SceneModuleUniTask.LoadSceneSingleAsync(scenePath, onProgress: p => { });
await SceneModuleUniTask.LoadSceneAdditiveAsync(sceneRef);
await SceneModuleUniTask.UnloadSceneAsync(scenePath);
await SceneModuleUniTask.UnloadAllAddedScenesAsync();
```

### 快速开始

1. 预放置（推荐）：把 `SceneModule` 挂到启动场景物体上（或不预放置——首次调用静态 API 时自动创建于
   `[Aesir Modules]` 宿主下）。预放置为根物体时受 `dontDestroyOnLoad` 字段（默认开）控制 DDOL——**保持开启**，Single
   加载会卸载所有旧场景，关闭 DDOL 的实例将随场景销毁并中断加载回调。

2. 用 `SceneAssetWrapper` 声明场景引用并在 Inspector 拖拽赋值（需 Odin）：

```csharp
using Runestone.AesirModules;
using UnityEngine;

public class LevelFlow : MonoBehaviour
{
    [SerializeField] SceneAssetWrapper gameplayScene; // Inspector 拖拽（需 Odin）

    void Start()
    {
        // 引用无效（空/不在 BuildSettings）或 Addressable 场景走 onFailed，不抛异常
        SceneModule.LoadSceneSingle(gameplayScene,
            onCompleted: () => Debug.Log("进入关卡"),
            onProgress: p => Debug.Log($"加载中 {p:P0}"));

        // 无 Odin 环境：代码构造引用同样可用
        // var sceneRef = SceneAssetWrapper.FromScenePath("Assets/Scenes/Gameplay.unity");
    }
}
```

3. 编辑器校验：wrapper 字段自带三态着色（Addressable 青 / 悬空与缺 Build 红 / 禁用黄 / 正常白）与一键修复按钮（添加到
   BuildSettings / 启用 / 加入 Addressables 默认组）。

### 设计边界

- **Odin Inspector 边界** — `SceneAssetWrapper` 的 Inspector 面板效果依赖 Odin（经 AttributeProcessor 注入）；未安装
  Odin 时仅保证 API 可用：`SceneAssetWrapper.FromScenePath(...)` 构造、编辑器下 `SceneAsset` 属性代码赋值、TryGet
  家族读取，面板不支持——请改用代码构造引用，把场景加入 BuildSettings 请在 Build Settings 面板手动操作。
- **Addressable 场景不经 SceneModule 加载** — 安装 Addressables 后 wrapper 提供地址（`Address` /
  `TryGetAddress`），加载请直接调用 `Addressables.LoadSceneAsync(wrapper.Address)`，卸载同理走 Addressables API。
- **重复叠加同一路径后果自负** — Unity 会加载两个场景实例而追踪列表按路径只记一条，`UnloadScene`
  按路径只卸载其一，剩余实例脱离追踪；请勿对同一路径重复 `LoadSceneAdditive`。
- **启动场景（Bootstrap）分工** — 运行时 `SceneModule` 只持有 `bootstrapScene` 引用供用户代码读取（
  `BootstrapSceneAssetWrapper`：实例序列化字段优先、未赋值时回退配置资产 `SceneModuleConfigSO`
  的全局启动场景），不做自动流转；BuildSettings 序号 0 与进 Play 强制打开 Bootstrap 场景由编辑器
  `BootstrapSceneHelper` 负责（`Tools → Aesir → Modules → Scene Module Settings` 中开启，默认关闭）。
- **不做场景间传参** — 跨场景传数据用框架 MiniEvent 或共享 Model；异步驱动仅在工程包含 UniTask 时经适配程序集提供可
  await 的 API（见「UniTask 适配」节），不内置其他 async 抽象。

### 目录结构

```
Runtime/Scene/                     # 汇入核心运行时程序集（层根锚点）
├── SceneModule.cs                 # 场景管理单例（静态门面 + 协程/UniTask 双驱动：加载 / 卸载 / 重载 / 激活切换 / 事件 / DDOL）
├── SceneModuleConfigSO.cs         # 模块全局配置资产（单例：启动场景兜底 + 进度上限，Resources 兜底 + 可注册加载器）
├── SceneAssetWrapper.cs           # 可序列化场景引用（GUID 锚点 + 状态机）
├── SceneAssetWrapperState.cs      # 引用状态机
├── SceneAssetWrapperUnsafeReason.cs
├── SceneAssetWrapperAddressablesBridge.cs  # Addressables 能力静态桥
└── Exceptions/                    # 专用异常族
Runtime/Integration/UniTask/       # UniTask 适配程序集（Runestone.AesirModules.UniTask，AESIR_MODULES_UNITASK 宏门控）
└── SceneModuleUniTask.cs          # 可 await 的场景加载/卸载适配 API
Editor/Scene/                      # 汇入核心编辑器程序集（层根锚点）
├── SceneEditorSettings.cs         # 编辑器设置单例（Bootstrapper 开关与路径，展示特性 #if ODIN_INSPECTOR 包裹，数据层零 Odin 依赖）
├── SceneModuleSettingsWindow.cs    # Scene Module Settings 设置窗口（原生 IMGUI 兜底，持菜单入口，经 OdinWindowOpener 路由）
├── BootstrapSceneHelper.cs        # Bootstrapper 场景搜集注册工具（默认关闭）
├── OdinInspector/                  # 汇入 Odin 编辑器程序集
│   └── SceneModuleSettingsWindowOdin.cs  # 设置窗口 Odin 版（InlineEditor 展示设置单例，经 asmref 汇入，无 Odin 整体排除）
├── SceneModuleConfigAssetInitializer.cs  # SceneModuleConfig 资产显式创建入口（幂等；导入时不自动执行，菜单见 Editor/Common/ModuleConfigAssetsMenuItem.cs）
├── SceneEditorSettings.cs         # 编辑器持久化设置
├── Tests/                         # EditMode 测试（SceneAssetWrapper 27 用例 + SceneModule 24 用例，含静态门面契约）；真实加载成功路径另见包根 Tests/Runtime 的 PlayMode 用例
├── OdinInspector/                 # SceneAssetWrapper Processor（经 asmref 汇入）
└── Addressables/                  # Addressables 胶水实现（经 asmref 汇入）
Editor/UniTask/
└── AesirUniTaskDefineKeeper.cs    # AESIR_MODULES_UNITASK 宏维护器（程序集在场自动增删全局宏，UPM 形态交由 versionDefines）
```

## Binder 组件绑定（Odin 可选）

组件骨架（`BinderAssistant` / `BinderTag` / `BinderInfo` / `[BinderBaseType]`）位于 `Runtime/UI/OdinInspector/Binder/`，经 asmref
汇入全平台的 `Runestone.AesirModules.OdinInspector`、随玩家包编译；代码生成、校验与 Inspector 工具链位于
`Editor/UI/OdinInspector/Binder/`，经 asmref 汇入仅编辑器的 `Runestone.AesirModules.Editor.OdinInspector`、不进玩家包
（需 Odin Inspector，未安装时两个程序集整体排除）。其类型选择器（组件 / 基类的 ValueDropdown）强依赖 Odin Inspector。

- `BinderTag` 挂在需要绑定引用的子物体上做标记（默认绑定 1 个组件），用「绑定组件数量」声明要绑定的组件个数；层级右键菜单
  `GameObject/Aesir/` 可为选中物体一键挂载 `BinderAssistant` / `BinderTag`；
- `BinderAssistant` 挂在根面板上，「构建绑定单元」按标记增量维护绑定列表（每条记录组件类型、字段名、绑定路径），支持两种生成模式（默认「同一脚本增量」）：「同一脚本增量」只替换目标
  `*.cs` 内「绑定字段（自动生成）」region 的内容（字段 + `BindComponents` 方法，类型与特性全限定、自包含），region
  外内容归开发者所有，文件不存在时自动创建脚手架；「Partial 分部类」产出手写 partial `*.cs`（仅生成一次）与自动维护文件（后缀可选，默认
  `.designer.cs`——Rider 中该后缀默认折叠，Rider 用户推荐）；生成脚本的绑定字段以 `TitleGroup`
  （「绑定字段（自动生成）」）分组标注自动生成；两种模式编译完成后都会自动挂载组件并执行一次绑定；
- 生成脚本的基类可下拉选择：内置 `MonoBehaviour`、由 Binder 预选的 Aesir 面板/窗口家族（`AesirBasePanel`、
  `AesirBasePanelView<T>`、`AesirBasePanelViewController<T>`、`AesirBaseWindow`、`AesirBaseWindowView<T>`、
  `AesirBaseWindowViewController<T>`——核心程序集无法反向引用 Odin 程序集标注特性，故由 Binder 经 typeof
  内置；Canvas 根物体上默认基类直指 `AesirBaseWindow`、默认脚本名后缀取 `Window`，面板根保持 `Panel`
  ，物体名已带对应后缀时不重复拼接），以及用户以 `[BinderBaseType]` 标记的类（需引用
  `Runestone.AesirModules.OdinInspector`）；选择 Aesir 泛型面板/窗口基类后在「Context 类型」下拉中选择项目内
  AbstractContext 派生类（占位不会写进生成代码）；
- 命名空间默认值与 partial 后缀候选列表经 ScriptableSingleton 在编辑器阶段持久化；
- 生成逻辑为纯文本拼装，配套 EditMode 测试程序集 `Runestone.AesirModules.Tests.Editor.OdinInspector`（包根
  `Tests/Editor/OdinInspector/`；Binder 依赖 Odin 类型，其测试随该 Odin 门控程序集编译）；`IComponentBinder`
  保留为自定义绑定器扩展点。

## 脚本文档生成模块（需 Odin）

反射分析层与编辑器工具位于 `Editor/ScriptDocGenerator/OdinInspector/`（含 `Reflection/`，经 asmref 汇入仅编辑器的
`Runestone.AesirModules.Editor.OdinInspector`，不进玩家包）；供用户标注的 `[Summary]` / `[ReferenceLinkURL]` 特性位于
`Runtime/ScriptDocGenerator/OdinInspector/Attributes/`（经 asmref 汇入全平台的
`Runestone.AesirModules.OdinInspector`，随玩家包编译）。**强依赖 Odin Inspector**，未安装时两个程序集整体自动排除。
命名空间 `Runestone.AesirModules.ScriptDocGenerator`（.Editor）。

- **Script Doc Generator** — 反射分析 C# 类型信息生成结构化 API 文档：全离线、单类型毫秒级、增量生成（保留
  `## Additional Notes` 之后的手写内容与 Front Matter）、Markdown 输出可直接用于 AI
  知识库；参数/返回值/备注/类型参数说明列全链路输出（Zensical 生成器）；支持自定义输出路径（默认项目根
  `ScriptDocGenerator/`，Assets 外无 .meta）/ 命名空间子目录 / 扩展名 / 单类型·多类型·单程序集·多程序集四种来源粒度（程序集下拉仅列脚本程序集），可经
  `DocGeneratorSettingsSO`、`IAnalysisDataFactory`、`IAttributeFilter` 扩展。入口
  `Tools → Aesir → Modules → Script Doc Generator`；面板之外另有无 UI 静态 API（
  `ScriptDocGeneratorAPI.GenerateDocsForType/ForTypes/ForAssembly/ForFolder`，支持程序集名与文件夹路径，
  `settings` 可选 Default / Zensical / 自定义设置），供自动化脚本与 AI 助手直接调用。
- **Summary 工具** — Project 窗口右键（`Assets → Script Doc Generator → Process Summary`）在 XML `<summary>` 注释与
  `[Summary]` 特性之间同步（特性为权威内容源，特性优先、XML 回退）：Sync（双向对齐保留双份）/ Replace（收敛为单份特性）/
  Remove（移除特性，带确认）三种模式、批量单次刷新、引号转义、行尾保持、宏定义感知、自动补 `using`。
- **自定义特性** — `[Summary]`（运行时可经 `GetSummary()` 读取）、`[ReferenceLinkURL]`（为类型附加文档链接）。

详细文档见 [Documentation~/script-doc-generator.md](./Documentation~/script-doc-generator.md)。

## AI 技能包（团结 Cowork / Codely CLI）

Aesir 的 AI 技能统一放在仓库根的整包扩展 [
`.codely-cli/extensions/AesirFrameworkGame/`](../../../.codely-cli/extensions/AesirFrameworkGame/)（
`AesirArchitecture` 与 `AesirModules` 共用一个扩展），不再随单个包分发。与本包相关的五个模块技能：`aesir-ui`
（面板/窗口/蒙版/世界空间 UI）、`aesir-events`（Script 订阅/优先级/过滤）、`aesir-audio`（SFX/BGM/音量持久化）、
`aesir-scene`（场景切换/进度/叠加追踪）、`aesir-save`（存档槽/事务写入/备份回退/版本迁移）；同一扩展里还有支撑写法的架构技能与入口路由 `aesir-router`。**依赖门禁**
：工程缺 RAM 或 RAA 时，AI 会先读记忆、再询问是否经 Git URL 安装（CNB 优先、GitHub 兜底），不会用原生 API 顶替。

下载与安装方式见 [`TuanjieCowork~/README.md`](./TuanjieCowork~/README.md)。

> 技能存放在 `.codely-cli/` 与 `~` 结尾目录内，对 AssetDatabase 不可见、不进 unitypackage——AI 内容不进入任何
> Unity 工程。

## 示例

- 本仓库直接浏览 / 下载源码：示例位于包内 `Samples/` 文件夹，可直接查看运行。
- Git URL 安装：Package Manager → 选中本包 → `Samples` 标签页按需导入（源在包内 `Samples~/` 隐藏目录，构建时自动剔除）。
- unitypackage 导入：示例随包内含，导入后即可运行。

当前提供：

| 示例                  | 说明                                                                                                                                                              |
|-----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Events/01_KeyPress`  | 事件模块基本发布-订阅示例：按键发布事件、Script 订阅 + 句柄退订                                                                                                   |
| `Events/02_Filters`   | 订阅者过滤器示例：Space 发布 `WithTag`+`InsideCollider2D` 双重过滤警报、R 发布 `OnlySelf` 家族命令，场景内置圈内/圈外/无标签、家族/无关多组对照，直观呈现精确投递 |
| `Events/03_SOAsset`   | SO 资产化示例：`ScoreEventAsset.asset` 配置事件载荷（SubclassSelector 下拉选型），`UnityEventOnAesirEvent` 桥接组件在 Inspector 零代码串联 UnityEvent 回调        |
| `Audio/01_BasicUsage` | 音频模块基础用法示例：SFX 播放（含音调抖动）、BGM 淡入淡出切歌、三通道音量与静音持久化                                                                            |
| `UI/01_BasicUsage`    | UI 模块基础用法示例：面板与 Canvas 根窗口两种形态协作、蒙版单遮/叠遮运行时切换对照、点击蒙版关闭、全屏加载窗口 payload 自动关闭                                   |

## 许可证

MIT


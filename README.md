# AesirFramework · Aesir 系列 Unity 框架集合

> 面向团结引擎 / Unity 的渐进式 MVC / MVP 架构 + UI 框架。两个子包通过 Git URL 直接安装，按需选用。

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![Tuanjie](https://img.shields.io/badge/Tuanjie-2022.3%2B-blueviolet.svg)](#)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](./CONTRIBUTING.md)
[![Code of Conduct](https://img.shields.io/badge/Contributor%20Covenant-2.1-4baaaa.svg)](./CODE_OF_CONDUCT.md)
[![English](https://img.shields.io/badge/README-English-blue.svg)](./README_EN.md)

> 🏠 **主仓库**：[GitHub](https://github.com/yuumixcode/AesirFramework)（提交 / PR / tag / 流水线源头，社区入口）· [CNB](https://cnb.cool/runestone-game/AesirFramework) 为国内下载仓（直连加速，内容由 GitHub CI 自动同步）。Issue / PR 请走 GitHub。

---

## ✨ 两个子包，独立可装

> **关键点：所有子包都通过同一 Git 仓库发布。** Aesir Modules **依赖** Aesir Architecture；两者均可独立安装 Architecture。

| 子包 | 用途 | 包名 | 版本 |
|---|---|---|---|
| **Aesir Architecture** | 渐进式 MVC / MVP 架构（能力接口组合、Command/Query、PlayerLoop 生命周期、响应式属性、事件模块） | `cn.runestone.aesir.architecture` | `0.40.0` |
| **Aesir Modules** | UI 框架（单门面多注册表、预设与自定义整数 Canvas 层、面板生命周期、Canvas 根窗口与蒙版）+ 音频管理 + 场景管理工具 + 脚本文档生成工具（需 Odin） | `cn.runestone.aesir.modules` | `0.40.0` |

> 📝 **命名空间**：所有子包统一使用 `Runestone.*` 命名空间（品牌名"符文石"）。

---

## 🏛️ Aesir Architecture（RAA）——架构框架

**RAA 是一个以"Unity 原生优先"为核心理念的渐进式 MVC / MVP 架构**。它不构建与引擎平行的自建体系，而是深度绑定 Unity 的 PlayerLoop、ScriptableObject、Editor API 等原生能力，在保持轻量的同时为中小型到中大型项目提供清晰的分层规范。框架以 **MVP 为默认模式**（AI 编码默认 MVP Quick：被动 View + 纯 C# Presenter），`IPresenter` 是推荐的开发入口；`IController`（MVC）作为备选模式（人手写或纯透传面板）—— MVP 与 MVC 正是 Unity 官方最佳实践所教授的范式（[官方教程](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)）。**暂不提供 MVVM**：其核心增量是数据绑定引擎，与框架轻量、Unity 原生优先的定位不符，`ObservableValue<T>` 已覆盖状态通知需求——这是经调研评估后的架构决策，完整论述与重评触发条件见[模式选择决策](./.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md)。

### 架构角色与能力接口

框架采用**能力接口组合**模式——每个角色通过组合细粒度能力接口按需暴露能力，而非继承大而全的基类接口：

| 角色 | 接口 | 能力 | 职责 |
|------|------|------|------|
| **Model** | `IModel` → `AbstractModel` | GetModel | 数据层；持有 `ObservableValue<T>`，修改必经写方法 |
| **Service** | `IService` → `AbstractService` | GetModel, GetService | 跨模块协调；可直写 Model，不能执行 Command/Query |
| **View** | `IView` | GetModel, GetService（只读） | 表现层；MVC 下自订阅 Model 通知刷新，MVP 下为被动 View（默认） |
| **Controller** | `IController` | GetModel, GetService, **ExecuteCommand**, **ExecuteQuery** | MVC 模式入口（MVC 备选） |
| **Presenter** | `IPresenter` | 全部 Controller + IDisposable | MVP 模式（默认，AI 编码默认）；中介 Model ↔ View，View 被动 |
| **Command** | `ICommand` → `AbstractCommand` | Execute() | 写操作（同步、无返回值） |
| **Query** | `IQuery<TResult>` | Execute() → TResult | 读操作（无副作用），CQRS 风格 |

`AbstractContext<T>`（CRTP 泛型静态单例）是架构根：子类在 `Configure()` 中注册 Model / Service，`Instance` 首次访问触发初始化（注册顺序初始化 Model → Service），未注册类型抛含修复提示的异常而非返回 null。

### 三档渐进路径（核心设计）

RAA 最鲜明的特征是**按档位渐进**——从最少概念跑通闭环，到读写全解耦的严格分层，每档只有一个核心增量。MVC 与 MVP 各三档逐课同构对照：

| 档位 | Model 暴露面 | MVC（View 自订阅） | MVP（View 被动、Presenter 推送） |
|------|-------------|--------------------|----------------------------------|
| **第一课 · 快捷档** | 具体类注册，可写 `ObservableValue` 直改 | `MonoViewController<T>` 直改值 | Presenter 直改值并推送 |
| **第二课 · 标准档** | 只读暴露 + 写方法 | Controller 直调写方法 | Presenter 直调写方法 |
| **第三课 · 严格档** | 接口注册 + 只读暴露 + 写方法 | Command 写 + Query 加工读 | Command 写 + Query 读 |

默认停在快捷档（直改合法、适合原型）；需要封装修改入口时升标准档（只读暴露 + 写方法）；需要读写全解耦 / 运行期替换实现时再升严格档。View / Controller / Presenter 在严格档按**业务窄接口**存储（类型层面拿不到 `ExecuteCommand` 等框架能力），读写分离由类型系统闭环。包内提供 6 个计数器示例 + ObservableValue / ObservableCollections / MiniEvent / AesirTimer / RuntimeInitializeLoadType 五个进阶示例，逐课可导入（第一次接触建议从 Counter-Mvp-Quick 开始，MVC 备选从 Counter-Mvc-Quick 开始）；另有不随包分发的完整游戏案例 `Assets/PlaneWar/`（纵版射击，宿主工程内可玩）。

### 核心机制速览

- **`ObservableValue<T>` 响应式属性** — Model 持有可写实例，View 经 `IReadOnlyObservableValue<T>` 只读订阅；`AddListenerAndInvoke` 订阅即同步初始值
- **可观察集合家族（ObservableCollections 轻量内置子集）** — 三种高频集合（List / Dictionary / HashSet）+ 单轨变更通知：`AddListener(Action<CollectionChangedEventArgs<T>>)` 覆盖 Add / Remove / Replace / Move / Reset 全语义（无变更不通知、批量操作逐项通知、Sort / Reverse / Clear 统一 Reset）+ Odin 内联调试面板；队列等其他集合形态用上游库
- **`MiniEvent` / `MiniEvent<T>`** — 零分配轻量事件（直接多播调用，原生 C# fail-fast 语义）；返回 `AutoRemoveListenerHandle` 自动清理，支持随 GameObject 销毁 / 场景卸载自动注销
- **PlayerLoop 原生生命周期** — `AesirPlayerLoop` 注入 `BeforeUpdate` / `AfterUpdate` 帧回调，无需 MonoBehaviour；第三方 SDK 覆盖 PlayerLoop 后 `EnsureInjected()` 自愈
- **DDOL 显式决策** — 根单例的 `dontDestroyOnLoad` 序列化字段统一控制预放置 / 运行时两种来源（默认跨场景持久；关闭时随场景卸载销毁，Inspector 警告 + 运行时提醒，多场景叠加加载自行处理）
- **Domain Reload 安全（铁律）** — 静态变量全部显式重置（非泛型类内 RIOLM / 泛型类经 `ResetStaticsAssistant`），反复进出 Play Mode 无残留
- **纯 C# 核心 + MonoBehaviour 适配** — Engine 层零 MonoBehaviour 依赖；`MonoView<T>` / `MonoViewController<T>` 等作为适配层，Odin 可选增强而非运行前置

### 设计哲学

1. **Unity 原生优先** — 用引擎能力（PlayerLoop / SO / Editor API），不自建平行体系
2. **极简边界** — 不做事件总线、Context 多实例、Command 池化 / async / Undo；低概率问题用文档约定与编辑期提示（InfoBox）杜绝，不加运行时防御兜底
3. **样式与逻辑分离** — Inspector 呈现主要经 Odin AttributeProcessor 动态注入；运行时程序集仅含 `#if ODIN_INSPECTOR` 门禁的少量样式特性（如 `SceneModule` 的 `[DetailedInfoBox]` / `[LabelText]`），无 Odin 时零残留

---

### 事件模块（EventModule）

Script 订阅事件系统：`AddListener<T>(subscriber, callback)` 注册委托、返回 `AutoRemoveListenerHandle` 精确退订，按 4 档优先级稳定排序、委托直调零反射；支持取消传播、订阅者过滤器、死引用清理、SO 资产化与公开诊断 API（`AesirEventDiagnostics`）。事件日志 / 订阅监视 / 手动触发三个编辑器窗口已移除；完整文档见 [`AesirArchitecture/Documentation~/event-module.md`](./Assets/Runestone/AesirArchitecture/Documentation~/event-module.md)。

## 🧱 Aesir Modules（RAM）——功能模块包

**RAM 是 Architecture 之上的功能模块集合**，当前提供 UI 框架、音频模块、场景模块、保存模块与脚本文档生成工具（需 Odin）。事件模块已并入 Aesir Architecture。

### UI 框架

- **`UIModule`（单门面 + 多注册表单例，无子 Manager 分层）** — 静态快捷 API：`UIModule.Show<T>()` / `Hide<T>()` / `Get<T>()` / `Prewarm<T>()` / `RegisterPrefab<T>()`；面板状态机为 激活 → 停用缓存 → 销毁
- **`UIRoot` 预设与自定义 Canvas 层** — 一键构建 Background / Normal / Popup / Top 分层 Canvas + UICamera + EventSystem；面板层直接使用整数 sortingOrder，`EnsureLayer` 或 `Show` 可自动创建自定义层，层级 Canvas 序列化引用持久化
- **面板生命周期** — `IUIPanel` 契约 `Initialize → Show(payload) → Hide → DestroyPanel`；`AesirBasePanel` 提供虚方法 `OnInit` / `OnShow` / `OnHide` / `OnClose`；`DestroyOnHide` 决定隐藏时销毁还是缓存复用
- **窗口（Canvas 根 UI）与蒙版** — 与面板并列的第二种形态：`AesirBaseWindow` 家族预制体根节点自带 Canvas、直接挂载于 UIRoot、默认 `sortingOrder` 2000 高于面板推荐自定义区间；静态 API `UIModule.Open<T>()` / `Close<T>()` / `GetWindow<T>()`；预制体 `Mask` 子物体为蒙版（`UIMaskMode` 单遮/叠遮统一调度、点击蒙版可关闭）；模态弹窗、全屏流转页推荐窗口形态，常驻 HUD 与非模态面板推荐面板形态（选型对比见包内文档）
- **世界空间 UI Canvas 预设** — `WorldSpaceUICanvas` 组件挂在场景物体上即获得 `RenderMode.WorldSpace` 渲染根，随世界对象移动 / 可面向相机（血条、名字牌、交互提示）；`UIRoot.CreateWorldSpaceCanvas(target)` 运行时创建，配置走独立链（`UIRoot.WorldSpaceCanvasConfig`），不进 UIModule 注册表
- **可插拔资源加载** — 默认 `ResourcesUILoader`（Resources 目录），实现 `IUIAssetLoader` 即可替换为 Addressables 等
- **预热** — `Prewarm<T>()` 逐帧预实例化，`PrewarmAll()` 分摊首次打开的实例化卡顿
- **Binder 组件绑定（Odin 可选）** — `BinderAssistant` / `BinderTag` 将 UI 元素自动绑定到面板脚本
- **Input System 适配** — 独立程序集在启用 Input System 时自动以 `InputSystemUIInputModule` 替换默认输入模块

### 场景模块与编辑器工具

- **`SceneModule`** — 启动场景（Bootstrap）经编辑器 `BootstrapSceneHelper` 按名搜集为序列化引用 / 全局配置 SO，运行时供用户代码读取编排（不自动搜索、不自动加载）；叠加场景动态加载追踪；安装 `com.unity.addressables` 后可选程序集 `Runestone.AesirModules.Addressables` 自动注册实现，同一套 API 即可加载 Addressable 场景（未安装时保持拒绝并走失败回调）
- **编辑器工具** — `SceneManagerWindow` 场景管理窗口、`BootstrapSceneHelper` 启动场景一键注册、`SceneAssetWrapper` 可序列化场景引用

---

## 🕸️ 依赖关系

```
┌──────────────────────┐
│  Aesir Architecture  │
│  MVC 架构（核心包）    │
│  能力接口 / 命令 / 事件 │
└──────────────────────┘
            ▲
            │ 依赖
            │
┌──────────────────────┐
│   Aesir Modules      │
│   UI 框架             │
└──────────────────────┘
```

**关键约束**：

- **Aesir Architecture** — 不依赖任何 Aesir 子包，可独立安装
- **Aesir Modules** — 依赖 `cn.runestone.aesir.architecture`

---

## 📦 安装方式

### 方式 1：常驻 latest 分支安装（推荐）

在 Unity Package Manager 窗口点击左上角 `+` → `Add package from git URL...`，填入对应子包的 Git URL：

| 子包 | Git URL（常驻分支，一次输入持续更新） |
|---|---|
| Aesir Architecture | `https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest` |
| Aesir Modules | `https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest` |
| Aesir Architecture（国内加速） | `https://cnb.cool/runestone-game/AesirFramework.git#AesirArchitecture-latest` |
| Aesir Modules（国内加速） | `https://cnb.cool/runestone-game/AesirFramework.git#AesirModules-latest` |

> **线路顺序**：GitHub 是主仓库，CNB 是国内下载仓——两条线路内容一致。安装时**先试 GitHub**；连不上或获取不到再走 CNB（国内直连，无需代理）。本文所有 GitHub Git URL 均可把 `github.com/yuumixcode` 换成 `cnb.cool/runestone-game` 得到 CNB 等价线路，分支 / tag / `?path=` 参数不变（方式 3、方式 4 同理）。
>
> `latest` 分支由 CI 在每次推送 `main` 时自动按包目录 subtree split 滚动更新（包内容即分支根目录），**分支名永久固定**——Git URL 只需输入一次，后续升级无需修改。Package Manager 不会对 Git URL 安装的包显示更新提示：**升级 = 移除旧包后用同一 URL 重新添加**（或删除 `packages-lock.json` 中对应条目后让 UPM 重新解析）。需要钉死某个旧版本时，改用 Release tag：`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.40.0`（`path` 换成对应包目录；**版本 tag 一旦发布即不可变、永久保留**，版本号 bump 后的首次推送才创建新 tag——钉版本请钉已发布的历史稳定版）。
>
> **两个包需要分别添加**：UPM 不支持在包内声明 Git URL 依赖（Unity 官方限制），仅添加 Aesir Modules 时其核心程序集会因缺少 Aesir Architecture 编译失败——可随后经菜单 `Tools → Aesir → Modules → Install Dependencies` 一键补装。

### 方式 2：unitypackage 导入 + 包内更新器（大陆 / 离线友好）

从 [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases)（国际）或 [CNB Releases](https://cnb.cool/runestone-game/AesirFramework/-/releases)（国内直连，推荐大陆用户）下载对应 unitypackage 拖入项目，两侧资产内容一致：

| 资产 | 内容 |
|---|---|
| `AesirArchitecture-v<版本>.unitypackage` | 仅 Aesir Architecture |
| `AesirModules-v<版本>.unitypackage` | 仅 Aesir Modules（不含依赖；缺 Architecture 时菜单 `Tools → Aesir → Modules → Install Dependencies` 一键补装） |
| `AesirFramework-v<版本>.unitypackage` | 两包合并 |

以此方式安装的包装在 `Assets/Runestone/` 下（代码可改），**更新无需手动重新下载**：Unity 菜单 `Tools → Aesir → Check for Updates` 打开包内更新器完成"检测新版本 → 查看更新日志 → 确认后静默导入 → 按差集清理残留"（安装 Odin Inspector 时更新器为 Odin 界面）。更新入口分两级：包列表行内「更新」按钮仅更新单个包（只使用其中一个包的项目按需更新，另一包在场且落后时确认框提示配套版本风险）；「全部更新」让整个框架到达远程版本——已安装的旧包更新、缺失的 Aesir 包补装（确认框明示「新安装」条目）。unitypackage 下载在 GitHub 直连失败时自动切换镜像站代理，全部线路失败时给出手动下载指引；下载进度条可随时点「取消」中止，已导入的包保持有效。版本检测按「直连 GitHub（Releases API → 302 探测 → 仓库 raw 内容）→ GitHub 镜像站 → CDN 中转」三层顺序兜底，单源 5 秒超时即落下一层；窗口显示本次能否直连 GitHub（能直连即版本信息 100% 实时）与最终获取线路，仅在落到 CDN 中转时提示可能有数小时延迟。

> 经 Git URL（UPM）安装的副本不在更新器管辖内——纯 UPM 安装形态下 `Check for Updates` 菜单不显示，升级方式见上方方式 1（移除后用同一 URL 重新添加）。

### 方式 3：跟踪 main 最新（开发预览）

```
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirModules
```

### 方式 4：通过 `manifest.json` 编辑安装

在项目的 `Packages/manifest.json` 文件中添加：

```json
{
  "dependencies": {
    "cn.runestone.aesir.architecture": "https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest",
    "cn.runestone.aesir.modules": "https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest"
  }
}
```

只添加你需要的子包——但注意 UPM 不支持在包内声明 Git URL 依赖（Unity 官方限制），只添加 Aesir Modules 时其核心程序集会因缺少 Aesir Architecture 编译失败；可先只装 Aesir Modules，再经菜单 `Tools → Aesir → Modules → Install Dependencies` 一键补装 Aesir Architecture。两条 URL 固定不变（`latest` 分支常驻滚动更新）：升级 = 移除后用同一 URL 重新添加，无需随发版修改（Package Manager 不会对 Git URL 包显示更新提示）。

### 安装示例（Samples）

- **本仓库直接浏览 / 下载源码**：示例编写主位在 `Assets/Samples/<包目录名>/`，可直接查看运行。
- **Git URL 安装**：Package Manager → 选中包 → `Samples` 标签页 → 按需 Import；示例源同时保留在各包的 `Samples~/` 隐藏目录中。
- **unitypackage 导入**：包不含示例；从对应版本 Release 下载 `*-Samples-v<版本>.unitypackage` 案例包导入，或经 Package Manager 的 Samples 标签页获取。

> **示例不进玩家构建**：示例脚本整文件包在 `#if UNITY_EDITOR` 内（编译期剔除）；即使把示例场景加进了 Build Settings，构建时也会自动把 Aesir 示例场景从本次构建剔除并在控制台输出 `[Aesir Build]` 剔除日志（Build Settings 列表本身不被修改；CI 直接调用 `BuildPipeline.BuildPlayer` 的自定义构建脚本不经过此钩子）。

---

## 🚀 快速开始

> 选一个你感兴趣的子包深入看，下面只是"嗅觉测试"。

### 5 分钟跑通第一个示例（第一次接触从这里开始）

1. 装包后打开 **Package Manager → Aesir Architecture → Samples → 导入 Counter-Mvp-Quick**（第一课，快捷档，默认模式）
2. 打开 `Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scene/SampleForCounterMvpQuick.unity`
3. 按 **Play**，点面板上的按钮——数字变化就是框架的完整闭环：View 点击 → Presenter 改 Model → `ObservableValue` 通知 → Presenter 推送 View 刷新

### Aesir Architecture — 最小五概念（其余概念用到再学）

跑通第一个示例只需要这五个概念：

| 概念 | 一句话 |
|------|--------|
| **Context** | 模块容器——`Configure()` 里注册 Model / Service，`Instance` 全局访问 |
| **Model** | 数据层——持有 `ObservableValue`（响应式属性），只能被写入命令修改 |
| **ObservableValue** | 值变了自动通知订阅者的属性（Presenter 订阅） |
| **View** | 被动面板——抛输入事件、接收显示赋值（默认 MVP 下拿不到 Model） |
| **Presenter** | 业务入口——订阅 Model、处理 View 事件并写 Model（MVC 备选模式对应 Controller） |

```csharp
using Runestone.AesirArchitecture;

// 第一课（快捷档）：具体类直接注册，最少概念跑通数据流
public class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure() => RegisterModel(new CounterModel());
}
```

标准档（Model 只读暴露 + 写方法）与严格档（接口注册 + Command 写 + Query 读）逐课递进，见包内 README 与 6 个计数器示例（Package Manager → Samples）——View 与 Presenter / Controller 的分层、每档只加一个新概念，课与课之间可直接对照源码。

> **注意**：示例脚本整体包在 `#if UNITY_EDITOR` 内（编辑器内正常编译运行，玩家构建自动剔除）——请勿把示例脚本抄进运行时程序集。

完整指南见 [`Assets/Runestone/AesirArchitecture/README.md`](./Assets/Runestone/AesirArchitecture/README.md)（中文）/ [`README_EN.md`](./Assets/Runestone/AesirArchitecture/README_EN.md)（English）。

### Aesir Modules — 一个 `Show<T>()` 打开面板

```csharp
UIModule.RegisterPrefab<MainMenuPanel>(prefab);
UIModule.Show<MainMenuPanel>();
UIModule.Show<ConfirmDialogPanel, ConfirmData>(new ConfirmData { message = "确定？" });
```

UI 框架提供单门面 + 多注册表单例、四个预设层与任意整数自定义层（`UILayers` + `UIRoot.EnsureLayer`）、面板生命周期（激活 → 停用缓存 → 销毁）与可插拔资源加载器（默认 Resources，可换 Addressables）。

完整指南见 [`Assets/Runestone/AesirModules/README.md`](./Assets/Runestone/AesirModules/README.md)（中文）/ [`README_EN.md`](./Assets/Runestone/AesirModules/README_EN.md)（English）。

---

## 🗺️ 文档地图

| 文档 | 位置 |
|---|---|
| 架构教学（中文/英文） | 各包 `README.md` / `README_EN.md` |
| AI 技能包「符文石游戏工作室」（任意 Unity 项目可装：14 个技能——13 个 Aesir 技能（路由 / 5 篇架构 / 项目结构 / 启动场景 / UI·事件·音频·场景·保存）+ 通用 Odin Inspector 技能 + 2 篇实战模板；未装 AesirFramework 时只激活 Odin 技能） | [`.codely-cli/extensions/RunestoneGameStudio/`](./.codely-cli/extensions/RunestoneGameStudio/)（下载与安装见 [`TuanjieCowork~/README.md`](./Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md)） |
| 事件模块详细手册 | [`AesirArchitecture/Documentation~/event-module.md`](./Assets/Runestone/AesirArchitecture/Documentation~/event-module.md) |
| 变更日志（仓库级聚合 / 各包子包） | 根 [`CHANGELOG.md`](./CHANGELOG.md) 及各包 `CHANGELOG.md` |

> 使用文档只在 `Documentation~/`（`~` 结尾的目录对 AssetDatabase 不可见、不进 unitypackage、不进玩家构建）——unitypackage 用户请读文档站或克隆仓库；英文说明在包根 `README_EN.md`。
> AI 技能包只存在于仓库根的扩展 `.codely-cli/extensions/RunestoneGameStudio/`（既不被 AssetDatabase 导入，也不进 unitypackage）——包内 `TuanjieCowork~/` 只留一份说明怎么下载与安装的 `README.md`。

---

## 🗂️ 仓库目录结构

> 这是一个**多包 monorepo**——两个子包的源都在这里，但每个子包都能独立通过 Git URL 安装。

```
AesirFramework/                            # 你现在看到的仓库
├── README.md                              # 本文件（中文）
├── README_EN.md                           # English version
├── LICENSE                                # MIT
├── CHANGELOG.md                           # 仓库级别变更日志（聚合两个子包）
├── CONTRIBUTING.md                        # 贡献指南
├── CODE_OF_CONDUCT.md                     # 社区准则
├── CODELY.md                              # 架构详细文档
├── Assets/Scripts/Editor/                 # 仓库本地编辑器工具（包导出等，不随包分发）
└── Assets/Runestone/
    ├── AesirArchitecture/                 # 不依赖其他 Aesir 子包
    │   ├── Runtime/  Editor/  （示例/测试已在工程根）
    │   ├── Samples/                       # 示例编写主位（工程根，仓库内直接可见可运行）
    │   ├── Samples~/                      # 示例源（Git URL 安装后按需导入）
    │   ├── Documentation~/                # 使用文档（AssetDatabase 不可见、不进 unitypackage）
    │   ├── TuanjieCowork~/README.md       # AI 技能下载与安装说明（技能本体在仓库根扩展）
    │   └── README.md  README_EN.md  CHANGELOG.md  package.json
    └── AesirModules/                      # 依赖 Architecture
        ├── Runtime/  Editor/
        ├── Samples/                       # 示例（仓库内直接可见可运行）
        ├── Samples~/                      # 示例源（Git URL 安装后按需导入）
        ├── Documentation~/                # 使用文档（AssetDatabase 不可见、不进 unitypackage）
        ├── TuanjieCowork~/README.md       # 同上（指向同一个整包扩展）
        └── README.md  README_EN.md  CHANGELOG.md  package.json
```

---

## ✅ 质量与 CI

- **测试** — EditMode 测试 818 个（含包内更新器、Context、Observable 家族等），PlayMode 测试覆盖 MonoLifecycleProxy 快照语义、生命周期事件顺序、场景模块真实加载/卸载路径等；命令行跑法见[开发环境](#️-开发环境)
- **CI（GitHub Actions）** —
  - `auto-release.yml`：每次推送 `main` 自动发布 GitHub Release（三个 unitypackage + 更新器所需的 update-info.json / files-manifest）
  - `auto-publish-branches.yml`：按包目录 subtree split 滚动更新常驻分支 `AesirArchitecture-latest` / `AesirModules-latest`（Git URL 一次输入持续更新），并自动清理废弃的版本分支

---

## 🛠️ 开发环境

> - **Unity / Tuanjie**: 2022.3.62f3c1（或等价 LTS 版本）
> - **渲染管线**: URP 14.0.12
> - **依赖**: [Odin Inspector](https://odininspector.com/) 3.3.x+ — 可选增强，Aesir Architecture / Modules 通过 `#if ODIN_INSPECTOR` 条件编译集成，未安装时自动排除

首次打开项目时，Unity 会自动从 `Packages/manifest.json` 解析依赖。

### 不想开 GUI 预热包缓存

```bash
Unity -batchmode -quit -projectPath . -nographics -logFile /dev/null
```

### CLI 测试

```bash
# Edit 模式
Unity -batchmode -projectPath . \
       -testPlatform editmode -runTests \
       -testResults TestResults.xml -logFile test.log

# Play 模式 — 把 editmode 换成 playmode
```

---

## 🤝 贡献

欢迎任何形式的贡献——Bug 报告、功能建议、文档改进、代码提交。

- 阅读 [`CONTRIBUTING.md`](./CONTRIBUTING.md) 了解提交流程
- 遵循 [`CODE_OF_CONDUCT.md`](./CODE_OF_CONDUCT.md)
- 推荐从 `main` 拉分支；提交信息遵循 [Conventional Commits](https://www.conventionalcommits.org/)

---

## 📄 许可证

本仓库及两个子包均采用 **MIT License** 开源。

```
MIT License

Copyright (c) 2026 Yuumix
```

详见根目录 [`LICENSE`](./LICENSE)。

---

## 🔗 推荐链接

同类方案对照、设计参考来源与素材出处集中收录在[文档站·推荐项目与参考致谢](https://yuumixcode.github.io/AesirFramework/product/acknowledgments/),含 QFramework、YokiFrame、Unity-Improved-Timers、Odin、ObservableCollections、Goldmetal 等项目。

- **Aesir Inspector** — 面向 Odin Inspector 开发者的学习工具包：[yuumixcode/AesirInspector](https://github.com/yuumixcode/AesirInspector)
- **QFramework** — 架构分层与包内更新器的设计启发：[liangxiegame/QFramework](https://github.com/liangxiegame/QFramework)
- **ObservableCollections** — 可观察集合的高频子集内置于 RAA,完整能力用上游：[Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections)
- **作者主页**：[yuumixcode](https://github.com/yuumixcode)

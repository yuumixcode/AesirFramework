---
description: "AesirFramework 两包共 19 个可导入示例:计数器六档对照、工具类用法与模块演示(另有仓库级完整游戏案例 PlaneWar,不随包分发)。"
---

# 示例总览

两包共 **19 个示例**:Aesir Architecture 16 个,Aesir Modules 3 个。第一次使用推荐[运行 MVP 计数器](../architecture/getting-started.md#sample);只想体验面板和窗口,可以直接看 [UI 示例](../modules/getting-started.md#sample)。

## 如何获取示例 {#acquire}

| 安装形态 | 如何获取示例 | 落地位置 |
| --- | --- | --- |
| UPM | Package Manager → 对应包 → **Samples** 标签页按需 Import;或用 **Tools → Aesir → Getting Started** 导入 / 定位 | `Assets/Samples/<包显示名>/<版本>/<示例名>/` |
| Release 安装包 | 在同版本 [Release 页](releases.md)下载 `AesirArchitecture-Samples-v<版本>.unitypackage` 或 `AesirModules-Samples-v<版本>.unitypackage` 案例包导入;Getting Started 的「获取案例链接」直达最新 Release | `Assets/Samples/<包目录名>/` |
| 克隆开发仓库 | 先[还原开发环境](../start/installation.md#clone),直接打开工程里的场景 | `Assets/Samples/<包目录名>/` |

下表使用 Package Manager 中的示例显示名。在 Project 搜索场景名即可,无需拼接目录。示例脚本仅供编辑器使用,通过脚本构建游戏时请[自行排除示例场景](../start/compatibility.md#runtime)。

## Aesir Architecture(16 个) {#architecture}

### 计数器六档(MVP 默认 / MVC 备选) {#counter}

先选 `Counter-MVP-Quick（快捷档）`。按 Play,依次点 `+1`、`+1`、`-1`、`Reset`,应看到 **0 → 1 → 2 → 1 → 0**。六个场景都使用 Unity UI (uGUI),不需要 Odin Inspector。

| 示例 | 场景 | 对照源码时看什么 |
| --- | --- | --- |
| `Counter-MVP-Quick（快捷档）` | `SampleForCounterMvpQuick` | Presenter 直接修改计数并订阅变化,被动 View 只显示结果 |
| `Counter-MVP-Standard（标准档）` | `SampleForCounterMvpStandard` | Model 提供只读值和写方法,View 实现界面接口 |
| `Counter-MVP-Strict（严格档）` | `SampleForCounterMvpStrict` | Presenter 用 Command 写、Query 读,显式刷新 View |
| `Counter-MVC-Quick（快捷档）` | `SampleForCounterMvcQuick` | `MonoViewController<T>` 同时负责显示和输入 |
| `Counter-MVC-Standard（标准档）` | `SampleForCounterMvcStandard` | 分离 View 和 Controller,共享 Model |
| `Counter-MVC-Strict（严格档）` | `SampleForCounterMvcStrict` | View 通过业务接口调用 Controller,读写分别使用 Query 和 Command |

### 工具类示例 {#tools}

| 示例(包清单显示名) | 场景 | 演示内容 |
| --- | --- | --- |
| `Event Module - Key Press` | 无独立场景(仅脚本) | 在空场景建一个空物体,挂 `EventSender` 和 `KeyPressSubscriber`。按 Play 后在 Game 窗口按 Space,在 Console 查看收到的事件 |
| `Event Module - Filters` | `SampleForEventFilters` | 订阅者过滤器对照:Space 发布 `WithTag("Player")` + `InsideCollider2D` 双重过滤警报、R 发布 `OnlySelf` 家族命令;场景内置圈内 / 圈外 / 无标签多组对照组与 HUD 日志 |
| `Event Module - SO Asset` | `SampleForEventSOAsset` | SO 资产化:Space 触发 `ScoreEventAsset` 发布 + `UnityEventOnAesirEvent` 桥接组件零代码串联 UnityEvent 回调 |
| `Event Module - Cancellation` | `SampleForCancellation` | 取消传播:四档优先级订阅同一伤害事件,Space 观察执行链,按住 Shift 再按 Space 发布不可取消事件作对照 |
| `Event Module - Diagnostics` | `SampleForDiagnostics` | 诊断 API:订阅公开门面 `AesirEventDiagnostics.TraceProduced` 实时展示事件链路快照;Space 发布、D 精确退订、F 批量退订、R 恢复(内置调试窗口已移除,纯公开 API 自建 HUD) |
| `MiniEvent` | `MiniEventSample` | 无参 / 单参事件的订阅、触发与自动退订(多参数载荷建议用 struct 包裹成单参事件) |
| `ObservableValue (Dependency Odin Inspector)`(需 Odin) | `ObservableValueInspector` | `ObservableValue<T>` 自定义 Drawer:int / float / string / bool / Vector2 基础类型与 struct / class 复合类型在 Inspector 中的编辑与通知 |
| `ObservableCollections（可观察集合）` | `ObservableCollectionsSample` | `ObservableList<T>` / `ObservableDictionary<TKey, TValue>` / `ObservableHashSet<T>` 变更通知:单轨 `AddListener` 按 Action 分流 Add / Remove / Replace / Move / Reset,经 ContextMenu 触发增删改查 |
| `RuntimeInitializeLoadType（初始化时机）`(需 Odin) | `RuntimeInitializeLoadTypeSample` | 五个 `RuntimeInitializeLoadType` 初始化时机的执行顺序与静态重置实践;设置窗口在 **Tools → Aesir → Getting Started** 中该示例卡片右侧的「初始化时机设置」按钮打开。此示例为纯编辑器工具程序集(Editor-only + `ODIN_INSPECTOR` 约束) |
| `AesirTimer（计时器）` | `AesirTimerSample` | 计时器用法:`Countdown` 延时与冷却、`NextFrame`、`Every` 有限 / 无限重复、`Pause` / `Resume` / `Restart` / `Cancel`;面板只读 `Remaining` / `Progress` / `RemainingExecutions` 画进度条(无驱动代码),另含一个不继承 MonoBehaviour 的纯 C# 冷却模型;动作在自定义 Inspector 里点按钮触发,配 `Tools → Aesir → Architecture → Timer Debugger` 对照运行时快照 |

**输入与依赖**:事件示例用 `UnityEngine.Input` 读取按键,需要旧输入系统或 Both。`ObservableValue` 和 `RuntimeInitializeLoadType` 示例程序集有 `ODIN_INSPECTOR` 约束,没有 Odin 时不会参与编译。这不影响在自己的代码中使用 `ObservableValue<T>`。

### 仓库级完整游戏案例(不随包分发) {#planewar}

按[开发仓库说明](../start/installation.md#clone)准备工程后,打开 `Assets/PlaneWar/Scenes/PlaneWar.unity`。用方向键或 WASD 移动,按住 Space 射击,失败后按 Space 重开。这是原生 MonoBehaviour 实现,不使用框架类型,不在上述示例清单中。

精灵素材来自 [Vertical 2D Shooting BE4](https://www.goldmetal.co.kr) (Copyright © 2021 Goldmetal),详见[参考与致谢](acknowledgments.md)。

## Aesir Modules(3 个) {#modules}

| 示例(包清单显示名) | 场景 | 演示内容 |
| --- | --- | --- |
| `Audio Module - Basic Usage` | `SampleForAudioBasic` | SFX 轮询播放、BGM 淡入淡出切换、三通道音量 / 静音持久化(OnGUI 面板驱动) |
| `Save Module - Basic Usage` | `SampleForSaveBasicUsage` | 保存/加载/删除存档槽、自动保存开关、加载状态与来源展示、破坏主存档演示备份回退(OnGUI 面板驱动) |
| `UI Module - Basic Usage` | `SampleForUIBasic` | 面板与 Canvas 根窗口两种形态协作:Normal 层控制面板 + Top 层日志 HUD、设置 / 叠加窗口的蒙版单遮与叠遮对照、全屏加载窗口、批量关闭白名单与只读注册表 |

## 打开示例与排错 {#troubleshooting}

- **找不到场景**:先确认按[安装形态](#acquire)真正导入了示例 —— 框架包本身不含示例,Release 需另导同版 `*-Samples-v<版本>.unitypackage`,UPM 在对应包的 **Samples** 标签页 Import。
- **脚本 Missing / 无法挂载**:确认 Unity / 团结引擎 2022.3+ 与示例同版的框架包在场;若 Missing 的是 `ObservableValue` 或 `RuntimeInitializeLoadType` 示例,请安装 Odin Inspector 后重新编译。
- **计数器有显示但按钮没反应**:场景里应只有一个启用的 EventSystem。自带计数器使用旧输入系统的 `StandaloneInputModule`;若项目只启用新 Input System,改用 `InputSystemUIInputModule` 并配置 UI Actions,详见[兼容性](../start/compatibility.md#integrations)。
- **仍有问题**:按[安装与升级](../start/installation.md#check)自检,再按[常见问题](../faq.md)排查,或到[获取帮助与贡献](../support.md)反馈。

## 继续阅读 {#next}

- [Architecture 快速开始](../architecture/getting-started.md) —— 手写第一个 MVP 计数器(默认档)
- [架构概念](../architecture/concepts.md) —— 示例背后的能力接口与 Context 机制
- [UI 框架](../modules/ui.md) · [事件模块](../architecture/events.md) · [音频模块](../modules/audio.md) · [场景模块](../modules/scene.md) · [保存模块](../modules/save.md)

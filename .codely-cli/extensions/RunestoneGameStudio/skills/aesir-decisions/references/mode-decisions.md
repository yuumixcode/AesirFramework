# 架构模式选择决策（MVC / MVP，以及为什么没有 MVVM）

> 2026-11-16 定稿，2026-12-14 反转默认档。框架提供的模式：**MVP（首推，AI 编码默认）** 与 **MVC（备选）**。
> **暂不提供 MVVM**——这是经调研评估后的架构决策，不是遗漏。本文是模式选择的唯一权威口径。

## 模式选择速查

| 场景 | 选择 | 理由 |
|------|------|------|
| 默认 / AI 编码 / 快速开发 / jam 开工 | **MVP Quick** | View 编译期拿不到 Model，AI 最省事的写法也塞不进业务逻辑 |
| 人手写 / 一值几按钮的纯透传面板 | MVP Quick 或 MVC Quick（备选） | 少一个类；纯透传时 MVC 更省事 |
| Model 需要封装修改入口 | Standard（只读暴露 + 写方法） | 升档是加法，两模式同构 |
| 读写全解耦 / 运行期替换实现 | Strict（接口注册 + Command/Query） | 只在确需替换实现时才值这个成本 |
| View 要换皮复用 / Presenter 需脱离 Unity 单测 | **MVP Standard+** | `IXxxView` 是契约边界，Presenter 是纯 C# |
| 用户要求"用 MVVM 写" | 说明本决策，引导 MVP（默认）或 MVC | 见下文；不擅自引入 ViewModel 层或绑定引擎 |

## 被动 View 的边界

**被动 = View 不持有 Model、不读不写 Model、不做业务判断；只做控件赋值与输入转发。** View 暴露 `SetXxx` 接收 Presenter 推送的值，不算破坏被动；要求"零行为"反而会产出接不上线的空壳。

MVP 相对 MVC 的三条真实差别：

1. **编译期隔离（跟面板复杂度无关）**：MVP 的 View 是 `AesirMonoBehaviour`，类体为空、只按宏选序列化后端，没有 `GetModel`；MVC 的 `AesirViewController<T>` 实现 `IView, IController<T>`，随时能取 Model。AI 想加功能时最省事的路径在前者被类型层面堵死，在后者只靠文档约定。
2. **规则归属（随复杂度放大）**：阈值、组合数据源、条件显隐归 Presenter，可脱离 Unity 跑测试；写在 View 里只能靠 Play Mode 验。只有 `count.ToString()` 这类纯透传时，这条收益退化。
3. **输入语义归属**：按钮"意味着什么"（前置判断、音效、联动）归 Presenter；MVC Quick 里只能塞进 UI 回调。

升档顺序：担心 AI 乱写状态时先升 Standard 收窄 Model 写入（只读暴露 + 写方法），再按需要叠 `IXxxView` / Command / Query；不默认上 MVP Strict——接口注册与 Command/Query 是给运行期替换实现用的。

刷新机制（**推荐，非强制**）：Presenter 订阅 Model 的可观察源，句柄存字段并在 `Dispose()` 中退订；`ObservableValue<T>` 是框架默认示例，用户已装 R3 / ObservableCollections 等上游包时等价可观察流同样合规，不绑定具体库。Quick / Standard 适用；Strict 保持 `ExecuteQuery` 拉取 + 显式推送——订阅会让 Presenter 直接接触 Model，破坏 CQRS 的"读取经 Query"契约。不要退回"改完 Model 后逐点调 `SetXxx`"——那是模板缺陷，漏一条路径 UI 就不刷新。

MVC 与 MVP 的三档模板见 [aesir-tiers](../../aesir-tiers/SKILL.md) 技能的 `references/`（`mvc-quick` / `mvc-standard` / `mvc-strict` / `mvp-quick` / `mvp-standard` / `mvp-strict`）。

## Unity 官方立场（调研证据，2026-11-16）

1. **官方最佳实践只教 MVC/MVP，未正式推荐 MVVM**：
   - 官方教程 [Build a modular codebase with MVC and MVP programming patterns](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)（Unity Technologies）；
   - 官方视频系列 [Game programming patterns](https://unity.com/cn/resources/game-programming-patterns-video-series)（MVP 篇配 QuizU 示例）；
   - [Unity 6 手册 Gameplay programming](https://docs.unity.com/en-us/engine/6000.6/manual/scripting) 亦只链接 MVP 视频。
2. **官方立场是"模式是工具不是教条"**：MVP 视频原话——"MVP 只是分离关注点的几种模式之一，还有 MVC 等变体……并非每个项目都需要 MVP 或其变体的正式结构……模式是你的工具，它们不是你的老板"。默认档按使用者是 AI 还是人来选择，不属于官方口径冲突。
3. **MVVM 在 Unity 生态是社区实践**（uMVVM、UniVue、CommunityToolkit.Mvvm 等）；官方 [UI Toolkit](https://docs.unity3d.com/Manual/UIElements.html) 的[运行时数据绑定](https://docs.unity3d.com/6000.2/Documentation/Manual/UIE-runtime-binding-define-data-source.html)在机制上是 MVVM 取向，但官方不以 MVVM 命名推广。

## 为什么暂不提供 MVVM

1. **定位契合**：Aesir 是面向 AI 编码的精简框架，MVP-first 用类型边界替代文档约定——AI 在 `MonoViewController<T>` 里能 `GetModel<T>()`，最省事的路径就是把业务判断糊进 UI 回调；被动 View 没有 Model 引用，路径被堵死。MVC 作为备选保留（人手写或纯透传面板更省类）。
2. **MVVM 的核心增量是数据绑定引擎**（View ↔ ViewModel 自动同步）。Aesir 的设计基调是"Unity 原生优先、不构建与引擎平行的自建体系"：`ObservableValue<T>` 已提供状态通知，MVP 的 Presenter 订阅 / MVC 备选档的 View 自订阅已覆盖表现层刷新需求。自建绑定引擎违背轻量定位，收益不抵概念与维护成本（三档示例、三档模板、测试、双份镜像、九档同构审查）。
3. **并非否定 MVVM**：表现状态独立、可测试等诉求在现有档位内可达成。业务侧仍可用 `ObservableValue<T>` 自行按 MVVM 风格组织代码（框架不禁止），只是框架包不提供一等公民支持——无 `IViewModel`、无绑定引擎、无官方模板。
4. **重评触发条件**（满足其一时重新评估）：
   - 项目转向 UI Toolkit 运行时绑定作为主力 UI 方案；
   - 大型数据驱动 UI 需要消除订阅胶水代码成为普遍诉求；
   - 社区出现明确且广泛的 MVVM 需求。
5. **AI 编码指引行为**：用户要求"用 MVVM 写"时，说明本决策并引导到 MVP（默认）或 MVC（备选）；不擅自引入 ViewModel 层或绑定引擎。

## 一句话总结

> AI 编码首推 MVP（被动 View 编译期拿不到 Model）；人手写或纯透传面板可选更省类的 MVC；MVVM 的绑定引擎与框架轻量定位不符，暂不提供，触发条件满足时重评。
# 模式选择决策：MVP 与 MVC 的定位，以及为什么暂不提供 MVVM

> 2026-11-16 定稿，2026-12-14 反转默认档。框架提供的模式：**MVP（首推，AI 编码默认）** 与 **MVC（备选）**。
>
> 本文是模式选择的权威口径；`.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md`
> 是技能侧副本，两处保持一致，改动请同步。

## 模式选择速查

| 场景 | 选择 | 理由 |
|------|------|------|
| 默认 / AI 编码 / 快速开发 / jam 开工 | **MVP Quick** | View 编译期拿不到 Model，AI 最省事的写法也塞不进业务逻辑 |
| 人手写 / 一值几按钮的纯透传面板 | MVP Quick 或 **MVC Quick（备选）** | 少一个类；纯透传时 MVC 更省事 |
| Model 需要封装修改入口 | Standard | 只读暴露 + 写方法，按[三档渐进路径](index.md)升档 |
| 需要读写全解耦 / 运行期替换 Model 实现 | Strict | 接口注册 + Command 写 + Query 加工读 |

MVC 与 MVP 各三档的逐课对照见[快速开始](getting-started.md)与[示例总览](../product/samples.md)。

## 被动 View 的边界：为什么 AI 编码默认 MVP

"先别搞复杂"的典型做法是把 View 与 Controller 合成一个类（MVC Quick）。这个写法本身没错——**在 MVC 模式里，
View 订阅 Model 的 `ObservableValue` 并刷新显示，输入经 Controller 处理；Controller 本来就可以访问 Model，
因此 View 拿到 Model 引用并不算越权**。

问题出在 AI 编码上：**AI 分不清"View 直读 Model 字段"与"业务逻辑该放哪"**。它会在 View 里直接改 Model 的值，
把"是否扣血、能不能购买"写进按钮回调。被动 View 从类型上拿不到 Model 引用，业务逻辑只能写在 Presenter 里，
界面侧只剩机械赋值——这是用类型边界堵住这条退化路径，不是 MVC 本身有缺陷。

## MVP 相对 MVC 的三条真实差别

1. **View 边界**：MVP 的 View 编译期拿不到 Model；MVC 的 View 按业务需要读 Model。
2. **类型系统约束**：MVP 的 Presenter 持有 View 接口，MVC 的 Controller 只持有业务接口——两者都靠窄接口收窄，
   区别在 MVP 多一层 View 接口。
3. **订阅位置**：MVC 的订阅在 View（绑定 MonoBehaviour 生命周期）；MVP 的订阅在 Presenter（绑定 `IDisposable`）。

## 升档顺序（默认 MVP Quick）

MVC 与 MVP 共用同一套三档渐进路径（Quick → Standard → Strict），**同一档位两侧结构同构**：

| 档位 | Model 暴露面 | MVC 写入路径 | MVP 写入路径 |
|------|-------------|-------------|--------------|
| Quick | 具体类注册，可写 `ObservableValue` 直改 | View 兼 Controller 直改 | Presenter 直改并推送 |
| Standard | 只读暴露 + 写方法 | Controller 直调写方法 | Presenter 直调写方法 |
| Strict | 接口注册 + 只读暴露 + 写方法 | Command 写 + Query 加工读 | Command 写 + Query 读 |

各档完整模板与逐课说明见 `.codely-cli/extensions/RunestoneGameStudio/skills/aesir-tiers/SKILL.md`
（六档分级模板与"什么情况升档"的触发条件）与[示例总览](../product/samples.md)（六份计数器示例）；
本页只负责"选哪个模式"。

## 刷新机制（推荐，非强制）

- **MVP 与 MVC 的 Quick / Standard 档**：订阅可观察源，在 `Dispose()` / 销毁时退订。默认示例是
  `ObservableValue<T>`；R3、ObservableCollections 等同类可观察源等价，不绑定具体库。
- **Strict 档例外**：不订阅，走 `ExecuteQuery` 拉取 + 显式推送，以维持 CQRS 的读写分离。

## Unity 官方立场（调研证据，2026-11-16）

1. **官方最佳实践只教 MVC/MVP，未正式推荐 MVVM**：
    - 官方教程 [Build a modular codebase with MVC and MVP programming patterns](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)（Unity Technologies）；
    - 官方视频系列 [Game programming patterns](https://unity.com/cn/resources/game-programming-patterns-video-series)（MVP 篇配 QuizU 示例）；
    - [Unity 6 手册 Gameplay programming](https://docs.unity.com/en-us/engine/6000.6/manual/scripting) 亦只链接 MVP 视频。
2. **官方立场是"模式是工具不是教条"**：MVP 视频原话 —— "MVP 只是分离关注点的几种模式之一，还有 MVC 等变体……并非每个项目都需要 MVP 或其变体的正式结构……模式是你的工具，它们不是你的老板"。
3. **MVVM 在 Unity 生态是社区实践**（uMVVM、UniVue、CommunityToolkit.Mvvm 等）；官方 [UI Toolkit](https://docs.unity3d.com/Manual/UIElements.html) 的[运行时数据绑定](https://docs.unity3d.com/6000.2/Documentation/Manual/UIE-runtime-binding-define-data-source.html)在机制上是 MVVM 取向，但官方不以 MVVM 命名推广。
4. **默认档按编码者是 AI 还是人来选**：AI 编码默认 MVP，人手写可选 MVC——这与官方立场一致，不构成口径冲突。

## 为什么暂不提供 MVVM

**暂不提供**：不做 `IViewModel` 接口、数据绑定引擎与官方 MVVM 模板。

1. **定位契合**：Aesir 是 game 快速使用框架，与官方教学口径一致；MVC 与 MVP 都是 Unity 官方教授的范式，按场景选用。
2. **MVVM 的核心增量是数据绑定引擎**（View ↔ ViewModel 自动同步）。Aesir 的设计基调是"Unity 原生优先、不构建与引擎平行的自建体系"：`ObservableValue<T>` 已提供状态通知，MVC 的 View 自订阅 / MVP 的 Presenter 推送已覆盖表现层刷新需求。自建绑定引擎违背轻量定位，收益不抵概念与维护成本（三档示例、三档模板、测试、双份镜像、九档同构审查）。
3. **并非否定 MVVM**：表现状态独立、可测试等诉求在现有档位内可达成。业务侧仍可用 `ObservableValue<T>` 自行按 MVVM 风格组织代码（框架不禁止），只是框架包不提供一等公民支持 —— 无 `IViewModel`、无绑定引擎、无官方模板。
4. **重评触发条件**（满足其一时重新评估）：
    - 项目转向 UI Toolkit 运行时绑定作为主力 UI 方案；
    - 大型数据驱动 UI 需要消除订阅胶水代码成为普遍诉求；
    - 社区出现明确且广泛的 MVVM 需求。

在触发条件满足前，不为 MVVM 增加框架级抽象。

## 一句话总结

> **AI 编码首推 MVP（被动 View 编译期拿不到 Model）；人手写或纯透传面板可选更省类的 MVC；MVVM 的绑定引擎与框架轻量定位不符，暂不提供，触发条件满足时重评。**

## 继续阅读

- [架构概览](index.md) — 角色能力接口与三档渐进路径
- [快速开始](getting-started.md) — 第一个 MVP 应用（默认档）
- [架构概念](concepts.md) — 能力接口组合与基类映射
- [示例总览](../product/samples.md) — 计数器六档（MVC / MVP 各三课）
- [特性总览](../product/features.md) — 完整能力边界
- [常见问题](../faq.md) — 高频陷阱与修法

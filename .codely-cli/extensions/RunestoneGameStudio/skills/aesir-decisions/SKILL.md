---
name: aesir-decisions
description: Aesir 技术决策表。选架构模式、提 MVVM、纠结状态变化用什么通知时加载——模式速查（MVP 首推 / MVC 备选 / 暂不提供 MVVM）、ObservableValue / MiniEvent / C# event / UnityEvent。触发词：用 MVC 还是 MVP、能不能用 MVVM、为什么不用 MVVM、用事件还是 ObservableValue、什么时候用 EventModule、状态变了怎么通知 UI。
---

# Aesir 决策表（模式 + 通知机制）

两张表覆盖绝大多数"我该用哪个"的犹豫。本文是模式选择的唯一权威口径。

## 一、模式选择

| 场景 | 选择 | 理由 |
|------|------|------|
| 默认 / AI 编码 / 快速开发 / jam 开工 | **MVP Quick** | View 编译期拿不到 Model，AI 最省事的写法也塞不进业务逻辑 |
| 人手写 / 一值几按钮的纯透传面板 | MVP Quick 或 MVC Quick（备选） | 少一个类；MVC 只在这里更省事 |
| Model 需要封装修改入口 | Standard（只读暴露 + 写方法） | 升档是加法，两模式同构 |
| 读写全解耦 / 运行期替换实现 | Strict（接口注册 + Command/Query） | 只在确需替换实现时才值这个成本 |
| View 要换皮复用 / Presenter 需脱离 Unity 单测 | **MVP Standard+** | `IXxxView` 是契约边界，Presenter 是纯 C# |
| 用户要求"用 MVVM 写" | 说明本决策，引导 MVP（默认）或 MVC | 不擅自引入 ViewModel 层或绑定引擎 |

六档与模板见 `aesir-tiers`。

### 被动 View 的边界（2026-12-14 裁决）

**被动 = View 不持有 Model、不读不写 Model、不做业务判断；只做控件赋值与输入转发。** View 暴露 `SetXxx` 由 Presenter 推送值，不算破坏被动；写成"零行为"反而产出接不上线的空壳。

MVP 相对 MVC 的三条真实差别：

1. **编译期隔离**：MVP 的 View 是 `AesirMonoBehaviour`（只选序列化后端），没有 `GetModel`；MVC 的 `AesirViewController<T>` 随时能取 Model，约束只靠文档。
2. **规则归属**：阈值、组合数据源、条件显隐归 Presenter，可脱离 Unity 跑测试；放在 View 里只能靠 Play Mode 验。
3. **输入语义归属**：按钮"意味着什么"归 Presenter；MVC Quick 里只能塞进 UI 回调。

诚实边界：只有 `count.ToString()` 这种纯透传时，第 2、3 条收益退化，MVP 独有收益只剩第 1 条——此时人手写可选 MVC Quick。

推荐 Presenter 订阅 Model 的可观察源（默认示例 `ObservableValue<T>`，R3 / ObservableCollections 等同类上游流等价）并在 `Dispose()` 退订，刷新覆盖所有写入路径；这是推荐而非强制，不把用户绑定到具体库。不要退回"改完 Model 逐点调 `SetXxx`"的旧模板写法。Strict 档例外：仍走 Query 拉取 + 显式推送，保持 CQRS 严格区分。

### 为什么暂不提供 MVVM（2026-11-16 裁决）

1. **定位契合**：Aesir 是面向 AI 编码的精简框架，MVP-first 用类型边界替代文档约定；MVC 作为备选保留（官方教学口径仍只教 MVC/MVP）。
2. **MVVM 的核心增量是数据绑定引擎**（View ↔ ViewModel 自动同步）。Aesir 的基调是"Unity 原生优先、不构建与引擎平行的自建体系"——`ObservableValue<T>` 已提供状态通知，MVC 的 View 自订阅 / MVP 的 Presenter 推送已覆盖表现层刷新。自建绑定引擎的收益不抵概念与维护成本。
3. **并非否定 MVVM**：业务侧仍可用 `ObservableValue<T>` 自行按 MVVM 风格组织代码，只是框架包不提供一等公民支持（无 `IViewModel` / 无绑定引擎 / 无官方模板）。
4. **重评触发条件**（满足其一）：UI Toolkit 运行时绑定成为主力 UI 方案 / 大型数据驱动 UI 消除订阅胶水成为普遍诉求 / 社区出现明确且广泛的 MVVM 需求。
5. **AI 行为**：用户要求 MVVM → 说明决策 + 引导 MVP（默认）/ MVC（备选），不擅自加层。

完整调研（Unity 官方教程与手册证据、社区实践现状）见 [references/mode-decisions.md](references/mode-decisions.md)。

## 二、通知机制

**每个场景有且只有一个默认答案**，不要在选择中瘫痪。

| 场景 | 唯一推荐 | 一句话理由 |
|------|---------|-----------|
| **Model 状态变了要通知外界**（血量/金币/分数） | `ObservableValue<T>` | 状态即数据，变化自动通知；用 `AddListenerAndInvoke` 拿当前值 |
| **一次性/瞬时通知，无状态**（"门开了""怪死了""关卡完成"） | `MiniEvent` / `MiniEvent<T>` | 零分配直调，句柄即泄漏防护 |
| **View 把自己的输入暴露给 Presenter**（MVP 内部） | 原生 C# `event` | 编译期限制外部只能 `+=`/`-=` |
| **Inspector 里拖拽连线的 UI 交互**（Button.onClick） | `UnityEvent` | 编辑器可视化配置，美术/策划可调 |
| **跨系统广播**（成就/全局播报/全局音效） | RAA `EventModule`（0.39.0 起归 RAA） | 发送方不该知道接收方——见 `aesir-events` 技能 |

### 反模式

| 反模式 | 问题 | 正确做法 |
|--------|------|----------|
| `public Action Xxx { get; set; }` 代替 `event` | 外部可整体替换 / 置空 / 触发别人的事件链 | `event Action Xxx;` |
| 用 `MiniEvent` 承载持续变化的状态 | 丢失"当前值"，新订阅者拿不到初始值 | `ObservableValue<T>` + `AddListenerAndInvoke` |
| 用 `UnityEvent` 做跨模块逻辑通知 | 配置藏在 Inspector，代码不可搜索/diff | 代码内 `MiniEvent` / `ObservableValue` |
| Model 直接持有 `UnityEvent` 字段 | 数据层与编辑器配置耦合，纯 C# 可测性被破坏 | `ObservableValue<T>` |

### 与档位的关系

| 档位 | 通知机制 |
|------|---------|
| Quick（MVP 默认） | 推荐 Presenter 订阅可观察源并在 `Dispose()` 退订（`ObservableValue` 为默认示例）；View 输入用 C# `event` |
| Quick（MVC 备选） | `ObservableValue` 直接暴露 + 直写直读（订阅刷新） |
| Standard | 推荐订阅只读可观察源刷新；写仍走 Model 写方法 |
| Strict | Query 拉取 + 显式推送；不订阅，保持 CQRS |

决策表原文见 [references/event-decisions.md](references/event-decisions.md)。

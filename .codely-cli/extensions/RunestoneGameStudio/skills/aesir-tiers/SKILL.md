---
name: aesir-tiers
description: Aesir（RAA）六档分级与模板。选档位、升档、写 Command/Query、要 MVP 或 MVC 模板时加载——Quick/Standard/Strict、升档触发条件、六份逐行模板。触发词：用 Quick 还是 Standard/Strict、怎么升档、什么时候要 Command/Query、用 MVP 怎么写、给我完整模板。
---

# Aesir 六档分级（默认 Quick，按需升档）

RAA 的"渐进式"落在这里：同一个业务可以停在三个档位中的任意一个，**升档是加法，不是重写**。

**默认模式 = MVP Quick（AI 编码场景）**；MVC Quick 是备选（人手写、一值几按钮的纯透传面板）。被动 View 的边界定义见 `aesir-decisions/SKILL.md`。

> 入口与最小闭环见 `aesir-framework/SKILL.md`；选 MVC 还是 MVP、用哪种通知机制见 `aesir-decisions/SKILL.md`。

## 档位速查

| 档位 | Model 注册 | Model 暴露面 | 写入路径 | 文件数 |
|------|-----------|-------------|---------|--------|
| **Quick（默认）** | 具体类 | 可写 `ObservableValue` 直接暴露 | 直改 `.Value` | MVP ~4 / MVC ~3 |
| Standard | 具体类 | 只读接口 `IReadOnlyObservableValue<T>` + 写方法 | 调 Model 写方法 | ~4-5 |
| Strict | 接口 | 只读接口 + 写方法 | `ExecuteCommand` | ~10-11 |

**升档触发条件**（满足其一就该升，别提前）：
- 写入逻辑 > 30 行 → Standard（把散落的 `model.X.Value = ...` 收成写方法）
- 跨多个 View 执行同一操作 → Standard
- 运行期需要替换实现 / 需要单测 Model → Strict（接口注册 + Command/Query）

## MVC 与 MVP 的差别

| | MVP（首推，AI 编码默认） | MVC（备选，人手写 / 纯透传） |
|---|---|---|
| 入口 | `IPresenter<T>`（纯 C#，View 被动） | `IController`（View 兼 Controller，Quick 档直接写） |
| View | `AesirMonoBehaviour`（无 Model 引用；Standard+ 加 `IXxxView`） | `AesirViewController<T>`（Quick）/ `AesirView<T>`（Standard+） |
| 数据流 | View 不自取数据；推荐 Presenter 订阅可观察源后推 `SetXxx`（默认示例 `ObservableValue`，同类上游流可替换；Strict 仍走 Query） | View 直接读 Model、订阅刷新 |

MVVM **暂不提供**（架构决策，非遗漏）——理由与重评触发条件见 `aesir-decisions`。

## View 基类对照

| 基类 | 能力 | 用途 |
|------|------|------|
| `AesirMonoBehaviour` | 只按宏选序列化后端，无 Model 访问 | **MVP 全档的被动 View** |
| `AesirViewController<T>` | IView + IController：GetModel / GetService / ExecuteCommand / ExecuteQuery | **MVC Quick 备选档**的 View 兼 Controller |
| `MonoViewController<T>` | 同上，裸 Unity 序列化 | 需脱离 Odin 时的 MVC Quick 替代 |
| `AesirView<T>` / `MonoView<T>` | GetModel / GetService（只读） | MVC Standard / Strict 的 View |

## 模板（按需加载，不要一次全读）

| 文件 | 内容 | 何时加载 |
|------|------|---------|
| [mvp-quick.md](references/mvp-quick.md) | **默认档**：被动 View + Presenter 推荐订阅可观察源（Context + Model + View + Presenter） | 写第一个系统时 |
| [mvc-quick.md](references/mvc-quick.md) | 备选档（人手写 / 纯透传）：`AesirViewController<T>` 三件套 | 用户指定 MVC 时 |
| [mvp-standard.md](references/mvp-standard.md) | View 契约 `IXxxView` + 只读 Model | 要可替换 View 或单测 Presenter 时 |
| [mvp-strict.md](references/mvp-strict.md) | 接口注册 + Command/Query + 窄接口持 Presenter | 运行期替换实现时 |
| [mvc-standard.md](references/mvc-standard.md) | 只读暴露 + 写方法 + View 分离 | MVC 升到 Standard 时 |
| [mvc-strict.md](references/mvc-strict.md) | 接口注册 + Command 写 + Query 读 + 窄接口 | MVC 升到 Strict 时 |

## 升档怎么做（口诀）

1. **收窄暴露**：`ObservableValue<T>` 字段转 private，对外给 `IReadOnlyObservableValue<T>` 属性。
2. **收写入**：把 `model.X.Value = v` 收成 `model.SetX(v)`；Model 内部自己算派生值。
3. **再叠接口**（可选）：`ICounterModel` 注册 + 获取两边一致（**Register 与 Get 必须用相同类型参数**）。
4. **再叠 Command/Query**（可选）：写走 `ExecuteCommand(new XxxCommand(...))`，读走 `ExecuteQuery(new GetXxxQuery())`——**只有加工/聚合值才需要 Query**，直接读原始值用订阅就行。

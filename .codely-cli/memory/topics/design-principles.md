# design-principles — 框架设计裁决、编码规范与模块设计（RAA/RAM 原则、命名、日志、API 取舍、模块实现）

本文件是 `.codely-cli/memory.md` 主文档 `→design-principles#锚点` 摘要行的**冷数据层**：下列条目逐字保留原文（含原始时间戳、Why / How / 数据），主文档行首时间戳为迁移时间。

<a id="framework-positioning"></a>
### [2026-11-08 02:40:00] 框架定位（最高优先级裁决）（原 Feedback）

- [2026-11-08 02:40:00] [feedback] **框架定位（最高优先级裁决）**：①面向**独立游戏**，精简 + 渐进式，受众是初学者与中级程序员；内置能力只留高频项，低频项写设计边界并引导上游。②**RAA 极简是第一排序标准**（低频公开 API 一律删/收窄），**RAM 功能性优先于极简**（功能模块的面是价值不是负担）。③核心架构默认**最低档 Quick**：不建 Model/Service 接口、不做只读 property 包装、直接持具体类、`Register*` 注册实现类型；只有确需多实现/替换才引入接口。④**Model = 运行时数据的底层数据源**，不是 UI 附属。

<a id="logging"></a>
### [2026-09-29 13:20:45] 日志规范：前缀加粗带色；禁止连续两个带色前缀（原 Feedback）

- [2026-09-29 13:20:45] [feedback] **日志规范**：前缀加粗带色；**禁止连续两个带色前缀**（方括号框选前缀不在此列）；生产路径一律走门面（RAA `AesirArchitectureDebug` / RAM `AesirModulesDebug`）。三处有意例外勿"顺手修正"：`Editor/Bootstrap/AesirDependencyInstaller`（零引用程序集）、`Samples/`、`Tests/`。

<a id="asset-no-type-prefix"></a>
### [2026-11-19 02:36:20] 资源命名不加类型前缀（原 Feedback）

- [2026-11-19 02:36:20] 资源命名不加类型前缀（项目裁决，2026-11-19）：场景/预制体/图片等资产文件名**不加** `scn_` / `pref_` 之类类型前缀——文件名本身自带语义（`MainMenu` 一看是场景、`Player` 一看是预制体），且代码引用时本来就带 `.unity` / `.prefab` / `.png` 扩展名，类型信息已由后缀承载，前缀冗余。Why: 用户明确纠正了目录结构技能里的前缀约定。How to apply: 生成/命名 Unity 资产、搭工程目录、写或改 aesir-project-structure / boot-scene 等技能时一律不加类型前缀。

<a id="api-minimal-not-one-path"></a>
### [2026-11-23 13:54:00] API 设计教训（原 Feedback）

- [2026-11-23 13:54:00] [2026-11-23] API 设计教训：不要为极简把某条路径定为「唯一」，先验证真实需求是否覆盖。用户质疑「句柄是唯一退订路径」——外部退订方（诊断工具强制解绑、临时屏蔽、外部解绑）拿不到句柄是真实场景，最终保留 `RemoveListener(obj)` 并新增 `RemoveListener<T>(obj)`。Why: 极简不等于消灭能力；「只有一条路径」的绝对化设计容易漏掉合法用例；冷路径的 O(n) 成本可接受，不该成为删能力的理由。How to apply: 提议删减公开 API 前，主动列出「谁会在没有这条路径时无法完成工作」；拿不准就用 ask_user 摆出取舍让用户拍板。

<a id="third-party-integration"></a>
### [2026-11-23 11:37:14] 融合第三方付费插件 Game Event Hub 到 RAM Eve（原 Project）

- [2026-11-23 11:37:14] [2026-11-23] 融合第三方付费插件 Game Event Hub 到 RAM EventModule 的硬约束：必须替换全部命名（用 Aesir 命名体系）、替换代码风格（Aesir 中文 XML 注释 + 标识符英文）、禁止 1:1 复刻（该插件是别人的付费资产），只提取最重要功能的"设计思路"重新实现。Why: 版权与合规风险，且用户框架设计基调是极简。How to apply: 分析与实现阶段只借鉴功能设计，不照搬类型名/代码结构/字段布局；产出必须是 Aesir 自己风格的自有实现。

<a id="no-attribute-subscription"></a>
### [2026-11-23 13:54:00] RAM EventModule 已彻底移除 [AesirListen（原 Project）

- [2026-11-23 13:54:00] [2026-11-23] RAM EventModule 已彻底移除 `[AesirListener]` 特性反射订阅（破坏性变更），只留 Script 订阅 `AddListener<T>(subscriber, callback)` → `AutoRemoveListenerHandle`。理由：特性订阅仅为省几行 AddListener、无独占能力，代价是无缓存绑定期反射（~50µs/对象，1000 对象≈50ms）、表达式树编译缓存、O(n) 退订、运行期才发现的类型错误；AI 时代高学习成本机制会被绕开。保留 `RemoveListener(obj)`（批量 O(n)）+ 新增 `RemoveListener<T>(obj)`（精确 O(1)），供无句柄的外部解绑（诊断工具强制解绑/临时屏蔽）。裁决全文见 `Aesir-Notebook/docs/decisions/remove-attribute-subscription.md`。本次不 bump 版本号、CHANGELOG 只记 [Unreleased]，发版时统一处理。How to apply: 处理事件模块时不要恢复特性订阅；用户旧代码迁移用 AddListener<T> + 句柄 + OnDisable 中 Dispose。

<a id="save-vs-es3"></a>
### [2026-11-23 20:31:29] 保存模块对标 Easy Save 3（原 Reference）

- [2026-11-23 20:31:29] [2026-11-23] 保存模块对标 Easy Save 3（项目内已装，源码 3.5.27，Assets/Plugins/Easy Save 3/）:分析结论、三项增强的决策与实施结果见 `.codely-cli/memory/save-module.md`;openspec 变更 `enhance-save-module`（批量原子会话/LoadOrDefault/GetTimestamp）12/12 任务已实施、门禁全绿，用户裁决暂不归档（等 add-save-module 一起按序归档）。Why:跨会话继续该目标或再被问引入 ES3 功能时避免重做源码分析。How to apply:读 save-module.md 块;归档状态以 openspec 为准。


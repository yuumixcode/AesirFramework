# workflows-and-env — 工作流与本机环境（规格先行、TJSpec、技能脚本、联网来源、记忆架构沿革）

本文件是 `.codely-cli/memory.md` 主文档 `→workflows-and-env#锚点` 摘要行的**冷数据层**：下列条目逐字保留原文（含原始时间戳、Why / How / 数据），主文档行首时间戳为迁移时间。

<a id="memory-index-legacy"></a>
### [2026-11-20 16:13:34] > 2026-11-20 三次整理（原 (未分区)）

- [2026-11-20 16:13:34] > 2026-11-20 三次整理（索引+分块架构）：本文件只作**主索引**——保留高频裁决、当前基线与指向分块的指针；过程性记录、踩坑细节、历史留档全部迁到 `.codely-cli/memory/` 下的主题块，按 `.codely-cli/memory/INDEX.md` 按需读取。正文重复内容一律不抄（CODELY.md 正文「设计基调 / 各模块小节 / 程序集定义 / 开发规范 / 测试规范 / 发布与分支」才是真源）。重构前完整快照归档 `.codely-cli/memory/archive/CODELY-memories-2026-11-20-pre-index-refactor.md`。跨项目规则（Homebrew git 等）在全局记忆。

<a id="game-spec-first"></a>
### [2026-11-23 13:54:00] 破坏性/大改动的工作流偏好（原 Feedback）

- [2026-11-23 13:54:00] [2026-11-23] 破坏性/大改动的工作流偏好：用户选择「先写规格文档再改代码」（game spec 工作流）。本次移除特性订阅先在 `Aesir-Notebook/docs/decisions/` 写规格（一句话目标 / 移除理由 / 精确到类型方法的清单 / 迁移指南 / 决策点 / 验收标准 / 执行顺序），用户确认关键决策点后才动代码。当用户说「走 game spec 工作流」而项目内无同名技能/流程定义时，指的是这个「规格先行、确认后实施」。How to apply: 涉及破坏性变更或多文件大改时先产出规格文档并确认决策点，不要直接开工；规格放私有笔记仓 decisions/，正文裁决不写进包内。

<a id="tjspec-workflow"></a>
### [2026-11-23 18:52:58] 「走 TJspec 工作流」= openspec 式提案流程 + T（原 Project）

- [2026-11-23 18:52:58] [2026-11-23] 「走 TJspec 工作流」= openspec 式提案流程 + TJSpec 进度仪表盘；TJSpec 扩展**本项目与 RTT 均已装**（本项目 0.47.0）。**macOS 调用入口**：包装器 bin/openspec.ps1 是 PowerShell 且本机无 pwsh → 直接 `node .codely-cli/extensions/TJSpec/runtime/openspec/node_modules/@fission-ai/openspec/bin/openspec.js <子命令>`。**装配坑**：SessionStart 自动装配 spawn `powershell.exe`，macOS 上静默失败 → openspec/schemas/ 缺失、引擎报 Unknown schema 'gamespec-code'；修法 = 手工 cp 扩展 schemas/gamespec-* 到 openspec/schemas/（勿跑整个 bootstrap，它会把 config.yaml 的 gamespec-code 改成 gamespec-game）。**capability 路径必须扁平单层**（`ai-extension-structure`，不是 `ai-extension/structure`）——引擎认多层但仪表盘解析变更 delta 只扫一层，多层会让规格在面板里彻底不可见。详见 .codely-cli/memory/external-workflow.md「TJSpec 工作流与进度仪表盘」与「Codely 扩展 hook 编写契约」两节。

<a id="local-skills"></a>
### [2026-11-16 18:25:42] 本机技能与脚本（原 Reference）

- [2026-11-16 18:25:42] [reference] **本机技能与脚本**：`.codely-cli/skills/`（2026-11-16 起**已入库**，与 settings/memory 一起版本化；`aesir-framework` / `aesir-boot-scene` 已迁入 `AesirFrameworkGame` 扩展，不再单放项目 skills）：`sync-samples`、`aesir-version-sync`、`code-review-unity`、`odin-*`、`unity-editor-scripting` 等。用户级技能权威目录 `~/.codely-cli/skills/`；`~/.agents/skills/` **优先级更高会遮蔽同名副本**，新增/移动后必须删旧副本。归档与手册在 `.codely-cli/memory/`（`archive/`、`cowork-session-cleanup.md`）。

<a id="web-source-reliability"></a>
### [2026-11-19 09:04:01] 联网来源可靠性索引（原 Reference）

- [2026-11-19 09:04:01] 联网来源可靠性索引（游戏 AI 日报检索用）：`.codely-cli/memory/web-source-reliability.md` — 记录本机实测可用/不可用的中文 AI 资讯与官方 changelog 站点、抓取受阻情况（阿里云公告、developer.unity.cn 脚本渲染；gamelook 502；api.github.com 未认证限流）、以及"日期检索不可靠、应先查官方 changelog 与 arXiv abs"的检索经验。

<a id="memory-arch-legacy"></a>
### [2026-11-20 16:13:47] 记忆采用「主索引 + 分块」架构（原 Reference）

- [2026-11-20 16:13:47] 记忆采用「主索引 + 分块」架构（2026-11-20 起）：本文件只留高频裁决、当前基线与指针，长过程记录/踩坑/历史留档在 `.codely-cli/memory/` 的 7 个主题块。遇到具体主题先读 `.codely-cli/memory/INDEX.md` 的分派表按主题定位块文件：version-release（发版/tag/CNB/门禁数字）、testing、unity-tooling、odin-migration、ui-instantiation、framework-core、external-workflow；另有 web-source-reliability / cowork-session-cleanup / docs-site-rebuild-api-nav.py。Why: 主索引曾膨胀到 121 行导致 read_memory 多次截断。How to apply: 新增长条目写进对应块、主索引只加一行指针；不要再把细节塞回主索引。


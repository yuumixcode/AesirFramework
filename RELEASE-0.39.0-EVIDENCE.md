# RELEASE 0.39.0 — 发版证据

> 执行日期：2026-12-14。依据 SOP：`.codely-cli/skills/aesir-version-sync/SKILL.md`（11 步）。
> 提案：`RELEASE-0.39.0-PROPOSAL.md`（用户裁决落盘）。目标版本 **0.39.0**（两包同号，破坏性次版本）。
> 本文件记录发版当天的实测证据与收口结果；推送前状态见末尾「发布验收」，推送后按该段验收。

## 版本

| 项 | 值 |
|---|---|
| 版本 | `0.38.1` → **`0.39.0`**（两包同号） |
| 基线 tag | `v0.38.1`（不可变）；范围 = `git log v0.38.1..HEAD` |
| 性质 | 破坏性次版本：RAA 有实质变更（事件模块迁入），RAM 有实质变更（Canvas 合并 / `DestroyOnHide` / 示例测试外迁） |

## 发布内容（`v0.38.1..HEAD` 已提交 11 个 commit + 本轮未提交工作树）

**已提交**（历史 commit）：
- `2b41b66f` / `b638b4db`（PR #8）：事件模块迁入 RAA、移除事件面板、评审砍掉整模块服务接口、缺席语义改日志。
- `74bf9f5f`：面板层级三字段方案；`c38251ed`：Canvas 配置合并；`93546b4b`：`DestroyOnHide` 可读写。
- `fde7e263` / `0489d7c2`（PR #9）：Addressables 场景加载 + 静态/句柄残留修复。

**本轮工作树提交**（随发版提交）：
- slim-packages：Samples / Tests 外迁到工程根、案例包发布流水线、迁移工具删除、Getting Started 换链接。
- 扩展改名 RunestoneGameStudio v2.0.0、MVP 首推裁决的示例改写、SaveModule 增强。
- 版本同步 11 步的全部文档落点。

## 版本同步 11 步核对

| 步骤 | 落点 | 结果 |
|---|---|---|
| 3 | 两包 `package.json` version | `0.38.1` → `0.39.0`，`python3 -m json.tool` 校验通过 |
| 4 | 两包 CHANGELOG `[Unreleased]` → `[0.39.0] - 2026-12-14` | RAA / RAM 均加破坏性版本警示头，内容按 Added/Changed/Fixed/Removed 分类保留 |
| 5 | 根 CHANGELOG 版本表 + `[0.39.0]` 段 | 已补 RAM 四项（发版提案 §2 的缺口），`### [architecture]` / `### [modules]` 分隔——Release 正文来源 |
| 6 | 根 README 中英 | 版本表两行 + 钉版示例 `#v0.38.1` → `#v0.39.0`（各 3 处） |
| 7 | 包 README 中英 | 版本徽章 + RAM 依赖 `>= 0.38.1` → `>= 0.39.0`（各 2–3 处） |
| 8 | CODELY.md | 版本表 + `当前状态与待办` 改 2026-12-14、新增 0.39.0 六条落地内容 + 门禁基线 |
| 9 | 全仓核对 | 剩余 `0.38.1` 仅为 CHANGELOG 历史段 / "取代 0.38.1" 陈述 / 历史证据 / "上一稳定版"，无遗漏落点 |
| 11 | 文档站 | `docs/changelog.md` 段 + `docs/product/releases.md` 版本表 + `docs/index.md` 徽章；`zensical build --strict` 0 issue |

## OpenSpec 收口

- 发版前活跃变更 10 个 → 收口后仅剩 `scope-tests-to-touched-modules`（0/7，按提案裁决推迟 0.39.1）。
- 本轮归档 8 个：`slim-packages-move-samples-tests`（上一轮）、`add-ui-batch-close-readonly`、`fix-raa-lifecycle-batch-p0`、`fix-ram-duplicate-destroy`、`streamline-raa-runtime-comments`、`split-odin-assemblies`、`streamline-docs-site`、`add-project-acknowledgments`。
- `move-events-to-raa-and-service-interfaces` 按用户裁决整体删除（未被 git 跟踪，无产物）。
- 5 份新主 spec 从 delta 同步：`ui-module-observability-and-batch-close`、`raa-observable-batch`、`raa-context-lifecycle`、`ram-module-lifecycle`、`odin-assembly-boundary`；连同既有共 10 份 `openspec validate --specs` 全通过。
- 提交类任务（9.1/9.2、6.1/6.2、1.1/3.3）按提案 §4 既定口径改写为「由发版提交承担」的说明行，不列为归档门禁项。

## 门禁实测（2026-12-14，batchmode）

| 项 | 结果 |
|---|---|
| 编译预热 | exit 0，**0 个 `error CS`** |
| EditMode 改动相关类 | `-testFilter` 跑 8 个相关类 **61/61 passed**、0 failed、exit 0 |
| PlayMode 最小类 | `-testFilter UIRootPlayModeTests` **1/1 passed**、exit 0 |
| EditMode / PlayMode 全量 | **未取得结果**：Test Framework 1.1.33 batchmode 全量及多类组合在回调委托链上递归栈溢出退出（exit 132，`.ips` 报告 `Thread stack size exceeded due to excessive recursion` / `EXC_BAD_ACCESS SIGILL`），属既有环境问题（0.39.0 前已记录同类 exit 132），非本版改动引入；按用户裁决如实记录后以相关类全绿勾选 |
| `sync_samples.py --check` | 零漂移 |
| 扩展 `validate.py` | 0 错误 0 警告 |
| `zensical build --strict` | 0 issue |

## 提交范围（用户裁决：精确排除本机配置）

- **纳入**：两包本体（Runtime/Editor/Samples~）、Samples/Tests 外迁的新旧路径、扩展改名、文档、版本同步全部落点、本证据文档与提案。
- **排除**：`Packages/manifest.json`、`Packages/packages-lock.json`、`.codely-cli/settings.json`、`.codely-cli/memory.md` 等本机配置产物。
- 精确路径 `git add`，不用 `git add -A`。

## 发布验收（合并 main 并推送后复查）

- `git ls-remote --tags origin 'v0.39.0'` 存在。
- 两包 latest 分支滚动到新提交。
- `gh release view v0.39.0 --json assets` 含五份产物：RAA / RAM / RAF + `AesirArchitecture-Samples-v0.39.0.unitypackage` / `AesirModules-Samples-v0.39.0.unitypackage`。
- CNB 侧 Release 同样五份（`https://api.cnb.cool/runestone-game/AesirFramework/-/releases`，带 `Accept: application/json`）；CNB main HEAD == GitHub main HEAD。

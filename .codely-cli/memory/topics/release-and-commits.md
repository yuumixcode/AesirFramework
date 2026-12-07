# release-and-commits — 发版流程与提交纪律（tag 不可变、双仓、CHANGELOG、版本基线、分批提交）

本文件是 `.codely-cli/memory.md` 主文档 `→release-and-commits#锚点` 摘要行的**冷数据层**：下列条目逐字保留原文（含原始时间戳、Why / How / 数据），主文档行首时间戳为迁移时间。

<a id="tag-immutable"></a>
### [2026-11-20 16:13:41] 铁律（2026-11-20 用户明确）（原 Feedback）

- [2026-11-20 16:13:41] 铁律（2026-11-20 用户明确）：**禁止连续推送相同的版本 tag**——同一版本 tag 推送后被 CI 消费（Release 正文/资产按 tag commit 生成），再推同名 tag 会破坏幂等与可追溯。哪怕只是很小的更新，也**必须 bump 补丁版本**（patch，如 0.34.1→0.34.2）再走完整发版流程，不得复用旧 tag。Why: tag 一旦推出即对外发布，重推同名 tag = 同一版本号指向不同 commit，Release 正文与用户下载内容不确定。How to apply: 发版后补 CHANGELOG/文档/memory 一律先升 patch 版本；禁止 `git push -f ... refs/tags/v<旧版本>`。完整发版流程与历史见 `.codely-cli/memory/version-release.md`。

<a id="changelog-history-first"></a>
### [2026-11-24 09:49:40] CHANGELOG 历史准确性优先于改法简单（原 Feedback）

- [2026-11-24 09:49:40] [2026-11-24] CHANGELOG 历史准确性优先于改法简单：当包 CHANGELOG 的 [Unreleased] 混入已发布版本的内容时，用户选择先补出遗漏的历史版本段、新版本段只放真正新增内容，而不是把 [Unreleased] 整体原样转成新版本（改法简单但会让已发布内容重复记成新版本）。Why: 用户在两个方案中明确选"历史最准确"，与项目"版本 tag 不可变 / CHANGELOG 历史段永不改写"的发布纪律一脉相承。How to apply: 发版整理 CHANGELOG 若发现历史版本段缺失或内容错位，按已发布版本边界拆分补段、根/包 CHANGELOG 对齐，不要图省事整体挪进新版本段。

<a id="no-auto-commit"></a>
### [2026-11-24 11:14:31] 多工作线共享未提交改动的工作区（原 Feedback）

- [2026-11-24 11:14:31] [2026-11-24] 多工作线共享未提交改动的工作区：用户一贯裁决「不自动提交、交由自己分拣」——本次 streamline-docs-site 文档站重构与 add-project-acknowledgments 致谢变更的 git 提交均交由用户处理。Why: README.md / docs/index.md / docs/product/releases.md 等文件同时被 SaveModule 工作线改动，整文件 git add 会把两条工作线混进一个提交。How to apply: 实施完成后先用 ask_user 摆出「不提交（推荐）/ git add -p 逐 hunk / 整文件提交」三选一，默认不提交；openspec tasks 里把提交项保留未勾选并写明裁决理由，不擅自 git add/commit。

<a id="batched-local-commits"></a>
### [2026-11-26 00:49:48] 用户明确要求「本地分批提交」时的口径（原 Feedback）

- [2026-11-26 00:49:48] [2026-11-26] 用户明确要求「本地分批提交」时的口径：①按逻辑主题精细分批，跨主题文件（README.md / CHANGELOG.md / docs/index.md / docs/product/releases.md / .codely-cli/memory.md / CODELY.md）逐 hunk 拆分保证每批纯净，禁整文件 git add 糊成一批；②本机产物一律排除——Assets/Plugins/Easy Save 3（收费插件源码）、Exports/、ProjectSettings/ProjectSettings.asset（本机 ES3 宏与 applicationIdentifier）、ProjectSettings/TimelineSettings.asset、Packages/manifest.json 的 codely.bridge 版本号、.codely-cli/settings.json 的 model 字段；③技能增删单独成一批，bridge/settings 环境改动不提交；④只做本地 commit 不 push。Why: 收费插件源码进 MIT 仓库是事故；README 等多工作线共改文件整文件 add 会混批。How to apply: 先 git reset 清暂存（只动 index 不碰工作区），按批精确 add；跨主题文件用 git diff 提指定 hunk 成 patch 再 git apply --cached；动手前 ask_user 确认分批粒度/排除清单/工具链归属。与 2026-11-24 11:14:31「实施后默认不提交、交用户分拣」互补：那条针对做完即止，本条针对用户明确要提交。

<a id="dual-repo-reversal"></a>
### [2026-11-23 17:20:53] 双仓架构反转（用户裁决）（原 Project）

- [2026-11-23 17:20:53] [2026-11-23] 双仓架构反转（用户裁决）：GitHub 升为开发主仓（origin=SSH GitHub），CNB 降为国内下载仓（cnb remote，零提交，main/包分支/tags 由 .github/workflows/sync-to-cnb.yml force 写入）；原因是 CNB AI Issue/PR 效果不佳。PR 在 GitHub 正常 Merge；CNB AI 修复分支经 .cnb/web_trigger.yml 按钮反推 GitHub；版本 tag 不可变（PR #7）。Secrets CNB_USERNAME/CNB_TOKEN 已配置，0.35.0 发版全链路验证通过（新 tag→派发 GitHub Release→CNB tag_push 触发 CNB Release），仅剩反推按钮未实测。详见 .codely-cli/memory/version-release.md。

<a id="merge-docs-site-done"></a>
### [2026-11-23 18:21:09] merge-docs-site 已实施完毕（原 Project）

- [2026-11-23 18:21:09] [2026-11-23] merge-docs-site 已实施完毕（PR #1 squash 8192c8b1 + 周边同步 842fb313）：docs/ + zensical.toml + docs.yml 同仓发布，新站 yuumixcode.github.io/AesirFramework/ 全深链 200；旧仓 AesirFramework-Site 跳转壳上线（旧深链浏览器级验证跳新站）、保留 active、本地克隆移废纸篓；Getting Started 404 死链与两包 documentationUrl 已修（随下次发版到达用户）；门禁 881/878/0/3 + zensical --strict 0 issue。openspec/changes/merge-docs-site/ tasks 全勾选留档。

<a id="v0360-released"></a>
### [2026-11-26 12:29:25] 0.36.0 已于 2026-11-26 正式发布（原 Project）

- [2026-11-26 12:29:25] [2026-11-26] 0.36.0 已于 2026-11-26 正式发布（v0.36.0 tag + GitHub/CNB 双仓 Release 三资产齐全，CNB 四项引用与 GitHub 完全一致）；门禁重跑全绿（编辑模式 944/941/0/3 含三个新增 Save 用例、PlayMode 41/41、编译 0 error、镜像零漂移、扩展 0/0、zensical 0 issue）。Pages 两个问题均已根治：Node 20 弃用警告经 docs.yml 五处 action 升 node24 消除（5b2308a5）；deploy-pages「Found 0 artifact(s)」工件可见性竞态经 deploy 前 sleep 20 + 校验 artifact_id 消除（aa765b2e，官方 issue actions/deploy-pages#451，run 45755354041 attempt 1 一次成功）。详见 `.codely-cli/memory/version-release.md` 的「0.36.0 发布」节。

<a id="v0361-released"></a>
### [2026-11-27 02:06:15] 0.36.1 已正式发布（原 Project）

- [2026-11-27 02:06:15] [2026-11-27] 0.36.1 已正式发布（文档勘误版），当前版本基线 = 0.36.1：AI 技能导流文档对齐 13 技能（aesir-save 补进包内两份 TuanjieCow~/README + 包根中英 README + 根 README）；SDG -of- 文件名收口补记。**Why:** 发版收口时发现根 CHANGELOG [Unreleased] 挂的 SDG 条目实为已随 0.36.0 发布的变更（bece11d5 当时漏收）——下次发版收口 [Unreleased] 前必须用 git log/diff 核对每条归属，防 CHANGELOG 写进不存在的新变更或漏记已发布行为；CODELY.md 门禁基线同步更新为 0.36.0 实测（EditMode 944/941/0/3 + PlayMode 41/41）。流水线一次全绿，tag v0.36.1 = 8fb10cd2，双仓 Release 三资产、四方引用对齐。**How to apply:** 发版细节（含 CNB Release 验收的 credential fill + Bearer API 方法）见 `.codely-cli/memory/version-release.md` 的「0.36.1 发布」节（该文件有工作区未提交改动，与 0.36.0 裁决一致暂不入库）。

<a id="v0362-baseline"></a>
### [2026-11-27 10:38:49] 0.36.2 已于 2026-11-27 正式发布（原 Project）

- [2026-11-27 10:38:49] 0.36.2 已于 2026-11-27 正式发布（文档与工具链版，两包运行时零改动），当前版本基线 = 0.36.2（取代 0.36.1）。内容为随包 AI 扩展 AesirFrameworkGame 1.6.0 + 清理未入库的 Easy Save 3 插件本体。Why: 下次发版需从 0.36.2 起 bump，旧版本号核对以此为准。How to apply: 发版细节与验收数据见 `.codely-cli/memory/version-release.md` 的「0.36.2 发布」节（该文件有工作区未提交改动，按既往裁决不入库）。

<a id="build-unitypackage"></a>
### [2026-09-05 16:20:30] 发布脚本 .github/scripts/build_unitypa（原 Reference）

- [2026-09-05 16:20:30] [reference] **发布脚本 `.github/scripts/build_unitypackage.py`**（纯 Python，**禁止换第三方 CLI**——实测产出重复 GUID / 全零 meta / 丢文件夹条目）：跳过 `~` 后缀与 `.` 开头目录（`Samples~` / `Documentation~` 不入包，.meta 与主位同 GUID）、排除 IncludeDependencies 拖入的内置包源、**无 Odin 铁律**（`ODIN_INSPECTOR` defineConstraints 原样保留）。


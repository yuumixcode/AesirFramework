# RELEASE 0.38.0 — 发版证据

> 执行日期：2026-12-08。依据 SOP：`.codely-cli/skills/aesir-version-sync/SKILL.md`（11 步）。
> 负责人裁决：「0.38.0，按 SOP 全部执行并推送上线」——提交、推送与发布均已授权。

## 版本

| 项 | 值 |
|---|---|
| 版本号 | `0.37.0` → `0.38.0`（两包同号） |
| 版本同步提交 | `d5587aa275b22598f5308c05198c02f9d076ae39`（`chore: 版本号同步至 0.38.0`，父提交 `b7fa9ccc`） |
| 证据提交 | 本文件所在的后续提交（见 `git log -- RELEASE-0.38.0-EVIDENCE.md`） |
| 变更范围 | `v0.37.0..b7fa9ccc`：Issue #2 批量关闭 + 只读状态（`b9642d27`）、Issue #3 整数 sortingOrder + 动态层（`53e0f9ba`）；RAA 无运行时代码变更 |

## 改了什么、为什么改

| 文件 | 改动 | 原因（SOP 步骤） |
|---|---|---|
| `Assets/Runestone/AesirArchitecture/package.json` | `version` 0.37.0 → 0.38.0 | 步骤 3 |
| `Assets/Runestone/AesirModules/package.json` | `version` 0.37.0 → 0.38.0 | 步骤 3 |
| `Assets/Runestone/AesirArchitecture/CHANGELOG.md` | 新增 `## [0.38.0] - 2026-12-08`（同步版本号，无运行时变更）；`[Unreleased]` 原说明移入该段 | 步骤 4 |
| `Assets/Runestone/AesirModules/CHANGELOG.md` | 新增 `## [0.38.0] - 2026-12-08`，`[Unreleased]` 的 Added ×2 / Changed ×3 原文移入；sortingOrder 条目标题补 Issue #3 | 步骤 4 |
| `CHANGELOG.md` | 当前版本表两行；`[Unreleased]` 内容移入新的 0.38.0 段（`### [modules]` / `### [architecture]`，`---` 分隔）；补入此前根 CHANGELOG 漏收的 Issue #3 整数 sortingOrder 条目（含迁移要求） | 步骤 5；auto-release.yml 从该段抽取 Release 说明 |
| `README.md` / `README_EN.md` | 版本表两行；钉版示例 `#v0.37.0` → `#v0.38.0` | 步骤 6 |
| `Assets/Runestone/AesirArchitecture/README.md` / `README_EN.md` | 版本徽章；钉版示例 `#v0.37.0` → `#v0.38.0` | 步骤 7 |
| `Assets/Runestone/AesirModules/README.md` / `README_EN.md` | 版本徽章；RAA 依赖 `>= 0.37.0` → `>= 0.38.0`（各两处） | 步骤 7 |
| `CODELY.md` | 包列表版本表两行；`## 当前状态与待办`：已发布版本行 + 新增「0.38.0 落地内容」四条。历史版本条目未改写 | 步骤 8 |
| `docs/changelog.md` | 版本表两行；`[Unreleased]` 摘要移入新的 0.38.0 段并补 Issue #3 条目与 RAA 说明 | 步骤 11 |
| `docs/product/releases.md` | 当前版本表两行 | 步骤 11 |
| `docs/index.md` | 首页徽章与版本说明 `0.37.0` → `0.38.0` | 步骤 11 |

## 执行的 SOP 步骤

1. 确定新版本号：0.38.0（负责人指定；新增功能 + 破坏性迁移 → 次版本 +1）。
2. 确认变更范围：`git log v0.37.0..HEAD`、`git diff v0.37.0..HEAD --stat`——仅 RAM 有运行时变更，RAA 仅 CHANGELOG。
3. 更新两包 `package.json` 的 `version`。
4. 更新两包 CHANGELOG（RAA 写同步记录）。
5. 更新根 CHANGELOG（版本表 + 0.38.0 段）。
6. 更新根 README 中英。
7. 更新包 README 中英 ×2。
8. 同步 CODELY.md 正文（版本表 + 当前状态与待办）。
9. 全仓核对：`git grep 0.37.0` 仅余各 CHANGELOG / docs 历史段落与 CODELY.md 历史条目；两份 `package.json` 经 `python3 -m json.tool` 校验合法；`extract_release_notes.py --version 0.38.0` 能抽出 0.38.0 段；`zensical build --strict` 0 issue。按 SOP，纯版本 / 文档变更未做编译验证，未重跑 Unity 测试。
10. 提交与推送：提交 `d5587aa2`，推送 `origin main`（未本地打 tag，tag 由 sync-to-cnb.yml 创建）。
11. 文档落点同批：`docs/changelog.md`、`docs/product/releases.md`、`docs/index.md` 随同一提交推送。`Aesir-Notebook`（独立仓库）本次未同步。

## 未改动项（有意）

- `.github/update-info.json`：由 CI 回写。
- 各 CHANGELOG 的历史版本段落：只新增 0.38.0 段，不重写历史。
- `CODELY.md` 门禁基线行（EditMode 947 / 944 pass / 0 fail / 3 skip，PlayMode 43/43）：这是 0.37.0 发布前的实测值，本次未重跑测试，故保留原数字与原标注。0.37.0 之后新增了 `UIModuleBatchTests`、`UILayerMigrationTests` 等用例，实际用例数应高于该基线，下次 batchmode 门禁后需刷新。
- `docs/product/releases.md` 没有「新增一行」：该页只有当前版本表（两行），历次发版均为原地更新，本次沿用。
- 负责人本地未提交、与本次发版无关的改动（未暂存、未提交、未改动）：`.codely-cli/memory.md`、`Packages/manifest.json`、`Packages/packages-lock.json`、`ProjectSettings/PackageManagerSettings.asset`、`ProjectSettings/ProjectSettings.asset`、`ProjectSettings/TimelineSettings.asset`。

## 发布验收

- 推送结果、tag `v0.38.0` 与 GitHub Release 资产的核对结果见负责人的发版回报；tag 由流水线在推送后创建，Release 由 `auto-release.yml` 随后发布，均需在流水线跑完后复查：
  - `git ls-remote --tags origin 'v0.38.0'`
  - `gh release view v0.38.0 --json assets`（应有 RAA / RAM / RAF 三份 unitypackage）
  - CNB 侧 Release：`https://api.cnb.cool/runestone-game/AesirFramework/-/releases`（带 `Accept: application/json`）

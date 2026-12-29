# Aesir 包版本同步

在 AesirFramework monorepo 中同步更新两个子包（Aesir Architecture / Aesir Modules）的版本号并走发布流程。

## 仓库结构

| 包 | package.json | CHANGELOG | 包 ID |
|----|-------------|-----------|------|
| Architecture | `Assets/Runestone/AesirArchitecture/package.json` | `Assets/Runestone/AesirArchitecture/CHANGELOG.md` | `cn.runestone.aesir.architecture` |
| Modules | `Assets/Runestone/AesirModules/package.json` | `Assets/Runestone/AesirModules/CHANGELOG.md` | `cn.runestone.aesir.modules` |

- 根目录聚合 CHANGELOG：`CHANGELOG.md`（顶部"当前版本 / Current Version"表格含两包版本号；安装说明为常驻 `latest` 分支口径，**不含版本号**）
- AesirInspector 已迁出独立公开仓库，不在本仓库版本同步范围内
- 依赖链：Architecture 无 Aesir 依赖；Modules 运行时依赖 Architecture——但 package.json **已不声明该依赖**（0.28.0 实测裁决：UPM 不支持包内 Git URL 依赖），缺依赖时经 `Install Dependencies` 菜单补装，**无 package.json 依赖版本需同步**

## 分支策略（2026-11-23 反转：GitHub 主仓后）

- 主仓在 GitHub（`github.com/yuumixcode/AesirFramework`），CNB（`cnb.cool/runestone-game/AesirFramework`）是国内下载仓；**唯一跨仓同步入口是 `.github/workflows/sync-to-cnb.yml`**（main push 触发，main / 两包分支 / tags 全部 force 写入 CNB）
- 本地 `origin` = GitHub（SSH），`cnb` remote 仅 fetch / 应急用；CNB 侧零提交，PR 在 GitHub 正常 Merge
- Git URL 安装锚定**常驻滚动分支** `AesirArchitecture-latest` / `AesirModules-latest`（main push 时 subtree split 滚动更新，分支名永久固定）——README 中的安装 URL **不含版本号，发版无需替换**；安装线路 GitHub 优先、CNB 兜底
- 钉旧版本用 Release tag（`?path=Assets/Runestone/<包目录>#v<版本>`）；**版本 tag 一旦发布即不可变**——远端已存在即复用，版本号 bump 后的首次推送才创建新 tag，禁止重推同名 tag
- 旧策略的版本分支（`AesirXxx-v<版本>`）已废弃，由 sync 流水线顺带清理两边
- GitHub Actions 推 CNB 依赖仓库 Secrets `CNB_USERNAME` / `CNB_TOKEN`（CNB 个人访问令牌，repo 读写权限），缺失时同步流水线失败

## 工作流程

### 1. 确定新版本号

向用户确认目标版本号。两包始终使用相同版本号（CI 会校验一致，不一致直接发布失败）。语义参考：功能/破坏性变更 → 次版本 +1；纯文档/修复 → 修订号 +1。

### 2. 确认变更范围

用 `git log v<上一版本>..HEAD --oneline` 与 `git diff v<上一版本>..HEAD --stat` 梳理待发布内容，确认哪些包有实际变更。

### 3. 运行版本号脚本

```bash
python3 .github/scripts/bump_version.py x.y.z --dry-run   # 先看 diff
python3 .github/scripts/bump_version.py x.y.z             # 写入，--date YYYY-MM-DD 可指定发版日期
```

脚本改两包 `package.json`、根与包 README（中英：版本表、徽章、依赖版本行、`#v<版本>` 钉版示例）、根 CHANGELOG 与 `docs/changelog.md` 的版本表、`docs/product/releases.md`、`CODELY.md` 包列表。新增版本号出现位置时，同步登记到脚本的 `LOCATIONS`。`.github/update-info.json` 由 CI 回写，勿手动改。

### 4. 手写两包 CHANGELOG

在 `[Unreleased]` 区块之下、上一版本之上插入 `## [x.y.z] - YYYY-MM-DD`。有实际变更的包按 Added / Changed / Fixed / Removed 分类编写；无实际变更的包写一条同步记录防止版本历史断档。

### 5. 手写根 CHANGELOG 段落

在"当前版本"表格之后、上一版本段落之前插入 `## [x.y.z] - YYYY-MM-DD`，用 `### [architecture]` / `### [modules]` 区分包，包之间用 `---` 分隔线。

**推送前必须存在该段落**——auto-release.yml 从根 CHANGELOG 提取 Release 说明，缺失则 CI 失败（version not found）。

### 6. 手写站点摘要与 CODELY.md 当前状态

- `docs/changelog.md` 补该版本段落（摘要视图）
- `CODELY.md` 的 `## 当前状态与待办`（`当前版本 **x.y.z**` 行 + 本轮增量 + 测试基线数字）；不要动记忆区里的历史版本号

### 7. 核对

`python3 .github/scripts/bump_version.py --check` 必须通过（CI 的 `version-consistency.yml` 跑同一条；`sync-to-cnb.yml` 开头也跑，不过则整条同步与发版中止）。纯版本/文档变更无需编译验证。

### 8. 提交与推送

- commit message：`chore: 版本号同步至 x.y.z` + 中文要点 body
- 推送被拒（fetch first）通常是上一次发版的 CI 回写提交（`chore: 同步 update-info.json 到 vX.Y.Z [skip ci]`）——`git fetch && git rebase origin/main` 后重推
- 推 `origin`（GitHub）`main` 自动触发 `sync-to-cnb.yml`：split 两包分支 → 回写 `update-info.json`（`[skip ci]` 提交推回 GitHub main）→ 版本 tag `v<版本>`（不存在才创建）→ 新 tag 时派发 GitHub Release → main / 两分支 / tags 全部 force 推 CNB。**tag 由流水线生成，不要本地手动打 tag**
- 两边各自发 Release：**GitHub 侧由 sync 流水线 `gh workflow run` 派发 `auto-release.yml`**（`GITHUB_TOKEN` 推的 tag 不触发 push workflow，必须显式派发）；**CNB 侧收到 v* tag push 触发 `.cnb.yml` 的 tag_push 流水线**（build + `git:release` + attachments）。资产共五份：RAA / RAM / RAF 三个包 + `AesirArchitecture-Samples-v<版本>.unitypackage` / `AesirModules-Samples-v<版本>.unitypackage` 两份案例包（0.39.0 起；案例包从工程根 `Assets/Samples/<包>/` 打包，产物名由 workflow 的 `${VERSION}` 自动带出，无需手改文件——只需核对两处 workflow 的命令还在）
- **tag 不可变**：同名 tag 已存在时流水线跳过创建、两边不重建 Release——发版后补内容一律 bump patch 版本再走完整流程；GitHub 侧同 tag 补发走 `auto-release.yml` 的 `workflow_dispatch`（正文仍取自 tag commit）
- 验收：`git ls-remote --tags origin 'v<版本>'` 存在、两包分支已滚动到新提交、`gh release view <tag> --json assets` 有 RAA/RAM/RAF + 两份 Samples 案例包共**五份**、CNB 侧 Release 同样齐全（`https://api.cnb.cool/runestone-game/AesirFramework/-/releases` 带 `Accept: application/json`）、CNB main HEAD == GitHub main HEAD

### 9. 文档落点同批

产品站已并入主仓（2026-11-23）：站点 `docs/changelog.md` 与 `docs/product/releases.md`（步骤 3、6 已处理）**随主仓发版提交一起提交推送**（触发 `docs.yml` 发布），不再独立仓推送。`Aesir-Notebook`（开发笔记）仍独立 git 仓库，同批直接 push，同步"当前基线"类陈述（版本号、测试计数、分发形态），不走主仓的 sync-to-cnb 同步。

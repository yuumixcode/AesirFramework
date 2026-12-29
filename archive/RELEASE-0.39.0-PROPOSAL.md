# RELEASE 0.39.0 — 发版提案

> 提案日期：2026-12-14。状态：**待用户确认，尚未执行**（未改版本号、未提交、未打 tag、未发 Release）。
> 版本同步的权威 SOP 是 `.codely-cli/skills/aesir-version-sync/SKILL.md`（11 步）；本文件只裁决本次的**发版范围、前置收口与门禁计划**，不替代 SOP。发布内容以两包 CHANGELOG 的 `[Unreleased]` 为唯一权威，本文件不重写历史段落。

## 1. 版本裁决

| 项 | 值 |
|---|---|
| 版本 | `0.38.1` → **`0.39.0`**（两包同号，CI 校验一致） |
| 级别 | **次版本 + 破坏性**：事件模块跨包迁移（命名空间 / 程序集身份 / 资产解析键变化）、示例与测试外迁、Canvas 配置合并、`DestroyOnHide` 契约变更 |
| 目标日期 | 2026-12-14 |
| 基线 tag | `v0.38.1`（已发布、不可变）；本次范围 = `git log v0.38.1..HEAD` |
| 当前状态 | `package.json` 两包仍为 `0.38.1`；CHANGELOG `[Unreleased]` 已写好；workflow 的案例包构建命令已就位 |

与 0.38.0 / 0.38.1（RAA 仅同步版本号）不同，**本次 RAA 有实质破坏性变更**，RAA CHANGELOG 必须写实际条目，不得写"同步版本号"。

## 2. 发布内容（权威 = 两包 CHANGELOG `[Unreleased]`）

### RAA — `cn.runestone.aesir.architecture`

- **BREAKING · 事件模块完整迁入 RAA（Issue #7）**：事件总线 / 参数 / 过滤器 / 取消传播 / 诊断 API / SO 资产化 / `UnityEventOnAesirEvent` 从 RAM 迁入 `Runtime/Modules/Event/`，命名空间 `Runestone.AesirModules` → `Runestone.AesirArchitecture`；宿主改 `AesirArchitecture.GetOrAddChild<T>`（新增同构实现），日志口改 `AesirArchitectureDebug`；编辑器仅保留 `AesirEventArgsSOEditor` / `SubclassSelectorDrawer`；测试、5 个示例与 `Documentation~/event-module.md` 一并迁入。
- **事件缺席语义**：`EventModule.InvokeEvent` 在模块不存在时由静默 `return` 改为按「模块缺失期」记录一条错误日志（退出 / 卸载阶段静默，避免刷屏）。**注意**：这是"记录日志"，不是原提案 tasks 7.1 写的"抛异常"——以已落地的 commit `b638b4db` 与 CHANGELOG 为准。
- **事件编辑器面板族整体移除**：日志 / 订阅监视 / 手动触发三个窗口及 Odin 变体（7 文件 739 行）删除；运行时诊断 API `AesirEventDiagnostics` 保留。
- **BREAKING · 示例与测试外迁**：示例主位 → `Assets/Samples/AesirArchitecture/`，测试 → `Assets/Tests/AesirArchitecture/`，包目录只留 `Samples~/`；Assets 形态不再含 16 示例 + 2 测试程序集。Getting Started 的「打开场景」改「获取案例链接」（跳 `releases/latest`）。

### RAM — `cn.runestone.aesir.modules`

- **BREAKING · 事件模块迁出**：主程序集不再声明事件类型，5 条事件示例从 `package.json.samples[]` 移除（迁移要求见 §3）。
- **BREAKING · 示例与测试外迁**：`Assets/Samples/AesirModules/` + `Assets/Tests/AesirModules/`，包目录只留 `Samples~/`；Assets 形态不再含 3 示例 + 5 测试程序集。
- **BREAKING · Canvas 配置合并**：`UICanvasConfigSO` 删除，字段并入 `UIModuleConfigSO`；`UIRoot` / `WorldSpaceUICanvas` / `CreateWorldSpaceCanvas` 的引用类型一并改变（GUID 不变、等价重命名）。
- **BREAKING · `DestroyOnHide` 可写**：`IUIPanel` / `IUIWindow` 契约由只读改为读写，`AesirBasePanel` / `AesirBaseWindow` 暴露公开属性。
- **面板层级配置**：0.38.1 的 `AppendNextDrawer` 方案被三字段方案取代（`layer` 预设 + `useCustomLayer` 开关 + `customLayer` 默认 450），`PresetLayerDrawer` 绘制；`AesirBasePanelAttributeProcessor` 不再注入 `ValueDropdownAttribute`。
- **新增面板自定义层迁移入口**（发版后本菜单随一次性工具一起移除，见下条）。
- **移除一次性迁移工具**：`Migrate UI Layers to Sorting Orders` / `Migrate Custom Panel Layers to Custom Field` 及专用测试、仅供迁移的 `UILayers.IsPreset` / `GetNearestPreset` 全部删除。
- **Added · SceneModule 支持 Addressables 场景**：核心新增窄接口 `ISceneLoadHandler` / `ISceneLoadOperation`（默认实现保持 SceneManager 行为、零 Addressables 依赖）；新程序集 `Runestone.AesirModules.Addressables`（宏 `AESIR_MODULES_ADDRESSABLES`）实现按地址加载并自行注册。
- **Fixed · SceneModule 静态 / 句柄残留**：`s_sceneLoadHandler` 纳入 `ResetStatics`；Single 加载经 `ISceneLoadHandlerDiscardListener` 丢弃被卸场景的失效句柄。

### 内容一致性缺口（发版前必修）

根 `CHANGELOG.md` 的 `[Unreleased]` 中，`### [modules]` 段**缺少** RAM 包 CHANGELOG 已有的 4 项：Canvas 配置合并、`DestroyOnHide` 可写、面板层级三字段方案、自定义层迁移入口；也缺少本次 RAA 的实质变更摘要与之对称展开。`auto-release.yml` 从根 CHANGELOG 抽取 Release 正文——不补齐会导致 GitHub / CNB Release 说明不完整。此项列入 §6 步骤 5。

## 3. 破坏性变更与用户迁移要求（Release 正文必须带）

| 变更 | 用户影响 | 迁移要求 |
|---|---|---|
| 事件模块迁入 RAA | 命名空间与程序集身份变化 | 补 `using Runestone.AesirArchitecture;`（RAM 其余模块仍在原命名空间，两个 using 都要保留）；既有 `AesirEventArgsSO` 资产因 `[SerializeReference]` 按「程序集 + 命名空间 + 类名」解析，需**重建或人工迁移**（本批最重的数据侧破坏） |
| 示例与测试外迁 | Assets 形态包不再含示例 / 测试程序集 | 仓库开发者按 `Assets/Samples/<包>/` 新路径获取；包用户从 Release 案例包或 Package Manager Samples 导入 |
| Canvas 配置合并 | `UICanvasConfigSO` 引用消失 | 场景 / 预制体上改挂 `UIModuleConfigSO`；代码里 `CreateWorldSpaceDefault()` / `ApplyToCanvas` / `ApplyToWorldSpaceCanvas` 的参数类型同步修改 |
| `DestroyOnHide` 可写 | 自定义实现契约变更 | 自定义 `IUIPanel` / `IUIWindow` 实现者补 `set` 访问器；仅继承 `AesirBasePanel` / `AesirBaseWindow` 的业务代码无需改动 |
| 一次性迁移工具移除 | 0.38.x → 0.39.0 升级窗口关闭 | **升级前**先用 0.38.1 执行一次 `Migrate UI Layers to Sorting Orders`；本版本发布后该入口不再存在，新三字段方案由 `Migrate Custom Panel Layers to Custom Field` 承担，但该工具也在本次一并移除——未迁移数据运行时行为不变，仅预设下拉选不到该值 |

> 发布说明顶部需放"破坏性版本"警示块，参照 0.38.0 的写法。

## 4. 发版前置：OpenSpec 变更收口（8 个）

用户裁决：**`move-events-to-raa-and-service-interfaces` 按最终实现整体删除（2026-12-14 已执行），不再收口**；`scope-tests-to-touched-modules`（0/7）推迟到 0.39.1。收口 = 修正 tasks.md 使其与实际实现一致 → 全勾 → 走 `openspec-verify-change` → `openspec-archive-change`。归档自动执行的动作（delta 合并 / 目录移入 archive）不写成任务。

| 变更 | 进度 | 收口动作 |
|---|---|---|
| `add-ui-batch-close-readonly` | 13/13 | 直接验证 + 归档 |
| `fix-raa-lifecycle-batch-p0` | 11/11 | 直接验证 + 归档 |
| `fix-ram-duplicate-destroy` | 13/13 | 直接验证 + 归档 |
| `split-odin-assemblies` | 22/22 | 直接验证 + 归档 |
| `streamline-raa-runtime-comments` | 27/27 | 直接验证 + 归档 |
| ~~`move-events-to-raa-and-service-interfaces`~~ | — | **用户裁决整体删除，2026-12-14 已执行**：A 组已随 PR #8（`2b41b66f` / `b638b4db`）落地，B 组服务接口经评审取消，旧稿与设计不再有任何待办价值，不保留、不归档 |
| `slim-packages-move-samples-tests` | 32/36 | 补跑全量门禁（8.3 / 8.4）后勾选；9.1 / 9.2 是精确路径提交，由发版提交统一承担，改写为说明行 |
| `streamline-docs-site` | 22/24 | 6.1 / 6.2 是提交任务，改写为说明行 + 归档 |
| `add-project-acknowledgments` | 4/6 | 1.1（拉分支）/ 3.3（提交）在当前 main 工作流下已不适用，改写为说明行 + 归档 |

> **删除说明**：`move-events-to-raa-and-service-interfaces/` 整个目录（proposal / design / tasks / github-issue / 两份 spec delta，共 6 文件）已整体删除。该目录未被 git 跟踪，删除不产生 git 变更、无历史包袱。事件能力的落地事实以 PR #8 与两包 CHANGELOG `[Unreleased]` 为准；不再保留该变更的规格增量，也不向主 specs 同步其 delta。

## 5. 门禁计划（发版前必跑全量）

`scope-tests-to-touched-modules` 虽推迟到 0.39.1，但**"发版前必跑一次全量"是当前 CODELY.md 的既有纪律**，本次照跑：

| 门禁 | 命令 / 方式 | 期望 |
|---|---|---|
| Samples 镜像 | `python3 .codely-cli/skills/sync-samples/scripts/sync_samples.py --check` | 零漂移 |
| 编译预热 | `Unity -batchmode -quit -projectPath . -logFile build.log` | 0 个 `error CS` |
| EditMode | `Unity -batchmode -projectPath . -testPlatform editmode -runTests -testResults TestResults-editmode.xml -logFile editmode-test.log` | exit 0；参考基线 959 total / 956 pass / 0 fail / 3 skip，程序集移至 `Assets/Tests/` 后数字以实跑为准 |
| PlayMode | 同上 `-testPlatform playmode`（必须 batchmode） | exit 0；参考基线 44/44 |
| 文档站 | `zensical build --strict`（docs 有变更） | 0 issue |
| 扩展校验 | `python3 .codely-cli/extensions/RunestoneGameStudio/scripts/validate.py` | 0 错 0 警 |

**已知风险**：`slim-packages` 的 8.3 / 8.4 记录过 batchmode 跑到在途工作线用例时编辑器 exit 132、无结果 XML（非该变更测试）。若本次复现，先定位退出用例是否为在途改动，再决定是否重跑；不得以"相关类已绿"替代全量发版门禁。

## 6. 版本同步 11 步 —— 本次落点

逐步执行 SOP，以下只标本次特殊点：

1. **版本号**：确认 `0.39.0`（本提案 §1 已裁决，待用户确认后执行）。
2. **范围核对**：`git log v0.38.1..HEAD --oneline` + `--stat`；本次 12 个提交，与 §2 内容对齐。
3. **两包 `package.json`**：只改 `version`；无依赖版本联动。
4. **两包 CHANGELOG**：把 `[Unreleased]` 转为 `## [0.39.0] - 2026-12-14`；RAA 写实质条目（不写"同步版本号"）；RAM 保留 Added / Changed / Fixed / Removed 分类。
5. **根 CHANGELOG**：顶部版本表两行 → `0.39.0`；插入 `## [0.39.0] - 2026-12-14`（`### [architecture]` / `### [modules]`，`---` 分隔）——**先按 §2 的内容缺口补齐再插入**，这是 Release 正文的唯一来源。
6. **根 README（中英）**：版本表两行；钉版示例 `#v0.38.1` → `#v0.39.0`（安装 URL 是 latest 常驻口径，无版本号，勿改）。
7. **包 README（中英各两包）**：版本徽章；RAM 依赖版本行 `>= 0.38.1` → `>= 0.39.0`（各两处）。
8. **CODELY.md**：版本表、依赖关系、`## 当前状态与待办` 新增 0.39.0 落地内容 + 门禁基线刷新；只在 `## Codely Added Memories` 之前替换。
9. **全仓核对**：`git grep 0.38.1` 剩余项应只剩历史 CHANGELOG 段落与 CI 回写文件；两份 `package.json` 过 `python3 -m json.tool`。
10. **提交与推送**：`chore: 版本号同步至 0.39.0` + 中文要点 body；**精确路径 `git add`**（当前 main 工作树有大量与发版无关的未提交改动——AI 扩展目录改名、`.cnb.yml`、`RESTORE.md` 等，严禁 `-A`）；推 `origin main` 触发 `sync-to-cnb.yml`。
11. **文档落点同批**：`docs/changelog.md` 补版本摘要段、`docs/product/releases.md` 版本表，随发版提交一起推送触发 `docs.yml`；`Aesir-Notebook`（独立仓）同步"当前基线"陈述后单独 push。

## 7. 发布产物与验收

`sync-to-cnb.yml` 生成 tag `v0.39.0`（**不存在才创建，禁止本地手打；tag 一旦发布不可变**），`auto-release.yml` 由 sync 显式 `gh workflow run` 派发。五份资产：

- `AesirArchitecture-v0.39.0.unitypackage`
- `AesirModules-v0.39.0.unitypackage`
- `AesirFramework-v0.39.0.unitypackage`
- `AesirArchitecture-Samples-v0.39.0.unitypackage`
- `AesirModules-Samples-v0.39.0.unitypackage`

验收清单：

- `git ls-remote --tags origin 'v0.39.0'` 存在；两包 latest 分支滚动到新提交。
- `gh release view v0.39.0 --json assets` 含上述五份。
- CNB 侧 Release 同样五份（`https://api.cnb.cool/runestone-game/AesirFramework/-/releases`，带 `Accept: application/json`）；CNB main HEAD == GitHub main HEAD。
- 案例包打包源必须是工程根 `Assets/Samples/<包>/`，**不能是 `Samples~`**（`build_unitypackage.py` 的 `_is_ignored_name` 会过滤成空包）。workflow 两处命令已就位（`auto-release.yml:80/83`、`.cnb.yml:41/44`），发版前只核对、不改写。

## 8. 风险与待决

1. **工作树污染（最高）**：当前 main 有大量未提交改动（AI 扩展目录 `AesirFrameworkGame` → `RunestoneGameStudio` 改名、`.cnb.yml`、`RESTORE.md` 等）。发版提交必须精确路径 `git add`，否则会把在途改动混进发版提交。
2. ~~**`move-events` tasks.md 过时**~~：已按用户裁决整体删除该变更（2026-12-14 执行），风险关闭；后续判断事件迁移状态以 PR #8 与 CHANGELOG 为准，不再看本地规划稿。
3. **根 CHANGELOG 内容缺口**：见 §2，不补齐会让 Release 正文漏掉 RAM 的四项破坏性变更。
4. **升级窗口**：一次性 UI 层迁移工具在本次删除，Release 正文必须在显眼位置提示"先升级到 0.38.1 执行迁移再升 0.39.0"。
5. **`AesirEventArgsSO` 资产**：按程序集 + 命名空间 + 类名解析，命名空间迁移后旧资产无法自动定位——需在 Release 正文与 `Documentation~/event-module.md` 双重提示重建。
6. **`scope-tests-to-touched-modules` 推迟**：本次不实施、不归档；发版前仍按既有纪律跑全量（§5）。

## 9. 确认后的执行顺序

1. 收口剩余 8 个 OpenSpec 变更（`move-events` 已整体删除，逐个 verify + archive）。
2. 补根 CHANGELOG `[Unreleased]` 缺口（§2），跑全套门禁（§5）并留证据。
3. 按 11 步（§6）改版本号与文档，精确路径提交，推 `origin main`。
4. 验收五份 Release 资产与 CNB 同步（§7）。
5. 归档本提案为 `RELEASE-0.39.0-EVIDENCE.md`（参照 `RELEASE-0.38.1-EVIDENCE.md` 的实测证据格式），把实际门禁数字与验收结果回填。

> 本提案本身是仓库文档变更（新建 `RELEASE-0.39.0-PROPOSAL.md`），按用户裁决落盘；未修改任何包代码或版本号。`move-events-to-raa-and-service-interfaces` 变更目录按用户裁决整体删除（原文件未被 git 跟踪，删除无 git 产物）。

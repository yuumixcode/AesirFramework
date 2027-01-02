# 变更记录

本扩展的版本号在 `gemini-extension.json` 的 `version`。技能正文的唯一主位是本扩展 `skills/`，包内不再有副本。

## 2.1.0 — 2027-01-02

补齐版本元数据同步，对齐主仓 0.40.0 已落地的技能内容更新；框架包运行时代码零改动，技能正文沿用现行内容。

### 变更

- **版本与变更记录补齐**：主仓 0.40.0 发版提交 `f003c91` 已把破坏性契约对应的技能内容同步进 5 个文件（`aesir-core-api` 的 Interval/Frequency 修复与 Context 注册权限收窄、`aesir-events` 的 fail-fast 与诊断开关、`aesir-pitfalls` 第 10 条），但扩展清单版本、CHANGELOG 与主仓 `CODELY.md` 的版本引用仍停在 2.0.0。本次将清单 `version` 升为 2.1.0、补本条 CHANGELOG 并更新两处版本引用，使扩展版本与已落地内容一致、通过 `validate.py` 一致性门禁。扩展版本号仍为独立 semver 线，不跟随主仓 0.40.x；`bump_version.py` 未登记扩展版本位置是本次滞后的根因，记录在案供后续决定是否纳入发版脚本。

## 2.0.0 — 2026-12-14

扩展改名为**符文石游戏工作室（Runestone Game Studio）**，从 AesirFramework 专属附录升级为任意 Unity／团结引擎项目可装的通用技能扩展；框架包运行时代码零改动，按用户裁决不进规格文档。

### 破坏性变更

- **目录与清单改名**：`.codely-cli/extensions/AesirFrameworkGame/` → `.codely-cli/extensions/RunestoneGameStudio/`，`gemini-extension.json` 的 `name` 同步改为 `RunestoneGameStudio`（与目录名一致），version 1.7.0 → 2.0.0。旧工作区按目录扫描自动切到新路径，只有显式 `codely extensions install` 登记过旧路径的才需卸载重装；技能正文与 GUID 无关，用户工程里的 Skills 副本若通过 `install.py` 安装则路径不变。
- **门禁升级为分级**：非 Unity 工程零注入；Unity 工程未装 AesirFramework 时不再激活任何 `aesir-*` 技能——hook 注入"13 个 `aesir-*` 技能不可用／禁止加载，只放行通用技能"；装了 AesirFramework 才按 RAA/RAM 实际形态给可用范围。理由：这些技能调用 AesirFramework API，在普通 Unity 工程里激活既无效又误导。

### 新增

- **`odin-inspector` 通用技能**（14 个技能 / 22 篇 references）：Odin Inspector 特性速查、CustomAttributeProcessor / Drawer、OdinEditorWindow / PropertyTree、OdinSerializer、跨程序集成员解析与性能坑位，附 Aesir 项目实战总结的推荐用法（标注为"仅装了 AesirFramework 时适用"）。不依赖 AesirFramework，任意 Unity 项目可用。
- 两篇 references：`odin-attributes.md`（特性速查与完整示例）、`odin-editor-tooling.md`（编辑器工具链完整代码 + Aesir 实战）。

### 变更

- **架构默认档反转（MVP 首推 / MVC 备选）**：面向 AI 编码场景，`aesir-decisions` / `aesir-tiers` / `aesir-router` / `aesir-framework` 与三份 MVP 模板统一改为默认 MVP Quick——被动 View 继承 `AesirMonoBehaviour`（只选序列化后端、无 Model 访问），Presenter 为纯 C# `IPresenter<T>`；`AesirViewController<T>` 退为 MVC 备选基类，`MonoViewController<T>` 仅作脱离 Odin 时的替代。**刷新推荐订阅可观察源**并在 `Dispose()` 退订（默认示例 `ObservableValue<T>`，R3 / ObservableCollections 等同类上游流等价，不绑定具体库）；Quick 与 Standard 适用，Strict 档保持 `ExecuteQuery` 拉取 + 显式推送以维持 CQRS 严格区分。人手写或纯透传面板仍可选更省一类的 MVC。框架包运行时代码与版本 tag 零改动。
- 全仓现行引用同步新路径：主仓 `CODELY.md` / README 中英 / 两包 `TuanjieCowork~/README.md` / 产品站 `docs/faq.md` 与 `docs/product/ecosystem.md` / `.gitignore` 白名单 / `RESTORE.md`。历史 CHANGELOG 与发版证据文档里的旧名保留原文（记录当时事实）。
- 6 条技能触发描述压缩（tiers / ui / audio / project-structure / decisions / router），删能力罗列、保留全部高辨识触发词，为第 14 个技能在总描述 ≤2800 硬约束内腾出预算；router 描述里的旧扩展名改为新名。
- 门面文档（README / CODELY）改写为通用扩展定位，技能表新增"类型"列区分 Aesir 与通用技能。
- **安装线路顺序反转**：GitHub 优先、CNB 兜底——先试 GitHub，连不上或获取不到再走 CNB。hook 注入文案、三处线路表格、两包导流文档的稀疏克隆段落、扩展门面文档、`aesir-version-sync` 与产品站安装说明同步；历史 CHANGELOG 与已归档提案里的旧口径保留原文。

## 1.7.0 — 2026-12-13

对齐两包的新结构与 API（事件模块自 0.39.0 起迁入 RAA、包内 `Samples/` 与 `Tests/` 取消），并按用户裁决不进规格文档；框架包运行时代码零改动。

### 变更

- **事件模块归属 RAM → RAA**：`aesir-events` 的 description 与前置改为"归 RAA、命名空间 `Runestone.AesirArchitecture`（类名不变）、只装 RAA 即可用、RAM 用户补一行 using"；删除 `AesirEventArgsSO` 资产迁移注意、`Documentation~/event-module.md` 与示例归属改指 RAA；`aesir-decisions`（SKILL + event-decisions）与 `aesir-framework`（SKILL + Mono 迁移表，移除已废弃的 `[AesirListener]` 写法）同步归属口径。
- **事件内置窗口已移除**：`aesir-events` 删除 Event Monitor / Log / Tester 内置窗口说明，改为"诊断 API 是数据底座、需要可视化自行实现"；设计边界同步。运行时诊断 API `AesirEventDiagnostics` 保留不变。
- **依赖门禁口径更新（hook 行为变化）**：`hooks/detect-packages.mjs` 将 `aesir-events` 移出"依赖 RAM 的五个模块技能"——它现在只依赖 RAA；"只有 RAA"场景注入文案改为架构/工程/`aesir-events` 可用、`aesir-ui`/`aesir-audio`/`aesir-scene`/`aesir-save` 失效。`aesir-router` SKILL 与 `dependency-gate.md` 的失效矩阵、扩展 `CODELY.md` 门禁表、扩展根 `README.md`、RAM 包 `TuanjieCowork~/README.md` 归属列与依赖提醒同步。
- **目录结构约定调整**：`aesir-project-structure` 与 `references/directory-layout.md` 把 `Sandbox/<username>/`、`Tests/`、`Scenes/` 从 `_Game/` 移到 `Assets/` 根（判定依据表补场景与测试/沙盒留根行）；`aesir-boot-scene` SKILL、`bootstrap-scripts.md`、`aesir-scene` SKILL 的场景路径 `Assets/_Game/Scenes/` → `Assets/Scenes/`，含写进启动脚本的 `ScenePath` 常量与 Build Settings 核对项。

### 修复

- `aesir-events` SKILL 正文改动后超 6000 字符上限，已将展开细节压缩（结论留正文），`validate.py` 恢复 0 错 0 警。
- 清单 version 1.6.0 → 1.7.0；主仓 `CODELY.md` 扩展版本引用 v1.6.0 → v1.7.0（历史条目不动）。

## 1.6.0 — 2026-11-27

按实际项目使用情况更新 `aesir-project-structure` 技能（纯技能文档变更，框架包与运行时代码零改动；按用户裁决不进规格文档）。

### 变更

- **结构调整必做：根目录分析**：决策速查新增"调整目录结构前必做什么"——先逐个分析 `Assets/` 根目录已有文件夹，判定哪些必须/推荐留根，完成后列出留根清单并逐项说明理由，此步不可省略；`references/directory-layout.md` §1.1 展开通用纪律与三类判定依据（固定路径/GUID 引用→必须留根，引擎约定目录→推荐留根，纯自有资源→进 `_Game/`）。理由：目录重组时把 Unity 系统/包按路径或 GUID 寻址的目录一并收进 `_Game/` 会造成无编译报错的静默断链，判定必须做在动手之前，并留清单给后续维护者。
- **六个留根目录实例**：目录模板把 `Resources/` / `Plugins/` / `TextMesh Pro/` / `Localization/` / `Settings/` / `AddressableAssetsData/` 放到 `Assets/` 根（与 `_Game/` 平级），逐项给出断链理由（Resources 路径被 26 处代码字符串引用、Addressables 分组存逻辑地址与 GUID 等），并明确 `AddressableAssetsData/` ≠ `AddressableResources/`；标注为单个项目的实例、非通用名单，别的项目须重新分析。
- 清单 version 1.5.1 → 1.6.0；主仓 `CODELY.md` 的扩展版本引用 v1.4.0 → v1.6.0（历史条目里的版本起点不动）。

## 1.5.1 — 2026-11-24

纯文案修正，技能与功能零变化（按用户裁决不进规格文档）。

### 修复

- 依赖门禁 hook `hooks/detect-packages.mjs`：`MODULE_SKILLS` 补 `aesir-save`；"12 个技能全部可用"→"13 个技能全部可用"、"四个模块技能失效"→"五个模块技能失效"，与实际的 13 技能 / RAM 五模块对齐。
- `aesir-router/references/dependency-gate.md`：失效矩阵与"只有 RAA"行补 `aesir-save`，"全部 12 个技能"→"全部 13 个技能"、"四个模块"→"五个模块"。
- 主仓 `CODELY.md`：当前状态两处技能数 12→13（历史变更记录 1.3.0 那条 12 保持不动）。

### 变更

- **Zensical 环境门禁**：`aesir-project-structure` 技能明确——涉及 Zensical 前先问用户是否需要；若机器已有全局 `zensical`，再问用户是否复用（同意才可直接用）；未装或用户不复用时，由用户在**项目内 venv** 与**项目内 uv** 之间二选一。**禁止为用全局而新装**（`pip install zensical` / `pipx` / `uv tool`），CI 一次性 runner 不在此限。展开参考给出两套锁 `0.1.1` 的项目内命令。规格见 `openspec/changes/zensical-install-gate/`（本次口径修订按用户裁决直接改文档、未回写规格）。

## 1.5.0 — 2026-11-23

新增保存模块技能（aesir-save），与框架仓 RAM SaveModule 同步（规格与验收口径见框架仓库 `openspec/changes/add-save-module/`）。

### 新增

- **`aesir-save` 技能**：SaveModule 保存/加载默认路径、三轨序列化选择表、四扩展点（ISaveSerializer / ISaveStorage / ISaveManager / ISaveTransform）、变换链与密钥管理、版本迁移、自动保存、八条陷阱。
- `aesir-router` 分派表、误路由表、组合路径补 save 路由；依赖门禁失效矩阵覆盖 aesir-save。

### 变更

- **触发描述再压缩**（为第 13 个技能在总和 ≤2800 硬约束内腾空间）：save / events / ui / core-api / scene / framework / pitfalls 七条 description 压缩，高辨识触发词保留。
- `aesir-router` 正文再瘦身至 ≤6000 字符（容纳 save 路由行）。
- 清单 version 1.4.0 → 1.5.0，description 与 keywords 同步 save 技能。

## 1.4.0 — 2026-11-23

按 Cowork 插件规范（结构、渐进披露、门面文档）优化扩展形态，技能的技术结论零变化。规格与验收口径见框架仓库 `openspec/changes/optimize-aesir-extension/`。

### 新增

- **依赖门禁 hook**：`hooks/hooks.json` + `hooks/detect-packages.mjs`，`SessionStart` 时用纯文件系统检查判定 RAA/RAM 的安装形态（内联 / UPM / 仅声明），注入一行结论与可用技能范围。非 Unity 工程零注入；任何异常静默放行；不写文件、不联网、不自动装包。可经 `hooks.disabled` 按名 `aesir-package-gate` 禁用。
- **人类可读门面**：本 `README.md`（概览 / 技能一览 / 安装 / 用法 / 维护）与本 `CHANGELOG.md`。
- **8 篇 references**（长内容下沉，正文只留决策与结论）：
  - `aesir-project-structure`：`directory-layout.md`、`docs-and-site.md`
  - `aesir-boot-scene`：`bootstrap-scripts.md`（两段完整脚本）
  - `aesir-ui`：`ui-pitfalls.md`（12 条详解）、`world-space-ui.md`、`ui-scene-ddol.md`
  - `aesir-events`：`dispatch-semantics.md`
  - `aesir-router`：`dependency-gate.md`
- **清单归属信息**：`author` / `license` / `repository` / `keywords`。
- **校验门禁六组**：清单归属字段、门面文档（含 CHANGELOG 版本号与清单一致）、正文与触发描述篇幅、系统垃圾文件、hook 配置结构；阈值集中为 `validate.py` 头部常量。

### 变更

- **5 个技能正文瘦身**（结论与默认路径全部保留，只搬展开与代码）：`aesir-project-structure` 15334 → 5599、`aesir-boot-scene` 8006 → 5107、`aesir-ui` 7561 → 5493、`aesir-router` 6466 → 5879、`aesir-events` 6170 → 5887 字符。UI 的 12 条坑位在正文保留编号 + 触发 + 后果速查表，详解进 references。
- **12 条触发描述压缩**：合计 4099 → 2799 字符（降 32%），单条 ≤260。删能力罗列，保留 API 名与用户原话；7 条独立场景说法回填，其余由更短子串覆盖。
- `aesir-router` 的依赖门禁第①步改为优先采信 hook 注入结论，未注入时按 references 手工探测；②读记忆与③询问安装两步不变。

### 移除

- 扩展根 `.DS_Store`（移入废纸篓，可回退）。

### 篇幅护栏（新增硬约束）

| 项 | 上限 |
|---|---|
| SKILL.md 正文（去 frontmatter） | 6000 字符 |
| 单条 frontmatter description | 260 字符 |
| 全部 description 总和 | 2800 字符 |

超限即 `validate.py` 报错（非警告）。references 不受篇幅上限约束。

## 1.3.0

- 新增 `aesir-project-structure` 技能，技能数达 12 个。
- 统一资产命名去类型前缀（场景／预制体／图片不加 `scn_` / `pref_`）与工程目录约定。
- 按 PlaneWar 三篇开发复盘优化 `aesir-boot-scene` / `aesir-framework` / `aesir-ui` / `aesir-router`：启动脚本模板补 `AssetDatabase.SaveAssets()`、主示例面板改用 `AesirBasePanelViewController<T>`、UI 坑位扩到 12 条并新增 `urp-ui-camera-stack.md`。

## 1.2.0 及更早

本扩展自 1.4.0 起才有独立 CHANGELOG。更早的演进见框架仓库 `CODELY.md` 的「AI 技能与 Codely 环境」节与本目录的 git 历史。
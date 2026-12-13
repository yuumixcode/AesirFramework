# 符文石游戏工作室（Runestone Game Studio）

**任意 Unity／团结引擎项目可装的 AI 编码技能扩展**，中文名「符文石游戏工作室」，v2.0.0。13 个 AesirFramework 技能 + 1 个通用 Odin Inspector 技能 = 14 技能，另有 22 篇按需加载的 `references/`（含 2 篇实战模板）。用 Unity／团结引擎 + AesirFramework 做独立游戏时使用——从零规划目录结构与搭工程骨架、组织 Context/Model/View/Controller（默认 Quick 档）、做面板与弹窗、发事件解耦、加音效与背景音乐、切场景与加载进度、存档读档与备份回退、把原生 MonoBehaviour 代码迁进框架；用 Odin Inspector 做编辑器工具时也直接用本扩展，无需 AesirFramework。

**面向独立游戏，主打精简 + 渐进式**：默认走最低档 Quick 且默认模式为 MVP（被动 View 不持有 Model，Presenter 是纯 C#，刷新推荐订阅可观察源）；MVC 降为备选，人手写或纯透传面板更省类。不建接口、不做只读包装、直接持具体类，只在确需扩展时升档；Strict 档保持 Query 拉取 + 显式推送，不订阅。

**渐进披露是硬约束**：技能正文只放决策、默认调用路径与坑位结论；完整代码模板、教程与展开原理在 `references/`。正文 ≤6000 字符、单条 frontmatter description ≤260、全部 description 总和 ≤2800，由 `scripts/validate.py` 判错（不是警告）。

## 用哪个技能

加载 `skills/aesir-router/SKILL.md`——它先过分级门禁，再按意图分派到 Aesir 技能，并给出"从零做小游戏 / 只补某一面 / 从原生代码迁移"三条组合路径。单点需求可直接加载对应技能；Odin 相关直接加载 `skills/odin-inspector/SKILL.md`，不需要 AesirFramework。

| 技能 | 类型 | 覆盖 | references |
|---|---|---|---|
| `aesir-router` | Aesir | 入口与分派：依赖门禁、意图 → 技能、组合路径、常见误路由纠正 | 1 |
| `aesir-framework` | Aesir | 架构底座：Context／Model／View／Controller、核心裁决、Quick 档（默认 MVP / MVC 备选）、命名规范 | 2 |
| `aesir-tiers` | Aesir | 六档分级与六份可运行模板（MVC／MVP 各三档）、升档触发条件 | 6 |
| `aesir-core-api` | Aesir | `ObservableValue`、可观察集合、`MiniEvent`、`AesirTimer`、`AesirPlayerLoop` | 1 |
| `aesir-decisions` | Aesir | MVC 还是 MVP、为什么没有 MVVM、四种通知机制怎么选 | 2 |
| `aesir-pitfalls` | Aesir | 十条高频陷阱（现象 + 原因 + 修法） | 0 |
| `aesir-project-structure` | Aesir | 工程初始化：PC 独立游戏目录模板、按用途分层 + Global/Shared/Unique、版本控制边界、docs 文档站与 Zensical 部署 | 2 |
| `aesir-boot-scene` | Aesir | 工程初始化：启动场景 `Bootstrap.unity` + `Bootstrap.cs` + Build Settings index 0 | 1 |
| `aesir-ui` | Aesir | `UIModule`／`UIRoot`：Panel 与 Window 选型、生命周期、蒙版单遮／叠遮、世界空间血条 | 4 |
| `aesir-events` | Aesir | `EventModule`：Script 订阅 + 句柄退订、四档优先级、订阅者过滤器、取消传播、诊断 API、SO 事件资产化 | 1 |
| `aesir-audio` | Aesir | `AudioModule`：PlaySfx 轮询、PlayBgm 淡变、三通道音量与持久化 | 0 |
| `aesir-scene` | Aesir | `SceneModule`：Single／Additive、进度归一化、叠加追踪、UniTask awaitable | 0 |
| `aesir-save` | Aesir | `SaveModule`：Save/Load 存档槽、事务写入与备份回退、三轨序列化、四扩展点、版本迁移、自动保存 | 0 |
| `odin-inspector` | **通用** | Odin Inspector：特性速查、CustomAttributeProcessor/Drawer、OdinEditorWindow/PropertyTree、OdinSerializer、跨程序集成员解析与性能坑位，附 Aesir 项目实战推荐用法 | 2 |

实战模板（本扩展独有，源自 `Assets/PlaneWar`（宿主工程完整游戏案例）与 `Samples/Counter-*`）：

| 文件 | 内容 |
|---|---|
| `skills/aesir-framework/references/templates-game-skeleton.md` | 完整可玩小游戏骨架：得分／失败状态、HUD 订阅、节奏生成器、开火冷却、`Dispose()` + `ReloadScene()` 重开 |
| `skills/aesir-framework/references/templates-migration-from-mono.md` | 原生 MonoBehaviour → Aesir 逐项迁移表（静态单例、每帧轮询、Update 计时、SceneManager 直切、PlayOneShot） |

## 依赖门禁（硬规则）

扩展可装进任意 Unity 工程，但**技能按前缀分级**：

| 工程状态 | 可用 | 不可用（禁止加载、禁止执行其操作） |
|---|---|---|
| 未检测到 AesirFramework | 仅 `odin-inspector`（通用技能） | 全部 13 个 `aesir-*` 技能——它们调用 AesirFramework API，在普通 Unity 工程里无效 |
| RAA + RAM（任意安装形态） | 全部 13 个 `aesir-*` + `odin-inspector` | — |
| 只有 RAA | 架构/工程/`aesir-events` + `odin-inspector` | `aesir-ui` / `aesir-audio` / `aesir-scene` / `aesir-save`（依赖 RAM） |
| 只有 RAM | 仅 `odin-inspector`——RAM 缺 RAA 连编译都过不了 | 全部 `aesir-*`；不要手写 manifest 依赖，走菜单 `Tools/Aesir/Modules/Install Dependencies` |

检测判据与安装操作细节在 `skills/aesir-router/SKILL.md` 的「依赖门禁」与 `references/dependency-gate.md`；SessionStart hook 自动注入分级结论。

技能只教**怎么写代码**，装包由 AI 在会话中按下面三步处理，顺序不可颠倒。任何 Aesir 模块技能都不得在缺包状态下硬写，也不得改用原生 API 顶替（`SceneManager` 直切、自建 Canvas 栈、`PlayOneShot`、`static event` 总线）。

| 阶段 | 动作 | 判定 |
|---|---|---|
| ① 触发条件 | **通常由 SessionStart hook 自动完成**（见下）；未注入时手工探测：`Packages/manifest.json` / `packages-lock.json` 有包 ID、`Packages/cn.runestone.aesir.*` 或 `Library/PackageCache/cn.runestone.aesir.*` 存在、内联安装时 `Assets/Runestone/AesirArchitecture\|AesirModules` 存在、能否 `using Runestone.Aesir*` 编译通过 | 未装 AesirFramework → 13 个 `aesir-*` 技能全部禁用，只保留 `odin-inspector` |
| ② 记忆读取 | **必须先** `read_memory`（scope=all），并看工程内 `AGENTS.md` / `CLAUDE.md` / `CODELY.md` 的显式约定 | 记忆明确"不要安装 RAM 包""只允许 RAA""禁止引入新包" → **不安装**，只做已装包的活 |
| ③ 询问与安装 | 记忆未明确禁止 → **必须** `ask_user` 询问，问句说清：装哪个包、从哪装、会写 `Packages/manifest.json` 并从网络下载 | 同意 → 先 RAA 后 RAM；线路**GitHub 优先、CNB 兜底**——先试 GitHub，连不上或获取不到再走 CNB |

| 包 | GitHub（首选） | CNB 国内直连（兜底） |
|---|---|---|
| RAA | `https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest` | `https://cnb.cool/runestone-game/AesirFramework.git#AesirArchitecture-latest` |
| RAM | `https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest` | `https://cnb.cool/runestone-game/AesirFramework.git#AesirModules-latest` |

只缺 RAA 但已装 RAM 时**不要手写 manifest 依赖**（RAM 的 `package.json` 不声明该依赖），走菜单 `Tools/Aesir/Modules/Install Dependencies`。装完等域重载结束再按 ① 复验，并把结论写进工程记忆，避免下次重复询问。

### 门禁自动化 hook（1.4.0 起，2.0.0 升级为分级）

`hooks/hooks.json` 在 `SessionStart` 注册 `aesir-package-gate`，执行 `hooks/detect-packages.mjs`：用纯文件系统检查判定两包的安装形态（内联 / UPM / 仅声明），注入一行 `[Aesir 依赖门禁]` 上下文，含两包状态、可用与失效的技能范围。

- **2.0.0 起分级**：未检测到 AesirFramework 时明确注入"13 个 `aesir-*` 技能不可用／禁止加载，只放行 `odin-inspector`"；检测到后才按 RAA/RAM 形态给可用范围。
- **只提供事实，不替代 ②③**：不自动装包、不改 `Packages/manifest.json`、不声称已获用户同意。读记忆与询问安装仍由 AI 在会话中执行。
- **零副作用**：不写文件、不 spawn 子进程、不联网、不碰 Unity 编辑器。
- **非 Unity 工程零注入**（cwd 无 `Assets/` 与 `Packages/`）；任何异常静默放行，诊断只走 stderr，stdout 只出 JSON。
- 注入是**会话启动快照**；中途装过包后按 ① 复验。
- 不想启用时在工程 `.codely-cli/settings.json` 的 `hooks.disabled` 里按名禁用 `aesir-package-gate`，技能功能不受影响。

## 安装

**给开发者看的下载与安装说明在框架包内 `TuanjieCowork~/README.md`**（`Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md` 与 `Assets/Runestone/AesirModules/TuanjieCowork~/README.md`）：团结 Cowork 用户走稀疏克隆 + `codely extensions install`（或直接拷进 `.codely-cli/extensions/`）；非 Cowork 用户从 CNB／GitHub 下载后把 `skills/` 拆进自己的 AI 工具。人类可读的扩展门面是根目录 `README.md`，版本演进见 `CHANGELOG.md`。

本机安装／登记本扩展（v1.x 的旧路径 `AesirFrameworkGame/` 已改名；目录扫描型登记自动切换，显式登记过旧路径才需重新 install）：

```bash
codely extensions install .codely-cli/extensions/RunestoneGameStudio --scope workspace --consent

# 单独装技能到项目级／全局技能目录（不登记扩展、不启用 hook）
python3 scripts/install.py
python3 scripts/install.py --scope global
python3 scripts/install.py --only aesir-router --check
```

## scripts

| 脚本 | 用途 |
|---|---|
| `scripts/install.py` | 批量安装技能到项目级／全局技能目录（`--only` 选技能、`--check` 干跑、`--force` 覆盖） |
| `scripts/validate.py` | 结构与篇幅校验：manifest 合规与归属字段（author／license／repository／keywords）、门面文档（README 五节 + CHANGELOG 版本号与清单一致）、frontmatter 与目录名一致、**正文与 description 篇幅上限**、相对链接可达、hook 配置结构、无 `.meta`／`.DS_Store` 混入、**包内不得再出现 `TuanjieCowork~/Skills`**。阈值常量在文件头 |

## 维护约定（改内容前必读）

1. **技能正文的唯一主位是本扩展的 `skills/`**：直接在 `.codely-cli/extensions/RunestoneGameStudio/skills/` 下编辑，**不再同步回包内**。两个包的 `TuanjieCowork~/` 只保留一份 `README.md` 导流文档（说明怎么下载／安装本扩展），出现 `TuanjieCowork~/Skills/` 会被 `validate.py` 判错。
2. `~` 结尾目录与 `.codely-cli/` 都不被 AssetDatabase 导入、不进 unitypackage，因此技能不会混进任何 Unity 工程或包产物。
3. 改完跑一遍 `python3 scripts/validate.py`（**0 错误 0 警告**才算完成）；动到技能名或目录结构时同步 `aesir-router` 的分派表、本文件、根 `README.md` 的技能一览与 `gemini-extension.json` 的 description；改版本号时同步 `CHANGELOG.md` 顶部条目。
4. 技能边界按"一个技能只回答一类问题"拆分：入口不写模板、模板不进核心 API、决策与陷阱各自独立，AI 按意图只加载需要的那一篇。
5. **结论留正文，展开进 references**：坑位与禁止项的结论（哪怕一句话）必须留在 SKILL.md，下沉的只是复现步骤、原理展开与完整代码。篇幅超限时先想"这段能不能下沉"，不要靠删结论达标。
6. **新增通用技能不进依赖门禁**：门禁按技能前缀分级——`aesir-*` 需 AesirFramework，其他前缀任意 Unity 工程可用；新增通用技能时同步 hook 的放行清单。
7. 压缩 description 时删能力罗列、保留 API 名与用户原话触发短语；改完核对触发词有没有丢。

## 上游

| 项 | 值 |
|---|---|
| AesirFramework 包 ID | `cn.runestone.aesir.architecture`（RAA）／`cn.runestone.aesir.modules`（RAM） |
| 依赖关系 | RAM 依赖 RAA；RAM 缺 RAA 时用菜单 `Tools/Aesir/Modules/Install Dependencies` 补装 |
| 仓库 | 主仓 [GitHub](https://github.com/yuumixcode/AesirFramework)（开发主线）· 国内下载仓 [CNB](https://cnb.cool/runestone-game/AesirFramework)（由主仓流水线同步） |
| Unity 版本 | 2022.3.x（Unity 中国版 LTS ／ 团结引擎均可） |
| 许可证 | MIT |

---

*This extension was converted using skill-converter*

# 符文石游戏工作室（Runestone Game Studio）

## 概览

**任意 Unity／团结引擎项目可装的 AI 编码技能扩展**，中文名「符文石游戏工作室」。它不再是 AesirFramework 的专属附录：Aesir 框架的技能与通用型技能（如 Odin Inspector）放在同一个扩展里统一分发。

- **14 个技能 + 22 篇 references**：13 个 `aesir-*` 技能服务 AesirFramework 项目，1 个 `odin-inspector` 是通用技能；技能正文只放决策、默认调用路径与坑位结论，完整代码模板与展开原理在 `references/`，按需加载。
- **分级门禁**：会话启动时 hook 判断当前工程是否装有 AesirFramework。装了才激活 13 个 `aesir-*` 技能（并按 RAA/RAM 实际形态给出可用范围）；没装则明确禁用它们，只放行 `odin-inspector`——普通 Unity 项目装本扩展不会被无效技能干扰。
- **篇幅护栏**：技能正文 ≤6000 字符、单条触发描述 ≤260 字符、描述总和 ≤2800，由 `scripts/validate.py` 机械把关。

AesirFramework 本身分两个 UPM 包：**RAA**（`cn.runestone.aesir.architecture`，渐进式 MVC/MVP 架构 + 事件模块，0.39.0 起事件归此包）与 **RAM**（`cn.runestone.aesir.modules`，UI／音频／场景／保存四个功能模块）。RAM 依赖 RAA。

## 技能一览

| 技能 | 类型 | 覆盖 | references |
|---|---|---|---|
| `aesir-router` | Aesir | 入口与分派：依赖门禁、意图→技能、组合路径、误路由纠正 | 1 |
| `aesir-framework` | Aesir | 架构底座：核心裁决、Quick 档（默认 MVP / MVC 备选）、约定与命名 | 2（小游戏骨架、Mono 迁移表） |
| `aesir-tiers` | Aesir | 六档分级与升档触发条件 | 6（MVC／MVP 各三档模板） |
| `aesir-core-api` | Aesir | ObservableValue、可观察集合、MiniEvent、AesirTimer、PlayerLoop | 1 |
| `aesir-decisions` | Aesir | MVC 还是 MVP、为什么没有 MVVM、四种通知机制怎么选 | 2 |
| `aesir-pitfalls` | Aesir | 十条高频陷阱（现象 + 原因 + 修法） | 0 |
| `aesir-project-structure` | Aesir | 工程目录模板、按用途分层、版本控制边界、docs 文档站 | 2（目录模板、建站与部署） |
| `aesir-boot-scene` | Aesir | 启动场景 Bootstrap.unity + Bootstrap.cs + Build Settings index 0 | 1（两段完整脚本） |
| `aesir-ui` | Aesir | UIModule／UIRoot：Panel 与 Window、蒙版、世界空间血条 | 4（12 条坑位、世界空间、UI 场景 DDOL、URP 相机堆叠） |
| `aesir-events` | Aesir | EventModule：订阅与句柄、优先级、过滤器、取消传播、诊断 | 1（分发语义） |
| `aesir-audio` | Aesir | AudioModule：PlaySfx、PlayBgm 淡变、三通道音量与持久化 | 0 |
| `aesir-scene` | Aesir | SceneModule：Single／Additive、进度归一化、UniTask awaitable | 0 |
| `aesir-save` | Aesir | SaveModule：Save/Load 存档槽、事务写入与备份回退、三轨序列化、四扩展点 | 0 |
| `odin-inspector` | **通用** | Odin Inspector：特性速查、Drawer、EditorWindow、PropertyTree、序列化、跨程序集与性能坑位，附 Aesir 实战推荐用法 | 2（特性与编辑器工具） |

单点需求直接加载对应技能；不确定用哪个、或要同时用到 Aesir 架构与多个模块时先加载 `aesir-router`。

## 安装

**给开发者看的完整下载与安装说明在框架包内 `TuanjieCowork~/README.md`**（随 AesirFramework 仓库分发时位于 [AesirArchitecture](../../../Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md) 与 [AesirModules](../../../Assets/Runestone/AesirModules/TuanjieCowork~/README.md)，路径以框架仓库根为基准）：团结 Cowork 用户走稀疏克隆 + `codely extensions install`，非 Cowork 用户下载后把 `skills/` 拆进自己的 AI 工具。

本机登记为工作区扩展（Cowork 打开该工程即自动加载，hook 随之生效）：

```bash
codely extensions install .codely-cli/extensions/RunestoneGameStudio --scope workspace --consent
```

只把技能装进技能目录（不登记扩展、不启用 hook）：

```bash
python3 scripts/install.py                 # 装到项目级 .codely-cli/skills/
python3 scripts/install.py --scope global  # 装到 ~/.codely-cli/skills/
python3 scripts/install.py --only aesir-router --check   # 干跑，只看会装/覆盖什么
```

**从 1.x 升级**：旧扩展目录 `.codely-cli/extensions/AesirFrameworkGame/` 已改名为 `RunestoneGameStudio/`。Codely 按目录扫描加载，重新打开工程后新会话自动用新路径；只有显式 `codely extensions install` 登记过旧路径的才需先卸载旧项再按上面的命令装新路径。技能正文不变，仅路径与清单名变化。

AesirFramework 缺席时，`aesir-*` 技能不会激活：hook 只放行 `odin-inspector`。有包但缺 RAA/RAM 时，先读工程记忆，再询问是否经 Git URL 安装（GitHub 优先、CNB 兜底）。只缺 RAA 但已装 RAM 时走菜单 `Tools/Aesir/Modules/Install Dependencies`。

## 用法

直接用自然语言提需求，技能按触发词自动加载：

| 你说 | 加载 |
|---|---|
| "用 Aesir 从零做个小游戏" | router → project-structure → boot-scene → framework |
| "加个暂停弹窗" / "做敌方血条" | aesir-ui |
| "状态变了怎么通知 UI" / "用事件还是 ObservableValue" | aesir-decisions → aesir-core-api |
| "技能冷却不用协程怎么写" | aesir-core-api（AesirTimer） |
| "切场景换背景音乐" | aesir-scene + aesir-audio |
| "让范围内敌人只收到这次爆炸" | aesir-events（过滤器） |
| "存档崩溃不丢" / "云存档扩展" | aesir-save |
| "Odin 下拉框怎么按类型过滤" / "ShowIf 不生效" / "Drawer 里怎么读单例" | odin-inspector（通用，无需 AesirFramework） |
| "Aesir 报错取不到 Model" | aesir-pitfalls |

会话启动时会看到一行 `[Aesir 依赖门禁]` 上下文，标明两包安装状态、可用技能范围，以及**未装 AesirFramework 时哪些技能被禁用**。它是**启动时快照**——会话中途装过包后按 `aesir-router` 的探测方法复验。

不想启用该 hook 时，在工程 `.codely-cli/settings.json` 的 `hooks.disabled` 里按名禁用 `aesir-package-gate`，技能功能不受影响（但失去自动门禁结论，AI 需按技能正文手工探测）。

## 维护

**技能正文的唯一主位是本扩展的 `skills/`**，包内不再有副本（两个包的 `TuanjieCowork~/` 只保留导流 README）。改完必须跑校验：

```bash
python3 scripts/validate.py          # 期望「0 个错误，0 个警告」
python3 scripts/validate.py --quiet  # 只在出错时输出
```

校验覆盖：清单字段与归属信息、门面文档、技能 frontmatter 与目录名一致、触发描述与正文篇幅上限、相对链接可达、hook 配置结构、目录洁净度（无 `.meta`／`.DS_Store`）、包内不得再出现技能副本。

改内容时遵守：

1. **一个技能只回答一类问题**——入口不写模板、模板不进核心 API、决策与陷阱各自独立。
2. **结论留正文，展开进 references**：坑位与禁止项的结论（哪怕一句话）必须留在 SKILL.md，下沉的只是复现步骤、原理展开与完整代码。
3. 篇幅超限时先想"这段能不能下沉"，不要靠删结论达标；阈值常量在 `scripts/validate.py` 头部。
4. 动技能名或目录结构时同步 `aesir-router` 的分派表、`CODELY.md` 与 `gemini-extension.json`。
5. **新增通用技能不进依赖门禁**：门禁按技能前缀分级——`aesir-*` 需 AesirFramework，其他前缀（如 `odin-inspector`）任意 Unity 工程可用。
6. `~` 结尾目录与 `.codely-cli/` 都不被 AssetDatabase 导入、不进 unitypackage，技能不会混进 Unity 工程或包产物。

许可证 MIT，与框架仓库一致。

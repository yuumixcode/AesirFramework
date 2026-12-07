# docs-site-and-credits — 文档站、笔记仓、致谢口径与内容组织（zensical、单一正主页、来源署名）

本文件是 `.codely-cli/memory.md` 主文档 `→docs-site-and-credits#锚点` 摘要行的**冷数据层**：下列条目逐字保留原文（含原始时间戳、Why / How / 数据），主文档行首时间戳为迁移时间。

<a id="zensical-reuse"></a>
### [2026-11-24 10:39:29] 用户规范（2026-11-23 修订）（原 Feedback）

- [2026-11-24 10:39:29] 用户规范（2026-11-23 修订）：框架扩展中涉及 zensical 时，禁止为用全局而新装，但允许复用用户已有的全局 zensical。Why: 裸 pip / pipx / uv tool 会写用户级 Python 环境；用户机器可能已有可用全局工具，直接复用比重装更省事。How to apply: ① 先 ask_user 问是否真需要 zensical；② 探测本机是否已有全局 zensical，已有则再问用户是否复用，同意才可直接用；③ 未装或用户不复用时，让用户在项目内 venv（python3 -m venv .venv + .venv/bin/pip install "zensical==0.1.1"）与项目内 uv（uv init/add + uv run）之间二选一，不得代选；禁止 pip/pipx/uv tool 全局安装；GitHub Actions 一次性 runner 例外。规范已落技能文档（SKILL.md 结论 + references/docs-and-site.md 三步门禁与两套命令）。本次口径修订按用户裁决直接改文档、未回写 openspec 规格，故规格仍是旧的"禁止复用全局"口径，以技能文档为准。

<a id="credits-attribution"></a>
### [2026-11-24 10:48:28] 文档站致谢/推荐口径（原 Feedback）

- [2026-11-24 10:48:28] [2026-11-24] 文档站致谢/推荐口径（用户明确纠正）：YokiFrame（HinataYoki/YokiFrame，MIT）的致谢点是 Aesir 编辑器窗口的 **UI Toolkit 样式组织方式**（设计令牌分层 / BEM 命名 / 微交互），不是计时器；计时器分层致谢归 **adammyhre/Unity-Improved-Timers**（MIT，AbstractTimer 抽象基类 + 具体计时器分层思路参考）。YokiFrame 与 StellarFramework（StarrDream/StellarFramework）是两个不同的开源项目，不可合并或互相替代。Why: 用户纠正了把计时器致谢误挂到 YokiFrame 的错误归因。How to apply: 写推荐/鸣谢页或回答相关溯源问题时按此口径；真源见 README.md:262-263 与 README.md:328。

<a id="docs-one-home"></a>
### [2026-11-24 11:14:31] 文档内容组织偏好（原 Feedback）

- [2026-11-24 11:14:31] [2026-11-24] 文档内容组织偏好（用户明确，反感「AI slop」式重复）：追求「精简基础上表达最多含义」，认可 Diátaxis 四支柱 + Unity 生态惯例——每个主题只有一个「正主」页、其余处只写就地链接不复制正文；Support/Contributing/Credits 收进工具区不占正文层级；FAQ 只设一个家；安装只保留一个权威页。Why: 用户指出文档站安装讲 6 处、support↔faq 双向互指、贡献 3 处，给读者造成困扰。How to apply: 写/改文档站、README、技能文档前先查该主题是否已有正主页，有则链接不复述；新增页面优先归入既有支柱而非并列新栏目。站点正文半角标点、中文标题带显式英文锚点、页内链接勿用中文锚点（slugify 丢中文，构建失败）——详见 tools/docs-site/README.md。

<a id="paid-plugin-cleanup"></a>
### [2026-11-27 10:39:00] 收费插件清理口径（原 Feedback）

- [2026-11-27 10:39:00] [2026-11-27] 收费插件清理口径（用户裁决）：移除第三方付费插件（如 Easy Save 3）时只删未入库的本地源码副本（走废纸篓），保留文档中的「提取来源署名 / 致谢」引用。Why: 致谢是 provenance 署名而非运行依赖，删引用会抹掉功能溯源且无必要；插件本体未入库，本就不随包分发。How to apply: 后续清理任何收费插件按此——只挪本体、不动致谢页 / save.md / save-module.md / 历史 CHANGELOG 的来源说明。

<a id="private-notebook"></a>
### [2026-11-08 12:21:38] 私有笔记仓 Aesir-Notebook/（原 Reference）

- [2026-11-08 12:21:38] [reference] **私有笔记仓 `Aesir-Notebook/`**（gitignored，远端 `Aesir-Docs`）：独立 `zensical.toml` + `docs/` 内容根，`~/.local/bin/zensical build --strict` 门禁。分区：`docs/standards/`（unit-testing-standards.md、design-changelog.md）、`docs/decisions/`、`docs/lessons/`（review-lessons.md、unity-behaviors.md、domain-reload-safety.md、editor-and-tooling.md）、`docs/engineering/`。**无归档区，过时内容直接删（用 git 追溯）**；文件名 ASCII slug；提交 `docs:` 中文单行主题。

<a id="public-site"></a>
### [2026-11-23 18:15:28] 公开产品站已并入主仓（原 Reference）

- [2026-11-23 18:15:28] [reference] **公开产品站已并入主仓**：内容在主仓根 `docs/` + `zensical.toml`，`.github/workflows/docs.yml` 发布（锁 zensical 0.1.1 + --strict），线上 `https://yuumixcode.github.io/AesirFramework/`；旧仓 `AesirFramework-Site` 为全路径跳转壳 + 历史留档。`docs/architecture/`、`docs/modules/` **物理路径不可动**（SDG 重生成与 package.json documentationUrl 依赖）。**站点约定**权威源 `tools/docs-site/README.md`：半角标点、中文标题显式英文锚点、表格 div markdown=1 包裹、edit_uri 显式置空、版本落点随发版替换（changelog 历史段永不改写）、身份 zeriying@gmail.com。**API 页增量重生成**：GenerateDocsForAssembly 显式传 ZensicalSettings 生成到临时目录 → diff 只拷差异 → index/nav/总数三件套 → --strict；脚本 `.codely-cli/memory/docs-site-rebuild-api-nav.py`（SITE 已改主仓根）。


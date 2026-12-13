## Codely Structured Memories

- [2026-11-27 10:49:12] →workflows-and-env#memory-index-legacy: 旧「主索引+分块」架构说明（2026-11-20，细节迁 .codely-cli/memory/ 主题块按 INDEX.md 读）——本次改为 topics/ 三层结构后此口径作废，仅作历史溯源；跨项目规则在全局记忆。



### User
- [2026-10-17 11:11:13] [user] yuumixcode（Runestone），Aesir 框架作者；本仓维护 RAA + RAM 两个包（Aesir Inspector 已迁出独立仓）。中文交流：注释/文档中文、标识符英文、git commit message 中文。

### Feedback
- [2026-11-27 10:49:19] →design-principles#framework-positioning: 框架定位最高裁决——独立游戏精简+渐进式，RAA 极简第一/RAM 功能优先，核心默认 Quick 档（不建接口、不只读包装、直接持具体类、Register* 注册实现类型），Model=底层数据源非 UI 附属。

- [2026-08-15 22:20:13] [feedback] **极简原则**：低概率问题、或由不推荐写法导致的问题，一律用文档约定杜绝，**不加防御性代码兜底**；异常不吞噬（fail-fast）；不做初始化回滚、不做自愈轮询。加任何"保护措施"前先问：防的问题概率多高？是否用户写错代码？隐性代价是什么？
- [2026-09-29 13:39:03] [feedback] **跨包命名三分法**（其余命名规则见正文「开发规范」）：跨包共用实现/框架级工件 → `Aesir` + 语义名不带包名段（`AesirMonoBehaviour` / `MiniEvent`）；两包各有一份同类角色 → 完整包名 `AesirArchitecture` / `AesirModules` + 语义名；单包自有且无对照 → 现状。
- [2026-11-27 10:49:23] →design-principles#logging: 日志前缀加粗带色、禁连续两个带色前缀，生产走 AesirArchitectureDebug/AesirModulesDebug 门面；三处例外勿改（Bootstrap 零引用程序集/Samples/Tests）。

- [2026-09-11 10:18:36] [feedback] **注释口径**：只描述当前行为与"为什么"，**不写历史演进**；XML 注释中文；非直觉的性能优化用 remarks 写原理 + 量级对比。

- [2026-11-27 10:49:32] →unity-tooling#unity-lts-not-tuanjie: 铁律：本项目只能 Unity 2022.3.62f3c1（f 版），禁 Tuanjie 打开；识别标志 t 后缀/m_TuanjieEditorVersion/-t1 包/yousandi tag，被改写须 git checkout 回退到 LTS 基线。

- [2026-11-27 10:49:39] →unity-tooling#trash-not-rm: 铁律：删除一律 mv 到 ~/.Trash，禁 rm -rf；osascript 让 Finder 删会重写 .DS_Store 致洁净门禁假红，mv 无此问题。


- [2026-11-27 10:49:48] →design-principles#asset-no-type-prefix: 资产文件名不加 scn_/pref_ 类型前缀——后缀 .unity/.prefab/.png 已承载类型信息、文件名自带语义；生成资产/改 aesir-project-structure 等技能时一律不加。

- [2026-11-27 10:49:55] →release-and-commits#tag-immutable: 铁律：版本 tag 推出即不可变，禁连续推同名 tag（CI 按 tag commit 生成 Release，重推破坏幂等）；任何补丁更新必须 bump patch 走完整发版，禁 git push -f refs/tags/v旧版本。

- [2026-11-27 10:50:13] →unity-tooling#no-tuanjie-open: 重开编辑器用 open -n -a "<Unity.app>" --args -projectPath <path>（不带 -n 会转发到已运行实例），起前查 Temp/UnityLockfile；batchmode 用 Unity.app 二进制，禁 tuanjie open/test（走 Tuanjie.app 路径 ENOENT、Bridge 连不上）。


- [2026-11-27 10:50:24] →design-principles#api-minimal-not-one-path: 极简不等于消灭能力——删公开 API 前先列「谁没这条路就干不了活」（如外部解绑拿不到句柄，故保留 RemoveListener(obj)+新增 RemoveListener<T>(obj)），拿不准用 ask_user。

- [2026-11-27 10:50:32] →workflows-and-env#game-spec-first: 「走 game spec 工作流」=破坏性/大改动先写规格文档（目标/理由/精确到类型方法的清单/迁移指南/决策点/验收/顺序，放 Aesir-Notebook/docs/decisions/）、用户确认决策点后才动代码；规格先行，正文裁决不写进包内。

- [2026-11-27 10:50:48] →unity-tooling#regex-backref-false-negative: BSD grep -E 与 ripgrep 不支持反向引用 \1/\2，静默返空——0.35.0 用它扫自引用漏报 6 处爆栈（Python re 才扫出）；安检空结果须先确认引擎支持语法，改用 Python re/grep -P。

- [2026-11-27 10:50:54] →unity-tooling#batchmode-executemethod: -executeMethod 进 Play 的域重载清空静态状态与 EditorApplication.update 订阅→headless 空转；诊断用 macOS sample <pid> 3 -f 抓栈（NoGraphicsMain→TickTimer=正常空转非死锁），能在 EditMode 验证就别驱动 Play，无显示加 -nographics。

- [2026-11-27 10:51:03] →unity-tooling#test-unity-only: 铁律：跑测试只能用 Unity 2022.3.62f3c1（f 版），禁 tuanjie test（拼 Tuanjie.app 路径 ENOENT 且污染仓库）；batchmode 用 Unity.app -batchmode -nographics -testPlatform editmode|playmode -runTests。

- [2026-11-27 10:51:11] →docs-site-and-credits#zensical-reuse: 不为用全局而新装 zensical，但可复用已有全局；否则项目内 venv/uv 二选一让用户定，禁 pip/pipx/uv tool 全局装（GitHub Actions 例外）；先 ask_user 确认需求，口径以技能文档为准。


- [2026-11-27 10:51:17] →release-and-commits#changelog-history-first: [Unreleased] 混入已发布内容时先补历史版本段、新段只放真新增，禁整体挪进新版本（虽省事但重复记账）——与 tag 不可变/CHANGELOG 历史段永不改写一脉相承。

- [2026-11-27 10:51:23] →docs-site-and-credits#credits-attribution: YokiFrame 致谢点是编辑器窗口 UI Toolkit 样式组织（设计令牌分层/BEM 命名/微交互，非计时器），计时器分层归 adammyhre/Unity-Improved-Timers；YokiFrame≠StellarFramework 勿合并，真源 README.md:262-263/328。

- [2026-11-27 10:51:31] →release-and-commits#no-auto-commit: 多工作线共享未提交改动时用户裁决「不自动提交、自己分拣」——实施后 ask_user 三选一（不提交推荐/git add -p 逐 hunk/整文件），默认不 add；openspec 提交项留未勾并写明理由。

- [2026-11-27 10:51:43] →docs-site-and-credits#docs-one-home: 反感「AI slop」重复——每主题只有一个正主页、其余就地链接不复述，Support/Contributing/Credits 收工具区、FAQ 只一个家、安装只一个权威页；写文档前先查正主页；半角标点+中文标题显式英文锚点（页内链接勿用中文锚点，slugify 丢中文会构建失败）。

- [2026-11-27 10:51:52] →release-and-commits#batched-local-commits: 用户要「本地分批提交」时按逻辑主题精细分批、跨主题文件（README/CHANGELOG/docs/index/memory.md/CODELY.md）逐 hunk 拆；排除本机产物（ES3 源码/Exports/ProjectSettings 本机字段/manifest bridge 版本/settings model）；技能增删单独成批；只 commit 不 push；先 git reset 清暂存再精确 add。

- [2026-11-27 10:52:00] →docs-site-and-credits#paid-plugin-cleanup: 移除收费插件只删未入库本地源码副本（走废纸篓），保留文档里的提取来源署名/致谢（provenance 署名非运行依赖，删引用抹掉溯源）；勿动致谢页/save.md/save-module.md/历史 CHANGELOG 来源说明。
- [2026-12-06 10:09:26] Bridge 1.0.96 的 `tuanjie command eval-editor --stdin` 可在编辑器保持打开（含后台失焦）时同步跑完 EditMode 全量（953 例约 10 秒）：`var api = ScriptableObject.CreateInstance<TestRunnerApi>(); api.RegisterCallbacks(writer, 0); var s = new ExecutionSettings(new[]{ new Filter{ testMode = TestMode.EditMode } }); s.runSynchronously = true; api.Execute(s);`，`RunFinished(ITestResultAdaptor)` 里用 `result.ToXml().OuterXml` 落盘到项目 `Temp/` 再解析，汇总取 `TestStatus / PassCount / FailCount / SkipCount`。Test Framework 1.1.33 没有 `TestRunnerApi.SaveResultToFile`、`ITestResultAdaptor` 没有 `Status`。脚本硬限制：禁 `Thread.Sleep` 等阻塞调用、末尾裸表达式不作为返回值、`Debug` 须写全 `UnityEngine.Debug`；跑前逐个 `SceneManager.GetSceneAt(i).isDirty` 检查，脏则中止。**Why:** CODELY.md 坑位仍写「TestRunnerApi 不推进测试走 batchmode」——那是旧结论，`runSynchronously = true` 使其不再成立（实测 pumps=0）；PlayMode 仍须 batchmode（编辑器内会误入 PlayerLauncher）。**How to apply:** 门禁的 EditMode 段不必再等用户退出编辑器；拿不准的 API 先用反射导出成员再写脚本，别按新版本 UTF 的签名猜。
- [2026-12-06 10:49:50] [2026-12-06] Odin 跨程序集成员解析：条件类特性（`ShowIf` / `InfoBox` 的 visibleIf）用「命名空间.类型.静态成员」字符串时**不生效**——特性对象在场、条件恒真、且无解析错误日志；`ValueDropdown` 等数据源的字符串成员路径则可正常解析。修法：条件改用 `@` 表达式并显式传入目标对象，例如 `@Ns.Type.Predicate((Ns.BinderAssistant)$property.Tree.WeakTargets[0])`；编辑器内用 `PropertyTree.Create(target)` + `UpdateTree()` + 递归 `Children` 断言 `State.Visible` 验证（注意 `PropertyTree` 没有 `Update()`）。Why: Binder 工具链迁往编辑器程序集时实测，字符串条件让普通基类下的「Context 类型」下拉仍显示，属静默失效。How to apply: 写 Odin AttributeProcessor 给跨程序集类型注入条件特性时一律用 `@` 表达式，不用成员名字符串；数据源用静态成员字符串即可。
- [2026-12-07 15:29:25] 2026-12-07 实测更正：编辑器在线时 EditMode 全量可走 `tuanjie cmd eval-editor --stdin` 里的 TestRunnerApi（`ScriptableObject.CreateInstance<TestRunnerApi>()` + 自定义 ICallbacks，在 RunFinished 里把 PassCount/FailCount/SkipCount 与失败清单写盘到 /tmp，再 shell 轮询该文件），本仓 968 例约 10–20 秒出结果——即旧记忆"TestRunnerApi 不推进测试、EditMode 只能 batchmode"应理解为"同步等待拿不到结果"，不代表测试不跑；因项目不可双开，能不开 batchmode 就别关编辑器。
- [2026-12-07 15:43:41] 2026-12-07 用户裁决（取代 2026-11 的「接口承载完整契约文档」）：注释原则为「非必要不注释，代码本身即文档」。用户原话举例 `bool Initialized` 一眼可知，不需要「是否已初始化」注释。只写三类——签名看不出的契约（异常/不变量/顺序/副作用）、非显然的取舍与代价（性能、为何不换写法）、易踩边界（跨域残留、反射耦合、宏导致的构建差异）；不写签名直译、`<param>`/`<returns>` 参数名转述、语言已保证的事实、"常见场景/典型用法"教程段、设计历史。口径落在 `CodeStyle/AesirCodeStyle.cs` 的 ArchitectureModules 段。**Why:** 复述型注释让真正重要的契约淹没在噪声里，且与实现漂移后只剩误导。**How to apply:** 写 RAA/RAM 代码或 review 时按此裁；代价是文档站 API 页会因删 summary 显示 `—`（用户知晓并接受取舍）。
- [2026-12-07 15:43:50] 2026-12-07 实测坑：`~/Library/Logs/Tuanjie/Editor.log` 是**最后打开的那个项目**的日志（本次读到的是 TileTheWay，不是当前工程），grep 它判断当前工程编译结果会得出错误结论。判当前工程编译只能看 Bridge 自带的 console 捕获：`tuanjie cmd editor compile --console-mode full --format json`（`data.console.entries` / `errors` / `warnings`）。另：增量 `compile` 的 warning 计数随重编译的程序集数变化（本项目会 8 ↔ 16 抖动，全是既有 `AesirTimer.cs` CS0108 重复计），要拿权威全量诊断必须加 `--clear-cache`。
- [2026-12-07 16:22:40] 2026-12-07 zensical 坑：页内显式锚点 `{#ai}` 前必须有空格（`## 标题 {#ai}`），紧贴标题（`## 标题{#ai}`）时 attr_list 不解析，`zensical build --strict` 报 "anchor does not exist" 但只给行号不点名根因。另：Markdown 表格化后原 `### 标题 {#b2}` 变成表格行，其 `[B2](#b2)` 锚点引用会失效——改指向仍存在的章节锚点（如 `#ai`）并保留项号文字。Why: RAM 优化清单 12-06 精简时踩此坑，strict 门禁连报两处断链。**How to apply:** 写/精简 Zensical 文档时锚点前留一个空格，删/表格化带锚点的标题后 grep 全仓 `[...](#锚点)` 引用同步修；本仓站点门禁＝`cd Aesir-Notebook && zensical build --strict`（0 issue 才算过）。

### Project
- [2026-11-27 10:52:06] →design-principles#third-party-integration: 融合第三方付费插件（如 Game Event Hub 进 RAM EventModule）须换全部命名（Aesir 体系）+换代码风格（中文 XML 注释+标识符英文）+禁 1:1 复刻，只提设计思路重实现——版权合规风险，产出必须是 Aesir 自有风格。

- [2026-11-27 10:52:13] →design-principles#no-attribute-subscription: RAM EventModule 已破坏性移除 [AesirListener] 特性反射订阅，只留 AddListener<T>(subscriber,callback)→AutoRemoveListenerHandle（特性订阅无独占能力却付 ~50µs/对象反射+O(n) 退订）；保留 RemoveListener(obj)+新增 RemoveListener<T>(obj) 供无句柄外部解绑；勿恢复特性订阅。

- [2026-11-27 10:52:21] →unity-tooling#bridge-missing-meta: Bridge 包 cn.tuanjie.codely.bridge@1.0.93 的 ChangeLogs/ 与 .md 缺 .meta（打包缺陷）→ Refresh 报 immutable folder，LogAssert 连带打红 9 个无关用例（SDG ×8 + ResourcesLoadAssetSemantics ×1）；补 Library/PackageCache 缓存 meta 再跑，别改测试。

- [2026-11-27 10:52:27] →release-and-commits#dual-repo-reversal: 双仓反转：GitHub=开发主仓（origin SSH），CNB=下载仓（cnb remote 零提交，sync-to-cnb.yml force 写 main/包分支/tags），因 CNB AI Issue/PR 效果差；PR 在 GitHub 正常 Merge，CNB 修复分支经 web_trigger 按钮反推；tag 不可变（PR #7）。

- [2026-11-27 10:52:34] →workflows-and-env#tjspec-workflow: 「走 TJSpec 工作流」=openspec 提案+进度仪表盘，本项目与 RTT 已装；macOS 无 pwsh 直接用 node .../openspec.js（非 bin/*.ps1）；SessionStart 装配 spawn powershell.exe 静默失败→手工 cp schemas/gamespec-*（勿跑 bootstrap 会改 config）；capability 路径必须扁平单层否则仪表盘不可见。



- [2026-11-27 10:52:43] →release-and-commits#merge-docs-site-done: merge-docs-site 已实施（PR #1 squash 8192c8b1）：docs/+zensical.toml+docs.yml 同仓发布，新站 yuumixcode.github.io/AesirFramework/ 全深链 200，旧仓跳转壳上线，Getting Started 404 死链与两包 documentationUrl 已修；门禁 881/878/0/3。

- [2026-11-27 10:53:22] →release-and-commits#v0360-released: 0.36.0 已 2026-11-26 发布（v0.36.0 tag+双仓三资产齐全）；门禁全绿（944/941/0/3、PlayMode 41/41、0 error、镜像零漂移、zen 0 issue）；Pages 两问题根治——Node 20 弃用经 docs.yml 五处 action 升 node24、deploy「Found 0 artifact(s)」竞态经 deploy 前 sleep20+校验 artifact_id。

- [2026-11-27 10:53:28] →release-and-commits#v0361-released: 0.36.1 已发布（文档勘误版，13 技能导流对齐+SDG -of- 收口补记）；教训：收口 [Unreleased] 前必用 git log/diff 核对每条归属，防写进不存在的新变更或漏记已发布行为（bece11d5 曾漏收）；tag v0.36.1=8fb10cd2，CNB 验收 credential fill+Bearer API 方法见 version-release.md。

- [2026-12-08 11:02:29] →release-and-commits#v0370-released: 当前版本基线=0.37.0（2026-12-08 破坏性变更版，发布提交 21d1cb8a → tag v0.37.0=1267c97b，三资产齐全），取代 0.36.2；下次发版从 0.37.0 起 bump。发版门禁 batchmode 实测：编译 0 error、EditMode 947/944/0/3、PlayMode 43/43、samples 零漂移、zen 0 issue、扩展 validate 0 错 0 警。三类破坏：RAM Odin 程序集按运行时/编辑器拆分（文档反射 API 移出玩家运行时）、Binder 编辑器工具链归位、RAA 移除 AesirTimerState.Uninitialized / AbstractSubmodule.Disposed / DisposeFailureModuleKey。

- [2026-12-06 09:55:31] [2026-12-06] RAM 优化清单（Aesir-Notebook/docs/engineering/architecture/ram-optimization-checklist-2026-12-06.md）A2 证据失实，勿照其修法实施：UI/OdinInspector 实际 8 文件 2061 行（清单称 4 文件 730），BinderAssistant.cs 已有 21 处 UNITY_EDITOR 守卫；BinderTag/BinderAssistant 是用户挂预制体的公开 MonoBehaviour，整目录 editor-only 化会致玩家构建 Missing Script，BinderHierarchyUtility 被 BinderTag.HierarchyPath 运行时调用。**Why:** 未来 Odin 程序集拆分（A2/F19）必须按类型逐一定归属，不能整目录切；SDG 子树 3616 行零守卫才是真问题。**How to apply:** 重估 A2 时先核 Binder 家族运行时消费者，再设计切分边界。
- [2026-12-06 09:55:39] [2026-12-06] 用户裁决：EventModule 类型精确匹配（注册表按参数实例运行期类型建键、泛型订阅按 typeof(T)、发布派生实例不命中基类订阅）是设计契约而非缺陷——RAM 清单 A3 走文档化路径（event-module.md「类型精确匹配契约」小节 + aesir-events 技能坑位 4 + dispatch-semantics.md），不实现多态分发（基类链回退会破坏 0.35.0 分发零排序设计）。**Why:** 防止后续会话把「基类订阅收不到派生发布」当 bug 修；基类委托接收的替代路径是非泛型 AddListener（传派生实例模板）。**How to apply:** 若确需多态分发须另立提案经用户裁决，勿直接改分发语义。
- [2026-12-06 10:49:50] [2026-12-06] 用户裁决（A2 重做）：SDG 反射分析层（19 文件、玩家包实占 3102 行）逐类型分析确认**零运行时消费者**——它是「反射→文档签名文本」渲染层，框架运行时基调零反射、IL2CPP stripping 下也不可靠——整体迁入仅编辑器的 `Runestone.AesirModules.Editor.OdinInspector`；`SummaryAttribute` / `ReferenceLinkURLAttribute` 是标注在用户运行时代码上的元数据，必须留全平台的 `Runestone.AesirModules.OdinInspector`，否则用户无条件标注会让玩家构建失败。Binder 的组件骨架（`BinderAssistant` / `BinderTag` / `BinderInfo` / 路径工具 / 基类特性 / 枚举）留运行时程序集（用户预制体不 Missing Script），编辑器工具链（代码生成器、编辑器设置、AttributeProcessor、Drawer、DidReloadScripts 回调）在编辑器 Odin 程序集；复用既有 `Editor.OdinInspector`，不新建程序集。Why: 清单原修法整目录 editor-only 化会破坏功能，本轮按类型逐一定归属解决；「Binder 整体 Odin 门控」是 2026-11-19 裁决的现行契约，未改。How to apply: 后续 Odin 程序集调整勿把两个标注特性或 Binder 组件骨架 editor-only 化；文档反射 API 仅编辑器可用是已声明的破坏性变更（CHANGELOG 已记），运行时代码需改用编辑器 API 或自有反射。
- [2026-12-06 19:26:53] Script Doc Generator 会剥离 `<inheritdoc/>`：`SourceSummaryParser` → `SourceScanner.StripXmlTags` 的「移除其他 XML 标签」把该标签剥成空 summary，且 SDG 无任何继承回退逻辑（全仓 grep inheritdoc 只命中 SDG 自己的一处自用）。实测证据：`docs/architecture/scripting-api/Runestone/AesirArchitecture/CountdownTimer.md` 第 69–70 行的 `Advance` / `Rearm`（源码写 `<inheritdoc />`）摘要列为 `—`。**Why:** 任何用 `<inheritdoc/>` 收敛接口↔实现文档的改动都会让文档站 API 页对应成员摘要变空——2026-12-06 的 streamline-raa-runtime-comments 实施前据此改写了方案并交用户裁决（接受、暂不同步重生成）。**How to apply:** 提议 inheritdoc 前先说明文档站影响并让用户裁决；"成员无 summary 时回退到接口/基类文案"属 RAM 的 SDG 功能变更，须另立提案，不在本包注释精简范围内。
- [2026-12-06 19:26:53] 门禁在编辑器常驻时的可执行通道：编译预热用 `tuanjie command editor compile`（等编译完成并返回 console 诊断，含 errors/warnings 计数）；EditMode 用 `tuanjie command eval-editor --stdin` 同步 TestRunnerApi（详见 2026-12-06 10:09 条）；读告警用 `tuanjie command console --action get --level warning --format json`。判定「本项目编辑器是否在运行」必须用 `lsof Temp/UnityLockfile`。**Why:** batchmode 会与已打开的同项目编辑器双开失败；2026-12-06 实测 `ps aux | grep Unity` 只显示 RTT 项目的 Unity，是 `lsof` 才查出本项目 PID 92260 仍持有锁文件（ps grep 项目名不可靠）。**How to apply:** 跑门禁前先 `lsof Temp/UnityLockfile` 判占用，占用则走 Bridge 通道（编译 / EditMode 均可，PlayMode 仍须 batchmode）。
- [2026-12-07 16:22:34] 2026-12-07 Aesir-Notebook 的 docs/decisions/ 从叙事体改为标准 ADR 格式：原 7 篇（architecture-core.md / modules.md / di-decision.md / event-roadmap.md / event-module-simplification.md / remove-attribute-subscription.md / index.md）重写为 adr-001~adr-016 + index（749→643 行），旧 6 文件名已删。每篇骨架＝背景/决策/备选方案与否决理由/后果 + 状态/日期/相关；状态 14 Accepted、ADR-007 Deferred(MVVM)、ADR-015 Superseded(旧 Event 双注册表)。旧→新映射与 28 处跨文件引用修复已落盘；要查映射看 docs/decisions/index.md 与根 zensical.toml nav，勿再引用旧文件名。流程背景：用户裁决「文档精简豁免」不走 OpenSpec，并授权把 branch-publishing.md 旧双仓拓扑（CNB 主仓）按 2026-11-23 反转重写。
- [2026-12-08 11:02:34] openspec/ 整目录在 .gitignore:157 被忽略（`git ls-files openspec/` 仅 1 个文件）：tasks.md 勾选与变更提案目录都不进 Git，TJSpec 仪表盘数据只在本地。**Why:** CODELY.md 目录结构里列了 `openspec/` 却没标注 gitignored，汇报「任务已勾选/提案已归档」时容易误以为会随提交推送出去。**How to apply:** 勾选 tasks.md 后不要把它算进提交范围（`git add` 会静默失败/无效果）；向用户汇报进度时说明这是本地仪表盘状态。

### Reference
- [2026-11-27 10:53:44] →docs-site-and-credits#private-notebook: 私有笔记仓 Aesir-Notebook/（gitignored，远端 Aesir-Docs）独立 zensical --strict 门禁，分区 standards/decisions/lessons/engineering；无归档区过时直接删（git 追溯）、文件名 ASCII slug、提交 `docs:` 中文单行主题。

- [2026-11-27 10:55:32] →docs-site-and-credits#public-site: 产品站并入主仓 docs/+zensical.toml+docs.yml（zen 0.1.1 --strict），线上 yuumixcode.github.io/AesirFramework/，旧仓跳转壳；docs/architecture/ 与 docs/modules/ 路径不可动（SDG+documentationUrl 依赖）；约定权威源 tools/docs-site/README.md，API 页重生成脚本 .codely-cli/memory/docs-site-rebuild-api-nav.py。



- [2026-11-27 10:54:33] →workflows-and-env#local-skills: .codely-cli/skills/ 已入库（sync-samples/aesir-version-sync/code-review-unity 等，aesir-framework/boot-scene 已迁 AesirFrameworkGame 扩展）；用户级权威 ~/.codely-cli/skills/，~/.agents/skills/ 优先级更高会遮蔽同名副本，移动后须删旧副本；归档在 .codely-cli/memory/archive/。


- [2026-11-27 10:54:38] →release-and-commits#build-unitypackage: .github/scripts/build_unitypackage.py 纯 Python 禁用第三方 CLI（实测产出重复 GUID/全零 meta/丢文件夹条目）；跳过 ~ 后缀与 . 开头目录、排除内置包源、无 Odin 铁律（ODIN_INSPECTOR defineConstraints 原样保留）。

- [2026-11-27 10:54:44] →workflows-and-env#web-source-reliability: 联网来源可靠性索引在 .codely-cli/memory/web-source-reliability.md：本机实测可用/不可用的中文 AI 资讯与官方 changelog、抓取受阻（阿里云公告/developer.unity.cn 脚本渲染、gamelook 502、api.github.com 未认证限流）；日期检索不可靠，先查官方 changelog 与 arXiv abs。

- [2026-11-27 10:54:51] →workflows-and-env#memory-arch-legacy: 旧「主索引+分块」架构（2026-11-20，7 主题块+INDEX.md 分派；version-release/testing/unity-tooling/odin-migration/ui-instantiation/framework-core/external-workflow）——已被本次 topics/ 三层结构取代，块仍在 .codely-cli/memory/ 仅作历史留档。

- [2026-11-27 10:55:00] →design-principles#save-vs-es3: 保存模块对标 Easy Save 3（已装源码 3.5.27）分析结论与三项增强决策见 .codely-cli/memory/save-module.md；openspec enhance-save-module（批量原子会话/LoadOrDefault/GetTimestamp）12/12 已实施门禁全绿，用户裁决暂不归档；归档状态以 openspec 为准。

- [2026-11-27 10:49:01] 归档分布说明：冷数据层在 .codely-cli/memory/topics/（5 文件/36 条逐字原文+原时间戳+锚点）。slug→主题域映射：design-principles=框架裁决/编码规范/模块设计(7)、unity-tooling=引擎身份/编辑器与batchmode踩坑(7)、release-and-commits=发版/双仓/提交纪律(10)、docs-site-and-credits=文档站/笔记仓/致谢/内容组织(6)、workflows-and-env=规格先行/TJSpec/本机技能脚本/联网源/记忆沿革(6)。主文档 →slug#锚点 摘要指向全文；热数据压缩版原文同样在 topic。

## Codely Added Memories

- 当前项目默认使用中文与用户交流；除非用户明确要求其他语言，否则请用中文回答。

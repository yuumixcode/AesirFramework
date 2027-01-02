## Codely Structured Memories





### User
- [2026-10-17 11:11:13] [user] yuumixcode（Runestone），Aesir 框架作者；本仓维护 RAA + RAM 两个包（Aesir Inspector 已迁出独立仓）。中文交流：注释/文档中文、标识符英文、git commit message 中文。

### Feedback
- [2026-11-27 10:49:19] →design-principles#framework-positioning: 框架定位最高裁决——独立游戏精简+渐进式，RAA 极简第一/RAM 功能优先，核心默认 Quick 档（不建接口、不只读包装、直接持具体类、Register* 注册实现类型），Model=底层数据源非 UI 附属。

- [2026-08-15 22:20:13] [feedback] **极简原则**：低概率问题、或由不推荐写法导致的问题，一律用文档约定杜绝，**不加防御性代码兜底**；异常不吞噬（fail-fast）；不做初始化回滚、不做自愈轮询。加任何"保护措施"前先问：防的问题概率多高？是否用户写错代码？隐性代价是什么？
- [2026-09-29 13:39:03] [feedback] **跨包命名三分法**（其余命名规则见正文「开发规范」）：跨包共用实现/框架级工件 → `Aesir` + 语义名不带包名段（`AesirMonoBehaviour` / `MiniEvent`）；两包各有一份同类角色 → 完整包名 `AesirArchitecture` / `AesirModules` + 语义名；单包自有且无对照 → 现状。
- [2026-11-27 10:49:23] →design-principles#logging: 日志前缀加粗带色、禁连续两个带色前缀，生产走 AesirArchitectureDebug/AesirModulesDebug 门面；三处例外勿改（Bootstrap 零引用程序集/Samples/Tests）。



- [2026-11-27 10:49:32] →unity-tooling#unity-lts-not-tuanjie: 铁律：本项目只能 Unity 2022.3.62f3c1（f 版），禁 Tuanjie 打开；识别标志 t 后缀/m_TuanjieEditorVersion/-t1 包/yousandi tag，被改写须 git checkout 回退到 LTS 基线。

- [2026-11-27 10:49:39] →unity-tooling#trash-not-rm: 铁律：删除一律 mv 到 ~/.Trash，禁 rm -rf；osascript 让 Finder 删会重写 .DS_Store 致洁净门禁假红，mv 无此问题。


- [2026-11-27 10:49:48] →design-principles#asset-no-type-prefix: 资产文件名不加 scn_/pref_ 类型前缀——后缀 .unity/.prefab/.png 已承载类型信息、文件名自带语义；生成资产/改 aesir-project-structure 等技能时一律不加。

- [2026-11-27 10:49:55] →release-and-commits#tag-immutable: 铁律：版本 tag 推出即不可变，禁连续推同名 tag（CI 按 tag commit 生成 Release，重推破坏幂等）；任何补丁更新必须 bump patch 走完整发版，禁 git push -f refs/tags/v旧版本。

- [2026-11-27 10:50:13] →unity-tooling#no-tuanjie-open: 重开编辑器用 open -n -a "<Unity.app>" --args -projectPath <path>（不带 -n 会转发到已运行实例），起前查 Temp/UnityLockfile；batchmode 用 Unity.app 二进制，禁 tuanjie open/test（走 Tuanjie.app 路径 ENOENT、Bridge 连不上）。


- [2026-11-27 10:50:24] →design-principles#api-minimal-not-one-path: 极简不等于消灭能力——删公开 API 前先列「谁没这条路就干不了活」（如外部解绑拿不到句柄，故保留 RemoveListener(obj)+新增 RemoveListener<T>(obj)），拿不准用 ask_user。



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

- [2026-12-07 15:43:41] 2026-12-07 用户裁决（取代 2026-11 的「接口承载完整契约文档」）：注释原则为「非必要不注释，代码本身即文档」。用户原话举例 `bool Initialized` 一眼可知，不需要「是否已初始化」注释。只写三类——签名看不出的契约（异常/不变量/顺序/副作用）、非显然的取舍与代价（性能、为何不换写法）、易踩边界（跨域残留、反射耦合、宏导致的构建差异）；不写签名直译、`<param>`/`<returns>` 参数名转述、语言已保证的事实、"常见场景/典型用法"教程段、设计历史。口径落在 `CodeStyle/AesirCodeStyle.cs` 的 ArchitectureModules 段。**Why:** 复述型注释让真正重要的契约淹没在噪声里，且与实现漂移后只剩误导。**How to apply:** 写 RAA/RAM 代码或 review 时按此裁；代价是文档站 API 页会因删 summary 显示 `—`（用户知晓并接受取舍）。
- [2026-12-07 15:43:50] 2026-12-07 实测坑：`~/Library/Logs/Tuanjie/Editor.log` 是**最后打开的那个项目**的日志（本次读到的是 TileTheWay，不是当前工程），grep 它判断当前工程编译结果会得出错误结论。判当前工程编译只能看 Bridge 自带的 console 捕获：`tuanjie cmd editor compile --console-mode full --format json`（`data.console.entries` / `errors` / `warnings`）。另：增量 `compile` 的 warning 计数随重编译的程序集数变化（本项目会 8 ↔ 16 抖动，全是既有 `AesirTimer.cs` CS0108 重复计），要拿权威全量诊断必须加 `--clear-cache`。
- [2026-12-07 16:22:40] 2026-12-07 zensical 坑：页内显式锚点 `{#ai}` 前必须有空格（`## 标题 {#ai}`），紧贴标题（`## 标题{#ai}`）时 attr_list 不解析，`zensical build --strict` 报 "anchor does not exist" 但只给行号不点名根因。另：Markdown 表格化后原 `### 标题 {#b2}` 变成表格行，其 `[B2](#b2)` 锚点引用会失效——改指向仍存在的章节锚点（如 `#ai`）并保留项号文字。Why: RAM 优化清单 12-06 精简时踩此坑，strict 门禁连报两处断链。**How to apply:** 写/精简 Zensical 文档时锚点前留一个空格，删/表格化带锚点的标题后 grep 全仓 `[...](#锚点)` 引用同步修；本仓站点门禁＝`cd Aesir-Notebook && zensical build --strict`（0 issue 才算过）。
- [2026-12-14 01:28:09] [2026-12-29 更正] 本机 batchmode 全量测试 exit 132（栈溢出）的真因是 `SceneModule.SceneUnloadedEvent => SceneUnloadedEvent` 属性自递归（0.39.0 引入，0.39.2 修复），**不是** Test Framework 1.1.33 的框架层环境问题——2026-12-14 那版结论是误判。修复后全量两平台均跑通（EditMode 981 / 977 pass / 4 skip，PlayMode 47/47）。0.39.0 之前记录的同类 exit 132 是否同因未核实。**`-testFilter` 语法**：裸类名管道分隔 `-testFilter 'ClassA|ClassB|ClassC'` 可用，`FullyQualifiedName~X|Y` 形式返回 total=0。Why: 当时把递归溢出归给框架，导致 0.39.0 在全量未通过的情况下带着崩溃缺陷发版。How to apply: 再遇 exit 132，读 `~/Library/Logs/DiagnosticReports/Unity-<时间>.ips` 确认是否递归溢出（`Thread stack size exceeded due to excessive recursion`），再按类、按用例二分定位到具体代码；日志尾部的 LogError 可能是用例的预期输出，不能当崩溃点；全量没跑通就不算过门禁，不得以框架问题为由勾选归档。
- [2026-12-14 09:21:42] [2026-12-14] 本仓测试门禁纪律（scope-tests-to-touched-modules 变更落地，已写入 CODELY.md `## 测试规范 → 按改动范围选跑`）：日常迭代只跑本次触及的程序集 / 模块，未修改内容的模块不跑其测试；三条连带升级不许省——① 改 RAA 核心（`AbstractContext`/`ObservableValue`/可观察集合/`MiniEvent`/`AesirTimer`/`AesirPlayerLoop`）→ RAM 全模块重跑；② 改 asmdef / `Tests/` 共享夹具 / 全局脚本宏 / 静态状态重置 → 全量；③ 改公开 API 签名 → 该包全部程序集。相关性判不准按全量；**发版前必跑一次全量**（历史基线即发版留档）。非编译输入的纯文档补丁（如只改 CODELY.md）不在三条边界内时不跑测试。**执行通道遵循用户裁决**：非必要不跑 batch mode，EditMode 在引擎内用 TestRunnerApi 跑即可；PlayMode 在编辑器内跑不了就如实标注"未跑"，不要为跑测试关掉编辑器改 batchmode，除非用户主动要求。Why: 无差别全跑把发版成本平摊到每次小改；但发版那次全量不可省。How to apply: 每次要跑测试先按这四条判范围，别默认全量也别默认 batchmode。

### Project
- [2026-11-27 10:52:06] →design-principles#third-party-integration: 融合第三方付费插件（如 Game Event Hub 进 RAM EventModule）须换全部命名（Aesir 体系）+换代码风格（中文 XML 注释+标识符英文）+禁 1:1 复刻，只提设计思路重实现——版权合规风险，产出必须是 Aesir 自有风格。

- [2026-11-27 10:52:13] →design-principles#no-attribute-subscription: RAM EventModule 已破坏性移除 [AesirListener] 特性反射订阅，只留 AddListener<T>(subscriber,callback)→AutoRemoveListenerHandle（特性订阅无独占能力却付 ~50µs/对象反射+O(n) 退订）；保留 RemoveListener(obj)+新增 RemoveListener<T>(obj) 供无句柄外部解绑；勿恢复特性订阅。



- [2026-11-27 10:52:27] →release-and-commits#dual-repo-reversal: 双仓反转：GitHub=开发主仓（origin SSH），CNB=下载仓（cnb remote 零提交，sync-to-cnb.yml force 写 main/包分支/tags），因 CNB AI Issue/PR 效果差；PR 在 GitHub 正常 Merge，CNB 修复分支经 web_trigger 按钮反推；tag 不可变（PR #7）。

- [2026-11-27 10:52:34] →workflows-and-env#tjspec-workflow: 「走 TJSpec 工作流」=openspec 提案+进度仪表盘，本项目与 RTT 已装；macOS 无 pwsh 直接用 node .../openspec.js（非 bin/*.ps1）；SessionStart 装配 spawn powershell.exe 静默失败→手工 cp schemas/gamespec-*（勿跑 bootstrap 会改 config）；capability 路径必须扁平单层否则仪表盘不可见。













- [2026-12-06 09:55:39] [2026-12-06] 用户裁决：EventModule 类型精确匹配（注册表按参数实例运行期类型建键、泛型订阅按 typeof(T)、发布派生实例不命中基类订阅）是设计契约而非缺陷——RAM 清单 A3 走文档化路径（event-module.md「类型精确匹配契约」小节 + aesir-events 技能坑位 4 + dispatch-semantics.md），不实现多态分发（基类链回退会破坏 0.35.0 分发零排序设计）。**Why:** 防止后续会话把「基类订阅收不到派生发布」当 bug 修；基类委托接收的替代路径是非泛型 AddListener（传派生实例模板）。**How to apply:** 若确需多态分发须另立提案经用户裁决，勿直接改分发语义。
- [2026-12-06 10:49:50] [2026-12-06] 用户裁决（A2 重做）：SDG 反射分析层（19 文件、玩家包实占 3102 行）逐类型分析确认**零运行时消费者**——它是「反射→文档签名文本」渲染层，框架运行时基调零反射、IL2CPP stripping 下也不可靠——整体迁入仅编辑器的 `Runestone.AesirModules.Editor.OdinInspector`；`SummaryAttribute` / `ReferenceLinkURLAttribute` 是标注在用户运行时代码上的元数据，必须留全平台的 `Runestone.AesirModules.OdinInspector`，否则用户无条件标注会让玩家构建失败。Binder 的组件骨架（`BinderAssistant` / `BinderTag` / `BinderInfo` / 路径工具 / 基类特性 / 枚举）留运行时程序集（用户预制体不 Missing Script），编辑器工具链（代码生成器、编辑器设置、AttributeProcessor、Drawer、DidReloadScripts 回调）在编辑器 Odin 程序集；复用既有 `Editor.OdinInspector`，不新建程序集。Why: 清单原修法整目录 editor-only 化会破坏功能，本轮按类型逐一定归属解决；「Binder 整体 Odin 门控」是 2026-11-19 裁决的现行契约，未改。How to apply: 后续 Odin 程序集调整勿把两个标注特性或 Binder 组件骨架 editor-only 化；文档反射 API 仅编辑器可用是已声明的破坏性变更（CHANGELOG 已记），运行时代码需改用编辑器 API 或自有反射。
- [2026-12-06 19:26:53] Script Doc Generator 会剥离 `<inheritdoc/>`：`SourceSummaryParser` → `SourceScanner.StripXmlTags` 的「移除其他 XML 标签」把该标签剥成空 summary，且 SDG 无任何继承回退逻辑（全仓 grep inheritdoc 只命中 SDG 自己的一处自用）。实测证据：`docs/architecture/scripting-api/Runestone/AesirArchitecture/CountdownTimer.md` 第 69–70 行的 `Advance` / `Rearm`（源码写 `<inheritdoc />`）摘要列为 `—`。**Why:** 任何用 `<inheritdoc/>` 收敛接口↔实现文档的改动都会让文档站 API 页对应成员摘要变空——2026-12-06 的 streamline-raa-runtime-comments 实施前据此改写了方案并交用户裁决（接受、暂不同步重生成）。**How to apply:** 提议 inheritdoc 前先说明文档站影响并让用户裁决；"成员无 summary 时回退到接口/基类文案"属 RAM 的 SDG 功能变更，须另立提案，不在本包注释精简范围内。
- [2026-12-06 19:26:53] 门禁在编辑器常驻时的可执行通道：编译预热用 `tuanjie command editor compile`（等编译完成并返回 console 诊断，含 errors/warnings 计数）；EditMode 用 `tuanjie command eval-editor --stdin` 同步 TestRunnerApi（详见 2026-12-06 10:09 条）；读告警用 `tuanjie command console --action get --level warning --format json`。判定「本项目编辑器是否在运行」必须用 `lsof Temp/UnityLockfile`。**Why:** batchmode 会与已打开的同项目编辑器双开失败；2026-12-06 实测 `ps aux | grep Unity` 只显示 RTT 项目的 Unity，是 `lsof` 才查出本项目 PID 92260 仍持有锁文件（ps grep 项目名不可靠）。**How to apply:** 跑门禁前先 `lsof Temp/UnityLockfile` 判占用，占用则走 Bridge 通道（编译 / EditMode 均可，PlayMode 仍须 batchmode）。
- [2026-12-07 16:22:34] 2026-12-07 Aesir-Notebook 的 docs/decisions/ 从叙事体改为标准 ADR 格式：原 7 篇（architecture-core.md / modules.md / di-decision.md / event-roadmap.md / event-module-simplification.md / remove-attribute-subscription.md / index.md）重写为 adr-001~adr-016 + index（749→643 行），旧 6 文件名已删。每篇骨架＝背景/决策/备选方案与否决理由/后果 + 状态/日期/相关；状态 14 Accepted、ADR-007 Deferred(MVVM)、ADR-015 Superseded(旧 Event 双注册表)。旧→新映射与 28 处跨文件引用修复已落盘；要查映射看 docs/decisions/index.md 与根 zensical.toml nav，勿再引用旧文件名。流程背景：用户裁决「文档精简豁免」不走 OpenSpec，并授权把 branch-publishing.md 旧双仓拓扑（CNB 主仓）按 2026-11-23 反转重写。
- [2026-12-08 11:02:34] openspec/ 整目录在 .gitignore:157 被忽略（`git ls-files openspec/` 仅 1 个文件）：tasks.md 勾选与变更提案目录都不进 Git，TJSpec 仪表盘数据只在本地。**Why:** CODELY.md 目录结构里列了 `openspec/` 却没标注 gitignored，汇报「任务已勾选/提案已归档」时容易误以为会随提交推送出去。**How to apply:** 勾选 tasks.md 后不要把它算进提交范围（`git add` 会静默失败/无效果）；向用户汇报进度时说明这是本地仪表盘状态。
- [2026-12-14 00:06:28] [2026-12-14] 更新 AesirFrameworkGame 技能扩展以对齐包变更属文档维护（不必另立 openspec），且必须以实测代码为准而非照抄 openspec 提案——提案常只部分落地（事件迁 RAA：A 组命名空间/目录已落地，B 组 IEventBus / .Service / SetService 在代码里全不存在）。Why: 照提案写会教用户尚不存在的 API；纯技能文档不属游戏实质面。How to apply: 写技能前先 grep 包源码确认类型/命名空间/菜单真实存在；若版本号取自 design 提案（如"0.39.0 起归 RAA"）需提示用户确认是否已发版。
- [2026-12-14 01:06:56] [2026-12-14] PR #8（事件模块迁入 RAA）按评审结论砍掉了整模块服务接口：五个门面接口 IEventBus / ISceneService / IAudioService / IUIService / ISaveService 连同各自的 Service / SetService / 默认适配器全部删除，静态 API 恢复为直接实现，InvokeEvent 模块缺席改为按「模块缺失期」记一条错误日志、不抛异常。原本地变更 openspec/changes/move-events-to-raa-and-service-interfaces 的 tasks.md（仅 2/42 勾选）与 design.md 是未同步评审结论的旧稿，其 2.5 / 6.x / 7.1 写的接口化任务在代码里并不存在；**该变更目录已于 2026-12-14 按用户裁决整体删除**（未被 git 跟踪，无 git 产物），不再保留规划稿与规格 delta，也不向主 specs 同步。Why: 我按本地 tasks 勾选数判断该变更未完成并停下 ask_user，从 gh pr view 8 的描述才查到真相；只看本地规划稿会得出错误结论。How to apply: 判断事件迁移的落地状态以远端已合并 PR #8 与两包 CHANGELOG [Unreleased] 为准，不要实现那些服务接口，也不要因旧稿勾选数低就认为工作没落地。

- [2026-12-14 00:41:59] [2026-12-14] AI 编码口径裁决：Aesir 技能与模板改为 MVP 首推、MVC 降备选（人手写 / 纯透传面板可选），框架定位进一步向「AI 新时代的精简框架」收拢。Why: AI 在 MonoViewController<T>/AesirViewController<T> 里随时可 GetModel，最省事路径就是把业务判断糊进 UI 回调；被动 View 继承 AesirMonoBehaviour（空壳、只选序列化后端）编译期拿不到 Model，能堵死该退化路径。人写 MVC 少一个类，AI 写 MVP 边界更稳。How to apply: 写/改 Aesir 面板模板默认 MVP Quick——View=AesirMonoBehaviour（保留 SetXxx 机械赋值，不破坏被动）、Presenter=纯 C# IPresenter<T>；刷新是**推荐订阅可观察源并在 Dispose() 退订**，`ObservableValue<T>` 只是框架默认示例，用户装了 R3 / ObservableCollections 等上游包时同类流等价——不写"必须"、不绑定具体库（用户明确纠正）。Standard 档同样推荐订阅只读接口（不破坏"只读暴露 + 写方法"约束）；Strict 档保持 `ExecuteQuery` 拉取 + 显式推送，因订阅会让 Presenter 直接持有 Model 可观察对象、破坏 CQRS 严格区分。AesirViewController<T> 仅作 MVC 备选基类，禁止当 Presenter 或被动 View 基类（它会重新授予 IView+IController 能力）；MVVM 暂不提供的裁决不变。

- [2026-12-14 00:35:46] [2026-12-14] AesirFrameworkGame 扩展已改名为 RunestoneGameStudio（中文名「符文石游戏工作室」），v2.0.0，目录 `.codely-cli/extensions/RunestoneGameStudio/`；升级为任意 Unity 工程可装的通用扩展，14 技能 = 13 个 aesir-* + 通用 odin-inspector，hook 分级门禁：未检测到 AesirFramework 时 13 个 aesir-* 禁用、只放行 odin-inspector。Why: 扩展不再只含 Aesir 框架内容，需让普通 Unity 工程也能用通用技能。How to apply: 后续引用扩展路径/技能数/门禁口径一律用新名；历史 CHANGELOG、发版证据、私有笔记仓与已归档 OpenSpec 里的旧名保留原文。
- [2026-12-14 00:37:32] [2026-12-14] 包／扩展安装线路顺序改为 **GitHub 优先、CNB 兜底**：先试 GitHub Git URL，连不上或获取不到再走 CNB 国内直连。Why: 用户裁决，取代此前"CNB 优先、GitHub 兜底"口径（GitHub 仍是开发主仓，CNB 仍是国内下载仓，这条只改获取顺序）。How to apply: SessionStart hook 注入、三处线路表格、两包 TuanjieCowork~/README.md 的稀疏克隆段落、扩展门面文档、aesir-version-sync 与产品站安装说明一律 GitHub 在前；历史 CHANGELOG、发版证据与已归档 OpenSpec 里的旧口径保留原文。
- [2026-12-14 00:50:16] [2026-12-14] SessionStart 注入的 [TJSpec 流程状态] 是旧快照，不能据此判断变更是否活跃：本次注入称 mvp-first-ai-templates 活跃 14/14，实际已在 00:43 被 openspec archive 移入 openspec/changes/archive/2026-12-14-mvp-first-ai-templates，按注入路径访问直接扑空。判断变更状态一律以磁盘为准（ls openspec/changes/ 与 openspec/changes/archive/）。用户裁决「并入该变更」但变更已归档时，直接在归档目录的 proposal/design/tasks.md 补留痕（本次补任务 7 并把「示例 Non-Goal」改为「并入任务 7」）；openspec 本地 gitignored 不进提交。Why: 照注入找变更会误以为要新建提案或误判豁免。How to apply: 任何涉及 openspec 变更的任务先核两个目录再动手。
- [2026-12-14 00:50:30] [2026-12-14] 根 CODELY.md「六档渐进示例」表的 MVP 行已与最新 samples 脱节，不可当作当前事实：MVP-1 快捷/View 列仍写「纯 MonoBehaviour，零接口」、读写路径列仍写「Presenter 直写并推送」，而 2026-12-14 已把 Counter-Mvp-Quick View 改为 AesirMonoBehaviour、Presenter 改为订阅可观察源 + Dispose 退订；MVP-2 标准的 View 也改为 AesirMonoBehaviour + 订阅只读接口。表格未随本轮更新（本轮只改 samples + 归档变更工件），后续若要同步文档需改该表。Why: 该表是α形成的口径速查，照读会写出旧的基类与刷新路径。How to apply: 写/查 MVP 示例先读 Assets/Samples/AesirArchitecture/Counter-Mvp-* 实际代码或扩展 skills/aesir-tiers/references/mvp-*.md，CODELY.md 表仅作历史参考。
- [2026-12-14 01:28:19] 本机 openspec（gamespec-code 流）归档一个变更的可复用流程（2026-12-14 实测）：① 本机**无 pwsh**，包装器 `bin/openspec.ps1` 不可直接用，直接 node 调引擎 `node .codely-cli/extensions/TJSpec/runtime/openspec/node_modules/@fission-ai/openspec/bin/openspec.js <子命令>`（node v24 可用）；② 归档门禁：`status --change <name> --json` 确认 `isComplete:true`、tasks.md 全勾（提交类任务按裁决改写为「非勾选说明行」而非留空勾）；③ delta spec 必须先同步进主 spec：`instructions specs --change <name> --json` 取规则快照 → 新 capability 把 delta 的 ADDED requirements 去掉操作头、统一落进主 spec 的 `## Requirements`（Purpose 逐字复制）→ `validate --specs` 0 fail → 再 `archive`；④ `archive <name>` 交互式确认在此环境读不到 stdin 会报「requires confirmation」，须加 `--yes`；主 spec 已同步时输出「Specs already in sync; no files changed」；⑤ 该目录 gitignored，归档/勾选全不进提交。Why: 本仓 TJSpec CODELY.md 只给了包装器命令（pwsh），本机无 pwsh 会卡第一步；`--yes` 与手工同步主 spec 是实测才发现的必需步骤。How to apply: 归档前先核 openspec/changes/ 与 archive/ 两目录真实状态（SessionStart 注入的进度是旧快照），再按上述五步走，勿照抄包装器命令。

- [2026-12-14 01:37:47] [2026-12-14] 本机发版/推送三条实操经验：① 精确暂存多工作线脏工作树用 `git add -A -- ':(exclude)<本机配置路径>' ...`（pathspec 排除语法），比逐文件列举可靠；本次排除 `Packages/manifest.json` / `packages-lock.json` / `.codely-cli/settings.json` / `.codely-cli/memory.md`，验证用 `git status --short -- <这些路径>` 看是否仍为未暂存（` M`）。② CI 推送 main 后会回写一个 update-info.json commit（如 `6a0343a9 chore: 同步 update-info.json 到 v0.39.0 [skip ci]`）使本地落后；直接 `git rebase origin/main` 会被未暂存的本机配置挡住，正解＝`git stash push -m tmp -- <本机配置路径>` → rebase → `git stash pop`，保持 tag/HEAD 一致又不丢本机配置。③ CNB 侧验收：`git ls-remote cnb main` 与 `git ls-remote --tags cnb 'v<x.y.z>'` 可核验 force 同步与 tag；但 `curl -H 'Accept: application/json' https://api.cnb.cool/<owner>/<repo>/-/releases` 在本机返回 `errcode:16 未登录`（token 仅 code 权限、读不到 Release API），属已知限制——无法从本机核验 CNB Release 资产清单时，改看 GitHub Actions 的 Sync to CNB run 各 step 是否 success（含 Force push everything to CNB）并说明该限制，别据此判发版失败。用户裁决的发版提交口径：精确排除本机配置、scope-tests 类未完成变更推迟不归档。
- [2026-12-15 19:49:16] [2026-12-15] 跨引擎 `.scene` 测试实测：本次由最小 `.unity` 夹具复制的 `.scene`，在 Unity 2022.3.62f3c1 下 `LoadAssetAtPath<SceneAsset>` 返回 null；在 Tuanjie 2022.3.62t19 下会导入为真实 `SceneAsset`，可用于 GUID 自愈红绿回归。**Why:** 后续跨引擎测试须在标准 Unity 侧如实记 skip，并在隔离 Tuanjie 工程另取通过证据，不能把 skip 当成兼容性验证。
- [2026-12-15 19:59:35] [2026-12-15] 0.39.1 已发布并取代 0.39.0 成为当前基线：版本提交 f76d785b，tag v0.39.1=6dfbc287（CI update-info 回写），GitHub Release 五份资产齐全，GitHub/CNB 的 main、两包 latest 与 tag 一致；修复 RAM Addressables 可选程序集引用和 SceneAssetWrapper 的团结引擎 .scene GUID 自愈。Why: 后续会话应以此版本与发布状态为事实源；本轮用户明确要求不跑测试/构建门禁，不能声称本轮测试全绿。

### Reference
- [2026-11-27 10:53:44] →docs-site-and-credits#private-notebook: 私有笔记仓 Aesir-Notebook/（gitignored，远端 Aesir-Docs）独立 zensical --strict 门禁，分区 standards/decisions/lessons/engineering；无归档区过时直接删（git 追溯）、文件名 ASCII slug、提交 `docs:` 中文单行主题。

- [2026-11-27 10:55:32] →docs-site-and-credits#public-site: 产品站并入主仓 docs/+zensical.toml+docs.yml（zen 0.1.1 --strict），线上 yuumixcode.github.io/AesirFramework/，旧仓跳转壳；docs/architecture/ 与 docs/modules/ 路径不可动（SDG+documentationUrl 依赖）；约定权威源 tools/docs-site/README.md，API 页重生成脚本 .codely-cli/memory/docs-site-rebuild-api-nav.py。



- [2026-11-27 10:54:33] →workflows-and-env#local-skills: .codely-cli/skills/ 已入库（sync-samples/aesir-version-sync/code-review-unity 等，aesir-framework/boot-scene 已迁 AesirFrameworkGame 扩展）；用户级权威 ~/.codely-cli/skills/，~/.agents/skills/ 优先级更高会遮蔽同名副本，移动后须删旧副本；归档在 .codely-cli/memory/archive/。


- [2026-11-27 10:54:38] →release-and-commits#build-unitypackage: .github/scripts/build_unitypackage.py 纯 Python 禁用第三方 CLI（实测产出重复 GUID/全零 meta/丢文件夹条目）；跳过 ~ 后缀与 . 开头目录、排除内置包源、无 Odin 铁律（ODIN_INSPECTOR defineConstraints 原样保留）。

- [2026-11-27 10:54:44] →workflows-and-env#web-source-reliability: 联网来源可靠性索引在 .codely-cli/memory/web-source-reliability.md：本机实测可用/不可用的中文 AI 资讯与官方 changelog、抓取受阻（阿里云公告/developer.unity.cn 脚本渲染、gamelook 502、api.github.com 未认证限流）；日期检索不可靠，先查官方 changelog 与 arXiv abs。



- [2026-12-15 23:14:14] →design-principles#save-vs-es3: 保存模块对标 Easy Save 3（已装源码 3.5.27）分析结论与三项增强决策（批量原子会话/LoadOrDefault/GetTimestamp，已随 0.36.0 落地）见 .codely-cli/memory/save-module.md。


- [2026-11-27 10:49:01] 归档分布说明：冷数据层在 .codely-cli/memory/topics/（5 文件/36 条逐字原文+原时间戳+锚点）。slug→主题域映射：design-principles=框架裁决/编码规范/模块设计(7)、unity-tooling=引擎身份/编辑器与batchmode踩坑(7)、release-and-commits=发版/双仓/提交纪律(10)、docs-site-and-credits=文档站/笔记仓/致谢/内容组织(6)、workflows-and-env=规格先行/TJSpec/本机技能脚本/联网源/记忆沿革(6)。主文档 →slug#锚点 摘要指向全文；热数据压缩版原文同样在 topic。

## Codely Added Memories

- 当前项目默认使用中文与用户交流；除非用户明确要求其他语言，否则请用中文回答。

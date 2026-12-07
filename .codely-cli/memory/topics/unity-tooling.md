# unity-tooling — Unity 引擎身份、编辑器与 batchmode 工具链踩坑（非 Tuanjie、废纸篓、批处理、Bridge 缓存）

本文件是 `.codely-cli/memory.md` 主文档 `→unity-tooling#锚点` 摘要行的**冷数据层**：下列条目逐字保留原文（含原始时间戳、Why / How / 数据），主文档行首时间戳为迁移时间。

<a id="unity-lts-not-tuanjie"></a>
### [2026-11-18 03:56:05] 目标铁律（用户明确）（原 Feedback）

- [2026-11-18 03:56:05] [2026-11-18] **目标铁律（用户明确）**：AesirFramework 开发仓库是 **Unity 2022.3 最新 LTS**（`2022.3.62f3c1`，f 版），**不是 Tuanjie 引擎版本**。框架要支持 Unity 2022。禁止把项目仓库变成 Tuanjie 项目仓库。**识别标志**：ProjectVersion 的 `t` 后缀（`2022.3.62t18`）、`m_TuanjieEditorVersion` 字段、manifest 里 `-t1` 包（URP 14.2.0-t1 / timeline 1.8.13-t1）、`yousandi.cn` YAML tag、`packages.tuanjie.cn` 源、ProjectSettings 下 AutoStreamingSettings/TextureManagerSettings/ThreadInfoSettings.asset（tuanjie 专属）。本次发现工作区被 Tuanjie 引擎打开自动改写（bridge 1.0.92 / URP t1 / timeline t1 / t18 / yousandi tag），已全部 `git checkout --` 回退到 HEAD 的 Unity LTS 基线（bridge 1.0.91 / URP 14.0.12 / timeline 1.7.7 / f3c1）。**Why:** Tuanjie 定制包在 Unity LTS 上无法解析（batchmode 报 com.unity.timeline@1.8.13-t1 cannot be found），导致验证失败且污染仓库定位。

<a id="trash-not-rm"></a>
### [2026-11-23 18:51:46] 目标铁律（用户明确）（原 Feedback）

- [2026-11-23 18:51:46] [2026-11-18] **目标铁律（用户明确）：删除必须走废纸篓，保证可回退**。任何删除操作（文件/目录）都不能用 `rm`/`rm -rf` 直接永久删除，必须用可恢复到废纸篓的方式，确保误删可回退。**Why:** 本次无 Odin 编译验证中，`rm -rf Assets/Plugins/Sirenix` 误删了完整 Odin 插件（付费、gitignored、无备份），虽从本机其它项目的同版本 4.0.2.4 副本恢复，但差点造成不可逆损失。**How to apply:** ①所有删除改用废纸篓；②验证脚本里的 `rm -f` 日志删除也要改；③遇到嵌套/同名目录重命名，先确认目标不存在再 mv，不靠 rm 清理；④**macOS 首选 `mv <目标> ~/.Trash/<唯一名>`，而不是 `osascript ... Finder delete`**——2026-11-23 实测：osascript 让 Finder 执行删除时，Finder 会访问父目录并**重新写入 `.DS_Store`**（刚删掉立刻又出现，导致"目录洁净"类门禁反复报红，看着像删不掉）；mv 到 ~/.Trash 同样可回退且不惊动 Finder。删空目录用 osascript 无此问题（父目录不被写入）。

<a id="no-tuanjie-open"></a>
### [2026-11-23 15:25:30] AesirFramework 项目由 Unity 中国版 2022.（原 Feedback）

- [2026-11-23 15:25:30] [2026-11-23] AesirFramework 项目由 Unity 中国版 2022.3.62f3c1（/Applications/Unity/Hub/Editor/.../Unity.app）打开，绝不可用 `tuanjie open <project>` 重开——该命令会用 CLI 配置的团结引擎 Tuanjie.app（本机 2022.3.62t18，未装 Bridge）启动，占住同一项目目录且 Bridge 连不上。Why: 用户明确该框架要从 Unity 开始支持，不是团结引擎项目；`tuanjie` CLI 只应用作已开 Unity 编辑器的 Bridge 操作入口（status / command / exec_editor_script / read_console 等），其 open/test 子命令会用 Tuanjie.app 路径。How to apply: ①重开编辑器用 **`open -n -a "<Unity.app>" --args -projectPath <path>`**（2026-11-23 实证：`open -a` 不带 -n 会转发到同 bundle 的已运行实例——如 RTT——而不新开；nohup 直接起二进制会被 shell 工具的进程组清理杀掉；同版本 Unity **可以**同时开两个不同项目，RTT+AesirFramework 已并存实证）；②启动前检查 Temp/UnityLockfile 残留（被杀的实例会留下死锁文件使新实例自行退出），移走后再起；③batchmode 测试直接用 Unity.app 二进制 `-batchmode -nographics -projectPath <path> -testPlatform editmode|playmode -runTests -testResults <xml> -logFile <log>`，不要用 tuanjie test（它拼 Tuanjie.app 路径会 ENOENT）。

<a id="regex-backref-false-negative"></a>
### [2026-11-23 17:20:53] 自引用/反向引用正则扫描的静默假阴性坑（原 Feedback）

- [2026-11-23 17:20:53] [2026-11-23] 自引用/反向引用正则扫描的静默假阴性坑：BSD/GNU `grep -E` 与 ripgrep 默认引擎都**不支持反向引用**（`\1`/`\2`），写了不报错、静默返回空结果——0.35.0 发版审查时用它扫属性自引用（`X => X;` 无限递归）得出"零命中"假象，换 Python `re`（支持反向引用）才扫出 6 处爆栈级损坏。**Why:** 扫描类安检得出空结果时，必须先确认引擎支持所用语法，否则"没扫到"≠"不存在"。**How to apply:** 需要反向引用的扫描一律用 Python re / grep -P（macOS BSD grep 无 -P）；配套手法：审查大批"格式化"改动用剥离注释+空白归一的 token 级 HEAD 比对逐文件过一遍，能拦下混入的语义损坏（本次 8 处：6 自引用 + 2 误删 [SerializeField]）。

<a id="batchmode-executemethod"></a>
### [2026-11-23 19:45:43] Unity batchmode -executeMethod 驱动（原 Feedback）

- [2026-11-23 19:45:43] [2026-11-23] Unity batchmode `-executeMethod` 驱动 Play 流程的陷阱：进入 Play 的域重载会清空 executeMethod 侧静态状态与 `EditorApplication.update` 订阅 → headless 下无人驱动流程、无人 Exit，永久空转。表象极易误判为导入死锁：CPU 300%+ 是 headless 无帧率上限的正常表现、-logFile 缓冲不 flush 导致日志停在启动早期线、Library DB 长时间不更新也可能是长事务。**诊断手法：macOS `sample <pid> 3 -f out.txt` 抓调用栈**——主线程在 `NoGraphicsMain→TickTimer→PlayerLoop→BehaviourManager::CommonUpdate` = 主循环正常空转（非死锁）。**正确做法**：API 可在 EditMode 真执行时用 EditMode 同步验证（open scene → 反射调组件方法 → 断言 → Exit）；Play 专属行为交给 PlayMode 测试；确需 editor 侧跨 Play 驱动则 `[InitializeOnLoadMethod]` 重订阅 + SessionState 持久化状态。另：无显示环境（锁屏/远程，CoreGraphics no active displays）GUI 编辑器会卡模态窗口 CPU 0%，batchmode 加 -nographics 规避图形初始化问题。

<a id="test-unity-only"></a>
### [2026-11-23 20:06:23] 测试铁律：AesirFramework 跑测试严禁用团结引擎（原 Feedback）

- [2026-11-23 20:06:23] **测试铁律：AesirFramework 跑测试严禁用团结引擎（Tuanjie）版本**，只能用 Unity 编辑器版本（Unity 中国版 2022.3.62f3c1 LTS，f 版）。**Why:** AF 框架基于 Unity 编辑器版本而非团结引擎构建；团结引擎是另一套引擎（本机 2022.3.62t18），其定制包（URP t1 / timeline 1.8.13-t1）在 Unity LTS 上无法解析，用 `tuanjie test` 走 Tuanjie.app 路径会 ENOENT / 验证失败并污染仓库定位。**How to apply:** batchmode 测试直接用 Unity.app 二进制 `-batchmode -nographics -projectPath <path> -testPlatform editmode|playmode -runTests -testResults <xml> -logFile <log>`，绝不用 `tuanjie test`/`tuanjie open` 跑本项目；与 2026-11-18「目标铁律：Unity 2022.3 LTS 非团结引擎」一脉相承，此处专就测试执行收口。

<a id="bridge-missing-meta"></a>
### [2026-11-23 15:05:40] Bridge 包 cn.tuanjie.codely.bridge@（原 Project）

- [2026-11-23 15:05:40] [2026-11-23] Bridge 包 cn.tuanjie.codely.bridge@1.0.93 的 ChangeLogs/ 目录及内部 .md 缺 .meta（打包缺陷）：batchmode 全量 EditMode 时每次 AssetDatabase.Refresh 报 "has no meta file, but it's in an immutable folder"，LogAssert 连带打红 9 个无关用例（ScriptDocGeneratorApiTests ×8 + ResourcesLoadAssetSemanticsTests ×1），其余用例全绿。修法：给 Library/PackageCache/cn.tuanjie.codely.bridge@1.0.93/ 补 ChangeLogs.meta（folderAsset: yes）与 md 的 TextScriptImporter meta（本地 gitignored 缓存，包重解析会还原、需重补）。Why: 失败表象与被测代码无关，极易误判为重构引入回归。How to apply: 门禁出现 immutable folder 错误先 grep 报错资产路径，属 Bridge 包则补缓存 meta 再重跑，不改测试。


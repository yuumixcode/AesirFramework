# Changelog / 变更日志

> **本文件为 monorepo 聚合视图**——同时记录两个子包（Aesir Architecture / Aesir Modules）的版本变更。每个条目标注 `[architecture]` / `[modules]` 归属。
>
> 各自子包的**详细历史**（含 0.4.0 之前的版本）见：
> - Aesir Architecture: [`Assets/Runestone/AesirArchitecture/CHANGELOG.md`](./Assets/Runestone/AesirArchitecture/CHANGELOG.md)
> - Aesir Modules: [`Assets/Runestone/AesirModules/CHANGELOG.md`](./Assets/Runestone/AesirModules/CHANGELOG.md)
>
> Aesir Inspector 已迁移至独立公开仓库（面向 Odin Inspector 开发者的学习工具包），其变更日志不再随本仓库维护。

格式基于 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，
版本号遵循 [Semantic Versioning](https://semver.org/lang/zh-CN/)。

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
versions follow [Semantic Versioning](https://semver.org/).

---

## 当前版本 / Current Version

| 子包 / Sub-Package | 包名 / Package ID | 版本 / Version |
|---|---|---|
| Aesir Architecture | `cn.runestone.aesir.architecture` | **0.40.1** |
| Aesir Modules | `cn.runestone.aesir.modules` | **0.40.1** |

> **安装方式 / Installation**：本仓库作为单一 monorepo 发布，两个子包均通过 [UPM Git URL](https://github.com/yuumixcode/AesirFramework.git) 拉取（推荐常驻 `latest` 分支 `#AesirArchitecture-latest` / `#AesirModules-latest`——一次输入持续更新，升级 = 移除后用同一 URL 重新添加；钉旧版本用 Release tag），按需选用。
> *The repository is published as a single monorepo. Both sub-packages are pulled via [UPM Git URL](https://github.com/yuumixcode/AesirFramework.git) (evergreen `latest` branches recommended — enter the URL once and re-add it to upgrade; pin older releases via Release tags) and used on demand.*
>
> **依赖关系 / Dependency**:
> - **Aesir Architecture** — 不依赖任何 Aesir 子包 / depends on no Aesir sub-package
> - **Aesir Modules** — 仅依赖 Aesir Architecture / depends on Aesir Architecture only

---

## [0.40.1] - 2027-01-02

**文档补丁**：精简仓库和两个包的中英文 README，按安装方式说明如何获取示例。通过 UPM 安装时从 Samples 导入；通过 `.unitypackage` 安装时，另取同版案例包。

相对 0.40.0，本版未修改运行时、编辑器行为或公开 API。从更早版本升级时，仍需查看 0.40.0 的迁移说明。

### [architecture] Aesir Architecture

- 重写 MVP Quick 计数器教程，区分运行现成示例和手写单按钮版本。明确只需挂载 View，并补充控件接线、初值同步和退订步骤。

---

### [modules] Aesir Modules

- 明确先安装 Architecture，再安装同版本 Modules。修正创建 UIRoot 的菜单路径，补齐面板预制体的注册和显示步骤，说明如何保留基类的激活与停用行为。

---

## [0.40.0] - 2027-01-02

> **破坏性变更版本**：Aesir Architecture 5 项公开契约收窄 / 行为变更与 6 项缺陷修复，均附迁移要求；升级前请备份工程。Aesir Modules 无运行时变更，仅同步版本号。

### [architecture] Aesir Architecture

**Fixed**

- **事件诊断开关与记录失真**：`AesirEventDiagnostics.Enabled` 删除死字段 `_enabled`，改用编译期默认值初始化与重置；`TraceCapacity` 调容按旧到新回填保留最新在前；`ClearTraces()` 释放参与者强引用；`EventModule.RemoveFromRegistry` 仅在真实移除成功时记解绑。
- **Interval 漏触发与卡顿追赶**：`IntervalTimer` 改用双精度累计有效时间与单一边界规则 `PlanPoints`，恰好落在终点的完整间隔同样有效、不足一间隔的尾段不触发；一帧跨过多个计划点只回调一次并跳到最新点，不补发过期点。
- **Frequency 长期偏慢**：`FrequencyTimer` 改用双精度相位累计 `有效秒数 × Hz`，跨过整数只回调一次并减去全部完整周期保留小数余量，维持目标平均频率；不再宣称与 `Every` 等价。
- **事件空分发与退订副作用**：`EventModule.InvokeEvent` 缺席日志按事件参数运行期实际类型去重；`RaiseEvent` 复位提前到查订阅表之前，无监听者时亦清除上一趟取消结果；`RemoveListener` 两个无句柄入口改走非创建查询，不创建模块或宿主。
- **PlayerLoop 与生命周期精确退订**：`AesirPlayerLoop.Register` 与 `MonoLifecycleProxy.AddListener` 在入队前分配 `InsertionIndex`，自动注销句柄按编号精确移除本次注册，避免同一委托跨优先级注册时误删其它档位。
- **HashSet 删除通知载荷**：`ObservableHashSet<T>.Remove` 经 `TryGetValue` 取回集合中实际存储的元素后删除，`OldItem` 携带该元素而非等值查询参数；`RemoveRange` 复用同一路径。

**Changed（破坏性）**

- **BREAKING — Context 注册权限收窄**：`IContext` 移除 `RegisterModel` / `RegisterService`，`AbstractContext<T>` 的两个注册方法改为 `protected`，移除初始化完成后的即时装配分支；注册只在派生类 `Configure()` 中完成。**迁移要求**：把外部注册统一前移到 `Configure()`；运行时状态变化改由业务模块写 Model 的可观察值，测试隔离用 `Context.Instance.Dispose()` 后重新访问 `Instance` 重建。
- **BREAKING — 只读观察者接口不再暴露全局管理能力**：`InvokeEvent()` / `ClearListeners()` 从 `IReadOnlyObservableValue<T>` 移到可写接口 `IObservableValue<T>`；`ClearListeners()` 从 `IObservableCollection<T>` 移到可写集合接口。**迁移要求**：强制刷新与对象池归还前清理改由持有可写接口或具体类的通知源所有者执行；只读消费者各自 Dispose 自己的句柄。
- **BREAKING — `ObservableList<T>.RemoveRange` 按原索引降序通知**：整批删除后按删除前索引从大到小逐项发 `Remove`（如 `[A,B,C,D,E]` 删 `RemoveRange(1,3)` 发 `D@3 → C@2 → B@1`）。**迁移要求**：移除消费端为升序删除维护的索引偏移修正。
- **BREAKING — 生命周期自动接口传递焦点 / 暂停状态**：`ICustomOnApplicationFocus.OnCustomApplicationFocus(bool focused)` 与 `ICustomOnApplicationPause.OnCustomApplicationPause(bool paused)` 传递 Unity 原值，重复布尔值逐次送达；与无参手动 `AddListener` 共用同一有序回调链。**迁移要求**：实现者补 `bool` 参数，删除按次数翻转的推断逻辑。
- **BREAKING — `EventModule` 业务异常改 fail-fast**：过滤器或订阅者抛出的首个业务异常原样向发布方传播并终止当趟分发（含 `Last`），不再逐监听吞异常后继续投递；本层缓冲与分发标记由 `finally` 复位。**迁移要求**：必须执行的收尾用业务侧 `finally` 承担，不要依赖 `Last` 档在异常路径执行。

**Changed**

- **Timer 引擎统一完成与首次入队挂钩**：`Rearm()` 返回 false 时由引擎收口完成态；驱动钩子改为首次入队才注册、未使用不挂钩；`Countdown` / `Every` 共用普通倒计时推进，删去 `AesirTimer` 的同名内部静态转发。
- **内部精简与调用约定**：精简角色接口与定位器的重复继承、复用无参 Command 注入路径、`CloneCollection` 以 `ArraySegment<T>` 表达有效段、订阅方法名改为按需读取；`AesirPlayerLoop.EnsureInjected` 单次读取 PlayerLoop 树、最多写回一次，`MonoLifecycleProxy` 持有两份驱动句柄精确释放；在 Context / 模块 / 句柄 XML 与文档写明单一所有者、初始化与释放禁区及替代写法，不新增防御代码。

---

### [modules] Aesir Modules

本包无运行时变更，与 Aesir Architecture 0.40.0 同号发版（仅同步版本号）。

---

## [0.39.2] - 2026-12-29

修复版本：**0.39.0 与 0.39.1 中访问 `SceneModule.SceneUnloadedEvent` 会导致进程崩溃，使用这两版 Aesir Modules 的项目应升级。** 公开 API 无变更。

### [architecture] Aesir Architecture

**Changed**

- README（中英）与包描述改为 MVP 默认、MVC 备选的口径，快速开始示例改为 MVP Quick（被动 View + 纯 C# Presenter）。本包无运行时变更。

---

### [modules] Aesir Modules

**Fixed**

- `SceneModule.SceneUnloadedEvent` 属性返回了它自身，任何访问都会无限递归、栈溢出，编辑器或玩家进程直接崩溃；现返回内部事件实例。框架内部广播直接使用字段，未访问该属性的项目不受影响。影响版本：0.39.0、0.39.1。

---

### [repository] 仓库工程

**Changed**

- 根 README（中英）与文档站对齐 MVP 默认、MVC 备选口径（0.39.0 起的裁决）：首页、快速开始、模式选择决策、示例总览等页面改写。
- 版本号改由 `.github/scripts/bump_version.py` 统一写入；新增版本一致性检查，在 push / PR 时运行，并作为同步与发版流水线的第一步（漂移即中止）。
- 仓库根的过程与发版证据文档移入 `archive/`，测试退出码文件取消跟踪。

## [0.39.1] - 2026-12-15

### [modules] Aesir Modules

**Fixed**

- **Addressables 可选程序集补齐编译所需引用** — `Runestone.AesirModules.Addressables` 显式引用 `Runestone.AesirArchitecture` 与 `Unity.ResourceManager`，避免 asmdef 引用不传递导致 `AesirMonoBehaviour`、`AsyncOperationHandle<T>` 与 `SceneInstance` 不可见；恢复可选程序集编译，公开 API 与加载行为不变。
- **`SceneAssetWrapper` 的 GUID 自愈兼容团结引擎 `.scene` 场景** — 对象引用丢失后，GUID 反查结果改按 `SceneAsset` 实际类型校验，不再只接受 `.unity` 扩展名；真实有效的 `.unity` 与 `.scene` 场景都会恢复当前路径并刷新 Addressables 地址，脚本等非场景 GUID 不触发回写，资产真正消失时的悬空判定语义不变。

---

### [architecture] Aesir Architecture

本包无运行时变更，与 Aesir Modules 0.39.1 同号发版（仅同步版本号）。

## [0.39.0] - 2026-12-14

> **破坏性变更版本**：事件模块迁入 RAA（命名空间变更 + `AesirEventArgsSO` 资产需重建）、示例与测试移出包目录、RAM 的 Canvas 配置合并与 `DestroyOnHide` 契约变更。升级前请备份工程并阅读各条迁移要求。RAA / RAM 两包同号，均有实质变更。

### [architecture] Aesir Architecture

**Added（Issue #7，破坏性）**

- 事件模块完整迁入 RAA：事件总线 / 参数 / 过滤器 / 取消传播 / 诊断 API / SO 资产化 / `UnityEventOnAesirEvent`，命名空间改为 `Runestone.AesirArchitecture`；编辑器保留 `SubclassSelectorDrawer` / `AesirEventArgsSOEditor`；5 个示例、测试与 `Documentation~/event-module.md` 一并迁入。
- `AesirArchitecture.GetOrAddChild<T>` 同构实现，事件模块宿主改挂 RAA。

**Changed / Removed（破坏性）**

- `EventModule.InvokeEvent` 在模块缺席时不再静默丢弃，改为每种事件类型在一个「模块缺失期」内记录一条错误日志；应用退出与场景卸载阶段静默、不抛异常，卸载完成后重新记录。
- 事件日志 / 订阅监视 / 手动触发三个编辑器窗口及其 Odin 变体（7 文件）整体删除；`AesirEventDiagnostics` 诊断 API 保留。
- **BREAKING — 示例与测试移出包目录**：示例编写主位迁到工程根 `Assets/Samples/AesirArchitecture/`，测试迁到 `Assets/Tests/AesirArchitecture/`，包目录只留 `Samples~/` 镜像；Assets 包不再含 16 个示例程序集与 2 个测试程序集。Getting Started 的「打开场景」改为「获取案例链接」（跳 `releases/latest`，按安装形态分流）。案例包 `AesirArchitecture-Samples-v<版本>.unitypackage` 自 0.39.0 起随版本独立发布；需要示例的仓库开发者按新路径获取，包用户从 Release 或 Package Manager 的 Samples 导入。

### [modules] Aesir Modules

**Added**

- **SceneModule 支持加载 Addressables 场景（独立可选程序集）** — 核心程序集新增范围很窄的 `ISceneLoadHandler` / `ISceneLoadOperation` 入口（默认 `SceneManagerSceneLoadHandler` 保持既有 SceneManager 行为，零 Addressables 依赖）；新运行时程序集 `Runestone.AesirModules.Addressables`（`Runtime/Integration/Addressables/`，`versionDefines` + `defineConstraints` 宏 `AESIR_MODULES_ADDRESSABLES`）实现按地址加载/卸载并在程序集加载时自行注册，注册可在任意时刻进行。调用方仍用 `SceneModule.LoadSceneSingle/LoadSceneAdditive/UnloadScene/SetActiveScene/ReloadScene` 的 wrapper 与路径重载，Single/Additive、记账、事件、进度与失败回调语义不变；未安装 Addressables 或未注册实现时 Addressable 场景记录错误并走失败回调，不抛未处理异常。
- **`DestroyOnHide` 运行时可读写（破坏性）** — `IUIPanel` / `IUIWindow` 的 `DestroyOnHide` 由只读改为读写，`AesirBasePanel` / `AesirBaseWindow` 以公开属性暴露序列化字段 `destroyOnHide`，可运行时切换销毁/隐藏复用策略；赋值只作用于当前实例、不写回预制体。自定义实现者需补 `set`，仅继承基类的业务代码无需改动。

**Changed（破坏性）**

- **Canvas 配置合并进 `UIModuleConfigSO`，移除 `UICanvasConfigSO`（破坏性）** — 渲染模式、缩放、密度、Raycaster 等全部 Canvas 字段统一到 `UIModuleConfigSO`；`UIRoot` / `WorldSpaceUICanvas` 的配置引用与 `CreateWorldSpaceCanvas` 参数类型一并改为新类型（`UIModuleConfigSOAttributeProcessor` 承接原 Odin 显示、GUID 不变）。迁移：场景/预制体的配置字段改挂 `UIModuleConfigSO`，代码中 `CreateWorldSpaceDefault()` / `ApplyToCanvas` / `ApplyToWorldSpaceCanvas` 调用方同步改类型。
- **面板层级配置拆成「预设下拉 + 自定义层开关」，取代 0.38.1 的 `AppendNextDrawer`** — 三个序列化字段 `layer`（预设）/ `useCustomLayer`（开关）/ `customLayer`（默认 450），`IUIPanel.Layer` 为 `useCustomLayer ? customLayer : layer`；Odin 下由 `PresetLayerDrawer` 绘制带层级名的预设下拉（勾选开关时置灰），自定义整数由开关 + `ShowIf` 承载。`AesirBasePanelAttributeProcessor` 不再注入 `ValueDropdownAttribute`，`UIRoot` 与层 Canvas 逻辑零变更。
- **新增面板自定义层迁移入口** — 菜单 `Tools → Aesir → Modules → Migrate Custom Panel Layers to Custom Field` 把预设层字段里遗留的自定义 sortingOrder（如 450）迁到 `customLayer` 并勾选开关、预设字段归最近预设，幂等可重复；本轮后随一次性工具一并移除，未迁移数据运行时行为不变（仅预设下拉选不到该值）。

**Fixed**

- **SceneModule 关闭域重载与 Single 加载的静态 / 句柄残留** — `s_sceneLoadHandler` 补入 `ResetStatics`（`SubsystemRegistration`），注册程序集在更晚的 `BeforeSceneLoad` 重新注册，关闭 Domain Reload 连续进入 Play 模式不再沿用上一轮实现；`AddressablesSceneLoadHandler` 的句柄表同步在 `SubsystemRegistration` 清空。Single 加载会由引擎卸掉旧场景却不经过 `BeginUnload`，现加载前快照将被卸场景键、成功后经独立旁路接口 `ISceneLoadHandlerDiscardListener` 通知当前实现丢弃，避免之后对失效 Addressables 句柄发起卸载；加载失败时保留。补齐 EditMode 替身用例。

**Removed（破坏性）**

- 事件模块迁出 RAM，RAM 主程序集不再声明事件类型；5 个事件示例条目移出 `package.json.samples[]`。迁移需补 `using Runestone.AesirArchitecture;` 并重建既有 `AesirEventArgsSO` 资产。
- **BREAKING — 示例与测试移出包目录**：示例编写主位迁到工程根 `Assets/Samples/AesirModules/`，测试迁到 `Assets/Tests/AesirModules/`，包目录只留 `Samples~/` 镜像；Assets 包不再含 3 个示例程序集与 5 个测试程序集。案例包 `AesirModules-Samples-v<版本>.unitypackage` 自 0.39.0 起随版本独立发布。
- **移除 UI 层迁移工具**：删除 `Migrate UI Layers to Sorting Orders` / `Migrate Custom Panel Layers to Custom Field` 两个一次性菜单项、实现与专用测试，及仅供迁移的 `UILayers.IsPreset` / `GetNearestPreset`。0.38.0 已发布的预设层常量与自定义层字段不受影响。

## [0.38.1] - 2026-12-08

### [modules] Aesir Modules

**Fixed**

- **面板 Inspector 的 UI 层下拉无法输入自定义整数 sortingOrder（Issue #6）** — `AesirBasePanelAttributeProcessor` 只注入 `ValueDropdownAttribute`，Odin 会用宽下拉替换整数抽屉，Inspector 里只能从 100 / 200 / 300 / 400 四个预设中选：运行时明明支持任意整数层（`UIRoot.EnsureLayer(int)`），面板 Inspector 却填不进 450 这类自定义值，与 0.38.0 的自定义层能力承诺和文档口径不一致。现给下拉加 `AppendNextDrawer`——宽下拉收成一个小按钮，右侧保留可编辑的整数抽屉，两者同步同一字段，预设选择与手工键入互不影响；并补 Inspector 提示说明自定义区间 401–999。运行时行为零变更（`AesirBasePanel.layer` 仅补 Tooltip 文案），Runtime 零 Odin 依赖的边界不变，`UIRoot` 与序列化字段无改动。配套 EditMode 回归用例 `AesirBasePanelAttributeProcessorTests`（断言注入的 `ValueDropdownAttribute.AppendNextDrawer` 为 true，并经 Odin 属性树校验实际属性与提示文案）。

---

### [architecture] Aesir Architecture

本包无运行时变更，与 Aesir Modules 0.38.1 同号发版（仅同步版本号）。Aesir Modules 修复面板 Inspector 无法键入自定义整数层的问题，详见上方 Aesir Modules 条目。

## [0.38.0] - 2026-12-08

> **破坏性变更版本**：RAM 的 UI 面板层由 `UILayer` 枚举改为整数 sortingOrder，`IUIPanel.Layer` / `AesirBasePanel.layer` 的类型变为 `int`，旧面板与 `UIRoot.layerCanvases` 中序列化的 0 / 1 / 2 / 3 必须迁移为 100 / 200 / 300 / 400。升级前请备份工程，并先执行一次 `Tools → Aesir → Modules → Migrate UI Layers to Sorting Orders`。RAA 无运行时变更，仅同步版本号。

### [modules] Aesir Modules

**Added**

- **UIModule 批量关闭与完整只读状态（Issue #2）** — 新增 `HideAllPanels` / `CloseAllWindows` 及静态 `HideAll` / `CloseAll`，支持调用级类型/基类/接口白名单与实际关闭计数。**为什么需要**：场景切换、Loading 过场和退出玩法时，要一次收起旧界面但保留 Loading UI 盖住画面；业务侧不应再遍历 UIRoot 层级树反查组件或逐个关闭窗口、重复产生蒙版中间态。批量采用“类型 + 实例”调用时快照，重入回调重建的新实例不被误关。同步公开 Panel/Window/Prefab/来源路径/加载器/UIRoot/DDOL 与单例状态查询，非必要不提供写入口。
- **只读集合采用独立快照而非内部字典** — 直接把 `Dictionary` 声明为 `IReadOnlyDictionary` 返回，调用方仍能强转回可写类型绕过 UIModule；外部枚举期间若 UI 回调修改实时字典还会抛 `InvalidOperationException`。现由独立副本 + `ReadOnlyDictionary` 同时解决写回和枚举失效，固定观察时点；每次读取 O(n) 分配，定位诊断/场景清理冷路径，逐帧单实例查询应使用 Get/TryGet。

**Changed**

- **UI 面板层改为整数 sortingOrder，支持运行时自定义层（破坏性，Issue #3）** — 移除 `UILayer` 枚举与固定排序字典，新增 `UILayers` 四个预设常量（100 / 200 / 300 / 400）；`IUIPanel.Layer` / `AesirBasePanel.layer` 改为 `int`，`UIRoot.EnsureLayer(int)` 幂等创建并接线自定义层，Show / Prewarm 与复用面板再次 Show 均自动确保目标层，Build 保留动态层。Window / WorldSpace 新组件默认 sortingOrder 分别调整为 2000 / 1000，面板推荐自定义区间为 401–999（非硬限制）。**迁移要求**：旧面板与 `UIRoot.layerCanvases` 中序列化的 0 / 1 / 2 / 3 必须映射为 100 / 200 / 300 / 400；升级后备份工程并先执行一次 `Tools → Aesir → Modules → Migrate UI Layers to Sorting Orders`，再使用自定义整数层；Builder 生成物需改 Builder 后重建。已有 Window / WorldSpace 的显式序列化排序值不被批量改写。缺层行为由报错中止改为自动创建或修复。
- **UIModule 按 Panel / Window 拆为 partial 文件** — 共享核心、Panel、Window 分别位于 `UIModule.cs`、`UIModule.Panel.cs`、`UIModule.Window.cs`；原脚本 GUID 与 Unity 组件引用保持不变。窗口单个/批量关闭统一在末尾结算蒙版，受控销毁后的帧末 OnDestroy 不重复刷新，外部 Destroy 的反清理行为保留。

---

### [architecture] Aesir Architecture

本包无运行时变更，与 Aesir Modules 0.38.0 同号发版（仅同步版本号）。Aesir Modules 的 UI 面板层改为整数 sortingOrder 并支持自定义动态层，详见上方 Aesir Modules 条目。

## [0.37.0] - 2026-12-08

> **破坏性变更版本**：RAM 的 Odin 程序集按运行时 / 编辑器职责拆分 —— 此前随玩家包编译的脚本文档生成反射分析 API 不再可从玩家运行时引用；RAA 撤销 7 项过度防御，删除 3 个公开 API 成员。升级前请读下方两条 **Changed**。

### [modules] Aesir Modules

**Changed**

- **Odin 程序集按运行时 / 编辑器职责拆分（破坏性）** — 脚本文档生成的反射分析层（19 个文件）迁入仅编辑器的 `Runestone.AesirModules.Editor.OdinInspector`，玩家构建不再携带这批编辑器专用代码；`[Summary]` / `[ReferenceLinkURL]` 两个供用户代码标注的特性留在全平台的 `Runestone.AesirModules.OdinInspector`，用户无条件标注不会导致玩家构建失败。**此前随玩家包编译的文档反射分析 API（`TypeData`、`TypeAnalyzerStaticExtensions` 等）不再可在玩家运行时引用，需改为在编辑器代码中引用 `Runestone.AesirModules.Editor.OdinInspector`**；编辑器内脚本文档生成功能与输出不变。新增 EditMode 静态守卫，阻止编辑器 API 回流运行时程序集或运行时组件骨架被误迁出。
- **Binder 编辑器工具链归位编辑器程序集** — `BinderCodeGenerator`、`BinderEditorSettings` 与 `BinderAssistant` 类内编辑器段迁至 `Editor/UI/OdinInspector/Binder/`，重组为编辑器控制器 + Odin AttributeProcessor + Drawer + 编译后回调；运行时 `Runestone.AesirModules.OdinInspector` 只保留 `BinderAssistant` / `BinderTag` / `BinderInfo` 组件骨架与路径工具，随玩家包编译、预制体引用与脚本 GUID 不变。Inspector 内的三个操作按钮、下拉与条件显隐、校验提示、编译后自动挂载与新增组件默认值行为保持。
- **InputSystem 可选集成目录归位** — `Runtime/UI/InputSystem/` 移至 `Runtime/Integration/InputSystem/`，与其余可选集成同址；程序集名 `Runestone.AesirModules.InputSystem` 与 `ENABLE_INPUT_SYSTEM` 门控不变。

**Fixed**

- **模块重复实例不再连带销毁宿主物体整树** — 宿主 `AesirModules` 与 `SaveModule` 的 Awake 重复实例分支由 `Destroy(gameObject)` 改为 `Destroy(this)`，对齐本包其余五个模块与 RAA 先例：模块组件可能被预放置在用户业务物体上，旧实现会静默销毁用户物体及其脚本与子物体。重复分支同时经日志门面输出编辑器警告（含既有实例与重复物体的层级路径；玩家构建剔除）。新增 PlayMode 回归用例（SaveModule / 宿主各一）与 EditMode 源码守卫（`Destroy(gameObject)` 仅允许面板 / 窗口销毁契约白名单，防缺陷族复发）。

**Documentation**

- **事件类型精确匹配契约明确化** — `Documentation~/event-module.md` 订阅章节新增「类型精确匹配契约」小节：注册表以参数实例运行期类型为键，泛型订阅按声明类型建键，发布派生实例不会命中基类订阅（静默不触发）；基类委托接收需走非泛型订阅（派生实例模板）。`aesir-events` 技能坑位与 references 同步补充该限制。

---

### [architecture] Aesir Architecture

**Changed**

- **撤销过度防御（审查 A1 / A2 / A3 与复核 F1 / F3 / F4 / F7，含公开 API 移除）** — 被撤销的分支防御的是正确用法下不可能发生的场景，改由文档与 fail-fast 承担：
  - **A1 / F1 初始化期注册**：`Initialize` 为顺序两阶段（先 Model 后 Service），`InitializePendingModules` 单趟遍历 `GetAll()` 快照——所有注册必须在 `Configure()` 中完成，`OnInitialize` 中注册不受支持。
  - **A2 / F7 批量操作结算**：`CloneCollection` 按源自报 `Count` 结算（`ArrayPool<T>.Shared.Rent(count)`），并删除 null 数组兜底分支；自报数与枚举结果不一致属源集合自身的实现缺陷，框架不为破坏契约的源兜底。
  - **A3 释放链异常隔离**：`AbstractContext.Dispose` 恢复简单 fail-fast 释放链（收尾不变量仍在 `finally`）；**移除公开 API `AbstractSubmodule.Disposed` 属性与 `DisposeFailureModuleKey` 常量**。
  - **F4 二线守卫**：`CapabilityExtensions.GetModel` / `GetService` 删除「已注册但未初始化」守卫与两段式诊断，未注册仍由 `IContext.GetModel` / `GetService` 抛出。
  - **F3 幽灵态**：**移除公开枚举成员 `AesirTimerState.Uninitialized`** 及其运行时分支与编辑器配色（`HasTimer` 保留——它守卫真实可达的空字段）；该状态不可达。
  - 文档站 `AbstractContext<T>` / `AesirTimerState` / `Editor/AesirTimerSnapshot` / `CapabilityExtensions` 四页 API 文档已重新生成；详见子包 CHANGELOG。
- **Runtime 注释精简（公开 API 签名与运行时行为零变化）** — 口径收紧为「非必要不注释，代码本身即文档」：只写签名看不出的契约（异常 / 不变量 / 顺序 / 副作用）、非显然取舍与代价、易踩边界；不写签名直译、参数名转述、语言已保证的事实、教程式段落与设计历史。实现类成员改 `<inheritdoc />` 继承接口文档，非公开成员的 XML 文档删除或降级为行内 `//`。**RAA Runtime 合计 7026 → 5097 行（−1929 / −27%）**，注释与文档行剩余 1333 行；口径落到 `CodeStyle/AesirCodeStyle.cs`。文档站 RAA API 页仅上述四页已重生成，其余仍反映精简前的注释。

**Fixed**

- **子模块释放收尾移入 `finally`（审查 A3）** — `AbstractSubmodule` 异常路径此前留下「已标记释放却仍持有 Context 图」的孤儿模块；收尾（断开上下文引用、重置 `Initialized`）移入 `finally`，`_disposed` 保持前置保幂等。

---

### 仓库级变更 / Repository-wide

- **文档站信息架构精简** — 导航收敛为五个正文支柱与单一工具入口分组，安装说明以 `docs/start/installation.md` 为唯一权威页，删去首页、快速开始与 FAQ 中的重复内容，并补入保存模块导航条目；Scripting API 参考页增至 337 个类型，`edit_uri` 已恢复（「编辑此页」链接可用）。

## [0.36.2] - 2026-11-27

> 文档与工具链版本：随包 AI 技能扩展 AesirFrameworkGame 升级至 1.6.0，并清理开发仓库中未入库的 Easy Save 3 收费插件本地副本；两包运行时代码零改动。

### [modules] Aesir Modules

**Changed**

- **随包 AI 技能扩展升级至 1.6.0** — `aesir-project-structure` 技能按实际项目使用情况更新：决策速查新增「调整目录结构前必做：根目录分析」（先逐个分析 `Assets/` 根目录，按固定路径/GUID 引用→必须留根、引擎约定目录→推荐留根、纯自有资源→进 `_Game/` 判定，完成后列出留根清单与逐项理由，杜绝无编译报错的静默断链）；`references/directory-layout.md` 展开通用纪律并附六个留根目录实例（`Resources` / `Plugins` / `TextMesh Pro` / `Localization` / `Settings` / `AddressableAssetsData`，标注为单个项目实例、非通用名单，并明确 `AddressableAssetsData` ≠ `AddressableResources`）。技能正文只在扩展目录维护，包运行时代码零改动。

**Removed**

- **清理开发仓库中未入库的 Easy Save 3 收费插件本地副本** — `Assets/Plugins/Easy Save 3/` 及同级 `.meta` 移入废纸篓（2.6 MB，未纳入版本控制，不随包分发）。文档中的提取来源署名（致谢页、`save.md`、`save-module.md`、历史 CHANGELOG）按用户裁决保留。

---

### [architecture] Aesir Architecture

本包无运行时变更，与 Aesir Modules 0.36.2 同号发版。随包 AI 技能扩展同步升级至 1.6.0（`aesir-project-structure` 目录结构规范增补）。

## [0.36.1] - 2026-11-27

### [modules] Aesir Modules

**Changed**

- **ScriptDocGenerator 输出文件名改为 URL 安全的 `-of-` 形式** — 泛型类型文档文件名从 `ObservableList{T}.md`
  改为 `ObservableList-of-T.md`（多参数 `Dictionary-of-Key-Value`）。尖括号/花括号/空格均为非法 IRI 字符，
  zensical 0.1.x 会把 `repo_url` + `edit_uri` + 页面源路径拼成绝对 URL 并按 IRI 校验，含非法字符的文件名导致
  站点构建 panic（上游 0.1.2 的 #1147 只修复了方括号转义，花括号至今未修），此前被迫置空 `edit_uri` 放弃
  「编辑此页」链接。命名规则收敛在 `TypeAnalyzerUtility.ConvertToDocumentationFileName` 单点，单元测试与
  既有文档链接、导航同步更新；站点 `edit_uri` 已恢复。
- **AI 技能导流文档对齐 13 技能** — 包内 `TuanjieCow~/README.md` 与包根中英 `README` 的 AI 技能清单仍停留在
  `aesir-save` 加入前的「四个模块技能 / 12 个技能」口径，现统一补上 `aesir-save`（技能数 12 → 13、模块技能
  四个 → 五个）。纯文档勘误，无运行时变更。

---

### [architecture] Aesir Architecture

**Changed**

- **AI 技能导流文档对齐 13 技能** — 包内 `TuanjieCow~/README.md` 技能数「12 个技能」→ 13、技能表补
  `aesir-save`、依赖提醒「四个模块技能」→ 五个。本版本无运行时变更，与 Aesir Modules 0.36.1 同号发版。

## [0.36.0] - 2026-11-24

### [modules] Aesir Modules

**Added**

- **保存模块（SaveModule）** — 独立游戏级事务式存档门面：存档槽 `Save`/`Load` 一行可用；写入经「临时文件 +
  强制刷盘 + 双 rename 备份轮换 + 原子提交」，任意崩溃点至少一份完整可读存档；CRC32 校验和，加载损坏自动回退备份
  （结果对象标明 Status/Source，环境失败不抛异常、编程错误 fail-fast）。三轨序列化（JsonUtility 默认 / Odin /
  Newtonsoft 可选）、四扩展点（`ISaveSerializer` / `ISaveStorage` / `ISaveManager` / `ISaveTransform`）、
  GZip + AES-256 变换链（默认关闭）、`ISaveMigrator<T>` 版本迁移、自动保存（复用 `AesirTimer` unscaled 周期 +
  切后台/退出钩子）、`SaveConfigSO` 配置资产（菜单显式幂等创建 + 内存兜底）。含 BasicUsage 示例。
- **保存模块增强：批量原子会话 / 默认值加载 / 存档时间戳** — `SaveBatch` / `LoadBatch` 把多条目打包成一个存档键
  一次事务提交；`LoadOrDefault<T>` 加载失败返回默认值；`GetTimestamp(key)` 经可选接口 `ISaveStorageTimestamp`
  返回存档最后写入 UTC 时间（存储不支持返回 null）。新增 EditMode 用例与示例用法。

### 仓库级变更 / Repository-wide

- **文档站并入主仓** — 产品站内容迁至仓库根 `docs/` + `zensical.toml`，由 `.github/workflows/docs.yml`
  构建发布（GitHub Pages）；站点 URL 由 `…/AesirFramework-Site/` 变为 `…/AesirFramework/`，旧仓
  `AesirFramework-Site` 切全路径跳转壳，存量深链保持可达。两包 `documentationUrl` / `changelogUrl`
  同步更新（随下次发版到达用户，期间旧地址跳转兜底）。

### [architecture] Aesir Architecture

- 本版本无运行时变更，与 Aesir Modules 0.36.0 同号发版；此前 0.35.0 的 Getting Started 死链修复与文档站 URL 更新已收录于对应包 CHANGELOG。

## [0.35.0] - 2026-11-23

### [architecture] Aesir Architecture

**Changed**

- 代码格式化与 XML 注释排版统一（无运行时行为变更）；版本号与 Aesir Modules 事件模块大版本同步至 0.35.0。

---

### [modules] Aesir Modules

**Added**

- **事件模块可观测性：取消传播 + 公开诊断 API + 三个调试窗口** — `AesirEventArgs.Cancel(canceller)` 中止本次分发（`First`/`Last` 两档始终执行，`NonCancellable()` 免疫取消）；新增 `AesirEventDiagnostics` 公开诊断 API（订阅树查询 + 环形缓冲链路快照，运行时零 Odin 依赖、关闭时零分配）；新增 `Tools/Aesir/Modules/Event Monitor | Event Log | Event Tester` 三个调试窗口（UI Toolkit 版 + Odin 版信息等价）；新增示例 `04_Cancellation` / `05_Diagnostics`。

**Changed**

- **事件模块分发性能与结构精简（功能面不变）** — 注册表改 `Type` 键 + 注册期有序插入（分发零排序）、分发去 `object[]` 间接层、非泛型订阅去反射、重入缓冲按深度复用、无实例快速路径负缓存、空间过滤器每趟缓存；诊断快照时间戳改 UTC。
- **【破坏性】同一参数实例的重入发布改为 fail-fast 拒绝** — 跨实例事件链不受影响；迁移：事件链使用新的参数实例，或经 `AesirTimer.NextFrame` 延后发布。

**Fixed**

- SDG 开放泛型成员默认值读取崩溃 — 声明类型或成员类型含泛型参数的静态成员按"无默认值"跳过，不再阻断整程序集文档生成。

**Removed**

- **【破坏性】移除 `[AesirListener]` 特性反射订阅，事件模块只保留 Script 订阅** — `AddListener<T>(this, callback)` + 句柄 `Dispose()` 退订；新增 `RemoveListener<T>(object)` 精确无句柄退订。迁移表见包内 `Documentation~/event-module.md`。
- **【破坏性】低频公开 API 收窄** — 删除 `AesirEventArgs.Clone()` / `ICloneable`、字符串绑定键与 `GetEventBindingKey` / `GetEventName<T>`；`BindingInfo` / `ScriptBindingInfo<T>` 转 internal，订阅管理统一经 `EventModule` 公开 API。

## [0.34.1] - 2026-11-20

### [architecture] Aesir Architecture

**Fixed**

- **恢复测试程序集的 Odin 预编译引用** — `fdc5724b`（「清理测试程序集 Odin 引用」）误删了 RAA PlayMode 测试 asmdef 的 `Sirenix.*.dll` `precompiledReferences`，而 `AesirMonoBehaviour` 的基类链在 Odin 环境下指向 `SerializedMonoBehaviour`，测试一碰即 `CS0012`（引用了未定义程序集的类型）。现补回 `Sirenix.OdinInspector.Attributes.dll` / `Sirenix.Serialization.dll` / `Sirenix.Utilities.dll`。对不存在程序集的预编译引用会被 Unity 静默忽略，故保留引用在「有 / 无 Odin」两种环境下都成立；测试只在本仓开发用、不随包分发（unitypackage 整目录剔除 `Tests/`），不受「运行时零 Odin 依赖」约束。

### [modules] Aesir Modules

**Fixed**

- **恢复三个测试程序集的 Odin 预编译引用** — 同 RAA：`fdc5724b` 误删了 `Tests.Editor` / `Tests` / `Tests.UniTask` 三个 asmdef 的 `Sirenix.*.dll` 引用导致 `CS0012`，现补回（`Tests.Editor` / `Tests` / `Tests.UniTask` 各含 `Sirenix.OdinInspector.Attributes.dll` / `Sirenix.Serialization.dll` / `Sirenix.Serialization.Config.dll` / `Sirenix.Utilities.dll`）。
- **`ScriptDocGeneratorApiTests` 临时夹具移出包内只读目录** — `CreateFixtureFolder` 原先把夹具建在测试文件所在目录（UPM 安装时 `Packages/` 是 immutable folder，新建文件夹拿不到 `.meta`，Unity 报 "has no meta file, but it's in an immutable folder" 并忽略资产）。现改为在可写的 `Assets/` 下创建（已存在则先删），`LocateFolderOfThisTestFile` 辅助方法随之移除。

---

## [0.34.0] - 2026-11-19

### 仓库级变更 / Repository-wide

- **AI 扩展新增「项目结构」技能，统一资产命名与工程目录约定（`AesirFrameworkGame` 1.2.0 → 1.3.0）** — 扩展从 11 技能扩到 12：`aesir-project-structure` 作为独立技能纳入，覆盖 PC 独立游戏目录模板、按用途分层 + `Global/Shared/Unique` 复用范围、版本控制边界、`docs/` 单一真源 + Zensical 站点与同仓部署 GitHub Pages、AI 友好的 `CODELY.md`，并作为唯一不依赖 RAA/RAM 的工程初始化技能，接在 router 依赖门禁与「从零做小游戏」组合路径的最前面。**资产命名去掉类型前缀**：场景 / 预制体 / 图片文件名不再加 `scn_` / `pref_` 之类前缀——名字本身即语义、代码引用时本就带 `.unity` / `.prefab` / `.png` 扩展名。**工程目录同步到最新约定**：自有资源根目录为**单下划线** `_Game`（非 `__Game`），场景直接放 `Assets/_Game/Scenes/`（启动场景 `Bootstrap.unity`，无 Boot 子目录），业务脚本按角色平铺在 `Assets/_Game/Scripts/{Contexts,Core,Model,View}/`（去掉 `Game/` 中间层），命名空间同步去掉 `Game.` 前缀（`Core` / `EditorTools`）；编辑器工具仍放 `Assets/Editor/`。上述路径 / 命名同步到全部 12 个技能、两篇实战模板、扩展 `CODELY.md` 与根 `CODELY.md` / `README.md` / 两包 `TuanjieCowork~/README.md`。**Why:** 技能里的脚本目录与场景名停留在旧 PlaneWar 结构（`Assets/Game/`、`Assets/Scenes/Boot/Boot.unity`、`namespace Game.Core`），与实际工程目录对不上，照抄即建错路径；类型前缀则与"名字自带语义 + 引用带扩展名"重复表达。**边界：** 纯 AI 技能正文与扩展元数据变更，无框架运行时代码改动；`validate.py` 校验 0 错误 0 警告
- **Odin 样式开关迁入 Preferences，移除 Binder / SDG 的 UI Toolkit 窗口** — 用户裁决：RAA / RAM 的运行时代码一律不依赖 Odin Inspector（已由 `#if ODIN_INSPECTOR` 守卫与零 Sirenix 引用的核心运行时程序集保证，observable value / 可观察集合 / MiniEvent / `SceneAssetWrapper` 在无 Odin 时代码层照常运行）；Odin 只负责样式优化。据此新增 `Preferences → Aesir` 偏好页 + Editor 专属样式 SO（`ScriptableSingleton`，不进构建，与随构建分发的 `SceneModuleConfigSO` 成对），`SceneAssetWrapper` 的显示改为 UI Toolkit 优先并可一键切回 Odin 样式；同时移除与运行时/配置无关的 Binder 与 Script Doc Generator 的 UI Toolkit 版本窗口，只保留原 Odin 工具。`RuntimeInitializeLoadType` 示例的配置窗口不再有独立菜单项，改由 Getting Started 中该示例右侧按钮打开。样式相关文件归入 `Editor/Common/InspectorStyle/`，包 CHANGELOG / README（中英）/ CODELY.md 同步。编辑器 UI Toolkit 样式（Getting Started 窗口 `AesirGetStarted.uss`）的组织方式（设计令牌分层 / BEM 命名 / 微交互）参考开源项目 [HinataYoki/YokiFrame](https://github.com/HinataYoki/YokiFrame)（MIT，学习致谢）；仅借鉴组织方式，配色保持 Unity 原生主题，非移植

### [architecture] Aesir Architecture

**Changed**

- **`AesirTimer` 拆为 `AbstractTimer` 抽象基类 + 六种具体计时器（无破坏性）** — 把原单类的调度引擎（注册表 / PlayerLoop 注入 / 两阶段结算 / 统计）与共有状态、查询、生命周期控制抽到 public `AbstractTimer`，用模板方法把"如何推进、何时到期"下沉给六个职责单一的具体类：`CountdownTimer`（一次性倒计时）、`NextFrameTimer`（下一帧）、`RepeatingTimer`（按间隔重复，限次 / 无限）、`IntervalTimer`（总时长内每隔固定间隔触发）、`FrequencyTimer`（每秒 N 次）、`StopwatchTimer`（正计时测时长）。`AesirTimer` 收敛为抽象门面（静态工厂 + 引擎委托），既有 `AesirTimer.Countdown/Every/NextFrame` 调用与 `AesirTimer` 字段声明零改动（具体类全部派生自 `AesirTimer`），编辑器调试面板与既有 15 + 3 例计时器测试全部回归通过。全部沿用既有语义：创建即开始、到期自动出队、`unscaled` 时间源、实例级暂停 / 重开 / 取消、同帧按创建顺序回调、卡顿帧不补发；区间形态以容差判定总时长耗尽，避免浮点残差导致到点后驻留。新增 9 例 EditMode 用例覆盖秒表 / 区间 / 频率核心契约，EditMode 全量 862 pass / 0 fail、PlayMode 36/36。分层思路参考开源项目 [adammyhre/Unity-Improved-Timers](https://github.com/adammyhre/Unity-Improved-Timers)（学习致谢），具体实现与调试工具为本框架自有。详细变更见 `Assets/Runestone/AesirArchitecture/CHANGELOG.md`

---

### [modules] Aesir Modules

**Added**

- **简化 UI 实例化：移除停用模板机制，改为 `Instantiate → SetActive(false)`** — 经多轮质疑与实测确认，"克隆停用模板 + 从模板实例化"是防御性编程过头的产物：框架约定面板 / 窗口不写 `Awake`/`OnEnable`（`OnInit`/`OnShow` 接管生命周期），克隆体初始化时跑一轮空原生回调无害，模板机制换取的"回调不提前跑"收益为零、却每预制体常驻一份完整克隆。`UIModule.InstantiateInactive` 现直接 `Instantiate(prefab) → SetActive(false)`，删除 `_inactiveTemplates` 缓存、`_templateContainer`、`GetInactiveTemplate`；**实例名复位为来源预制体名**（去掉 `(Clone)(Clone)` 叠层，面板 / 窗口各一条命名回归测试）。补 `Resources.Load` 资产语义实证（`Tests/Editor/UI/ResourcesLoadAssetSemanticsTests.cs`，3 用例）与决策复盘文档 `Documentation~/ui-instantiation-mechanism.md`。详细变更见 `Assets/Runestone/AesirModules/CHANGELOG.md`

**Changed**

- **模块配置资产不再随包导入自动创建，改为显式菜单 + 运行时兜底（行为变更）** — 移除配置资产的 `[InitializeOnLoadMethod]` 自动调度，新增菜单 `Tools/Aesir/Modules/Create Module Config Assets`（幂等）显式创建；未创建资产时以代码默认值在内存中兜底、不写用户工程。原先依赖自动创建的工程若要在 Project 窗口编辑配置需主动点一次菜单；仅用默认值则无需操作
- **`SceneAssetWrapper` 的 Inspector 绘制改为 UI Toolkit 优先 + IMGUI 兜底，零 Odin 依赖** — `SceneAssetWrapperDrawer` 去掉 Odin 编译门控、新增 `CreatePropertyGUI`，IMGUI 兜底；Processor 读取样式开关，关 Odin 样式时强制让路。运行时 `SceneAssetWrapper` 本身仍是零 Odin 的纯 C# 类型
- **移除 Binder / Script Doc Generator 的 UI Toolkit 窗口** — 两个工具只保留原 Odin 窗口为唯一入口，数据层零 Odin 依赖不变

---

## [0.33.0] - 2026-11-16

---

**仓库级变更 / Repository-wide**

- **AI 技能统一到整包扩展 `AesirFrameworkGame`，包内 `Skills/` 删除** — 两个包各自的 `TuanjieCowork~/Skills/`（RAA 六篇 + RAM 四篇）全部并入仓库根 `.codely-cli/extensions/AesirFrameworkGame/skills/`，与扩展独有的 `aesir-router` 和两篇实战模板合成一处：11 个技能 + 2 篇模板。包内只保留一份 `TuanjieCowork~/README.md`，改写为"怎么下载这个扩展、怎么装"的导流文档——团结 Cowork 用户稀疏克隆 `.codely-cli/extensions/AesirFrameworkGame`（`git clone --depth 1 --filter=blob:none --sparse`，CNB 优先、GitHub 兜底）后 `codely extensions install ... --scope workspace`，或直接拷进 `<工程>/.codely-cli/extensions/`（目录即插即用）；不用 Cowork 的开发者从同一处取 `skills/` 拆进自己的 AI 工具。`scripts/sync_from_packages.py` 随第二份主位一起删除，`scripts/validate.py` 新增"包内不得再出现 `TuanjieCowork~/Skills`"守护。根 `README` / 两包 `README`（中英）的技能链接、结构树与模式决策链接同步改指扩展内文件。**Why:** 两个包各自维护技能时，跨包交叉引用只能写"另一个包里的那篇"——架构技能要教 RAM 模块用法、模块技能要指回架构，开发者只装一个包时链接就断；合成一个扩展后 `aesir-router` 先做依赖门禁再分派，跨包互链退回同级相对路径，装一次就全在。**边界：** 仅 AI 技能与文档分发形态变更，无运行时代码改动；unitypackage 与 UPM 形态本就不含技能，不受影响。
- **扩展新增「依赖门禁」三条硬规则** — 写进扩展 `CODELY.md`、`aesir-router`（完整判定表）、`aesir-framework`、`aesir-boot-scene` 与四个模块技能顶部：①**触发条件**——先探测工程实际装了哪个包（`manifest.json` / `packages-lock.json` / `Library/PackageCache` / 内联 `Assets/Runestone/*` / 能否 `using` 编译），缺 RAA 则全部技能失效、缺 RAM 则四个模块技能失效，缺包时禁止改用原生 `SceneManager`、自建 Canvas 栈、`PlayOneShot`、`static event` 总线顶替；②**记忆读取**——必须先 `read_memory` 并看工程约定文件，记忆明确"不要安装 RAM 包 / 只允许 RAA"就不装，只在已装能力范围内做事；③**询问与安装**——记忆未明确禁止时**必须**用选择题询问开发者，问句说清装哪个包、从哪装、会写 `Packages/manifest.json` 并从网络下载，线路固定 **CNB 优先、GitHub 兜底**，两个都缺时先 RAA 后 RAM，只缺 RAA 时走菜单 `Tools/Aesir/Modules/Install Dependencies`。**Why:** 技能容易在缺包时"顺着用户话往下编"——拿原生 API 假装框架能力，或静默往 `manifest.json` 里塞依赖；前者产出跑不通的代码，后者越过开发者的环境与依赖决策（部分团队明确只要架构层）。把"探测 → 读记忆 → 询问"定成顺序不可颠倒的三步，AI 才有稳定行为。**边界：** 纯技能正文与扩展上下文变更，无运行时代码改动。

- **PlaneWar 迁出包外，成为宿主工程的完整游戏案例** — 纵版射击 PlaneWar 从包内 `Samples/PlaneWar`（连同 `Samples~/` 镜像）迁至仓库根 `Assets/PlaneWar/`，按实际游戏项目分层（`Art/` / `Prefabs/` / `Scenes/` / `Scripts/` / `Materials/`），场景改名 `PlaneWar.unity`；**同时从 `package.json` 的 samples 清单移除**，Getting Started 窗口的「实战示例」分组、分组排序与图标分支一并删除（可导入示例回到 11 个）。**身份随之改变：** 脚本不再是"示例"——类名去 `Sample` 前缀（`PlaneWarGameManager` / `PlaneWarPlayer` / `PlaneWarEnemy` / `PlaneWarEnemySpawner` / `PlaneWarBullet` / `PlaneWarGameHUD`）、命名空间改 `PlaneWar`、程序集改 `PlaneWar.Mono`、整文件 `#if UNITY_EDITOR` 包裹**移除**（案例正常编译进玩家构建，也不再被示例场景构建剔除规则拦截）。所有 `.meta` 随文件一起移动，GUID 不变，场景与预制体对脚本/资产的引用无需重连。**Why:** 包内示例的定位是"单个 API 的最小用法"，整文件 `#if` 包裹与场景构建剔除都服务于"示例不进玩家包"；而一款能从头玩到尾的游戏恰恰要能打包、要能当 `Assets/` 形态的真实参考工程——两种身份混在 `Samples/` 里，既让包体背着完整游戏，又让案例永远进不了构建。**边界：** 无框架运行时代码改动；`Third Party Notices.md` 移除 Goldmetal 素材条目（精灵已不随包分发，授权声明留在 `Assets/PlaneWar/README.md` 与根 README）
- **AI 技能包独立成 `TuanjieCowork~/`（两个包，仅此一处）** — 原挂在 `Documentation/` 下的 AI Skill 迁出为包根 `TuanjieCowork~/Skills/<skill-name>/`，目标是「开发者拿到这个目录就能导入团结 Cowork」：每包一份 `TuanjieCowork~/README.md` 给导入命令（`codely skills install "<路径>/Skills/<name>" --scope user|workspace`）与获取路径（仓库内 `Assets/Runestone/<包>/TuanjieCowork~/Skills/`、UPM `Packages/<包ID>/TuanjieCowork~/Skills/`）。**刻意不设无波浪线的 `TuanjieCowork/` 主位：** 尾随 `~` 的目录不被 AssetDatabase 导入、不生成 `.meta`、也不进 unitypackage（`build_unitypackage.py` 的 `_is_ignored_name`），因此 AI 内容不会进入任何 Unity 工程、也不会分发给 unitypackage 用户。技能互链只用同级相对路径、不链接 `Documentation/` 内文件——单个技能目录可独立拷走。**Why:** `Documentation/` 的定位是"给人读的使用文档"，技能是"给 AI 加载的指令集"，混在一处既让文档目录里出现可执行技能，又让 AI 内容被迫随包进入工程。**边界：** 仅文档与分发形态变更，无运行时代码改动；unitypackage 用户拿不到技能包（需要就走 Git URL 或克隆仓库）
- **分发：unitypackage 整目录剔除单元测试（`Tests/`）** — 打包脚本 `.github/scripts/build_unitypackage.py` 新增包根排除表 `EXCLUDED_ROOT_DIRS = {"Tests"}`，三个 Release 产物（`AesirArchitecture` / `AesirModules` / `AesirFramework`）的 unitypackage 与配套 `.github/update-info.json` 文件清单均不再包含包根 `Tests/`（连同目录自带的 `.meta`；RAA 31 条、RAM 71 条）。**Why:** 包内用例断言的是框架内部契约，对使用者没有价值；一旦以 Assets 形态导入，测试程序集就会在消费者项目的 Test Runner 里与该工程自己的测试并列——几百条框架用例混进来后，筛选与红绿判读全变噪音。**按整目录剔除而非只删 asmdef：** 残留的测试脚本会并入 `Assembly-CSharp` 并因 NUnit 引用失效报 `CS0246`，比不删更糟。**边界：** 仅 unitypackage 导出线剔除；UPM（Git URL / `*-latest` 分支）形态维持现状——Package Manager 默认不编译包内测试程序集（需 Project Settings → Testables 主动 opt-in），不会污染消费者工程。存量安装的残留由更新器「上次清单 − 新版清单」差集在下次更新时自动清理（连带 `.meta` 删除与空目录回收）
- **包内 `Documentation/` 目录取消（两个包）** — 英文说明 `Documentation/README_EN.md` 升到各包根 `README_EN.md`（`.meta` 随之移动、GUID 不变），使用文档（RAA `observable-collections.md`、RAM 五篇模块文档）只保留在尾随 `~` 的 `Documentation~/`；`Documentation/` 整目录与 `Documentation~/README_EN.md` 一并删除，根/包 README 的徽章、链接与结构树同步改写。**Why:** `Documentation/` 在 `Assets/` 可见区，Unity 会把里面的 `.md` 当资产导入、unitypackage 也照发，而使用文档在文档站已有权威副本；`~` 目录已覆盖"随包分发但不进工程"，再留一个无 `~` 主位只是双份维护。**代价：** unitypackage 用户不再随包拿到使用文档（读文档站或克隆仓库）。**边界：** 仅文档与分发形态变更，无运行时代码改动

### [architecture] Aesir Architecture

**Added**

- **`AesirTimer` 计时器原语** — `Runtime/Modules/Timer/AesirTimer.cs`（与 Observable / Event / Locator 同级的**内置功能模块**，不再放在 `Common`）：框架驱动的倒计时器，调用即开始、到期自动出队，让纯 C# 的 Model / Service / Command 不借 MonoBehaviour、不借协程即可延时与做冷却进度。**每个计时器是一个独立实例**（时长 / 剩余 / 时间源 / 回调都挂在实例字段上），注册表只保存"哪些实例还活着"用于每帧推进——因此既可持有引用读 `Progress` 直接喂 UI 进度条，也可创建后丢弃引用（到期自动出队，不泄漏）。同时提供 `AesirTimer.NextFrame(...)`（此后第一次结算执行一次，与"当帧执行"的边界有明确语义）与 `unscaled` 选项（暂停菜单 / UI 动画不受 `Time.timeScale` 影响）。注入**复用既有 `AesirPlayerLoop`**（`BeforeUpdate` + `order: int.MinValue`）而不是自行 `PlayerLoop.SetPlayerLoop`，直接继承注入自愈（第三方 SDK 覆盖 PlayerLoop 后不会静默失效）；结算期与执行期两阶段分离，回调内新建 / 取消无需挂起队列；单趟扫描 + 就地压实保持 O(n)、零分配，且同帧多个到期严格按创建顺序回调。**有意不做**：`Start`（工厂即开始）、自带 `Tick` 的不自驱形态（有 `Update` 的地方用本地 float 字段，不与既有路径重复）、正计时秒表（永不结束的计时器是泄漏源，用 `Time.time` 差值）、对象池。重复执行与实例级暂停由随后补齐的 `Every` / `Pause` / `Resume` 承担（见下一条）。**归因修订**：0.30.0 移除 `AesirScheduler` 的依据是"全仓零使用"，但根本原因是它的 `Delay(s, cb)` 形态表达不出"可重复 + 可查询"这两类真实用例（PlaneWar 全部计时都属于这两类，因此"最该用的场景恰恰用不上"）；新原语以单一实例类型同时覆盖两者
- **`AesirTimer` 单元测试** — `Tests/Editor/AesirTimerTests`（15 用例：累加到期、同帧保序、回调内新建延后一帧、取消互斥、零时长与 `Progress` 边界、`Restart` 幂等、`NextFrame` 两种时机、`unscaled` 时间源，及 `Every` 无限/有限重复与跨多间隔卡顿只回调一次、`Pause` 冻结与 `NextFrame` 恢复对齐、`Restart` 复位暂停的重复计时器）+ `Tests/Runtime/AesirTimerTests`（3 用例：真实 PlayerLoop 跨帧到期、`NextFrame` 落在下一帧、`timeScale = 0` 时只有 unscaled 推进）
- **`AesirTimer.Every` / `Pause` / `Resume` / `RemainingExecutions`** — 补齐"重复执行"与"实例级暂停"两类真实需求。`Every(interval, onTick, repeatCount = -1, unscaled = false)`：首次回调在 `interval` 之后，`repeatCount < 0` 无限、有限次数用尽自动出队转 `IsFinished`、`0` 表示一次也不执行；**一帧卡顿跨越多个间隔只回调一次**（重新装填用 `= duration` 而非 `+=`），避免"越慢越忙"的回调雪崩。`Pause()` / `Resume()` 只挂起单个实例（`unscaled` 同样有效），暂停期间保留在注册表、`Remaining` 与 `Progress` 冻结；`Resume` 对 `NextFrame` 形态会重新对齐结算周期号，不会"恢复即到期"。`Restart()` 语义扩展为"完整重来"：剩余时间、执行计数、暂停态一并复位。`RemainingExecutions` 返回"从此刻起还会回调几次"（无限为 -1，结束/取消为 0）
- **`AesirTimer` 调试面板（Odin 版 + IMGUI 兜底版）** — `Tools/Aesir/Architecture/Timer Debugger`（priority 996，装了 Odin 时经 `OdinWindowOpener` 路由到 Odin 版）。**拉取与重绘分离**：工具栏可调拉取节奏（按时间 0.05–10 秒 / 按帧 1–600，`EditorPrefs` 持久化，默认 0.5 秒），只有到点才枚举注册表并重建行快照，其余重绘只读缓存——面板开销与计时器数量、重绘频率解耦。逐行显示状态（运行中 / 已暂停）、形态（单次 / 下一帧 / 重复 ×N / 重复 ∞）、时间源（scaled / unscaled，`timeScale = 0` 标注冻结）、剩余秒数、进度条、已执行 / 总次数、**还剩几次**、存活时长、回调归属（Lambda 折叠成"类型.外层方法 λ"）；另附累计创建 / 到期 / 取消 / 结算帧统计。按紧迫度排序（已暂停靠后、其余按剩余时间升序），超过 200 行截断并标出总数
- **`AesirTimer` 字段检视** — 原生 `[CustomPropertyDrawer]`（状态词着色 + 进度条 + 单行摘要）与 Odin `OdinValueDrawer`，共用 `AesirTimerText` 的文案与颜色、`AesirTimerSummaryView` 的进度条与摘要外观。**前提**：原生 Inspector 只为可序列化类型创建属性，`AesirTimer` 字段需标 `[SerializeReference]`；Odin 侧需宿主是 `SerializedMonoBehaviour` / `SerializedScriptableObject` 或字段标 `[ShowInInspector]`。两者都不满足时用调试面板（零侵入），或给自己的组件写自定义 Inspector（见 `Samples/AesirTimer`）。绘制器取值走 `fieldInfo` 反射而非 `SerializedProperty.managedReferenceValue`——后者对 null 引用会顺手实例化对象

- **`AesirTimer` 示例** — `Samples/AesirTimer/`（+ `Samples~/` 镜像，已登记 `package.json` 的 `samples`）：延时 / 冷却 / 有限重复在进入 Play 后自动开始，其余动作经**自定义 Inspector 的按钮**触发（`NextFrame` / 无限重复 / `Pause` / `Resume` / `Restart` / `Cancel`；`ContextMenu` 走同一批方法，脱离示例脚本也能用）；左上角面板只读 `Remaining` / `Progress` / `RemainingExecutions` 画进度条，**没有任何驱动代码**（即「查询式计时」的用法示范），配 `Tools/Aesir/Architecture/Timer Debugger` 可对照同一批实例的运行时快照。另含 `SkillCooldown`——一个不继承 MonoBehaviour 的纯 C# 冷却模型（`TryCast` / `IsReady` / `Progress` / `Pause`），示范 Model 层如何持有计时器

**Changed**

- **AI 技能拆分：`aesir-framework` 一分为五** — 原单篇技能（169 行正文 + 11 篇 references）按"一个技能只回答一类问题"拆开：`aesir-framework`（入口：定位与五条核心裁决、Quick 三件套、十条关键约定、工程初始化、命名、技能地图）/ `aesir-tiers`（六档分级 + MVC 三档与 MVP 三档六份模板）/ `aesir-core-api`（ObservableValue、可观察集合、MiniEvent、Context 细节、AesirTimer、PlayerLoop、能力矩阵）/ `aesir-decisions`（模式选择 + 通知机制两张决策表）/ `aesir-pitfalls`（十条高频陷阱）。各技能的 description 收紧到自己的触发词，AI 按意图只加载需要的那一篇，不再"提到 Aesir 就整包进上下文"。同时**删除 `references/modules-api.md`**（RAM 四模块白名单 152 行）——RAM 的 `aesir-ui` / `aesir-events` / `aesir-audio` / `aesir-scene` 四个技能已逐条覆盖且以源码为准，两份说法并存只会产生冲突口径。配套：`pitfalls.md` 内容提升为 `aesir-pitfalls/SKILL.md` 正文，`mode-decisions.md` / `event-decisions.md` / 六份模板 / `core-api.md` 随各自技能迁移并修正交叉链接；包内 `README`、根 `README`、`CODELY.md` 的技能清单与 `mode-decisions` 链接同步改指新路径。**无运行时代码变更**
- **`AesirTimer` 面板重构：数据源与显示样式解耦** — `AesirTimerDebugModel`（行内含预格式化文案的 `AesirTimerInfo`）拆成四层：`AesirTimerSnapshot` / `AesirTimerStatistics` 只搬数据（状态枚举、秒数、次数、进度、回调归属，零文案零颜色）；`AesirTimerDebugSource` 负责抓取节奏与汇总；`AesirTimerText` 是把快照翻成中文文案与颜色的样式层；`AesirTimerSummaryView` 是"进度条 + 单行摘要"的外观。IMGUI 窗口、Odin 窗口、原生绘制器、Odin 绘制器全部改为消费快照——换一套面板样式只写新视图，抓取与数据不动
- **`AesirTimer` 面板在编辑模式下归零** — 数据源在非 Play 模式不再枚举注册表、不读累计计数，统计行与表格恒定为零（此前退出 Play 后可能残留上一个会话的"累计创建 / 累计到期 / 结算帧"）；Play 状态切换那一刻立即重抓并重绘，面板不会滞后一个拉取间隔
- **`AesirTimer` 示例补自定义 Inspector** — `AesirTimerSample` 把展示数据抽成内部 `TimerRow`（标签 / 状态 / 明细 / 进度 / 颜色），运行时 `OnGUI` 面板与 `AesirTimerSampleInspector` 共用同一份行数据、各用一套样式（与调试面板的解耦同构）；Inspector 提供四组动作按钮（编辑模式下整组禁用），播放中约 10 Hz 重绘。示例脚本仍整文件 `#if UNITY_EDITOR` 包裹（并入示例程序集 `Scripts/`，由 `AesirSamplesScriptGuardTests` 守护）

**Fixed**

- **Getting Started「打开场景」强制另存临时场景** — `AesirGetStartedService.OpenSampleScene` 原用 `EditorSceneManager.SaveOpenScenes()` 一次性保存全部打开场景，对无资产路径的临时场景（新建未保存 / 崩溃恢复出的 `Temp/__Backupscenes` 场景）Unity 无处可写，只能弹出另存为面板强制命名——点示例卡的「打开场景」时先被这个面板挡住，只能取消（而取消即中止切换）。改为「有路径的场景静默落盘（示例导航不打断）+ 无路径的临时场景跳过静默保存、走 Unity 标准的保存询问（不保存 / 取消 / 保存）」，取消才中止切换；Toast 去掉"切换前的场景已保存"

**文档同步**

- **架构决策落文档：暂不提供 MVVM（2026-11-16 裁决）** — 新增 `AesirFramework-Skill/references/mode-decisions.md`（模式选择速查 + Unity 官方立场调研 + 不提供 MVVM 的五点论述 + 重评触发条件）；README / README_EN 模式定位段、CODELY.md 设计基调、SKILL.md 核心裁决与 references 索引、包内 README_EN 同批对齐口径。**Why:** Unity 官方最佳实践只教 MVC/MVP（[官方教程](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns) / 视频系列），MVVM 的核心增量是数据绑定引擎，与轻量、Unity 原生优先定位相悖，`ObservableValue<T>` 已覆盖状态通知。快速开发首推 MVC 不变，MVP 保留官方范式可选地位；无任何运行时代码变更。决策记录见 Aesir-Notebook `decisions/architecture-core.md` 第十一章
- 站点 `Scripting API` 新增 `AesirTimer` 页（SDG 重生成）；`architecture/features.md`「延时与下一帧」重写为计时器 + 四路径选择表；`product/features.md` 能力矩阵与设计边界同步（原"时间调度原语：不做"改为"只保留 `AesirTimer`"）；包内 `AesirFramework-Skill` 的 `core-api.md` 增补计时器一节；同批删除 jam 实战手册 `jam-playbook.md`（其核心缺口已被 `AesirTimer` 覆盖，工程初始化要点并入 `SKILL.md`）

### [modules] Aesir Modules

**Added**

- **世界空间 UI Canvas 预设（`WorldSpaceUICanvas`）** — 补齐 UI 模块缺失的 `RenderMode.WorldSpace` 预设：组件挂在场景物体上（或经 `UIRoot.CreateWorldSpaceCanvas(target, name, config)` 运行时创建）即自动接线 Canvas / RectTransform(square) / CanvasScaler(ConstantPixelSize) / GraphicRaycaster，子树归入 UI 层(5)，默认 sortingOrder 450（面板层 100–400 与窗口 ≥500 之间）。支持跟随父级变换或显式 `FollowTarget` + `PositionOffset` 偏移，以及 `FaceCamera` / `Billboard`（None / YLocked / Full）+ `FlipFacing` 朝向控制。世界空间 UI 是与 Panel / Window 并列的第三种形态，**不进 UIModule 注册表与蒙版调度**，生命周期随宿主场景物体；配置走独立链（组件字段 → `UIRoot.WorldSpaceCanvasConfig` → `UICanvasConfigSO.CreateWorldSpaceDefault()`），`ApplyToCanvas` 在世界空间配置下跳过屏幕缩放字段写入，避免 Screen Scale 模式污染世界空间 Canvas
- **世界空间 Canvas 预设 EditMode 守护用例** — `Tests/Editor/UI/WorldSpaceUICanvasTests.cs`（7 用例）：默认配置、Canvas 接线、世界空间配置跳过屏幕 Scaler、sortingOrder / UI 层、显式跟随目标与偏移、运行时创建入口与配置传递、空目标防呆

**Changed**

- **AI 技能迁出包外：`TuanjieCowork~/Skills/` 删除，只留一份导流文档** — 四个模块技能（`aesir-ui` / `aesir-events` / `aesir-audio` / `aesir-scene`）全部并进仓库根整包扩展 `.codely-cli/extensions/AesirFrameworkGame/skills/`；包内 `TuanjieCowork~/` 只剩 `README.md`，内容改为"怎么下载这个扩展、怎么装"。模块技能顶部新增**依赖门禁**指引：工程缺 RAM 或 RAA 时，AI 先探测、再读记忆、记忆未明确禁止才询问是否经 Git URL 安装，不得改用原生 `SceneManager` / 自建 Canvas 栈 / `PlayOneShot` / `static event` 总线顶替。**Why:** 技能分居两个包时，"用 UI 模块要先读架构那包里的那篇"这类跨包引用只能靠文字描述，只装一个包就断链。**无运行时代码变更**
- **`Documentation/` 目录取消：英文说明升到包根，各模块使用文档只留 `Documentation~/`** — `Documentation/README_EN.md` 移到包根 `README_EN.md`（`.meta` 随文件移动、GUID 不变），`ui-module.md` / `event-module.md` / `audio-module.md` / `scene-module.md` / `script-doc-generator.md` 只保留在尾随 `~` 的 `Documentation~/`；`Documentation/` 整目录（含 `.meta`）与 `Documentation~/README_EN.md` 一并删除。**Why:** `Documentation/` 位于 `Assets/` 可见区，Unity 会把这些 `.md` 当资产导入、unitypackage 里也照发，而使用文档在文档站已有权威副本，`~` 目录已覆盖"随包分发但不进工程"的全部需求。**代价：** unitypackage 用户不再随包拿到使用文档。**无运行时代码变更**

---

## [0.32.0] - 2026-10-17

---

**仓库级变更 / Repository-wide**

- **AI 原生 Skill 文档集 + Scene/UI 全量核查修复** — RAA 包内三类 AI 文档（旧 AesirArchitecture-Skill / 常见陷阱清单 / 事件机制决策表）整合为自包含的 **AesirFramework-Skill**（全框架 AI 编码指南 + 六档模板 + 模块速查 + Jam 实战手册，默认档位口径修订为 Quick 档），并新增 **AesirBootScene-Skill**（启动场景一键创建）；产品文档收敛为三类（英文 README / 使用文档 / AI Skill），内部文档迁至私有仓不再随包分发。RAM 落地 Scene / UI / Wrapper 全量核查修复批次（无 Odin Inspector 兜底、`Show`/`Open` 路径重载、Single 并发互斥、场景卸载对账等，详见 [modules] 节）

### [architecture] Aesir Architecture

**Added**

- **AI Skill 文档集整合（AesirFramework-Skill）** — 新建全框架 AI 编码指南（`Documentation/AesirFramework-Skill/`），整合收编项目全部 AI 相关文档：原 AesirArchitecture-Skill 六档模板（MVC/MVP × Quick/Standard/Strict）与 core-api 速查、常见陷阱清单（10 条）、事件机制决策表、Jam 实战手册（工程约定 / JamTimer / GameFlowModel / JamInput / UI 资产生成器 / 自检脚本 / 反模式清单，原私有规范文档首次随包分发）与新增 RAM 四模块 API 速查（UI/Scene/Event/Audio，基于 0.31.x 源码逐项实证）。**档位口径按最新裁决修订：默认按最低档（Quick）执行**——具体类注册、可写 `ObservableValue` 直接暴露、不建 Model/Service 接口、不做只读 property 包装、不用 Command/Query；升档为加法，触发条件成表
- **AI 启动场景 Skill（AesirBootScene-Skill）** — `Documentation/AesirBootScene-Skill/`：项目初始化阶段一键创建启动场景（主菜单场景）+ 启动脚本——空场景 + 唯一 `GameBootstrap` 物体（挂启动脚本 + AudioListener，无 Main Camera，杜绝编辑器 AudioListener 警告与重复渲染），登记 Build Settings index 0；含幂等的 `BootSceneBuilder` 编辑器脚本模板与六项验证清单

**Removed**

- **AesirArchitecture-Skill / 常见陷阱清单.md / 事件机制决策表.md（独立文档收编）** — 三者内容已全部收编进 AesirFramework-Skill 的 SKILL.md 与 references/（用户拷走单个 skill 目录即自包含可用）；独立副本按裁决删除，README 文档地图与结构树同步改指新 skill
- **产品文档精简：内部文档迁出产品包** — `Documentation/` 收敛为纯产品文档三类（英文 README / 使用文档 / AI Skill）：内部审查报告 `Docs/Architecture-Review.md` 与演进记录 `设计变更记录.md` 迁至开发者私有文档仓（Aesir-Docs），不再随 unitypackage 分发；README 结构树同步移除对应条目、`Documentation~` 镜像同步移除；后续废弃机制的历史演进记录改写入私有仓的《设计变更记录》

### [modules] Aesir Modules

**Added**

- **世界空间 UI Canvas 预设（`WorldSpaceUICanvas`）** — UI 模块此前只有 ScreenSpaceCamera 的层 Canvas 与窗口根 Canvas，缺少跟随世界空间对象的渲染根。新增第三种并列形态：`WorldSpaceUICanvas` 组件（菜单 Add Component → Aesir Modules → UI）在 Awake 自动接线 `RenderMode.WorldSpace` Canvas + 正方形 RectTransform + CanvasScaler(ConstantPixelSize) + GraphicRaycaster，子树归入 UI 层(5)，默认 sortingOrder 450（面板 ≤400 / 窗口 ≥500 之间）；支持随父级移动或显式 `FollowTarget` + `PositionOffset`，以及 `FaceCamera` / `Billboard`（None / YLocked / Full）+ `FlipFacing` 朝向控制。`UIRoot.CreateWorldSpaceCanvas(target, name, config)` 运行时创建；配置走独立链（组件 → `UIRoot.WorldSpaceCanvasConfig` → `UICanvasConfigSO.CreateWorldSpaceDefault()`），与屏幕空间配置互不覆盖。**不进 UIModule 注册表与蒙版调度**，生命周期随宿主场景物体（细节见包内 `Documentation/ui-module.md`「世界空间 UI Canvas 预设」节）。配套：`UICanvasConfigSO` 新增 `ApplyToWorldSpaceCanvas` / `CreateWorldSpaceDefault`，`ApplyToCanvas` 在世界空间配置下跳过屏幕缩放字段写入；EditMode 守护用例 7 条
- **无 Odin 环境的 Scene/配置 Inspector 兜底** — 新增 `SceneAssetWrapperDrawer`（原生 PropertyDrawer）与 `SceneModuleConfigSOEditor`（原生 CustomEditor），均 `#if !ODIN_INSPECTOR` 包裹（Odin 在场时整体剔除、面板效果仍由 Odin Processor 提供）：未安装 Odin 时 `SceneAssetWrapper` 也能在 Inspector 拖拽赋值、看状态行（与 Odin 版同源着色）并使用"添加到 BuildSettings / 启用"一键修复；`SceneModuleConfigSO` 的启动场景与进度上限可在 Project 窗口直接编辑（此前两个 internal 字段无任何可视编辑途径，Inspector 只剩空面板）。配套：一键修复方法与着色方法从 private 放宽为 internal（`nameof` 绑定与既有测试反射不受影响），Runtime 程序集补 `InternalsVisibleTo("Runestone.AesirModules.Editor")`
- **`Show<T>(string path)` / `Open<T>(string path)` 重载** — 位置参数直接传资源路径：`Show<T>("UI/Xxx")` 的字符串此前会命中 `object payload` 形参被吞掉、随后报"未注册预制体且未提供 path"且不揭示真实原因；新重载消除该陷阱（原 `payload, path` 双参版不变）
- **外部场景卸载自动对账** — SceneModule 订阅 `SceneManager.sceneUnloaded`：经原生 `SceneManager` API 卸载掉叠加追踪中的场景时自动移出记账并告警（此前完全绕过记账、`AddedScenePaths` 持续虚报，只能等下次批量卸载才自愈）；顺带在宿主失活/销毁时配平批量卸载的重入深度（协程被中断时 finally 不保证执行）

**Changed**

- **查询类静态 API 不再创建模块实例** — `UIModule.Get<T>()` / `ContainPrefab<T>()` / `GetWindow<T>()` / `ContainWindowPrefab<T>()` 改经 `TryGetExisting` 非创建式取值：无实例（场景卸载、启动即查询、编辑器期探测）时返回 `null` / `false`，不再凭空创建 `[Aesir Modules]` 宿主树（与 SceneModule / AudioModule 的既有口径对齐）
- **Single 加载并发互斥** — 进行中的 Single 期间收到新 Single 请求：同路径幂等忽略（告警、不触发回调，回调交给进行中的那次）；异路径拒绝并触发 `onFailed`（此前两个 Single 各起一条流程，先完成者取回已被后者换掉的场景，产生伪错误、事件双广播）
- **裸场景名与完整路径双支持** — `LoadSceneSingle` / `LoadSceneAdditive` 记账取回场景时按路径查找失败后按名回退（`LoadSceneAsync` 本身两者都接受）：传裸名不再产生"加载完成但未能按路径取回有效场景"伪错误；**推荐完整资产路径**（`Assets/.../Xxx.unity`，BuildSettings 粒度即路径、无重名歧义）
- **面板克隆子树递归归入 UI 层** — 面板实例化对齐窗口侧的 `SetLayerRecursively`：GameObject.layer 不随父级继承，预制体内非 UGUI 渲染器（如 SpriteRenderer）此前会因 layer 0 被 UICamera 的 cullingMask 挡掉不渲染，与窗口行为不对称
- **引用注册后带 path 调用给出诊断** — 经 `RegisterPrefab` / `RegisterWindowPrefab` 注册的条目再带 `path` 调用 Show/Open 时输出"path 被忽略"警告（此前静默失效）；加载器初始化收敛为惰性（Edit Mode 下 `AddComponent` 不触发 Awake 时首次 path 加载不再 NRE）；面板/窗口的加载失败文案按契约分派，不再一律写"面板"

**Fixed**

- **失活预放置的 SceneModule 实例不再被采纳** — 预放置模块所在 GameObject 处于失活状态时跳过（失活物体无法启动协程，采纳会让首次加载直接抛 UnityException），改为运行时新建并告警；UI 示例场景（SampleForUIBasic）主相机 cullingMask 排除 UI 层与 TransparentFX（此前 Everything 与自家"主相机须排除 UI 层"规则相悖，照抄示例即 UI 双渲染）

## [0.31.2] - 2026-10-06

---

**仓库级变更 / Repository-wide**

- **编译告警清理** — RAA 的 `IGenericLocator<T>` 删除与 `IDisposable.Dispose()` 签名完全相同的冗余声明，消除 `CS0108` 告警；接口契约、实现类与调用点零变化。文档站同步该 API 页（方法摘要表 / 成员详情段 / 类级备注）

### [architecture] Aesir Architecture

**Changed**

- **`IGenericLocator<T>` 删除冗余的 `Dispose()` 声明（编译告警修复）** — 接口已继承 `IDisposable`，另行声明同名同签名成员只是隐藏继承成员并触发 `CS0108`；删除后契约不变（`IDisposable.Dispose()` 仍在），原声明上的语义文档（清空仅解除注册关系、不销毁被注册的实例；`AbstractContext<T>.Dispose` 经接口而非具体实现清空）上移到接口级 `<remarks>`

### [modules] Aesir Modules

**Changed**

- **文档同步（无代码变更）** — 源码与 0.31.1 一致；本次仅随 RAA 的告警修复同步版本号

---

## [0.31.1] - 2026-09-29

---

**仓库级变更 / Repository-wide**

- **文档补丁版本（两包源码与 0.31.0 一致，无功能变更）** — 本轮内容全部落在公开文档站（AesirFramework-Docs）与仓库记忆，源码零改动：① **Scripting API 页全量重生成**至 0.31.0 口径（RAA 131 页 / RAM 153 页，9 个程序集 284 类型）——新增 `IView<T>`、`AesirPlayerLoop` 家族、`AudioChannel`、`SceneModuleUniTask`、`NiceTypeName`、`SceneModuleSettingsWindow(Odin)` 等页，移除 `Internal/ListExtensions`、`Editor/SceneManagerWindow`；② **修复站点侧栏 API 导航缺陷**——导航路径前缀重复（`architecture/scripting-api/architecture/scripting-api/…`）导致全部 API 链接 404，修复后 284 条导航目标全部有效且与页面一一对应；③ **内容页对齐 0.31.0 共 27 处**（示例总数 9/10 → 11、`RuntimeInitializeLoadType` 的登记状态与程序集约束、已删除的 `RegisterCustomLifecycle` 用法示例、`AesirPlayerLoop` 自愈按帧节流口径、双注册表收 internal、Binder 编辑器工具链不随 Player 打包、包不再声明测试框架依赖，以及 `IView<T>` / `GetAllEntries` / `ClearListeners` 接口面 / `EventModule` DDOL / `BinderEditorSettings` 持久化 / `Channels` / `AudioChannel` 等新能力补录）；④ **补第三方素材出处**——PlaneWar 示例使用的 Vertical 2D Shooting BE4（Goldmetal）在站点补上版权与授权口径（与包内 `Third Party Notices.md` 对齐）

### [architecture] Aesir Architecture

**Changed**

- **文档同步（无代码变更）** — 源码与 0.31.0 一致；本次仅同步公开文档站与仓库记忆

### [modules] Aesir Modules

**Changed**

- **文档同步（无代码变更）** — 源码与 0.31.0 一致；本次仅同步公开文档站与仓库记忆

---

## [0.31.0] - 2026-09-29

---

**仓库级变更 / Repository-wide**

- **三轮审查修复全量落地（复核 / 终审 / 修复优化方案）** — 覆盖初始化语义、程序集边界、静态重置、日志规范、持久化与分发裁剪等 100 余项（构建期含破坏性 API 变更，详见两包 CHANGELOG）。附带两项仓库级设施：① `auto-publish-branches.yml` 在 `git subtree split` 后剔除开发侧 `Samples/` 与 `Documentation/`（UPM 产物只保留 `~` 镜像）——两套镜像带相同 GUID，原样推送会让消费工程无条件多出样例程序集、且经 Package Manager 导入样例时撞 GUID；② 开发仓库接入 UniTask（`com.cysharp.unitask`，UPM Git URL）用于双态验证，实测确认 **asmdef 的 `versionDefines` 产生的宏只对声明它的那个程序集可见**——凡以某宏作 `defineConstraints` 的程序集必须各自再声明一份对应的 `versionDefines`，漏声明会被 Unity 静默排除出编译管线（零报错、用例整体消失）

### [architecture] Aesir Architecture

**Added**

- **`IView<T>` 泛型表现层接口** — 对齐 `IController<T>` / `IPresenter<T>` 的默认接口实现（DIM）形态：声明泛型参数即自动绑定 `AbstractContext<T>.Instance` 单例。View 适配对（`AesirView<T>` / `MonoView<T>`）改经 DIM 绑定并删除手写显式实现；VC 适配对改用 `IController<T>`（View 角色保持非泛型 `IView` 声明，避免双 DIM 冲突）
- **`IGenericLocator<T>.GetAllEntries()` 诊断成员** — 近失识别等诊断路径经抽象取注册键值对，接口同时继承 `IDisposable`

**Changed**

- **`AesirArchitecturePlayerLoop` → `AesirPlayerLoop`、`AesirArchitectureLifecyclePhase` → `AesirLifecyclePhase`（破坏性改名）** — 该类型是跨包共用的框架级帧钩子工件，按命名规范精简去包名段；宿主 `AesirArchitecture` 与日志门面 `AesirArchitectureDebug` 保持全名（与 RAM 成对）。调用点改 `AesirPlayerLoop.Register(AesirLifecyclePhase.BeforeUpdate, …)`；文件同步 `git mv`（GUID 不变）。自愈检测改按 `Time.frameCount` 每帧至多复查一次（手动 `EnsureInjected()` 与 `Initialize()` 仍无条件执行）
- **初始化语义修正（破坏性修复）** — `Initialize()` 曾在 `Configure()` 之前就置位内部标志，使 `Configure()` 里注册的每个模块**当场初始化一次、遍历时再初始化一次**、且两阶段顺序被打乱。现改为「集体初始化未完成时注册只登记、完成后注册立即初始化」，遍历期间注册的模块由「重复取快照直到没有未初始化模块」同轮补齐
- **`AbstractContext<T>.Dispose()` 由 `virtual` 收为非虚（破坏性）** — 定制点统一为 `OnDispose()`，杜绝子类覆写 `Dispose()` 漏调 `base` 时单例缓存不清、`Initialized` 残留的僵尸上下文；收尾段移入 `finally` 保证不变量
- **容器依赖接口化与快照契约统一（DIP）** — Model / Service 容器字段改声明 `IGenericLocator<T>`；`GetAll()` 与 `GetAllEntries()` 均物化为快照（枚举期间注册/注销不再抛"集合已修改"）；`ClearListeners()` 补进 `IObservableCollection<T>` / `IReadOnlyObservableValue<T>` 接口面；`RemoveListenerHandleCollection` 收 internal；三个 Odin AttributeProcessor 收 `internal sealed`

**Fixed**

- **域重载重置链路无异常隔离 + 先 Dispose 后置空** — 任一回调抛异常即中断后续全部重置；现逐回调 `try/catch`（记警告后继续）且先置空 `_instance` 再 `Dispose`
- **`AesirAssetPaths` 静态构造异常护栏** — 锚点定位的 AssetDatabase 调用抛异常会让类型整体初始化失败，此后更新器菜单 / 双窗口 / Getting Started / 构建剔除全部重抛 `TypeInitializationException`；现降级为单次可恢复的路径降级警告
- **更新器差集清理两处数据安全缺陷** — 对"新清单为空"补守卫（半截 `update-info.json` 曾会整包删光）；差集前缀改按包目录名从清单反推（安装根被移动时清理曾静默失效）
- **`ScriptingSymbolEditorUtilityTests` 改写真实宏导致 Test Runner 中途域重载** — 增删语义抽为纯函数，测试改纯逻辑断言
- **`ObservableDictionary` / `ObservableHashSet` 补 `[SerializeField]`**（注释早已宣称，字段漏标 → Odin 序列化上下文中初始键值/元素不持久化）；`ObservableHashSet.AddRange` / `RemoveRange` 先物化源序列（传自身作源曾留部分变更）；两个集合的「零分配」宣称修正为仅 `Invoke` 路径成立

**Removed**

- **`ObservableQueue<T>` 整体移除（破坏性）** — 四集合中使用频率最低且唯一没有写侧接口；内置家族收敛为 List / Dictionary / HashSet，需要队列时用上游 [Cysharp.ObservableCollections](https://github.com/Cysharp/ObservableCollections)
- **`AesirScheduler` 帧粒度时间调度器整体移除（破坏性）** — 自引入后全仓零使用（唯一调用点在自身测试），同一需求已有 `MonoLifecycleProxy` 帧代理与协程两条路径
- **`MonoLifecycleProxyExtensions` 整类移除（破坏性）** — 6 个扩展方法全仓零使用且均为一行转发；**更新器死入口 `FetchLatestReleaseSnapshotAsync`**；**`Internal/ListExtensions.cs` 整文件**

### [modules] Aesir Modules

**Added**

- **UniTask 驱动链 PlayMode 测试程序集** — `Runestone.AesirModules.Tests.UniTask` 覆盖 `SceneModuleUniTask` 全部 8 个公开 API（含入口即取消、加载中取消、宿主销毁不悬挂、进度归一化）；`defineConstraints` 双守卫，未装 UniTask 的工程整体不编译
- **日志门面补 `ScriptDocGeneratorTag`** 与**测试守护网三处**（`UIRoot.CreateInputModule` / `AesirEventUtility.KeyCache` 静态重置、重复实例销毁粒度——后者落在 PlayMode，引擎 EditMode 下 `Destroy` 两种粒度都是 no-op）

**Changed**

- **测试程序集按「是否依赖 Odin 类型」重新划分（破坏性）** — 原先编辑器测试程序集带 `ODIN_INSPECTOR` 门控，未装 Odin 时整程序集静默不编译、44 个用例消失且无任何报错。现分两层：真正依赖 Odin 类型的用例（Binder + ScriptDocGenerator 全模块）迁入门控程序集 `Runestone.AesirModules.Tests.Editor.OdinInspector`；其余留在基线程序集（保留 `Sirenix.*.dll` 预编译引用但移除门控——指向不存在程序集的预编译引用被 Unity 静默忽略，故有/无 Odin 两种环境同时成立）
- **Binder 编辑器工具链移出 Player 构建** — `BinderCodeGenerator` / `BinderEditorSettings` 回到运行时可见程序集（纯文本逻辑 + 整文件 `#if UNITY_EDITOR`），编辑器入口 `BinderMenuItems` 落 Odin 编辑器程序集；一度新建的模块级程序集 `Runestone.AesirModules.Editor.Binder` 整体撤销（按模块拆程序集会产生与既有程序集逐字段相同的重复锚点）
- **ScriptDocGenerator 运行时代码解除对 Odin 运行时程序集的依赖** — 新增 `NiceTypeName` 承接类型格式化（逐条移植 Sirenix 规则，27/27 输出一致）
- **`EventModule` 双注册表收窄为 internal（破坏性）**；**`BinderEditorSettings` 改为真持久化**（补 `[FilePath]` + 基类 `Save(true)`，重启编辑器后保留）；**`SceneEditorSettings` 各 setter 值相等早退**（消灭拖拽时逐 tick 写盘）
- **`UIRoot` 重复实例改 `Destroy(this)`（行为变更）**；`AesirModules` / `UIModule` / `UIRoot` 补非泛型单例静态重置；`AudioModule` 通道维度收敛为单一数据源 `AudioChannel`（新增通道改动点由约 20 处降到约 4 处，公开成员与 PlayerPrefs 键名逐字不变）；样例程序集 `autoReferenced` 归位为 `false`；**日志输出统一收敛到门面**（生产路径 50 余处裸 `Debug.Log*` 改走 `AesirModulesDebug`，控制台前缀形态变化、文本子串不变；`AesirDependencyInstaller` 因所在程序集零引用铁律保留裸日志）

**Fixed**

- **序列化数据层四处静默失效** — `UIRoot` 四层 Canvas 引用表因 `readonly` + 缺 `[SerializeField]` 永远以空列表进入运行时（层改名即双 Canvas 叠加渲染）；`SceneEditorSettings` / `RuntimeInitializeLoadTypeSettings` 的私有字段同样漏标（`ScriptableSingleton` 落盘为空、编辑器重启即回落默认）
- **面板 / 窗口的销毁反清理可被子类屏蔽** — `OnDestroy` 由 private 改 `protected virtual` 并在 remarks 强制调 `base`，同时 `UIModule` 增加按 Unity 假 null 驱逐已销毁记录的自愈
- **`EventModule` 预放置路线不受 `DontDestroyOnLoad` 保护**（补字段 + Awake 守卫）；**`FindAnyObjectByType` 跳过 inactive 预放置模块**（全模块统一为 `FindObjectsInactive.Include`，Inspector 配置不再被静默忽略）
- **`SubclassSelector` 下拉滤掉全部事件参数子类**（`IsDefined(..., inherit: false)` 改为继承判定，SO 资产化主路径恢复可用）；**`RaiseEvent` 重入时共享参数实例的 `Sender` 被内层覆写**（改为局部 sender 逐绑定重新断言）
- **`SceneAssetWrapper` 判等与哈希统一主键（行为变更）** — 原 `Equals` 按 GUID、`GetHashCode` 按路径，违反哈希契约会静默丢字典命中；现路径优先、任一侧无路径时回退 GUID，空包装器仍可作键；GUID 自愈分支补回写 Addressables 地址
- **`SceneModule` 场景事件改静态持有**（宿主被 Single 加载销毁后订阅永久失联）；`AddedScenePaths` 外泄内部可变列表改返回快照；`UnloadScene` 补"最后一个已加载场景"保护（改按真实场景数统计，排除 DDOL 伪场景）
- **更新器重载锁泄漏（整会话无法域重载）** — 收尾重构为「加锁移入 try + 局部配平标志 + 先解锁再清 Busy」，异常路径恰好解锁一次；配套 `SessionState` 兜底恢复
- **`ScriptDocGenerator` PropertyTree 域重载泄漏**（每次域重载 GC 报错）与**绘制期资产库操作**（单例解析收敛到 `OnEnable`、实例按域缓存）；`ScriptDocGeneratorUtility` 双 Front Matter 缺陷（重生成已带 FM 的文件会叠加两份）；调试检查模式 `ShowIf` 组合改单一复合条件（Odin 多个 `ShowIf` 是 OR 语义，该 bug 曾让 TypeData 列表无视调试开关常驻窗口）
- **UniTask 门控测试程序集从未参与编译（8 条用例静默消失）** — 该程序集自身漏声明 `versionDefines`；`SceneModuleUniTask` PlayMode 套件首次真跑另暴露两处用例缺陷（进度末值断言与生产语义相反、缺场景卫生被同学例遗留的双实例污染，现以"锚场景 + 按 Scene 句柄逐个卸载"根治）

---

## [0.30.0] - 2026-09-27

---

**仓库级变更 / Repository-wide**

- **Git 分支策略重构：版本分支废弃，改用常驻 `latest` 分支** — 旧策略（版本分支 `AesirArchitecture-v<版本>` / `AesirModules-v<版本>` 随发版轮换、旧分支随发版删除）下，消费者经 Git URL 钉住的分支会在发版后从远端消失（Package Manager 报 `Could not clone`），且每次升级都必须改 URL——无法一次输入持续更新。新策略：① `auto-publish-branches.yml` 每次推送 `main` 时按包目录 subtree split 滚动更新**常驻分支** `AesirArchitecture-latest` / `AesirModules-latest`（分支名永久固定，包内容即分支根目录），Git URL 一次输入持续可用，升级 = Package Manager 移除后用同一 URL 重新添加（或删除 `packages-lock.json` 对应条目重新解析）；② 钉旧版本改用 Release tag：`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/<包目录>#v<版本>`（tag 永久保留）；③ CI 自动清理远端残留的 `AesirXxx-v*` 版本分支。README（根 + 两包，中英 + Documentation~ 镜像）与文档站安装指引全部同步

### [architecture] Aesir Architecture

**Changed**

- **README 安装指引改锚常驻 `latest` 分支** — UPM（Git URL）安装 URL 由固定版本分支改为 `#AesirArchitecture-latest`，升级口径同步为「移除后用同一 URL 重新添加，无需随发版修改」

### [modules] Aesir Modules

**Changed**

- **`AesirDependencyInstaller` 补装 URL 常驻分支化** — 缺 Aesir Architecture 时一键补装的 Git URL 由「本包 version 动态拼接版本分支」改为固定常量 `https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest`（旧策略的版本分支随发版删除，拼接出的 URL 会失效）；移除版本推导函数（`ReadSelfVersion` / `BuildDependencyBranchName` / `BuildDependencyGitUrl`）与 `FallbackSelfVersion` 兜底常量（发版不再需要同步 bump，消灭易漏项），安装确认框与收尾日志文案同步；`AesirDependencyInstallerTests` 以常量 URL 守卫用例替代版本拼接用例（断言 URL 不含版本号）
- **README 安装指引改锚常驻 `latest` 分支** — UPM（Git URL）安装 URL（含 manifest.json 示例）改为 `latest` 分支，升级口径同步为「移除后用同一 URL 重新添加」

---

## [0.29.0] - 2026-09-27

---

### [architecture] Aesir Architecture

**Added**

- **Getting Started 窗口支持 UPM / 嵌入式安装的示例一键导入** — 未导入示例的卡片：整卡点击的 Toast 改为导入引导（「请点击右侧「导入 Sample」按钮导入 xxx Sample 案例」），右侧按钮由「去导入」（跳转 Package Manager 窗口）升级为「导入 Sample」——点击弹出 Unity 确认框（含示例介绍与导入后位置，可取消），确认后经 Package Manager 的 Sample API（`UnityEditor.PackageManager.UI.Sample`）直接导入到 `Assets/Samples/<包显示名>/<版本>/<示例显示名>/`；导入成功自动重扫示例清单，卡片即时切换为已导入态（可继续「打开场景」/定位）。示例已导入时幂等跳过；Package Manager 清单中匹配不到条目时以红色 Toast 提示兜底。IMGUI 兜底窗口与 Odin 版同步。新增测试 `AesirGetStartedServiceTests`（Sample 查找经参数注入伪造，不触碰真实 Package Manager）
- **`package.json` 新增 UPM 元数据链接字段** — `documentationUrl` 指向文档站 Architecture 分区、`changelogUrl` 指向文档站更新日志页：UPM（Git URL）安装后在 Package Manager 包详情页出现「View documentation」「View changelog」链接；README 安装指引（中英）同步补充具体升级操作——Package Manager 不对 Git URL 包显示更新提示，升级 = 移除旧包后重新添加新版本分支的 Git URL，或修改 `manifest.json` 中的分支名

**Removed**

- **PlaneWar 场景引用修复菜单** — 移除 `Tools → Aesir → Architecture → Samples → PlaneWar → Fix Scene References`（`PlaneWarSceneSetup`）——开发期用于一次性修复示例场景 HUD / Player 预制体引用的工具，引用已随资产固化进仓库，无需随包分发；示例 Editor 程序集 `Runestone.AesirArchitecture.Samples.PlaneWarMono.Editor` 一并移除。`RuntimeInitializeLoadType` 示例菜单显式 priority 995 接管 Architecture 组排序锚点，`Tools/Aesir` 菜单布局不变

### [modules] Aesir Modules

**Added**

- **`package.json` 新增 UPM 元数据链接字段** — `documentationUrl` 指向文档站 Modules 分区、`changelogUrl` 指向文档站更新日志页：UPM（Git URL）安装后在 Package Manager 包详情页出现「View documentation」「View changelog」链接

## [0.28.0] - 2026-09-27

---

### [architecture] Aesir Architecture

**Changed**

- **`Tools → Aesir → Check for Updates` 菜单按安装形态显隐** — 新增菜单 validate：扫描不到 Assets 形态的 Aesir 包安装（AesirAssetPaths 锚点定位安装根 + 解析 package.json，纯本地目录 IO）时菜单整体隐藏——纯 UPM（Git URL）安装的副本由 Package Manager 管辖，更新器没有管辖对象，显示菜单只会误导；Assets 形态安装（含与 UPM 混合并存）时照常显示。IMGUI 与 Odin 版窗口共用同一菜单入口，一处验证双窗口生效

### [modules] Aesir Modules

**Removed**

- **`package.json` 依赖声明整段移除（破坏性）** — ① Aesir Architecture 的 Git URL 依赖条目：Unity Package Manager 不支持在包内声明 Git URL 依赖（仅项目 manifest.json 可声明，Unity 官方硬规定），保留会使 UPM 单独安装本包直接失败（`Version 'https://...' is invalid. Expected a 'SemVer' compatible value.`）——移除后单装可成功，缺 RAA 时经菜单 `Tools → Aesir → Modules → Install Dependencies` 一键补装（菜单所在程序集零依赖，其余程序集编译失败时仍可用），安装教程改为两包分别添加；② `com.unity.test-framework` 硬依赖：测试程序集已有 `UNITY_INCLUDE_TESTS` 守卫（未安装 Test Framework 时整体排除），硬依赖非必需，只会把未安装 Test Framework 的项目强行拉入该包

**Changed**

- **测试程序集收敛（破坏性）** — 每包只保留 `xxx.Tests.Editor`（EditMode）与 `xxx.Tests`（PlayMode）两个测试程序集，Test Runner 不再出现第三个程序集折叠节点：`Runestone.AesirModules.Scene.Tests`（`Editor/Scene/Tests/`）并入包级 EditMode 程序集并迁移至 `Tests/Editor/Scene/`（文件 GUID 不变）；包级 EditMode 程序集 `Runestone.AesirModules.Tests` 改名 `Runestone.AesirModules.Tests.Editor`（对齐 RAA 命名模式，asmdef 移至 `Tests/Editor/`）；PlayMode 程序集 `Runestone.AesirModules.Tests.Runtime` 改名 `Runestone.AesirModules.Tests`（命名空间同步去掉 `.Runtime` 后缀）；5 处 `InternalsVisibleTo` 目标名同步更新
- **Scene 模块设置双窗口与无 Odin 编译修复** — `Editor/Scene/` 的设置类曾直接 `using Sirenix` 且无守卫（汇入主编辑器程序集 `Runestone.AesirModules.Editor`），无 Odin 消费者环境（unitypackage / UPM 均然）下该程序集编译失败、「Odin 可选」宣称不成立（UPM E2E 实测 108 个 CS0246，开发仓装 Odin 从未暴露）。修复：①`SceneEditorSettings` 留主程序集作纯数据层，Odin 展示特性整体 `#if ODIN_INSPECTOR` 包裹（数据读写零变化）；②Odin 版窗口 `SceneModuleSettingsWindowOdin`（原 `SceneManagerWindow`）迁至 `Editor/Scene/OdinInspector/` 经 asmref 汇入 ODIN 守卫程序集；③新增原生 IMGUI 兜底 `SceneModuleSettingsWindow`（持菜单入口，`OdinWindowOpener` 静态委托按 Odin 可用性路由，与包内更新器双窗口同款模式），未装 Odin 时展示等价信息量（两个开关 + 两个只读路径 + 手动搜集按钮）。菜单 `Tools → Aesir → Modules → Scene Editor Settings` 更名 **`Scene Module Settings`**（窗口标题同步）。无 Odin 环境 file: 双包 E2E 0 编译错误（修复前 108 个）、主项目 Odin 窗口真实绘制通过、EditMode 794/0/2 零回归
- **`Install Dependencies` 补装菜单适用范围扩展** — 除 unitypackage 只导入本包外，UPM 单独安装本包（缺 Aesir Architecture、核心程序集编译失败）同样触发该菜单一键补装；包内注释与 README 口径同步（此前「UPM 自动拉取依赖」的宣称失实——Unity 不支持包间 Git URL 依赖）

## [0.27.1] - 2026-09-27

---

### [modules] Aesir Modules

**Fixed**

- **UniTask 集成的程序集名错误（asmdef 引用名与宏维护器检测名）** — UniTask 的命名空间名 `Cysharp.Threading.Tasks` 被误当作程序集名使用（com.cysharp.unitask 包内 asmdef 实际名为 `UniTask`）：①核心与适配程序集的 asmdef `references` 解析不到任何程序集，含 UniTask 的消费工程刷新即报 `CS0246`（`'Cysharp'` / `'UniTaskVoid'` 找不到）；②`AesirUniTaskDefineKeeper` 按该名检测域内程序集恒为 false，unitypackage / DLL 安装形态下已装 UniTask 的工程全局宏 `AESIR_MODULES_UNITASK` 反被误删、UniTask 分支与适配程序集静默失效零报错（UPM 安装形态宏由 versionDefines 管理，未受影响——多数工程未察觉的原因）。现 references 改按程序集名 `UniTask` 引用；检测改为白名单（`UniTask`——asmdef 源码 / unitypackage 形态；`Cysharp.Threading.Tasks`——NuGet 预编译 DLL）；`AesirUniTaskDefineKeeperTests` 新增命名守卫 2 用例（白名单含真实程序集名 + 两处 asmdef 引用锁定），共 7 用例

架构包（Aesir Architecture）本版本无功能变更，随版本配套发布。

## [0.27.0] - 2026-09-27

---

### [architecture] Aesir Architecture

**Added**

- **更新器单包更新入口** — 包列表每行新增「更新」按钮（IMGUI 与 Odin 窗口同步），另一已知包在场且落后时确认框前置「配套版本警告」，提示但不阻止
- **「全部更新」升级为"补全 + 更新"语义** — 目标扩展为"过期包 + 缺失的已知包补装"（`ComputeUpdateTargets`），确认框逐包标注「更新 / 新安装」并前置缺包说明

**Fixed**

- **「全部更新」在 GitHub 直连不可用时卡死在下载进度条** — unitypackage 下载按「直连 → 镜像站代理（`ghproxy.net` / `gh-proxy.com`）」逐线路兜底，全部失败时异常附手动下载指引
- **更新进度条不可取消** — 下载阶段进度条改用 `DisplayCancelableProgressBar`，取消后温和收尾（区分已完成导入与未更新的包）
- **更新流程收尾异常导致程序集重载锁泄漏** — 收尾重构为配平守卫结构，任何异常路径恰好解锁一次；顺序改为「先解锁、再清忙碌标记」，不再存在死锁窗口
- **`AESIR_ARCHITECTURE` 宏确保器写入时机重入风险（预防性加固）** — 写宏推迟到 `EditorApplication.delayCall`，仅在符号缺失时写入
- **Tools/Aesir 组菜单排序随域重载抖动** — Getting Started priority -1000 → -980，稳定居 Tools/Odin 组之后并自动插独立分割线

**Changed**

- **移除 DDOL 关闭时的运行时 Warning 提醒日志** — 非 DDOL 提示完全由 Inspector 信息框承担
- **DDOL 开关字段前移至类声明首位** — 确立各单例类「DDOL 开关在最上」的统一排布
- **更新确认框文案重构** — `BuildUpdateConfirmation` 拆为全部/单包两个入口；`UpdatePackagesAsync` 返回 `UpdateResult`（已完成包 / 是否取消 / 未更新包）

**Removed**

- **移除更新器更新前自动备份机制（`.aesir-backup/`）** — 全量复制数千文件对消费者 git 仓库构成无谓噪音；回滚走 GitHub Releases 旧版 unitypackage 重新导入（确认框已明示），`BackupRunestone` / `UpdateResult.BackupPath` 等 API 一并移除

---

### [modules] Aesir Modules

**Added**

- **Scene 模块 UniTask 适配（新程序集 `Runestone.AesirModules.UniTask`）** — 安装 UniTask 时内部流程自动改为 UniTask 驱动，新增可 await 的 `SceneModuleUniTask` API（`LoadSceneSingleAsync` 等 5 个）；宏 `AESIR_MODULES_UNITASK` 由 versionDefines + 编辑器宏维护器自动维护
- **UI 模块全局配置资产 `UIModuleConfigSO`（单例）** — 窗口蒙版模式等模块级配置迁出 `UIModule` 序列化字段，不再要求预放置；加载器注册 → Resources 兜底 → 内存默认实例三级解析，编辑器自动创建兜底资产
- **场景模块全局配置资产 `SceneModuleConfigSO`（单例）** — 承载全局启动场景兜底 `bootstrapScene` 与加载进度归一化上限 `progressCap`，设计对齐 `UIModuleConfigSO`
- **Script Doc Generator 静态 API（`ScriptDocGeneratorAPI`）** — 面板的无 UI 等价入口，供自动化脚本与 AI 直接调用（按类型/程序集/文件夹生成，返回 `ScriptDocGenerationResult`）

**Changed（含破坏性）**

- **`SceneModule` 公开 API 静态门面化（破坏性）** — 全部公开成员改为静态（直接 `SceneModule.LoadSceneSingle(...)`），实例侧全私有（守护用例锁定）；顺带修正 `LastLoadedScene` / 事件自动属性的序列化残留隐患
- **窗口蒙版模式配置迁移至 `UIModuleConfigSO`（破坏性）** — 移除 `UIModule` 的 `maskMode` 序列化字段，升级后以配置资产为准
- **加载进度上限配置迁移至 `SceneModuleConfigSO`** — 常量 0.9 改为配置资产字段，消费端钳制 (0, 1]
- **移除各模块 DDOL 关闭时的运行时 Warning 提醒日志；DDOL 开关字段统一前移至类声明首位**
- **Script Doc Generator「调试检查模式」重排至窗口最底部** — TypeData 中间结果列表位于开关下方，提示三态化

**Fixed**

- **Script Doc Generator 调试检查模式关闭时 TypeData 列表仍显示** — 根因是 Odin 对同一成员的多个 ShowIf 为 OR 语义，现合并为复合条件属性（AND）
- **Script Doc Generator 调试模式警告信息框表达式解析错误** — `$value` 误用，改为 `@成员名` 根实例上下文解析
- **Script Doc Generator 窗口 PropertyTree 未释放** — `OnDisable` 释放并置空，消除 GC 警告
- **Script Doc Generator 绘制回调内解析资产库单例导致卡顿与 "GUIStateObj is deleted" 报错** — 单例解析收敛到 `OnEnable` + 按域缓存

---

## [0.26.0] - 2026-09-25

---

### [architecture] Aesir Architecture

**Added**

- **更新器检测线路可见化** — 检测结果新增线路模型（`ReleaseRouteKind` 直连 GitHub / 镜像站 / CDN 中转 + `DetectionAttempt` 各层尝试记录 + `ReleaseCheckResult`）：窗口显示「GitHub 直连是否可用（可用即版本信息 100% 实时）」与「最终获取线路」，新增「检测详情（各层尝试）」折叠区（含每层耗时与失败原因），结果来自 CDN 中转时额外给出延迟提示

**Changed**

- **更新器版本检测改为「直连 GitHub → 镜像站 → CDN 中转」三层兜底（修复新版本检测延迟）** — 此前 jsDelivr CDN 排在首位，其分支缓存最长约 12 小时，刚发布的版本在窗口里仍会显示为旧版本（实测：v0.25.1 发布 3 分钟后窗口仍报 v0.25.0）。现直连层依次尝试 Releases API、`releases/latest` 的 302 探测、仓库内 `update-info.json` 的直连 raw（单源超时 5 秒即落下一层），直连不可用才落镜像站（`ghproxy.net` / `gh-proxy.com`，代理 raw 内容、版本实时），最后才是 CDN 中转；只有 tag 的结果会按同 tag 校验补齐文件清单——拒绝陈旧清单，避免错删文件

**Fixed**

- **更新/检测缺少超时，进度条可能长时间卡住** — 连接检测与 unitypackage 下载补齐硬性墙钟上限：单源检测 5 秒、整轮检测 30 秒（超时后不再发起新请求并留痕）、下载「总时长 120 秒 + 连续 30 秒无进展」双判据（`UnityWebRequest.timeout` 只覆盖「完全无数据」，服务端慢速滴水时不会触发）；任一超时都会中止请求并抛明确异常，上层 `finally` 必定收起进度条
- **两个包连续更新时流程可能中途断裂（进度条停留 + 按钮提前可点）** — 导入 unitypackage 带来的脚本变更会触发域重载，异步流程随旧域消失导致第二个包等不到、进度条停在上一包的导入文案上，而 `Busy` 因 `[NonSerialized]` 被重置又让按钮可点。现整段更新流程用 `EditorApplication.LockReloadAssemblies()` 锁住程序集重载（实测能推迟编译后的重载），只在全部收尾后解锁一次；导入期间先收起本工具进度条避免与 Unity 自带导入条互相覆盖；另加域重载兜底收尾清理被强杀流程残留的进度条与重载锁
- **Odin 版更新器窗口正文被渲染成「禁用灰」** — Odin 对不可编辑属性（`[ReadOnly]`、只读属性）会推入 `GUI.enabled = false` 绘制，挂在同一属性链上的 InfoBox、列表标签、行文本与状态行全部呈禁用态（实测文字亮度约 128/255，正常约 196）。修复：只读成员与行视图字段一律标注 `[EnableGUI]`（Super 优先级 2.0 包在最外层），不可编辑语义不变；实测行文本亮度 128 → 196
- **Odin 版更新器窗口在域重载时抛异常（静态初始化器调用 AssetDatabase）** — `NoPackageText` / `HeaderSubtitleText` 原为 `static readonly` 字段，初始化器在 ScriptableObject 构造期运行而锚点定位内部要调 `AssetDatabase.GUIDToAssetPath`，导致类型初始化失败、窗口绘制中断（窗口开着时每次域重载必现）。修复：改为惰性静态属性

---

### [modules] Aesir Modules

- 与 Aesir Architecture 0.26.0 版本同步发布 — 本包无功能变更；Architecture 侧升级包内更新器（检测三层兜底与线路显示、超时补齐、两包连续更新的交互修复）

---

## [0.25.1] - 2026-09-25

---

### [modules] Aesir Modules

**Fixed**

- **PlayMode 场景套件把测试场景常驻 EditorBuildSettings（并被打进玩家构建）** — 此前经 `[InitializeOnLoadMethod]` 在编辑模式域加载期把两个测试场景登记为 enabled 条目且从不摘除，条目随 `ProjectSettings/EditorBuildSettings.asset` 落盘、进入玩家构建（本仓库该文件已入库这两条，本次一并清除）。现改为 `IPrebuildSetup` 在进入 Play 前的编辑模式阶段登记、`IPostBuildCleanup` 退出 Play 后按名摘除——条目仅存在于本次运行期间；另有域加载兜底清扫回收被强杀运行遗留的条目。新增 EditMode 守护用例 `SceneModuleTestSceneHygieneTests` 锁定「测试场景不得常驻 BuildSettings」
- **SceneModule 测试无法随包进入实际工程** — `SceneAssetWrapperTests` 硬依赖宿主工程存在 `Assets/Scenes/SampleScene.unity`（消费工程可能已删除它），缺失时 `FromScenePath` 直接抛 `SceneAssetWrapperCreationException`：现由 SetUp 在缺失时从包内最小场景夹具临时复制、TearDown 按「谁创建谁删除」还原（含空目录）。PlayMode 套件与 `SceneAssetWrapperTests` 的资产路径不再写死 Assets 相对路径，改为按文件名经 AssetDatabase 定位（Assets 安装 / 嵌入式包 / UPM Git 安装自适应）

---

### [architecture] Aesir Architecture

- 与 Aesir Modules 0.25.1 版本同步发布 — 本包无功能变更；Modules 侧修复场景测试套件的 BuildSettings 污染与可移植性

---

## [0.25.0] - 2026-09-25

---

### [modules] Aesir Modules

**Fixed**

- **Script Doc Generator 增量重生成产出双 Front Matter** — Zensical 生成器自产 YAML 头后，`ScriptDocGeneratorUtility` 的增量合并逻辑（`TryGetFrontMatter` 拼接）会把旧文件的 Front Matter 再拼一份到新内容前，对已存在文档重生成必然产出双重头部（Zensical 解析失败）；合并逻辑收敛为 `MergeFrontMatterWhenMissing`：新内容自带 Front Matter 时以新生成的为准，不自带（如中文 API 生成器）仍保留旧文件头部。EditMode 回归测试 4 用例（`FrontMatterMergeTests`）

---

### [architecture] Aesir Architecture

- 与 Aesir Modules 同步发布 0.25.0（版本号对齐，本包无功能变更）

---

## [0.24.0] - 2026-09-25

---

### [architecture] Aesir Architecture

> 本批为「框架零对象池裁决」批次：两包均不内置对象池模块（PlaneWar 示例如需池，实现放示例内部）。

**Added**

- **Aesir Getting Started Window（示例导航）** — 菜单 `Tools/Aesir/Getting Started`（priority -1000 居顶 + 独立分割线）：概览页展示包卡片（含未安装包占位引导），包页按教学分组列出示例，整卡点击定位示例文件夹、有场景的示例经「打开场景」按钮直达，动作结果经右下角 Toast 提示；数据层以各包 package.json samples 清单为唯一真源，包发现覆盖 Assets / 嵌入式 / UPM Git 三形态。IMGUI 兜底窗口在核心编辑器程序集，Odin 版窗口（页面栈 + 概览收起 / 页间滑动动效，参照 Odin Inspector Getting Started）经 `OdinWindowOpener` 委托路由
- **示例构建剔除钩子（`AesirSamplesBuildFilter`）** — 构建时把 Build Settings 场景列表中的 Aesir 示例场景从本次构建剔除并输出 `[Aesir Build]` 明细日志（Build Settings 持久数据不动）；示例「不进玩家构建」自此覆盖脚本与场景两条路径，EditMode 测试锁定
- **安装位置锚点机制（Runestone 可移动到项目任意文件夹）** — 每包包根新增 `AesirPathLookup.asset` 空壳锚点（机制参照 Odin Inspector），`AesirAssetPaths` 按「默认根 → 锚点 GUID → 类型搜索」三级解析实际安装根；构建剔除、包更新器扫描与备份、Getting Started 包定位三个消费端全部动态化；锚点带防误删 Inspector
- **示例脚本构建剔除守护测试（`AesirSamplesScriptGuardTests`）** — 运行时示例程序集内每个 .cs 必须整文件 `#if UNITY_EDITOR` 包裹，漏包裹 / 格式偏差在 EditMode 测试失败；与构建剔除钩子测试共同锁死两条剔除路径

**Changed**

- 包更新器 Odin 窗口标题区改为手绘（移除灰暗的 `[Title]`，标题固定于滚动区外）；Tools/Aesir 菜单按包分组（包专属项归入 `Architecture/`、`Modules/` 子菜单，PlaneWar 修复工具归位 `Architecture/Samples/PlaneWar/`）；Check for Updates 移至菜单最底部（priority 1100 + 独立分割线）；`QuickCreateSOMenuItem` 移入新建 `Editor/MenuItems/`；`AesirArchitecturePlayerLoop` / `AesirScheduler` 文件归位 `Runtime/Common/`（`Modules/Utilities/` 仅留 `PlayerLoopUtility.cs`，类名与命名空间零变化）

**Renamed（破坏性变更）**

- `ScriptingSymbolUtility` → `ScriptingSymbolEditorUtility` — 落实「Utilities 目录下脚本以 `Utility` / `EditorUtility` 结尾」命名规范，外部脚本若直接引用需同步更名

---

### [modules] Aesir Modules

**Added**

- **UI 模块新增 Canvas 根窗口形态（`IUIWindow` / `AesirBaseWindow` 家族）** — 与 Panel 并列的第二种 UI 形态：窗口预制体根节点自带 Canvas，挂载到 UIRoot 下（不经四层 Canvas），默认 `sortingOrder` 500 恒在面板四层之上；静态快捷 API `UIModule.Open<T>()` / `Close<T>()` / `GetWindow<T>()` / `PrewarmWindow<T>()` / `RegisterWindowPrefab<T>()`；预制体结构约定 `Mask`（蒙版）+ `Content`（内容容器）
- **窗口蒙版遮罩机制** — `UIModule.maskMode` 单遮（仅最高层可见窗口蒙版生效）/ 叠遮（各窗口独立）两种模式，运行时可切换；蒙版点击经 `OnMaskClicked()` 虚方法默认按 `closeOnMaskClick` 关闭本窗口
- **Binder 支持 Canvas 根窗口感知** — 基类预选下拉新增窗口家族，根节点带 Canvas 时默认脚本名后缀 `Window`、默认基类直指 `AesirBaseWindow`（顺带修复 `ScorePanelPanel` 存量双后缀瑕疵）
- **示例 UI Basic Usage（`Samples/UI/01_BasicUsage`）** — 面板与窗口协作演示（控制面板 + 日志 HUD + 设置/叠加窗口蒙版对照 + 全屏加载窗口），已登记 package.json samples
- **UI 窗口与蒙版 EditMode 测试 22 用例**（`UIModuleWindowTests` 17 + `BinderAssistantWindowTests` 5）
- **缺依赖一键补装（`AesirDependencyInstaller`）** — unitypackage 形态下 RAA 缺失时新菜单 `Tools/Aesir/Modules/Install Dependencies` 确认后经 UPM `Client.Add` 按 Git URL 版本分支自动补装（URL 由本包 version 动态拼接）；配套 package.json 对 RAA 依赖由不可解析的 semver 改为 Git URL 版本分支（UPM 安装时自动递归拉取），新增零引用 `Runestone.AesirModules.Editor.Bootstrap` 程序集；EditMode 测试 14 用例

**Changed**

- Script Doc Generator 菜单归入 `Tools/Aesir/Modules/`（priority -895 → 999，顶部位让给 Getting Started）；Scene Editor Settings 菜单归组 `Tools/Aesir/Modules/`；Odin / Addressables 细分程序集锚点由 `Common/` 迁至 `Integration/`（性质为第三方适配/集成，程序集名与引用零变化）；示例 `KeyPressedEvent` 的 using 指令移入 `#if UNITY_EDITOR` 内（守护测试驱动，对齐统一包裹形态）

**Planned（下期候选）**

- SmartShowHide 伪隐藏（全屏窗口弹出时自动伪隐藏被遮挡面板、关闭后恢复），待蒙版机制经实际项目验证后再评估

---

## [0.23.0] - 2026-09-23

---

### [architecture] Aesir Architecture

> 本批为全仓锐评修复与「Aesir Architecture 保持极简」定位收敛，含破坏性变更（详见包内 CHANGELOG 的 [0.23.0] 段）。

**Added**

- `ObservableQueue<T>` 专属测试（8 用例，补齐四集合专属测试的最后缺口）；AesirScheduler NaN 延时回归用例

**Changed**

- AesirScheduler NaN 延时语义与文档对齐（`Math.Max` 传播 NaN = 永不触发）；`ObservableList<T>.Move` 同索引零变化不通知；`MiniEvent` / `MiniEvent<T>` 的 AddListener 补 null 守卫；`ObservableQueue<T>` 结构补齐对齐其余三集合（sealed / `[Serializable]` / 结构体枚举器 / 构造 null 容忍）；根 README 双轨失实宣称改单轨口径、测试数与示例计数修正、快速开始改版为最小五概念快车道

**Removed（破坏性变更）**

- `ObservableHashSet<T>` 集合代数全套 10 方法（`IObservableHashSet<T>` 不再继承 `ISet<T>`，改继承 `ICollection<T>`——需要时用内部 `HashSet<T>` 或上游 Cysharp.ObservableCollections）；`ObservableList<T>` 区间 Sort / Reverse 重载；ReadOnlySpan 批量重载 ×5（保留 `T[]` 与 `IEnumerable<T>` 双轨）；Dictionary / HashSet 构造器收敛至「默认 / 初始元素 / 比较器」三个；`ObservableValue<T>.SetValue` 别名（含接口成员）
- 调试 / 测试专用面收窄 internal：`IContext` 删除 `UnregisterModel` / `UnregisterService` / `GetAllModels` / `GetAllServices`，`IGenericLocator<T>` 删除 `IsRegistered` / `Clear` / `GetByType` / `GetAllEntries`，`MiniEvent.GetListeners` / `AesirArchitecturePlayerLoop.Reset` / `GetHookCount` / `PlayerLoopUtility.GetCurrentPlayerLoopDescription` 等（测试程序集经 InternalsVisibleTo 照常使用）
- （Renamed）`ObservableValue<T>.Clear()` → `ClearListeners()`——命名对齐集合家族语义

---

### [modules] Aesir Modules

**Added**

- Binder 代码生成器同类型多组件测试 ×2（按出现序号取 `GetComponents<T>()[n]`）；SceneModule 批量卸载重入 PlayMode 回归 ×1（内外两层各自完整完成）

**Fixed**

- Binder 三处 P1：Missing 脚本组件空引用（GetComponents 返回 null 元素未过滤）、增量模式自动挂载静默失效（类型全名改从目标文件实际命名空间解析）、同类型多组件错绑（统一 GetComponent 解析到同一实例）；partial 模式生成文件头时间戳移除（恢复重生成幂等）
- SceneModule 批量卸载重入洞（复用快照缓冲被嵌套调用 Clear 截断外层迭代）；UIModule / AudioModule / EventModule 重复实例销毁粒度统一为 `Destroy(this)`（不再连带销毁宿主整树）；UIModule.PrewarmPanel 补键语义守卫
- 三个测试 asmdef 补 `ODIN_INSPECTOR` 装配守卫（无 Odin 消费者环境启用 Test Framework 即编译失败，与装配承诺矛盾）；Editor 侧 Odin asmdef 移除 `AESIR_ARCHITECTURE` 守卫口径统一
- SDG：`XmlCodePart` 缩进正则不含换行；SourceScanner 显式接口实现的文档键错配修复（裸名会错配同类型同名公开成员，改 fail-closed 告警跳过）

**Changed**

- 更新器双窗口编排上提共享控制器 `AesirUpdateController`（检测 / 日志 / 更新执行 / 忙碌门禁只此一份，消除 ~200 行双真源）；ui-module.md 补 Binder 两条边界声明（仅编辑期构建、生成产物使用 Odin 特性）

---

## [0.22.0] - 2026-09-22

---

### [architecture] Aesir Architecture

**Added**

- **可观察集合升级为 ObservableCollections 轻量内置子集（参考 Cysharp/ObservableCollections，MIT）** — 新增 `ObservableQueue<T>`；`ObservableList<T>` / `ObservableDictionary<TKey, TValue>` / `ObservableHashSet<T>` 就地升级，统一单轨变更通知 `AddListener` / `RemoveListener`：`MiniEvent<T>` 承载（Invoke 零分配）、载荷为普通只读结构体 `CollectionChangedEventArgs<T>`、返回 `AutoRemoveListenerHandle`（支持 using / Dispose / 绑定 Unity 生命周期自动移除）；语义：无变更的写操作不通知、批量操作逐项通知、字典值更新以 Replace 表达（旧值在 `OldItem`）、`Move` 单事件、`Sort` / `Reverse` / `Clear` 统一 `Reset`；Odin Inspector 内联调试面板（可选）；与上游库可在同一项目共存（程序集 / 包名 / 命名空间三层隔离，同名类型经命名空间别名消歧）
- 单轨通知测试回归（含句柄绑定 GameObject OnDisable 自动移除的集成用例），RAA Editor EditMode 186 用例全绿

**Changed**

- **可观察集合移除内部加锁与 `SyncRoot`** — 4 个集合共 51 处 `lock (SyncRoot)` 删除；Monitor 同线程可重入，主线程模型下零收益且制造线程安全错觉；集合边界统一为「仅主线程使用」
- 中英 README 与 `Documentation/observable-collections.md` 对齐单轨通知与上游共存口径

**Removed（破坏性变更）**

- 轻量事件 API 全套：`AddAddedListener` / `AddRemovedListener` / `AddReplacedListener` / `AddUpdatedListener` / `AddClearedListener` 与对应 `Remove*` 方法、`CollectionAddEventArgs<T>` / `CollectionRemoveEventArgs<T>` / `CollectionReplaceEventArgs<T>` / `DictionaryUpdateEventArgs<TKey, TValue>`——语义并入单轨事件（迁移：改订阅 `AddListener`，按 `e.Action` 分流）
- 原生 `CollectionChanged` 事件、`NotifyCollectionChangedEventHandler<T>`、`NotifyCollectionChangedEventArgs<T>`（`readonly ref struct`，含 Span 载荷）与 `SortOperation<T>`——原生 event 订阅无法返回句柄绑定 Unity 生命周期，ref struct 载荷与 `MiniEvent<T>` 承载冲突
- Internal：`ResizableArray<T>`（逐项化后无消费者）

---

### [modules] Aesir Modules

**Changed**

- 与 Aesir Architecture 0.22.0 版本同步发布，本包无功能变更

---

## [0.21.0] - 2026-09-14

---

### [architecture] Aesir Architecture


### Added

- **包内更新器：Odin Inspector 界面、更新日志面板与更新前确认框** — Odin 版窗口 `AesirUpdateWindowOdin` 与 IMGUI 兜底窗口共用全部服务逻辑（菜单经静态委托路由，装 Odin 自动打开 Odin 窗口）；检查更新后按远程 tag 拉取包内 `CHANGELOG.md` 提取「本地 → 远程」区间段落展示在面板（jsDelivr 多域名 → GitHub Raw 兜底，失败回退本地最新段落）；更新前弹确认框逐包列示版本变化/备份位置/覆盖说明（检测到 `.git` 追加开发仓库警告）
- **`AesirScheduler` 帧粒度时间调度原语** — 纯 C# 静态 API（`Delay(seconds, callback)` / `NextFrame(callback)`），经 PlayerLoop BeforeUpdate 钩子结算（首次使用自动注册），为无协程能力的 Model / Service / Command 提供合法延时手段；有意收窄：帧粒度精度、游戏时间（受 `timeScale` 影响）、一次性任务无句柄/取消/暂停/不池化、仅主线程、稳态零分配；新增 `AesirSchedulerTests`（9 用例）
- **package.json samples 登记 `RuntimeInitializeLoadType` 示例** — 结构树早已列出但 samples 数组未登记，UPM 用户此前在 Package Manager 看不到该导入项；现三方口径统一（共 11 个可导入示例）
- **测试扩充（全仓锐评盲区补齐）** — 新增 `ViewAndTriggerTests`（View / MonoViewController 基类 Context 绑定 + RemoveListener 触发器族——两轮锐评点名的零测试带）、`ScriptingSymbolUtilityTests`、`QuickCreateSOMenuItemTests`；`AesirUpdateServiceTests` 19→32；`MiniEventTests` 补 `RemoveListener` 精确移除用例；Editor 程序集新增 `AssemblyInfo.cs`（internal 逻辑对 EditMode 测试开放）

### Changed

- **包内更新器：逻辑下沉与绘制期零开销** — 更新执行流程下沉为 `AesirUpdateService.UpdatePackagesAsync`（双窗口共用）；检测结果/更新日志改序列化字段（域重载后窗口内容不丢）；Odin 行视图模型仅状态变化时重建，IMGUI 消除 OnGUI 期间 LINQ 与磁盘 IO
- **脏排序只重排脏列表** — `MonoLifecycleProxy` 与 `AesirArchitecturePlayerLoop` 的 `EnsureSorted` 此前任一注册即全量重排所有列表；现按事件/阶段粒度追踪脏项，只重排发生注册的列表并跳过单元素排序

### Fixed

- **包内更新器：预发布版本比较** — `CompareVersion` 此前把 `0.15.0-rc1` 与 `0.15.0` 判等（预发布标识被吞），装过 rc 的用户对正式版永显"已是最新"；现按 SemVer 比较
- **包内更新器：移除单包"更新到 X"入口** — Modules 依赖 Architecture 且两包同 Release 发布，单包更新造成版本撕裂；统一走「全部更新」
- **包内更新器：残留清理移到导入成功之后** — 此前"先删后导"，`ImportPackage` 静默失败时旧文件已删新文件未进；现导入后校验包目录再清理，失败时跳过清理并告警指向备份
- **QuickCreateSOMenuItem：脚本名恰为 "SO" 时不再产生空资源名** — 后缀裁剪增加长度守卫
- **DDOL 根物体保护三单例同形** — `AesirArchitecture.Awake` 与 `UIRoot.Awake` 此前无条件调用 `DontDestroyOnLoad`（预放置为子物体时引擎仅打警告且无效）；现与 `UIModule` 范式统一：仅根物体调用，子物体跟随宿主
- **PlayMode 测试卫生** — `UnityEngineObjectCheckNullTests` 拆分合并断言并连带销毁宿主 GameObject；`RemoveListenerOnSceneUnloadedTriggerTests` 改 `[UnityTearDown]` 等待卸载完成；`ContextReplacementWarningTests` 否定断言改全量 Warning 捕获；`AllFrameEvents` 等待改真实时间窗（batchmode 兼容）

---

### [modules] Aesir Modules


### Added

- **场景模块 PlayMode 测试套件（RAM 首个 PlayMode 程序集）** — 新增 `Tests/Runtime/`（`Runestone.AesirModules.Tests.Runtime`）覆盖 SceneModule 真实加载成功路径：Single 回调顺序（进度 1.0 归一化 → `SceneLoadedEvent` → onCompleted）、激活场景切换与追踪清空、模块 DDOL 存活、Additive 追踪、`UnloadAllAddedScenes` 全量卸载、广播期间嵌套叠加的快照迭代语义；测试场景经 `[InitializeOnLoadMethod]` 编辑模式域加载期登记 BuildSettings
- **音频模块：音量滑条"拖动结束落键"示范** — 音量 setter 每次赋值即写 PlayerPrefs，连续拖动逐帧落键属误用；模块文档补指引，包内示例滑条改鼠标松开一次性写入（`Samples~` 镜像同步）
- **测试扩充（全仓锐评盲区补齐）** — `EventModuleTests` 22→32（重入三层嵌套、快照退订/注册、跨轨全序、Attribute 轨死引用、`WithTag` 空串/null、千订阅者软门槛）；`AudioModuleTests` 30→38（RIOLM、淡出续接/幂等、协程驱动、pitch 钳制）；`UIModuleTests` 13→17（递归 Show、OnShow 异常、生命周期契约）；`XmlSummaryToolTests` 25→34；新增 `ZensicalScriptingAPIOutputTests`（7 用例，引擎合并护栏）

### Changed

- **事件模块：优先级稳定排序** — 排序以 `Priority` 为主键、注册序号 `InsertionIndex` 为次键；同优先级订阅者从"无契约"收紧为"按注册顺序执行"
- **事件模块：摘除"实验性"标注** — 分发正确性三缺陷（重入/快照/稳定排序）修复后，README 与模块文档删除"实验性"帽子；"约定不在回调内同步发布事件"免责声明改写为快照迭代与重入安全语义说明；"热路径稳态零分配"收敛为精确口径（零字符串分配/零装箱/零闭包，顶层零列表分配）
- **脚本文档生成：Default 生成器引擎合并** — 四成员节收敛到与 Zensical 共享的 `MemberGrouper` 分组引擎（582→343 行），分组语义两生成器单源化；Default 输出格式护栏测试锁定不变

### Fixed

- **事件模块：重入分发覆写共享参数数组（全仓最严重单点缺陷）** — 订阅者回调内再发布事件（同型或异型）时，内层覆写共享参数数组，外层剩余订阅者收到内层事件参数（编译委托抛异常被吞成错误日志）；现重入层使用独立局部参数数组/迭代列表/死绑定收集，外层分发不受干扰；性能计时仅顶层生效
- **事件模块：分发中退订跳过订阅者** — 分发改注册表快照迭代（顶层复用缓冲区稳态零分配），回调内退订/注册不再干扰本趟
- **事件模块：`WithTag` 构造拒绝 null 与空串**（fail-fast）；**UnityEventOnAesirEvent 早退路径显式归零句柄**
- **音频模块**：类内补 `ResetStatics` 静态重置（RAM 唯一漏掉的单例铁律）；`PlayBgm` 幂等条件追加"无进行中淡变协程"（淡出中重播同曲取消淡出并续接，不再被幂等吞掉）；`PlaySfx` 音调钳制 `[0.01, 3]`（pitch 与 jitter 任意组合不再反播）
- **UI 模块**：`ShowPanel` / `PrewarmPanel` 注册时序前移（`OnShow` 抛异常不泄漏、递归 Show 不重复实例化）；re-show 强转改 `as` + 判空报错；`InstantiateInactive` try/finally 恢复源预制体；`RegisterPrefab` 换路径诊断警告
- **场景模块**：`UnloadAllAddedScenes` 快照迭代（广播期间嵌套加载/卸载不干扰本趟）；Single 成功路径 `SetActiveScene` 前校验 `Scene.IsValid()`
- **脚本文档生成**：XML 实体解码（含泛型实体文档不再双重转义）；多成员代码块归属分析 + 非首成员持 `[Summary]` 时跳过告警（fail-closed）；Remove 模式补 header 区清理；Sync 幂等空白压缩；`EventData` 空守卫；合成方法过滤改 `IsSpecialName` 精确判定；孤儿空 `///` 行清理；字段过滤收敛单一真源

---

## [0.20.0] - 2026-09-11

---

### [architecture] Aesir Architecture


### Added

- **《设计变更记录》文档（`Documentation/设计变更记录.md`，`Documentation~` 镜像同步）** — 按设计点收录已废弃机制（Context 事件总线体系、ModelReplaced/ServiceReplaced、120 帧自愈轮询、初始化失败回滚、监听异常吞噬、BeforeFixedUpdate、GenericLocator.Global/GetRegistry、Interface→Instance 更名、DDOL 标志组合、fake-null 隐式重置）与设计来源（QFramework / Odin Inspector / Aesir Inspector / Cysharp.ObservableCollections），附命名演进速查表；源码注释此后只描述当前行为，历史演进统一收录于此

### Changed

- **注释精简（12 文件，净 −44 行）** — 移除源码注释中的废弃设计历史叙述（`AbstractContext.Instance` 的更名史、`AesirArchitecture.ResetStatics` 的 fake-null 演进史、`QuickCreateSOMenuItem` 的 Aesir Inspector 复刻细节、`ScriptingSymbolUtility` 的 Odin 来源、包内更新器的 QFramework PackageKit 对比段）；重复注释去重（4 个能力标记接口 remarks、4 个 Execute 扩展方法 remarks、`RemoveListenerOnSceneUnloadedTrigger` 单例说明、`AesirArchitecturePlayerLoop` 注入点标识、`AbstractContext.Dispose` 双重注释、`ObservableValue` 类级重复段）

### Fixed

- **`AesirArchitecture.DontDestroyOnLoad` 补 `new` 修饰符** — 显式隐藏 `UnityEngine.Object.DontDestroyOnLoad(Object)` 静态方法，消除 0.19.0 引入该属性时遗留的 CS0108 编译警告（行为不变）

---

### [modules] Aesir Modules


### Added

- **事件模块分发增强与 SO 资产化**：
  - **订阅者过滤器（精确投递）** — `ISubscriberFilter` 策略接口 + `AesirEventArgs.WithFilter/WithFilters` 链式 API；内建五种过滤器：`WithTag` / `WithPriority` / `SameSceneAsEmitter`（多场景叠加加载）/ `OnlySelf`（自身/子树/父级链）/ `InsideCollider2D`（空间局域广播）；过滤器无法解析对象时按不通过处理（fail-closed），异常与其他订阅者隔离
  - **死引用清理** — 分发时自动检测已销毁的 Unity 订阅者并从双注册表移除（编辑器内输出告警）；此前仅跳过不清理，注册表会永久累积
  - **性能监控** — `EventModule` 新增 `executionMsLimit` 字段（毫秒阈值，默认 0 关闭），单次分发超阈值输出 Warning（含事件名、耗时与订阅者数量）；静态 Stopwatch 复用零稳态分配
  - **SO 资产化** — `AesirEventArgsSO`（Project 右键 `Create → Aesir → Event Module → AesirEventArgsSO` 创建，以资产为发布者触发）+ `UnityEventOnAesirEvent` 桥接组件（Inspector 串联 UnityEvent 回调）+ `SubclassSelector` / `ExcludeSubclassSelector`（`[SerializeReference]` 子类下拉，UI Toolkit PropertyDrawer）+ SO 自定义 Inspector（运行模式限定 Raise 按钮）
  - **热路径绑定键缓存** — `GetEventBindingKey` 按事件类型缓存 `AssemblyQualifiedName`：原生拼接每次发布 ~1µs 且新分配一个字符串（分发热路径上唯一剩余分配点），缓存后 ~20ns 字典查询、稳态零分配；实测编译委托调用 ~4ns/次（vs `MethodInfo.Invoke` ~300ns，加速 ~78 倍），1000 订阅者单次发布 ~571µs（含死引用检查、过滤器检查与排序）
  - 新增 EditMode 测试 `EventModuleTests`（22 用例：过滤器全五类、链式 API、死引用清理、性能监控、SO 资产化、多特性订阅、类型推断注册，性能特征回归锁——键缓存引用同一性断言 + 编译委托 vs 反射 20 万次迭代对比计时）
  - **包内示例** — `Samples/Events/02_Filters`（Space 发布 `WithTag`+`InsideCollider2D` 双重过滤警报、R 发布 `OnlySelf` 家族命令，场景内置多组对照组 + uGUI HUD 日志）、`Samples/Events/03_SOAsset`（`ScoreEventAsset.asset` 配置事件载荷、`UnityEventOnAesirEvent` 桥接组件零代码串联 UnityEvent 回调）；均已登记 package.json samples 并同步 `Samples~` 镜像
- **音频模块（Audio Module）** — 2D 音频极简门面 `AudioModule`（MonoBehaviour 单例，公开 API 全为静态成员）：
  - **SFX** — 固定数量独占音源轮询（默认 8，可配）：无每播实例化开销，每次播放的局部音量/音调独立生效，源全忙时抢占最旧；`PlaySfx(clip, volume, pitch, pitchJitter)` 支持音调随机抖动
  - **BGM** — 专用循环音源；同曲在播幂等返回（跨场景重复触发不打断音乐）；`PlayBgm(clip, fadeSeconds)` / `StopBgm(fadeSeconds)` 协程淡入淡出（`unscaledDeltaTime`，slow motion 不变调）
  - **音量与静音** — Master / BGM / SFX 三通道乘法链 + 三通道静音（Master 总闸），设置即时生效并经 PlayerPrefs 持久化（键前缀可配）
  - **暂停** — `PauseAll` / `ResumeAll`
  - **配置** — 零配置可用；`AudioConfigSO`（Create 菜单 `Aesir Modules → Audio → AudioConfig`）管默认音量、持久化开关与键前缀；预放置实例 Inspector 说明由 Odin AttributeProcessor 注入
  - 新增 EditMode 测试 `AudioModuleTests`（30 用例：单例生命周期、SFX 轮询、BGM 语义、音量/静音乘法链、持久化、配置载入）与示例 `Samples/Audio/01_BasicUsage`（OnGUI 面板驱动全部 API，自包含程序化 wav 音频）
- **场景模块（Scene Module）行为层补齐与缺陷修复**：
  - **生命周期对齐** — `SceneModule` 补 `dontDestroyOnLoad` 序列化字段（默认开，对齐 UIModule 三态 DDOL 范式：预放置根物体 DDOL / 子物体跟随宿主 / 关闭警告）；此前预放置实例会被自己的 `LoadSceneSingle` 随场景卸载销毁、加载回调静默丢失
  - **`SetActiveScene`** — 激活场景切换 API（`path` / `SceneAssetWrapper` 双重重载，返回 bool），补齐多场景叠加工作流刚需（决定光照设置来源与 Instantiate 默认落点）
  - **场景事件广播** — `SceneLoadedEvent` / `SceneUnloadedEvent`（`MiniEvent<string>`，参数为场景路径），多系统可订阅场景生命周期
  - **加载进度** — `LoadSceneSingle` / `LoadSceneAdditive` 新增 `onProgress` 逐帧进度回调（按 Unity 场景激活上限 0.9 归一化到 1）；移除全仓零消费者的 `GetTotalLoadingProgress`
  - **API 收敛** — 移除零消费者且语义有陷阱的 `BootstrapScene` 属性（stale Scene 快照）及运行时 bootstrap 半链（`AutoSetupBootstrapScene`）；`PresetBootstrapSceneNames` 改只读 `IReadOnlyList<string>`；`UnloadAllAddedScenes` 单个场景卸载失败改为跳过并告警（原为空等一帧静默跳过）
  - **`SceneAssetWrapper`** — 新增 `IsDangling` 悬空判定与 Inspector 悬空 Error 信息框（此前只有红色着色无说明）；`TryGetAddress` XML 修正"与 Address 一致"的失实表述
  - **Inspector 文案** — `SceneModule` 的 DetailedInfoBox 由失实的"自动搜索 BuildSettings"改为 DDOL 使用须知
  - 新增 EditMode 测试 `SceneModuleTests`（20 用例：拒绝矩阵、协程失败分支、Single 失败保留追踪、SetActiveScene、事件、重复实例与 DDOL 语义）与专属文档 `Documentation/scene-module.md`
- **系统事件（元事件）与 DefaultChannel 频道标签暂缓** — 依赖编辑器工具链（Subscription Monitor / Event Log 等调试窗口），待工具链立项后一并设计；单实例合并不实施（Awake 已销毁重复实例，且订阅均经 `Instance` 单一通道注册，重复实例不可能积累绑定）
  - **UI 模块文档补齐** — 新增专属文档 `Documentation/ui-module.md`（架构总览、生命周期与 OnClose/OnDestroy 职责分界、注册键语义、加载契约、Canvas 配置、设计边界）；中英 README 的 UI 章节补 `AesirBasePanelViewController<T>`（核心类型表与目录结构此前漏列，仅 Binder 节提及）、键语义警示与设计边界节
- **脚本文档生成模块（ScriptDocGenerator）修复与增强**：
  - **生成器正确性修复** — 中文 API 生成器三处输出 bug：单事件类/单方法接口曾整体丢失"事件/方法"章节（入口阈值 `<= 1` 应为 `<= 0`）；public 非 const 字段曾混入"常量字段"表并被双重展示（过滤布尔写反）；仅私有继承属性的类型曾输出空"继承的属性"章节（flag 预计算漏 API 守卫）。回归测试锁定（`DefaultScriptingAPIOutputTests` 4 用例）
  - **参数/备注全链路输出（Zensical 生成器）** — 参数表与返回值表新增"说明"列（XML `<param>` / `<returns>` 注释落地）；类型头部与成员详情渲染 `<remarks>` 备注、`<value>` 属性值说明与 `<typeparam>` 泛型参数说明；参数类型改从分析期结构化数据直取（`IParameterData[]`），移除约 80 行格式化字符串反解析
  - **分析数据层注释链路打通** — `ITypeData.TypeParamSummaries` / `IPropertyData.ValueSummary` / `IMemberData.RemarksSummary` / `IConstructorData.Parameters` 与 `ParamSummaries`：六种 XML 文档标签全部从 SourceScanner 流到数据类与生成器；源码文档缓存在每次分析前失效（此前仅靠域重载）
  - **调试检查模式** — 分析中间结果（完整成员树）默认不再绘制进 Inspector 且不写入面板资产（此前程序集模式下数百类型整图序列化进 .asset，窗口卡顿 + 资产膨胀）；新增"调试检查模式"开关按需开启渲染，程序集模式下开启时有性能警告信息框
  - **面板状态与交互** — 域重载不再清空用户配置（此前每次编译丢输出路径/生成器/类型来源，仅保留跨域必然失效的分析态）；程序集下拉只列项目脚本程序集并排序（此前全域数百项含引擎模块）；分析完成提示改用 Odin 原生 Toast 与正确文案
  - **默认输出目录移出 Assets** — 项目根 `ScriptDocGenerator/`（.gitignore 已登记），生成的 .md 不再产生 .meta；需随包分发时可在面板改回 Assets 内路径或任意绝对路径
  - **窗口收敛** — 移除 UI Toolkit 版窗口与其菜单项（功能子集且写死默认生成器、状态不落盘、工作流逻辑双份）；Odin 窗口为唯一主入口
  - **Summary 工具语义升级（行为变更）** — 内容源改为 **`[Summary]` 特性优先**：已存在可解析特性时以特性文本为权威（Sync 模式 XML 与特性不一致时回写 XML 对齐，Replace 模式保持特性内容），无特性时回退 XML 生成特性；拼接字符串实参等无法安全解析的特性按"无特性"处理回退 XML
  - **Summary 工具源码安全修复** — 特性文本双引号/反斜杠转义（此前含 `"` 的 summary 会生成非法 C#）；保留原文件行尾风格（此前 CRLF 整文件转 LF）；`////` 四斜杠普通注释不再误判为 XML 文档注释；Remove 模式批量删除前确认对话框、无特性文件原样跳过不重写；批量处理仅触发一次 `AssetDatabase.Refresh`
  - **Front Matter 修复** — 旧文档无闭合 `---` 分隔符时不再把整个文件误当 Front Matter 拼回（此前产物为"旧全文 + 新文档"叠加）
  - **其他修复** — 事件访问器方法过滤 `Contains` → `StartsWith`（名字含 `add_` 的正常方法曾被误杀）；移除 `TypeData.TypeInfo` 死属性、`GetReadableTypeName` 不可达的 `obj` 尾部截断、`ReflectionUtility` 两处异常吞噬/包装（恢复 fail-fast）；字段式事件 `IsStatic` 改以 AddMethod 为准（原 `GetRaiseMethod` 必空引用）
  - 新增 EditMode 测试：`DefaultScriptingAPIOutputTests`（4）与 `XmlSummaryToolTests` 新语义 7 用例（双向对齐/转义/CRLF/`////`/无变化跳过/拼接回退）

### Changed

- **UI 模块注册表重构（含破坏性变更）**：
  - **单注册表** — `_activatedPanelDict` / `_deactivatedPanelDict` / `_uiPanelDict` 三字典合并为单实例注册表 `_panelDict`（键 = 实际类型）；激活/停用状态由面板自身 `IUIPanel.IsOpen` 承担，消灭三表双写不一致空间与理论不可达的"内部状态异常"防御分支；`ShowPanel` / `HidePanel` / `PrewarmPanel` 的重复实例化/挂层管线收敛为 `InstantiateAndAttach` 单实现（原先 4 处复制粘贴）
  - **键语义诊断（行为变更）** — 注册表以实例实际类型为键；以基类类型调用时：重复 `ShowPanel` **报错拒绝并返回 null**（此前会静默重复实例化）、`HidePanel` / `GetPanel` 记录键语义警告（此前 `HidePanel` 静默无效、`GetPanel` 警告文案指向错误方向）；精确未命中且无关联实例时三者均按幂等语义静默（`GetPanel` 原警告移除，与 `HidePanel` 口径统一）
  - **层 Canvas 缺失中止（行为变更）** — `ShowPanel` / `PrewarmPanel` 在面板所属层 Canvas 缺失（UIRoot 层级结构性损坏）时记录错误并中止显示、清理半挂载实例（此前仅跳过挂层、生命周期照跑，产出不可见僵尸面板）
  - **`HidePanel<T>` 泛型约束统一** — `where T : IUIPanel` 收紧为 `where T : MonoBehaviour, IUIPanel`（与 Show/Get/Prewarm 家族一致）
  - **Assets/Create 默认 UICanvasConfig 菜单幂等化** — 已存在时复用并提示（原为拒绝创建 + 警告），与 UIRoot Inspector 按钮共用同一实现，消灭两份等价代码的行为漂移
- **面板 `OnClose` 语义修正（文档）** — XML 注释与 README 明确：仅受控销毁路径（`HidePanel` 且 `DestroyOnHide=true`）调用；场景卸载/外部 `Destroy` 只触发 `OnDestroy`，事件解绑与订阅释放须放 `OnDestroy`（或两处都写），仅写 `OnClose` 会在场景切换时泄漏
- **加载器契约收敛（文档）** — `IUIAssetLoader` 宣称从"可替换为 Addressables 等"收敛为同步语义（Resources / 同步缓存）；异步管线需自行预加载后同步返回，XML 与 README 均已注明 WebGL `Handle.Result` 死锁风险

### Removed

- **`UIModule.RegisterUIRoot(UIRoot)`（破坏性）** — UIRoot 不再在 Awake 中反向注册 UIModule，改为纯拉方向（`UIModule.EnsureReady` 经 `UIRoot.Instance` 惰性发现，行为不变）；根因：编辑器菜单 `GameObject → Aesir Modules → UI/Create UIRoot` 此前会经 `RegisterUIRoot` 连带触发 `UIModule.Instance → [Aesir Modules]` 宿主的运行时懒创建链，使运行时路径物体被固化进场景（且 Undo 只注册 UIRoot、撤销会残留连带物体）
- **`IUIAssetLoader.Unload(GameObject)`（破坏性）** — 全仓零调用的死接口方法；预制体引用由 UIModule 注册表持有、生命周期与模块一致，契约不设释放方法

### Fixed

- **UI 模块缺陷修复**：
  - `AesirBasePanel.OnClose` XML 注释失实修正（"面板即将销毁前调用"→ 仅受控销毁路径调用 + OnDestroy 职责分界说明）
  - UIRoot Editor 段（`CreateAndLoadCanvasConfigAsset`）与 `UIModuleMenuItems.CreateUICanvasConfigAsset` 双份等价实现统一为 `UIRoot.EnsureDefaultCanvasConfigAsset` 共享入口
  - `UIModule` 顶部残留的空 `#if ODIN_INSPECTOR` 条件编译块清除
  - 新增 EditMode 测试 `UIModuleTests`（13 用例，`Tests/Editor/UI/`）：三路 Show 状态迁移与生命周期顺序（OnInit → OnShow，Awake 推迟由复用断言锁定）、Hide 的 DestroyOnHide 双分叉、Prewarm 幂等与复用、以基类类型操作的键语义诊断（Error/Warning 分级）、`RemovePanelRecord` 外部销毁反清理、层 Canvas 缺失中止、未知类型幂等静默——补齐 0.1.0 时代 UIManager 面板流程测试（拆分时丢失）的回归保护
- **Scene 模块缺陷修复**：
  - Single 加载失败不再误清叠加追踪——`_addedScenePaths` 清空从"加载前"移至"加载成功后"，失败路径保留旧追踪
  - 重复实例改为 `Destroy(this)`（不连带销毁宿主物体上的其他组件，对齐 RAA 先例），并补 `[RuntimeInitializeOnLoadMethod]` 静态重置
  - `BootstrapSceneHelper` 预设名搜索修复"子串命中即断 + 大小写双标"：`FindAssets` 子串命中但精确过滤落空时继续尝试下一个预设名、文件名比较统一 `OrdinalIgnoreCase`——此前 `Foo_Bootstrapper` 之类会吞掉真实启动场景（如小写 `bootstrap.unity`）的注册
  - `SceneEditorSettings` 设置资产路径迁至 `ScriptableSingleton/AesirModules/`（遵循项目 ScriptableSingleton 前缀约定，自动被 .gitignore 覆盖；原 `ProjectEditorSettings/` 为未忽略的游离目录）
  - 编辑器窗口菜单归位 `Tools/Aesir/Scene Editor Settings`（原 `Tools/场景管理方案设置窗口`，违反包内菜单约定）
  - 文档对齐实现：README"启动场景"段拆写运行时（仅持有引用）与编辑器（`BootstrapSceneHelper`，默认关闭）双系统职责；README 依赖节与 `SceneAssetWrapper` XML 明示 Odin Inspector 边界——wrapper 的 Inspector 面板效果需 Odin，未安装仅保证 API 可用（`FromScenePath` 构造 / `SceneAsset` 代码赋值 / TryGet 家族），面板不支持
- `AesirListenerAttribute` 补 `AllowMultiple = true`（文档早已宣称、`Bind` 亦按多特性编写，此前单个方法无法标注多个 `[AesirListener]` 监听多种事件）
- 修正文档与代码不一致：`SubscriberPriority` 实际为 4 档（First/High/Medium/Last），此前 XML 注释、中英 README 与 event-module.md 均描述为 5 档（含 Essential/Low/Cleanup 等不存在的枚举值）

---

## [0.19.0] - 2026-09-11

### [architecture] Aesir Architecture

#### Added

- **`IContext` / `AbstractContext<T>` 新增 `UnregisterModel<TModel>` / `UnregisterService<TService>`** —— 按类型键摘除注册并释放被摘除实例（订阅不迁移），与动态替换语义配套；未注册时静默无操作（幂等），注销后再次注册按新插入语义追加到注册顺序末尾
- **`AesirArchitecture` 新增只读属性 `DontDestroyOnLoad`** —— 对外暴露 DDOL 决策的当前取值，供运行时查询与编辑器条件提示（Odin 可见性表达式）复用

#### Fixed

- **补齐 `AesirArchitectureAttributeProcessor` 宣称的类级条件 Warning 信息框** —— XML 文档宣称"DDOL 开关关闭时显示的类级 Warning"，此前实现只有两个 Info 框（宣称与实现不符）；现以 `@!$value.DontDestroyOnLoad` 表达式条件注入（仅关闭时显示，与运行时提醒日志口径一致）
- **`RemoveListenerOnSceneUnloadedTriggerAttributeProcessor` 的宿主 DDOL 警告改为条件显示** —— 此前无条件常显，默认配置（DDOL 开启）下构成高严重度噪音；现仅在宿主存在且关闭时显示（经 `GetComponent` 读宿主只读属性；组件误放至非宿主物体时不显示）
- **`AbstractSubmodule.Dispose` 现重置 `Initialized` 为 false** —— 已释放的模块不再自称已初始化，消除动态替换场景下旧实例初始化状态的误导
- **`RemoveListenerOnSceneUnloadedTrigger.Awake` 现写入静态单例缓存** —— 与 `AesirArchitecture` / `MonoLifecycleProxy` 单例范式同形；预放置双实例在各自 Awake 期完成判重，修复"两个从未经 `Instance` 访问的预放置实例双双订阅 `sceneUnloaded`"的窗口（`Instance` getter 的 `FindAnyObjectByType` 保留为销毁后重发现与执行顺序竞态的兜底）

#### Changed

- **示例：Counter-Mvc-Quick / Counter-Mvp-Quick 的 Model 改为只读属性暴露可写 ObservableValue** —— 公开可变字段 `count` 收敛为私有 `[SerializeField]` 字段 + 只读属性 `Count`（写入路径 `Count.Value++` 不变，快捷档零封装语义不受影响；序列化名不变，既有场景/预制体数据兼容），防外部整体替换 ObservableValue 实例导致订阅悬空
- **示例：Counter-Mvc-Strict / Counter-Mvp-Strict 查询改缓存实例复用** —— Controller / Presenter 缓存 Query 实例经带实例重载执行（零分配），替代此前每次调用无参重载（每次分配一个查询实例）；严格档 View 注释同步改写为"复用查询实例"教学口径
- **README（中英）：MiniEvent"零分配事件"项目结构行补"（Invoke 路径）"限定** —— 0.18.0 修正类文档同款失实时漏网的两处
- **README（中英）项目结构补列 `ObservableCollections` 与 `RuntimeInitializeLoadType` 示例目录** —— 此前树中缺失

---

### [modules] Aesir Modules

#### Changed

- 版本号与 Aesir Architecture 同步更新至 `0.19.0`，本包本版本无功能性变更

---

## [0.18.0] - 2026-09-10

---

### [architecture] Aesir Architecture

#### Added

- **`AesirArchitecturePlayerLoop.Register` 返回 `AutoRemoveListenerHandle`** — Dispose 时自动注销本次注册，对齐全框架监听句柄风格；忽略返回值的既有调用不受影响
- **`CapabilityExtensionsTests`（10 用例）** — CQRS 执行链首次获得测试覆盖：带参/无参命令与查询、命令链、查询组合、`IController<T>` 默认接口实现绑定、Model 初始化阶段获取 Service 的两阶段约束异常语义、Dispose 后单例重建

#### Fixed

- **修复 Model 初始化阶段获取 Service 的误导性报错** — `CapabilityExtensions.GetService` 原报错指示"调整注册顺序"，但框架按「先全部 Model、后全部 Service」两阶段初始化，Model 的 `OnInitialize` 阶段无论注册顺序如何都无法获取 Service；现明确提示须延迟到运行期方法调用中获取
- **修复 `AbstractContext<T>.Dispose` 后的"僵尸单例"** — 释放后解除 `Instance` 单例缓存，再次访问将按懒加载语义重建并重新初始化全新上下文，而非返回容器已清空的空壳（原先此时 `GetModel`/`GetService` 会抛出指向性错误的"未注册"异常）
- **修正三处 XML 文档失实** — `AesirArchitecture` 组件宣称"使架构基础设施先于业务逻辑完成初始化"（实际不初始化任何架构数据，纯 C# Context 懒加载，组件仅为 DDOL 宿主）；`AesirArchitecturePlayerLoop` 残留已废弃的"MonoLifecycleProxy 运行期间周期性检测"宣称（120 帧自愈轮询 0.9.0 已移除）；`MiniEvent`"零分配的监听管理"（仅 Invoke 路径零分配，订阅路径有多播合并与句柄闭包分配）——`ObservableValue` / `ObservableList` / `ObservableDictionary` / `ObservableHashSet` 类文档同步修正
- `IView` 文档口径修正——"一切写操作经 Command"是严格档编写约定而非接口强制，接口层仅封命令执行入口
- `ICustomLifecycle.cs` 文件级文档错挂到 `ICustomFixedUpdate`（双 `<summary>` 的 XML 产物错乱），已并入正确的接口文档
- `RemoveListenerOnSceneUnloadedTrigger` 补重复实例守卫（原先重复实例会重复订阅 `sceneUnloaded` 造成分桶分裂）
- `ObservableList.AddRange` 传入 null 现抛 `ArgumentNullException`（对齐 BCL 行为，原为 NullReferenceException）

#### Changed

- **解除 Editor 工具对测试框架的结构绑定** — Editor 主程序集移除 `UNITY_INCLUDE_TESTS` defineConstraint、package.json 移除 `com.unity.test-framework` 硬依赖：消费者移除测试框架时宏确保器 / 包内更新器等编辑器工具不再整程序集静默消失，生产项目也不再被强塞测试框架
- **PlayMode 测试程序集以 `ODIN_INSPECTOR` 守卫** — `Tests/Runtime` 引用 Sirenix 预编译 DLL（Odin 序列化基类链所需），无 Odin 的消费环境自动排除该程序集，修复与"Odin 可选"宣称矛盾导致的导入编译错误
- `MonoLifecycleProxyExtensions.RegisterCustomLifecycle(mono / GameObject, evt, callback)` 现将监听绑定到所在 GameObject 的销毁事件自动移除——与无参重载语义对齐，消除"同名重载生命周期语义分裂"陷阱（行为变更：原先监听不会随物体销毁自动移除）
- `AesirArchitecture` / `MonoLifecycleProxy` 重复实例改用 `Destroy(this)`——不再连带销毁用户预放置组件的业务物体
- 私有 `Reset` 更名 `ClearState`——避免撞名 Unity 魔法方法导致编辑器 Inspector Reset 回调误触（`MonoLifecycleProxy` / `RemoveListenerOnSceneUnloadedTrigger`）
- `AbstractQuery` 补 `[Serializable]`（与 `AbstractCommand` 对齐）
- 严格档示例 `UpdateCountText` 收敛为 private 并补"勿在通知回调热路径反复 Query"注释

---

### [modules] Aesir Modules

#### Added

- **ScriptDocGenerator 模块（需 Odin）** — 原 `Assets/ScriptDocGenerator` 独立工具整合为 Aesir Modules 功能模块：反射分析 C# 类型生成结构化 API 文档（增量保留手写内容），附 Summary 工具（XML `<summary>` ↔ `[Summary]` 双向同步）。命名空间 `Runestone.AesirModules.ScriptDocGenerator`(.Editor)，代码经 asmref 汇入 Odin 程序集；入口 `Tools → Aesir → Script Doc Generator`

## [0.17.0] - 2026-09-06

---

### [architecture] Aesir Architecture

#### Added

- **`InternalContextAttribute`** — 标记框架内部 Context（示例 / 测试等非用户工作流用途）的元数据特性；AesirModules Binder 的「Context 类型」选择器会跳过被标记的类型
- 包内全部示例与测试 Context（含嵌套）标注 `[InternalContext]`

#### Fixed

- **示例场景无法运行（0.14.0 起回归）** — 示例程序集从 Editor-only（`includePlatforms`）改为运行时程序集 + 示例脚本整文件 `#if UNITY_EDITOR` 包裹：Editor-only asmdef 的 MonoBehaviour 被 Unity 判定为"编辑器脚本"、禁止挂载场景物体，导致全部示例场景组件 Missing Script；重构后编辑器内正常编译、挂载与 Play Mode 运行，玩家构建仍整体剔除（示例类型 0 入包）

---

### [modules] Aesir Modules

#### Added

- **Binder 组件绑定全面完善** — 双生成模式（「同一脚本增量」默认 / 「Partial 分部类」后缀可选、默认 `.designer.cs`）；「Context 类型」下拉扫描 AbstractContext 派生类并自动排除 `[InternalContext]`；基类下拉新增 `AesirBasePanelView<T>` / `AesirBasePanelViewController<T>` 预选（新增 `AesirBasePanelViewController<T>`）；层级右键菜单快捷挂载 `BinderAssistant` / `BinderTag`；生成代码 TitleGroup 分组、4 空格缩进、全限定自包含；命名空间默认值与后缀候选经 ScriptableSingleton 持久化；新增 EditMode 测试程序集 `Runestone.AesirModules.Tests`（69 个用例）

#### Fixed

- Binder 生成脚本 `IComponentBinder` 接口不匹配导致的编译错误；Partial 模式重新生成覆盖手写 controller 文件的问题；绑定校验空引用 / 层级路径越界；EditorPrefs 键规范与自动挂载的跨 asmdef 类型解析
- **示例场景无法运行（0.14.0 起回归）** — 同 Architecture 机制：`Events/01_KeyPress` 示例程序集改为运行时程序集 + 整文件 `#if UNITY_EDITOR`，修复 Editor-only asmdef 禁止挂载导致的 Missing Script；玩家构建整体剔除

---

## [0.16.2] - 2026-09-06

---

### [architecture] Aesir Architecture

#### Changed

- **`LICENSE.md` 与 `Third Party Notices.md` 移至包根** — 对齐 UPM 包根约定（Package Manager 识别包根的 Third Party Notices），包 README 的 LICENSE 徽章链接随之生效；版权行统一为 Runestone Yuumix

---

### [modules] Aesir Modules

#### Changed

- **`LICENSE.md` 与 `Third Party Notices.md` 移至包根** — 同 Architecture；`Documentation~/` 镜像不再存放两文件的副本

---

## [0.16.1] - 2026-09-06

---

### [architecture] Aesir Architecture

#### Changed

- **Third Party Notices 收录 ObservableCollections（Cysharp，MIT）** — 设计参考条目：可观察集合高级能力（Move / Sort / 同步视图 / R3 集成）的推荐替代库；注明仅设计参考、未包含源码
- 根 README（中英）推荐链接新增 ObservableCollections

---

### [modules] Aesir Modules

#### Changed

- **新增 `Documentation/Third Party Notices.md`** — 收录 Eflatun.SceneReference（MIT）设计参考条目（Scene 模块 `SceneAssetWrapper` 吸收其功能设计）；注明仅设计参考、未包含源码
- **README（中英）Scene 模块 `SceneAssetWrapper` 条目补注功能设计参考来源**
- 根 README（中英）推荐链接新增 Eflatun.SceneReference

---

## [0.16.0] - 2026-09-06

---

### [architecture] Aesir Architecture

#### Changed

- 版本号与 Aesir Modules 同步更新至 `0.16.0`，本包本版本无功能性变更

---

### [modules] Aesir Modules

#### Added

- **`SceneAssetWrapper` 功能增强（吸收 Eflatun.SceneReference）** — GUID 锚点自愈（`sceneGuid` 序列化字段 + `EditorSyncFromAsset`）、`State` / `UnsafeReason` 状态机校验、`TryGet` 安全读取家族、`FromScenePath` / `FromAsset`（编辑器）工厂方法、`Address` 序列化缓存与 `AddressablesSupportEnabled`
- **Addressables 条件架构** — 核心 asmdef `versionDefines` 定义 `AESIR_MODULES_ADDRESSABLES`；独立胶水程序集 `Runestone.AesirModules.Editor.Addressables`（未安装 Addressables 时整体不编译，零报错），经 `SceneAssetWrapperAddressablesBridge` 静态委托桥注册地址查询与加入默认组能力
- **Scene 模块测试程序集 `Runestone.AesirModules.Scene.Tests`** — 27 个 EditMode 用例，自适应装 / 未装 Addressables 环境

#### Changed（破坏性变更）

- **删除 `AddScene` / `UnloadAddedScene`**（含 `*WithSceneAssetWrapper` 变体）— 统一为 `LoadSceneAdditive` 纯叠加追踪：不再自动卸载上个场景、不再抢占激活场景
- **`ReloadScene` 同步改异步** — 带 `onCompleted` / `onFailed` 回调
- **加载失败新增 `onFailed` 回调** — `LoadSceneSingle` / `LoadSceneAdditive` / `UnloadScene` / `ReloadScene` 全系支持
- **`SceneAssetWrapper` 空引用语义收紧** — `ScenePath` / `Guid` / `SceneName` / `BuildIndex` / `LoadedScene` 空引用由返回空值改为抛 `EmptySceneAssetWrapperException`
- **`*WithSceneAssetWrapper` 6 个方法改为同名重载**

#### Changed（包结构重组）

- **目录调整为标准 Unity 自定义包根结构** — 包根两级目录 `Runtime/` 与 `Editor/`，功能模块（UI / Scene / Events）以子目录存在于对应层级，模块间零依赖，删除模块 = 删除对应层的模块子目录；核心程序集锚点在层根（模块主代码自动汇入），Odin / Addressables 细分程序集锚点收拢至 `Common/` 下，模块专属代码经 4 个 asmref 汇入；程序集名称与公共 API 不变

---

## [0.15.0] - 2026-09-05

---

### [architecture] Aesir Architecture

#### Added

- **可观察集合 `ObservableHashSet<T>`** — 与 List / Dictionary 同构：组合 `HashSet<T>` 存储 + `MiniEvent` 零分配事件；事件负载单值直传 `Action<T>`（对齐 Dictionary 的 KeyValuePair 直传先例）；只读接口 `IReadOnlyObservableHashSet<T>` 为不变型；新增 ObservableHashSetTests 14 个
- **RuntimeInitializeLoadType 示例** — 编辑器窗口演示 `RuntimeInitializeLoadType` 五个初始化时机的执行顺序与静态重置最佳实践；菜单归位 `Tools/Aesir/Architecture/Samples/RuntimeInitializeLoadType`；ScriptableSingleton 落盘统一 `ScriptableSingleton/` 前缀

#### Changed

- **包内更新器大陆优化（jsDelivr 方案）** — 版本检测三级兜底：jsDelivr 四域名拉取仓库内 `.github/update-info.json`（CI 发版后以 `[skip ci]` 提交回 main）→ GitHub Releases API → `releases/latest` 302 重定向探测；unitypackage 下载仍走 GitHub Release 直链
- **CI** — `build_unitypackage.py` 的 files-manifest 升级为 update-info.json（顶层 version/tag）；`auto-release.yml` 发布后回写 main
- **ObservableDictionary.Remove(TKey) 优化** — 改用 `Dictionary.Remove(key, out TValue)` 单次哈希查找取回旧值
- **Odin 编辑器处理器命名空间对齐** — `Editor.OdinIntegration` → `Editor.OdinInspector`（与 0.9.0 程序集/目录改名对齐）
- **文档核查整理** — 两包中英 README 修正过时描述并补更新器/unitypackage 安装说明；AesirModules README 从 UIManager 旧架构重写为 UIModule 架构；Skill core-api.md `Interface` → `Instance`；CONTRIBUTING 单例规范更正

#### Fixed

- **PlaneWar 场景引用修复工具** — 原硬编码 `Assets/Samples/.../0.12.0` 路径失效，改为 `FindAssets` 动态定位（兼容包内 `Samples/` 与 UPM 导入副本两种布局）

---

### [modules] Aesir Modules

#### Changed

- 版本号与 Aesir Architecture 同步更新至 `0.15.0`，本包无功能性变更；中英 README 随全项目文档核查刷新至 UIModule 架构

---

### [repo] 仓库级

#### Changed

- **根 README 重构（中英）** — 新增 Aesir Modules 对等章节、文档地图、质量与 CI；安装方式扩为 4 种（新增 unitypackage 导入 + 包内更新器）
- **CONTRIBUTING 修正** — OdinIntegration 旧命名更正；MonoBehaviour 单例规范更新为预放置优先 + `dontDestroyOnLoad` 序列化字段

#### Removed

- **仓库本地 AesirPackageInstaller**（`Assets/Scripts/Editor/`）— 硬编码版本常量需发版手动同步，本地复制安装路线已被 unitypackage Release 管线取代；版本/安装检查统一为包内更新器

---

## [0.14.0] - 2026-09-05

---

### [architecture] Aesir Architecture

#### Changed

- **AesirFramework 转型** — AesirInspector 已从本仓库移出，作为面向 Odin Inspector 开发者的学习工具包独立发布；本仓库更名定位为 AesirFramework，由 Aesir Architecture 与 Aesir Modules 组成
- **Samples 双目录结构** — 包内同时提供 `Samples/`（仓库内直接可见可运行）与 `Samples~/`（Git URL 安装后经 Package Manager 按需导入的源镜像）；以 `Samples/` 为编写主位，内容同步至 `Samples~`，两份内容保持一致
- **示例程序集构建剔除** — 全部示例程序集（asmdef）`includePlatforms` 收窄为 `Editor`，示例脚本与资产（场景/预制体/贴图均无 Resources 目录、无构建场景引用）不会进入玩家构建包
- **示例命名空间统一** — 计数器六档与 PlaneWar 示例统一为 `Runestone.AesirArchitecture.Samples.<示例名>`（MvcQuick / MvcStandard / MvcStrict / MvpQuick / MvpStandard / MvpStrict / PlaneWarMono）；`MiniEvent` 与 `ObservableValue` 两示例因命名空间段与所演示的框架类型同名冲突（CS0118），保留 `Runestone.AesirArchitecture.Samples` 前缀命名空间

#### Added

- **PlaneWar 实战示例（Mono 版）** — 纵版射击飞机大战：自包含素材、得分 HUD、三型敌机与重开流程；已注册进 package.json samples，并纳入 Samples 双目录同步

---

### [modules] Aesir Modules

#### Changed

- **AesirFramework 转型同步** — 依赖声明 `cn.runestone.aesir.architecture` 同步至 `0.14.0`
- **Samples 双目录结构** — 包内同时提供 `Samples/` 与 `Samples~/`；示例目录统一为 `Events/01_KeyPress`（与 package.json samples 路径一致），示例代码随最新版本更新（EventEmitter → EventSender、OnKeyPressed → KeyPressedEvent）并以 `Samples/` 为编写主位同步至 `Samples~`
- **示例程序集构建剔除 + 命名空间统一** — 示例程序集 `includePlatforms` 收窄为 `Editor`（不进入构建包）；命名空间统一为 `Runestone.AesirModules.Samples.Events.KeyPress`

---

## [0.13.0] - 2026-09-03

---

### [architecture] Aesir Architecture

#### Added

- **可观察集合 `ObservableList<T>` / `ObservableDictionary<TKey, TValue>`** — 组合 `List<T>` / `Dictionary<TKey, TValue>` 存储 + `MiniEvent` 零分配事件（与 ObservableValue 同一套读写分离与事件模式）；List 事件 Added / Removed / Replaced / Cleared，Dictionary 事件 Added / Removed / Updated / Cleared；readonly struct 事件参数（`CollectionAddEventArgs` 等）；只读接口 `IReadOnlyObservableList<T>` / `IReadOnlyObservableDictionary<TKey, TValue>` 为不变型（结构体事件参数与协变冲突）；监听 API 返回 `AutoRemoveListenerHandle` 自动清理；新增测试 25 个

#### Changed

- **Context 动态替换模块输出 Warning** — `RegisterModel` / `RegisterService` 键命中已有实例时输出一条 Warning（提醒旧实例 Dispose 后事件订阅不迁移）；首次注册不输出，替换仍为合法操作
- **README 中英文同步** — 新增"可观察集合"特性条目与"集合可观察全家桶不做"设计边界（高级能力推荐 Cysharp.ObservableCollections）

---

### [modules] Aesir Modules

#### Changed

- **UIRoot 序列化引用重构** — 层 Canvas / UICamera / EventSystem 序列化引用持久化（`List<LayerCanvasEntry>` 替代字典），存在性判定只依赖引用非空，子物体重命名不再破坏引用；旧版层级按约定名一次性回收；`PresetLayers` 静态缓存避免 `Enum.GetValues` 装箱
- **Input System 集成目录迁移** — `Runtime/InputSystem/` → `Runtime/UI/InputSystem/`

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.13.0`，本包本版本无功能性变更

---

## [0.12.0] - 2026-08-22

---

### [architecture] Aesir Architecture

#### Added

- **AI Skill 文档集** — `Documentation~/AesirArchitecture-Skill/` 新增 AI 编码指南，供 AI 助手按 RAA 架构规范快速生成代码：SKILL.md 主指南（MVC/MVP 模式决策树、Quick/Standard/Strict 三档分级表、核心 API 速查、事件机制决策表、10 条关键约定、命名规范与文件组织指南）+ 6 份三档完整代码模板（MVC/MVP 各三档）+ core-api.md 辅助模块 API 速查

---

### [modules] Aesir Modules

#### Changed

- 版本号与 Aesir Architecture / Aesir Inspector 同步更新至 `0.12.0`，本包本版本无功能性变更

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.12.0`，本包本版本无功能性变更

---

## [0.11.0] - 2026-08-22

---

### [architecture] Aesir Architecture

#### Breaking Changes

- **DDOL 机制重设计：预放置/运行时创建统一由 `dontDestroyOnLoad` 序列化字段控制** — 默认勾选时（含场景预放置实例）一律加入 DontDestroyOnLoad 场景（此前预放置实例保留在场景中）；取消勾选时随所在场景卸载销毁，须自行处理多场景叠加（Additive）加载。移除 `_pendingDontDestroyOnLoad` 静态标志与 `_isPrePlaced`
- **MVP 快捷档更名：`Counter-Mvp-Simple` → `Counter-Mvp-Quick`** — 档位命名与 MVC 对齐（简单档 → 快捷档）；类名 / asmdef / 场景 / 预制体同步更名（GUID 不变）
- **MVP View 统一为纯 `MonoBehaviour`** — 三档 View 不再继承 `MonoView<T>`（被动视图不携带 Context 能力）；快捷档零接口抽象（移除 `ISampleMvpSimpleCounterView`）

#### Added

- **示例家族从 4 个扩为 6 个渐进档位**（MVC / MVP 各三档）— 新设 `Counter-Mvc-Standard`（只读暴露 + 写方法，View/Controller 分离共享 Model）与 `Counter-Mvp-Standard`（Presenter 直调写方法 + Model 直读推送）；MVC-1 移除 Model 接口对齐零接口抽象
- **MVC-3 严格档重设计** — Controller 抽为纯 C# 类 + 业务窄接口 `ISampleMvcStrictCounterController`（独立文件，不继承 `IController`）；View 按接口持有 Model 订阅刷新（撤销"View 零持有"旧口径）；Query 收窄为加工值场景（`GetRoundedCountQuery` 替代 `GetCounterValueQuery`）
- **严格档双接口设计** — MVC-3 / MVP-3 View 按业务窄接口存储 Controller / Presenter，类型层面拿不到 `ExecuteCommand` / `GetModel` 等框架能力，读写分离由类型系统闭环
- **DDOL 开关字段级 InfoBox** — `[Tooltip]` 迁移为 AttributeProcessor 注入的 Info 级信息框（样式与逻辑分离，运行时程序集零 Inspector 样式特性）

#### Fixed

- **DDOL 警告 InfoBox 可见性反转** — Odin `visibleIfMemberName` 对 bool 成员为"true 时显示"语义，旧写法导致警告在开关开启时显示、关闭时静默；改用 `"@!" + 字段名` 表达式反转（探针验证 8/8 PASS）

#### Changed

- **README 新增「示例（Samples）」总览节**（8 示例双三档对照表）；移除「与 QFramework 的差异」对比章节；英文 README 同步并修正安装 URL `?path=` 参数
- **package.json samples 六档条目**；《事件机制决策表》MVC-3 口径修正（原始值订阅刷新，Query 仅加工值）
- **全包 XML 注释与代码格式统一**

---

### [modules] Aesir Modules

#### Breaking Changes

- **DDOL 机制重设计：预放置/运行时创建统一由 `dontDestroyOnLoad` 序列化字段控制** — `AesirModules` / `UIRoot` / `UIModule` 新增 `[SerializeField] bool dontDestroyOnLoad = true`（默认加入 DontDestroyOnLoad 场景，此前预放置实例保留在场景中）；取消勾选时随所在场景卸载销毁，须自行处理多场景叠加（Additive）加载。`UIModule` 字段仅预放置为根物体时生效（运行时创建挂载于 [Aesir Modules] 宿主下跟随宿主决策）；移除 `AesirModules` / `UIRoot` 的 `_pendingDontDestroyOnLoad` 静态标志

#### Added

- **DDOL 开关字段级 InfoBox + 警告可见性修复** — 新增 `AesirModulesAttributeProcessor` / `UIModuleAttributeProcessor`、扩展 `UIRootAttributeProcessor`：字段级 Info 信息框（替代运行时 `[Tooltip]`，样式与逻辑分离）+ 类级警告框改用 `"@!" + 字段名` 反转表达式（修复 Odin VisibleIf 语义导致的可见性反转）

#### Changed

- **依赖版本同步** — Architecture 依赖版本号更新至 `0.11.0`；全包 XML 注释与 asmdef 缩进格式统一

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.11.0`，本包本版本无功能性变更

---

## [0.10.0] - 2026-08-19

---

### [architecture] Aesir Architecture

#### Breaking Changes

- **`AbstractContext<T>.Interface` 更名 `Instance`，返回类型 `IContext` → `T`** — 消除与 C# 关键字混淆；Context 子类自定义成员免强转。迁移：全局替换 `.Interface` → `.Instance`

#### Fixed（框架运行时一致性）

- **`AesirArchitecture` 根单例补类内静态重置**（此前依赖 fake-null 隐式救援）
- **`GenericLocator<T>` 保序 + `AbstractContext.Dispose` 真逆序**（此前 Dispose 正序遍历，与注释"逆序"矛盾）
- **未注册异常近失识别**（实现类注册/接口查询时提示类型参数一致）
- **`IModel` 注释纠错**（去除误述的 GetService 能力）

#### Fixed（示例与框架承诺对齐）

- **MVP 被动视图接口去 `IView`**（"View 不访问 Model"从接口层面落实）
- **MVP 事件化**（`Action` 属性 → `event`，外部不可替换/置空/触发委托链）
- **按钮监听精确配对**（`RemoveAllListeners` → 对称 `RemoveListener`）
- **MVP 标准档写入改走 Command**（与 MVC 共享"表现层写入必经 Command"铁律）
- **场景初始值同步**（`AddListenerAndInvoke` / `SyncInitialValue`）

#### Added（渐进式示例家族）

- **示例从 2 个扩为 6 个渐进档位**：`Counter-Mvc-Quick`（快捷）/ `Counter-MVC`（标准）/ `Counter-Mvc-Strict`（严格）/ `Counter-Mvp-Simple`（简单）/ `Counter-MVP`（标准）/ `Counter-Mvp-Strict`（严格）
- **Model 暴露面分档**（通常档可写 ObservableValue / 严格档只读接口 + 写方法；全家族统一 `[SerializeField]` 字段 + 属性转发形式）
- **7 个新增 EditMode 测试**（测试总数 34 → 41）
- **《事件机制决策表》《常见陷阱清单》**（Documentation~/）

#### Changed（文档）

- **README 快速开始对齐真实示例**（MonoView + 无参 Controller；Model 可写 ObservableValue）
- **写入约定三档口径**（设计边界表新增写入纪律档位）
- **三档渐进路径**（快捷 → 标准 → 严格三课）
- **设计原则第 7/8 条**（Inspector 精简原则 AI 优先 / Odin 三条铁律）
- **英文 README 同步**

## [0.9.0] - 2026-08-15

---

### [architecture] Aesir Architecture

#### Changed

- **MVC 优先定位** — package.json/README 从「MVP/MVC」改为「MVC」，IController 为推荐入口，IPresenter 为可选严格模式
- **目录重构** — Runtime/ 从 Component/ + Engine/ 两级扁平改为三层：Core/（Context + MVC/MVP 核心）、Modules/（Event/CustomLifecycle/Locator/Observable/Utilities 辅助模块）、Common/（框架基础设施）
- **极简化** — MiniEvent 恢复零分配直调，撤销异常吞噬（统一原生 C# fail-fast 语义）；Interface 改为初始化成功后才赋值，失败不缓存、不做回滚；移除 120 帧自愈轮询（保留 EnsureInjected + Register 期检测）；移除 ModelReplaced/ServiceReplaced 替换通知；移除 GenericLocator.Global 与 GetRegistry()
- **Odin 程序集重命名** — OdinIntegration → OdinInspector（三包统一）
- **场景卸载分桶改 Scene.handle** — 消除同名场景误清；新增 RemoveListenerExtensions 显式归桶重载
- **GetModel/GetService 未注册时抛 InvalidOperationException** — 不再返回 null
- **静态变量重置职责拆分** — 非泛型单例类内 RIOLM，泛型经 ResetStaticsAssistant

---

### [modules] Aesir Modules

#### Changed

- **Odin 程序集重命名** — OdinIntegration → OdinInspector（三包统一）
- **依赖版本同步** — Architecture 依赖版本号更新至 0.9.0

#### Fixed

- **UI 模块缺陷修复** — InstantiateInactive 停用态实例化、字典键归一化、AesirBasePanel.OnDestroy 静态反清理、EventSystem 全场景检查、Build 统一走 EnsureCanvasConfig、GetLayerRoot 缺层 LogError、内部状态异常补 Error 日志、ShowPanel/Show 泛型重载

---

### [inspector] Aesir Inspector

#### Changed

- **Odin 程序集重命名** — OdinIntegration → OdinInspector（三包统一）：Runtime/Editor/Tests 三处目录 + 6 个引用方 asmdef 同步更新
- **文档同步** — aesir-inspector.md 程序集表、development.md 依赖图更新

---

## [0.8.0] - 2026-08-06

---

### [architecture] Aesir Architecture

#### Fixed

- **MonoLifecycleProxy 排序 Bug 修复** — `InvokeEvent` 原先排序 `_sortedListeners` 后仍调用 `MiniEvent.Invoke()`（按注册顺序），导致 `order` 参数无效。改为直接遍历 `_sortedListeners` 按排序结果调用回调。移除 `MiniEvent` 死代码（`_events` 字典、`GetOrCreateEvent` 方法）

#### Removed

- **移除 `BeforeFixedUpdate` 事件** — 该事件通过 PlayerLoop 每帧触发，但 `FixedUpdate` 并非每帧执行，语义误导且无实际使用。涉及删除 `MonoLifecycleEvent.BeforeFixedUpdate` 枚举值、`AesirArchitectureLifecyclePhase.BeforeFixedUpdate` 枚举值、PlayerLoop 注入逻辑、`ICustomBeforeFixedUpdate` 接口、`MonoLifecycleProxy` 中对应的注册/注销分支

#### Changed

- **`AesirArchitectureLifeCyclePhase` → `AesirArchitectureLifecyclePhase`** — 统一拼写为 Lifecycle（一个单词）
- **`FindFirstObjectByType` → `FindAnyObjectByType`** — 后者不依赖 InstanceID 排序，在 Unity 6 中向前兼容
- **`ClearAllListeners` 不再注销 PlayerLoop** — PlayerLoop 注销移至 `OnDestroy`，避免测试间 PlayerLoop 注册丢失
- **新增 `MonoLifecycleProxyTests`** — PlayMode 测试覆盖订阅、排序、稳定排序、句柄取消订阅、监听者数量、全帧级事件顺序

---

### [modules] Aesir Modules

#### Changed

- **`FindFirstObjectByType` → `FindAnyObjectByType`** — 所有 MonoBehaviour 单例（`AesirModules`、`UIRoot`、`UIModule`、`EventModule`、`SceneModule`）的 `Instance` getter 改用 `FindAnyObjectByType`，后者不依赖 InstanceID 排序，在 Unity 6 中向前兼容

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.8.0`，本包本版本无功能性变更

---

## [0.7.0] - 2026-08-05

---

### [architecture] Aesir Architecture

#### Changed

- **单例模式重构：预放置优先** — 所有 MonoBehaviour 单例（`AesirArchitecture`、`MonoLifecycleProxy`、`RemoveListenerOnSceneUnloadedTrigger`）的 `Instance` getter 优先通过 `FindAnyObjectByType` 搜索已加载场景中预放置的实例，未找到时才运行时创建
- **条件式 DontDestroyOnLoad** — `AesirArchitecture` 新增 `static bool _createdByRuntime` 标志，仅运行时创建的实例调用 `DontDestroyOnLoad`，场景中预放置的实例保留在场景中随场景生命周期销毁
- **移除 Bootstrap 自动初始化** — 移除 `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)] Bootstrap()` 方法，避免在场景加载前创建 DDOL 实例抢占预放置实例

#### Removed

- `AesirArchitecture.Bootstrap()` 方法及其 `[RuntimeInitializeOnLoadMethod]` 特性

---

### [modules] Aesir Modules

#### Changed

- **单例模式重构：预放置优先** — 所有 MonoBehaviour 单例（`AesirModules`、`UIRoot`、`UIModule`、`EventModule`、`SceneModule`）的 `Instance` getter 优先通过 `FindAnyObjectByType` 搜索已加载场景中预放置的实例，未找到时才运行时创建
- **条件式 DontDestroyOnLoad** — `AesirModules` 和 `UIRoot` 新增 `static bool _createdByRuntime` 标志，仅运行时创建的实例调用 `DontDestroyOnLoad`，场景中预放置的实例保留在场景中随场景生命周期销毁
- **移除 Bootstrap 自动初始化** — 移除 `AesirModules` 的 `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)] Bootstrap()` 方法

#### Removed

- `AesirModules.Bootstrap()` 方法及其 `[RuntimeInitializeOnLoadMethod]` 特性

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.7.0`，本包本版本无功能性变更

---

## [0.6.0] - 2026-08-05

---

### [architecture] Aesir Architecture

#### Added

- **MonoLifecycleProxy 生命周期代理** — 全局单例组件，将 Unity 原生生命周期回调和自定义 PlayerLoop 阶段统一为可订阅的 MiniEvent
- **ICustomXXX 生命周期接口** — 8 个接口，实现后通过 `RegisterAuto()` 自动注册到匹配事件
- **MonoLifecycleProxyExtensions 扩展方法** — 支持 MonoBehaviour / GameObject / object 的 `AddListener` / `RemoveListener` / `RegisterLifecycle` 扩展方法
- **全包 XML 文档注释增强** — 69 个 .cs 文件补充完整详细的 XML 文档注释

#### Changed

- **MonoLifecycleEvent 移除低实用性事件** — 移除 Awake / OnEnable / OnDisable / OnDestroy，新增 OnApplicationFocus / OnApplicationPause
- **Samples 目录版本对齐** — `Assets/Samples/Aesir Architecture/0.5.0/` → `0.6.0/`

---

### [modules] Aesir Modules

#### Changed

- 版本号与 Aesir Architecture / Aesir Inspector 同步更新至 `0.6.0`，本包本版本无功能性变更

---

### [inspector] Aesir Inspector

#### Added

- **源代码文件查找与内容缓存**：新增 `SourceFileEntry` 数据容器，支持缓存避免重复读取
- **块注释内的假 XML 注释过滤**：逐行跟踪 `/* */` 块注释状态，块注释内的 `///` 不被误判
- **跨程序集同名类型区分**：summary 缓存键加入程序集名前缀
- **重载方法 summary 区分**：方法 summary 键附加参数类型列表，支持多行声明参数跨行
- **嵌套类型和泛型类型 summary 解析**：不再错误返回外层类的 summary
- **文件名与类型名不匹配时的源文件查找**：通过全局内容扫描找到源文件
- **多程序集批量分析模式**：`TypeSource` 枚举新增 `MultipleAssemblies` 模式
- **反射解析器迁移至 Runtime/Unity**：使 `[Summary]` 和 `[ReferenceLinkURL]` 特性不再依赖 `ODIN_INSPECTOR` 程序集约束
- **源码解析单元测试**：新增 38 个测试（SourceParsingTests 34 + OverloadPrefixTests 4），总计 107 个测试全部通过

#### Changed

- **移除 OdinBridge 桥接层**：改为 `#if ODIN_INSPECTOR` 条件编译直接使用 `Sirenix.Utilities` API
- **模块整合**：将 `ReflectionAnalyzer`、`SummaryTool`、`OdinSourceFileHelper` 整合到 `ScriptDocGenerator` 模块下
- **回归单面板设计**：从 4 个独立 Panel SO 回归为单个 `ScriptDocGeneratorSO` + `TypeSource` 枚举切换模式
- **OdinSourceFileHelper 精简**：移除花括号跟踪、类型体定位等复杂逻辑
- **Summary 解析优先级**：优先检查 `[Summary]` 特性，无则回退到源代码 XML 注释解析

#### Removed

- **OdinAutoTooltip 自动 Tooltip 功能**
- **OdinBridge 桥接模式**（4 个文件）
- **多 Panel 设计**（5 个文件）

#### Fixed

- **块注释内的 XML 注释被误解析**：修复后块注释内的 `///` 行被正确忽略
- **泛型类型的 summary 无法解析**：修复后泛型类型的 summary 可正常解析
- **Type 自身的 summary 无法解析**：修复后类型自身的 summary 可正常解析
- **嵌套类型的 summary 返回外层类的注释**：修复后嵌套类型返回各自的 summary
- **多行属性声明的成员名提取失败**：修复后可正确提取成员名
- **泛型方法和表达式体泛型方法的成员名提取错误**：修复后可正确提取方法名
- **重载方法的 summary 互相覆盖**：修复后每个重载方法通过参数类型列表区分
- **重载方法的 `[Overload]` 前缀重复追加**：修复后每个重载方法只追加一次
- **`ReferenceLinkURL` 特性在文档中显示不全**：修复后完整显示特性及其参数
- **文件名与类型名不匹配时源文件无法找到**：修复后通过全局内容扫描找到源文件
- **`null` 关键字被误提取为成员名**：修复后不再被提取
- **多行方法声明参数跨行时参数类型提取失败**：修复后通过跨行收集声明文本直到括号匹配

---

## [0.5.0] - 2026-08-01

---

### [architecture] Aesir Architecture

#### Fixed

- **单例竞争修复**：`AesirArchitecture` 重复实例 `Destroy` 后提前 `return`，避免继续执行赋值和 `DontDestroyOnLoad`；`OnDestroy` 仅在 `_instance == this` 时清空，避免销毁非自身实例时误清
- **RemoveListenerTrigger**：移除 `[DisallowMultipleComponent]` 限制

---

### [modules] Aesir Modules

#### Changed

- 目录重命名：`Odin Integration` → `OdinIntegration`（与 Inspector 保持一致）
- 版本号与 Aesir Architecture / Aesir Inspector 同步更新至 `0.5.0`

---

### [inspector] Aesir Inspector

#### Added

- **Odin 自动 Tooltip (OdinAutoTooltip)** ⚡：从源代码 XML `/// <summary>` 注释自动生成 Inspector Tooltip 的 Odin 属性处理器。提取自 [JakePineOdinTools](https://github.com/JakePineGames/JakePineOdinTools)（MIT, © 2026 Jake Pine）。已有 Tooltip 时读取现有值并追加新内容后动态替换原特性
- **ScriptDocGenerator 源码 Summary 解析**：`MemberData` 添加 `SummaryResolver` 委托，Editor 程序集加载时注入源码解析实现，从 `.cs` 文件的 XML `/// <summary>` 注释中读取成员摘要
- **ScriptDocGenerator OdinMenuEditorWindow 重构**：窗口从 `OdinEditorWindow` 重写为 `OdinMenuEditorWindow`，左侧菜单 4 种工作模式（单脚本、多脚本、单程序集、多程序集），每种模式独立面板 SO
- **共享源码解析工具**：`OdinSourceFileHelper`（源文件定位与成员声明提取）和 `SourceSummaryParser`（XML summary 解析），消除 `SourceSummaryInitializer` 与 `OdinAutoTooltipAttributeProcessor` 之间的重复代码

#### Changed

- 目录重命名：`Odin Integration` → `OdinIntegration`
- **Third Party Notices 更新**：替换占位内容，添加 JakePineOdinTools 第三方组件记录
- **Summary 工具标注为推荐替代**：README 中标注推荐新代码使用 OdinAutoTooltip

#### Removed

- **移除 `[Summary]` 特性装饰**：252 个文件中 897 处 `[Summary("...")]` 装饰已全部移除。`SummaryAttribute` 类保留作为 ScriptDocGenerator 的回退兼容
- **移除 MIT LICENSE 头部**：所有 `.cs` 文件的 LICENSE 头部已移除，仅在 `CodeStyle/AesirInspectorCodeStyle.cs` 保留一份

#### Fixed

- 修复 `ScriptDocGeneratorController.GenerateMultipleTypeDocs` 中 `generatorSettings` 被当作 bool 的 bug

---
- Editor 工具链（SO Inspector / MVP 脚手架 / 模块可视化）
- 运行时集合（RuntimeSet）

**Aesir Modules**:
- Scene 模块（SceneLoader、SceneReference）
- 对象池扩展（当前用隐藏复用，必要时增加 UIForm 对象池）

---

## [0.4.2] - 2026-07-24

---

### [architecture] Aesir Architecture

#### Fixed

- **GetModel / GetService 初始化状态校验** — 在 `GetModel<T>()` 和 `GetService<T>()` 扩展方法中，null 检查之后新增 `Initialized` 状态检查。若目标已注册但尚未初始化，抛出 `InvalidOperationException` 并报告调用者类型和目标类型，提示注册顺序错误或循环依赖。此前获取已注册但未初始化的模块会静默返回半成品实例，可能导致难以排查的运行时错误

---

### [modules] Aesir Modules

#### Changed

- 版本号与 Aesir Architecture / Aesir Inspector 同步更新至 `0.4.2`，本包本版本无功能性变更

---

### [inspector] Aesir Inspector

#### Changed

- 版本号与 Aesir Architecture / Aesir Modules 同步更新至 `0.4.2`，本包本版本无功能性变更

---

## [0.4.1] - 2026-07-24

---

### [architecture] Aesir Architecture

#### Changed

- **Samples 代码优化**：Counter-MVC 的 View（`SampleMvcCounterMainPanel`）和 Counter-MVP 的 Presenter（`SampleMvpCounterPresenter`）从缓存 Model 字段引用改为属性每次获取（`=> this.GetModel<T>()`），并添加注释说明此模式支持运行时动态替换 Model/Service，旧实例可被 GC 正常回收
- **Samples 版本文件夹**：`Assets/Samples/Aesir Architecture/0.3.2/` → `0.4.0/`，与 `package.json` 版本对齐

---

### [inspector] Aesir Inspector

#### Changed

- **Samples 版本文件夹**：`Assets/Samples/Aesir Inspector/0.4.0-pre.1/` → `0.4.0/`，与 `package.json` 版本对齐

---

## [0.4.0] - 2026-07-24

> **总览 / Overview**：本版本三大里程碑 — ① Aesir Inspector 完成品牌命名空间统一（RunLab → Runestone）；② Aesir Modules 重构为 Manager of Managers 模式；③ Aesir Architecture 引入 Query 查询系统（CQRS 读操作）。三个子包**版本号统一对齐到 0.4.0**。
>
> *Three milestones: ① Aesir Inspector brand namespace unification (RunLab → Runestone); ② Aesir Modules refactor to Manager of Managers pattern; ③ Aesir Architecture introduces the Query system (CQRS read). All three sub-packages unified to version 0.4.0.*

---

### [architecture] Aesir Architecture

#### Added

- **Query 查询系统** — 新增 `IQuery<TResult>` / `AbstractQuery<TResult>` / `ICanExecuteQuery` 能力接口及 `ExecuteQuery` 扩展方法，实现 CQRS 读写分离。Controller 和 Presenter 同时具备 ExecuteCommand + ExecuteQuery 能力，Service 保持不参与 Command/Query 执行

---

### [modules] Aesir Modules

#### Changed（Manager of Managers 模式，合并为 UIManager）

- **架构重构**：UI 模块从 RAA Service 简化为 Manager of Managers 模式。原 `UISystem`（纯 C# 单例）与 `UIRoot`（MonoBehaviour 根节点）合并为 `UIManager`——单一 MonoBehaviour 单例（继承 `AesirMonoBehaviour`），同时承担面板管理与 UI 层级构建职责。
- **两层结构**：移除 `Runtime/Odin Integration/` 空壳程序集，架构精简为 Engine/UI/（接口、配置、枚举）+ Component/UI/（UIManager、AesirUIPanel、UICanvasConfigSO）。Odin 条件编译通过 `#if ODIN_INSPECTOR` 实现，无需独立程序集。
- **API 精简**：移除 `Back()`、`CloseAll()`、`Get<T>()`、`pauseUnderneath`、`OnPause`/`OnResume`、`SetUIRoot()` 等不适用的功能；生命周期简化为 `OnInit` → `OnShow` → `OnHide`/`OnClose`。
- **命名调整**：管理器统一为 `UIManager`；面板基类 `Panel` → `AesirUIPanel`；加载器接口 `IUILoader` → `IUIAssetLoader`。
- **预制体管理**：恢复 `RegisterPrefab<T>` 静态快捷方法，支持注册模式和路径模式并存。
- **XML 注释**：全部公共成员补充 XML 文档注释，统一使用多行格式。
- **文档重写**：README、使用手册、机制文档、调研分析全部同步为当前架构。
- **依赖升级**：`cn.runestone.aesir.architecture` 依赖由 `0.3.2` → `0.4.0`

---

### [inspector] Aesir Inspector

#### ⚠ BREAKING CHANGES（破坏性变更 · 升级前必读 / Read before upgrading）

> **品牌命名空间统一 / Brand namespace unification**：将所有 `RunLab` 引用统一为 `Runestone`（符文石），与 Aesir Architecture / Aesir Modules 保持一致。
> 所有 `RunLab.*` 命名空间、`cn.runlab.aesir-inspector` 包名、9 个 asmdef 全部改名为 `Runestone.*` / `cn.runestone.aesir.inspector`。
> 升级后**所有使用本包的代码需要批量替换 `using RunLab.*` → `using Runestone.*`**。

##### 迁移指南 / Migration Guide

| 范围 / Scope | 旧 / Before | 新 / After |
|---|---|---|
| 包名 / Package ID | `cn.runlab.aesir-inspector` | `cn.runestone.aesir.inspector` |
| 命名空间 / Namespace | `RunLab.AesirInspector` | `Runestone.AesirInspector` |
| 命名空间 / Namespace | `RunLab.AesirInspector.Editor` | `Runestone.AesirInspector.Editor` |
| 命名空间 / Namespace | `RunLab.AesirInspector.Tests` | `Runestone.AesirInspector.Tests` |
| 命名空间 / Namespace | `RunLab.AesirInspector.Editor.Tests` | `Runestone.AesirInspector.Editor.Tests` |
| 命名空间 / Namespace | `RunLab.AesirInspector.OdinIntegration` | `Runestone.AesirInspector.OdinIntegration` |
| 命名空间 / Namespace | `RunLab.AesirInspector.OdinIntegration.Editor` | `Runestone.AesirInspector.OdinIntegration.Editor` |
| 命名空间 / Namespace | `RunLab.AesirInspector.Samples.*` | `Runestone.AesirInspector.Samples.*` |
| asmdef 名称 / Assembly name | `RunLab.AesirInspector`（及所有变体） | `Runestone.AesirInspector`（及所有变体） |
| 版权字符串 / Copyright | `Copyright (c) 2026 RunLab - Yuumix` | `Copyright (c) 2026 Runestone - Yuumix` |

##### 代码侧替换示例 / Code-side replace examples

```csharp
// 旧 / Before
using RunLab.AesirInspector;
using RunLab.AesirInspector.Editor;
using RunLab.AesirInspector.OdinIntegration;

// 新 / After
using Runestone.AesirInspector;
using Runestone.AesirInspector.Editor;
using Runestone.AesirInspector.OdinIntegration;
```

```jsonc
// asmdef references 旧 / Before
"references": [
  "RunLab.AesirInspector",
  "RunLab.AesirInspector.Editor"
]

// 新 / After
"references": [
  "Runestone.AesirInspector",
  "Runestone.AesirInspector.Editor"
]
```

##### 范围 / Scope
- 422 个 .cs 文件 / 12 个 asmdef + 12 个 asmdef.meta / 1 个 package.json / 1 个 LICENSE.md / 多份 README/CHANGELOG/CONTRIBUTING

#### Changed

- 将 `OdinWrapper` 重命名为 `Odin Integration`（目录）/ `OdinIntegration`（命名空间与程序集），以更准确表达集成层的语义
- 将 `Runtime/Unity/Bilingualism/` 重命名为 `Runtime/Unity/Localization/`，对齐 Unity 官方 Localization 包命名
- 将 `Runtime/Unity/InspectorControls/` 重命名为 `Runtime/Unity/Inspector/`，采用 Unity 单数名词惯例
- 将 `Runtime/Unity/Logger/` 重命名为 `Runtime/Unity/Logging/`，对齐 Unity 源码 `Runtime/Export/Logging/` 命名

---

## 版本策略 / Versioning Policy

> **monorepo 版本号与子包版本号独立维护，但本次（0.4.0）三个子包统一对齐。**
> - **monorepo 视图（本文件）**：聚合三个子包的变更，便于仓库级用户一眼看完。
> - **子包视图（各子包 `CHANGELOG.md`）**：只记录该子包自己的变更历史，含 0.4.0 之前的版本。
> - **版本号规则**：本次特殊，三个子包均升到 0.4.0。未来允许各子包独立 bump。
>
> *Monorepo view (this file) aggregates all three sub-packages; per-package view tracks individual history. Version 0.4.0 is unified across all three sub-packages; future versions may bump independently.*

---

## 仓库级变更 / Repository-Level Changes

> 仓库结构、文档、跨子包变更等"monorepo 层面"的事情。子包自身的功能变更记录在上面 `[0.4.0]` 聚合区块。

### 0.4.0 - 2026-07-24

#### Added
- **根目录文档**：monorepo 级别 `README.md`（中英双语段对照，三个子包总入口）、`CONTRIBUTING.md`（统一贡献指南）、`CODE_OF_CONDUCT.md`（Contributor Covenant v2.1）
- **CHANGELOG 聚合模式**：根 CHANGELOG 改为聚合视图，同时记录三个子包变更
- **品牌命名空间统一**：Aesir Inspector 所有 `RunLab` 引用统一为 `Runestone`

#### Changed
- 三个子包版本号统一对齐到 `0.4.0`
- 三个子包均通过单一 monorepo Git URL (`https://github.com/yuumixcode/Unity-Aesir-Packages.git`) 发布，不再有独立子包仓库
- 根 `README.md` 从占位符（2 行）重写为完整总入口
- 三个子包 README 顶部增加 monorepo 引用块

---

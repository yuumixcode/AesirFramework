# Scene 模块

场景加载、叠加追踪与卸载回收模块，语义对齐 Unity 原生 `LoadSceneMode`：Single 卸载全部场景并重设激活场景；Additive
纯叠加、不改变激活场景，叠加场景统一记入追踪列表。

## 核心类型

| 类型                                        | 说明                                                                                                                                                                                                                                                                                                                     |
|---------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SceneModule`                               | 场景管理单例（MonoBehaviour，预放置优先/运行时自动创建于 `[Aesir Modules]` 宿主下）；公开 API 全部为静态成员（静态门面，经 `Instance` 单例转发）                                                                                                                                                                         |
| `ISceneLoadHandler` / `ISceneLoadOperation` | 场景加载/卸载实现入口与异步操作统一视图（核心程序集）：默认实现 `SceneManagerSceneLoadHandler` 为纯 SceneManager 逻辑，可在任意时刻经 `SceneModule.RegisterSceneLoadHandler` 替换                                                                                                                                        |
| `AddressablesSceneLoadHandler`              | Addressables 实现（独立程序集 `Runestone.AesirModules.Addressables`，工程安装 `com.unity.addressables` 时自动编译并由 Hook 自行注册）：按地址加载/卸载 Addressable 场景，常规场景委托默认实现                                                                                                                            |
| `SceneModuleUniTask`                        | UniTask 适配 API（独立程序集 `Runestone.AesirModules.UniTask`，工程包含 UniTask 时自动参与编译）：可 await 的加载/卸载/重载/批量卸载                                                                                                                                                                                     |
| `SceneModuleConfigSO`                       | 模块全局配置资产（单例）：全局启动场景兜底 + 加载进度归一化上限；可显式创建 Resources 资产（菜单 `Tools/Aesir/Modules/Create Module Config Assets`），可注册自定义加载器，缺失时内存默认兜底                                                                                                                             |
| `SceneAssetWrapper`                         | 可序列化场景引用：GUID 锚点自愈、状态机校验、TryGet 安全读取家族、Addressables 地址缓存                                                                                                                                                                                                                                  |
| `SceneAssetWrapperState`                    | 引用状态枚举：`Regular`（BuildSettings 途径）/ `Addressable` / `Unsafe`                                                                                                                                                                                                                                                  |
| `SceneAssetWrapperUnsafeReason`             | 不安全原因：`Empty` / `NotInBuild`                                                                                                                                                                                                                                                                                       |
| `SceneModuleSettingsWindow`                 | Scene 模块设置窗口（双窗口模式，与包内更新器同款）：菜单 `Tools → Aesir → Modules → Scene Module Settings` 经静态委托按 Odin 可用性路由——装 Odin 打开 `SceneModuleSettingsWindowOdin`（InlineEditor 展示 `SceneEditorSettings` 单例），未装打开原生 IMGUI 兜底窗口（信息量等价：两个开关 + 两个只读路径 + 手动搜集按钮） |
| `SceneAssetWrapperException` 异常族         | 空引用 / 创建失败 / Addressables 未装包 / 不可寻址四类，消息带"修复 / 规避"双指引                                                                                                                                                                                                                                        |
| `BootstrapSceneHelper`                      | 编辑器 Bootstrapper 场景搜集注册工具（默认关闭，`Tools → Aesir → Modules → Scene Module Settings` 开启）                                                                                                                                                                                                                 |

## SceneModule API

公开 API 全部为静态成员，直接 `SceneModule.xxx` 调用（首次调用自动创建/查找单例，无需写 `Instance`）：

```csharp
// 加载：path / SceneAssetWrapper 双重重载；完成/失败/进度回调全部可选
SceneModule.LoadSceneSingle(scenePath,
    onCompleted: () => { },
    onFailed:    () => { },
    onProgress:  p => { });   // 逐帧 0-1，已按配置的激活上限归一化（SceneModuleConfigSO.progressCap，默认 0.9）
SceneModule.LoadSceneAdditive(scenePath);

// 卸载：经本模块叠加加载的场景自动移出追踪；批量卸载单个失败跳过并告警
SceneModule.UnloadScene(scenePath);
SceneModule.UnloadAllAddedScenes();

// 激活场景切换（决定光照设置来源与 Instantiate 默认落点），返回是否成功；纯静态操作，不会创建模块实例
SceneModule.SetActiveScene(scenePath);

// 重载当前激活场景（异步 Single 语义）
SceneModule.ReloadScene();

// 场景生命周期广播（MiniEvent<string>，参数为场景路径，AddListener 返回自动清理句柄）
SceneModule.SceneLoadedEvent.AddListener(path => Debug.Log($"已加载 {path}"));
SceneModule.SceneUnloadedEvent.AddListener(path => Debug.Log($"已卸载 {path}"));

// 查询：AddedScenePaths（叠加追踪）/ LastLoadedScene / BootstrapSceneAssetWrapper（实例字段优先，未赋值回退配置资产的全局启动场景）
```

## UniTask 适配（可选）

游戏工程包含 UniTask 时，模块自动完成两件事（无需任何配置）：

1. **内部异步驱动替换** — 宏 `AESIR_MODULES_UNITASK` 由编辑器自动维护（UPM 包 `com.cysharp.unitask` 安装经
   versionDefines 生效；unitypackage / DLL 安装经 `AesirUniTaskDefineKeeper` 按域内 UniTask
   程序集自动增删全局宏，检测按程序集名白名单——asmdef 源码 / unitypackage 形态为 `UniTask`，NuGet 预编译 DLL 为
   `Cysharp.Threading.Tasks`），加载/卸载流程改由 UniTask 驱动（`UniTask.NextFrame` / `ToUniTask`，宿主销毁随
   `destroyCancellationToken` 静默中止，语义与协程完全一致）；未包含 UniTask 时回退协程驱动，公开 API 不变。
2. **可 await 的适配 API** — 适配程序集 `Runestone.AesirModules.UniTask`（`Runtime/Integration/UniTask/`
   ，宏关闭时整体不编译）提供 `SceneModuleUniTask` 静态类：

```csharp
// 全部返回 UniTask；onProgress 逐帧归一化进度与回调版一致
await SceneModuleUniTask.LoadSceneSingleAsync(scenePath, onProgress: p => { });
await SceneModuleUniTask.LoadSceneAdditiveAsync(sceneRef);
await SceneModuleUniTask.UnloadSceneAsync(scenePath);
await SceneModuleUniTask.ReloadSceneAsync();
await SceneModuleUniTask.UnloadAllAddedScenesAsync();
```

语义约定：失败（无效路径 / 不在 BuildSettings / Addressable 场景等）时 await 侧抛 `InvalidOperationException`
（具体原因已由 SceneModule 输出 Console）；`CancellationToken` 取消仅中止等待，底层流程继续完成（Unity
场景操作不支持中途取消）；SceneModule 宿主被销毁时内部流程静默中止，等待方以取消收场（不会无限悬挂）。

> 边界：若移除 unitypackage 形态的 UniTask 后出现 `Cysharp.Threading.Tasks` 相关 CS0246，为宏移除先于编译的时间窗，重装
> UniTask 或在 Project Settings → Scripting Define Symbols 移除 `AESIR_MODULES_UNITASK` 即可恢复（UPM
> 安装形态无此问题，versionDefines 装卸自动生效）。

## Addressables 场景加载（可选）

工程安装 `com.unity.addressables` 时，宏 `AESIR_MODULES_ADDRESSABLES` 由 versionDefines 生效，
运行时程序集 `Runestone.AesirModules.Addressables`（`Runtime/Integration/Addressables/`）参与编译，
并在加载时自行注册实现（编辑器 `[InitializeOnLoad]` + 运行时 `RuntimeInitializeOnLoadMethod(BeforeSceneLoad)`，
与 InputSystemModuleHook 同款做法）。**注册可在任意时刻进行**，无需在首次加载前手动调用；
未注册时核心的默认 SceneManager 实现照常工作，行为与安装 Addressables 之前完全一致。

调用方无需改代码，仍是同一套静态 API：

```csharp
// ① SceneAssetWrapper：Addressable 状态（State == SceneAssetWrapperState.Addressable）自动按缓存地址加载
var wrapper = SceneAssetWrapper.FromScenePath("Assets/Scenes/Gameplay.unity");
SceneModule.LoadSceneSingle(wrapper, onCompleted: () => { }, onFailed: () => { });
SceneModule.LoadSceneAdditive(wrapper);          // Additive 不改变激活场景，仍记入叠加追踪

// ② 路径参数：不在 BuildSettings 的路径（含目录分隔或 .unity 后缀）视为 Addressables 地址
SceneModule.LoadSceneSingle("Scenes/Gameplay");
SceneModule.LoadSceneAdditive("Scenes/Overlay");

SceneModule.UnloadScene(wrapper);                // 按同一引用卸载；批量卸载同样有效
SceneModule.SetActiveScene(wrapper);             // 已加载场景按引用设激活（按名回退）
SceneModule.ReloadScene();                       // 重载当前激活场景（含 Addressable 场景）
```

- **记账不变**：追踪列表、最后加载场景、`SceneLoadedEvent` / `SceneUnloadedEvent`、Single/Additive 语义、进度归一化与失败回调仍由
  `SceneModule` 负责；实现只做「加载和卸载一个场景」的具体动作。
- **地址优先级**：`SceneAssetWrapper.State` 为 `Addressable` 时取 `TryGetAddress` 缓存地址；路径入参且不在
  BuildSettings 时按地址处理。已在 BuildSettings 的完整路径与裸场景名仍走原生 `SceneManager`，保证既有行为不变。
- **未安装 Addressables / 未注册实现**：遇到 Addressable 场景记录错误并调用 `onFailed`，不抛出未处理异常；
  `SceneAssetWrapper.AddressablesSupportEnabled` 为 false 时访问 `Address` / `TryGetAddress` 仍抛
  `AddressablesSupportDisabledException`。
- **手动注册/注销**：`SceneModule.RegisterSceneLoadHandler(ISceneLoadHandler)` / `UnregisterSceneLoadHandler()`
  ，重复注册覆盖前一个实现，注销恢复默认实现——供测试替身与自定义加载器使用。
- **关闭域重载**：静态注册字段与 Addressables 句柄表都会在每次进入运行时重置（`SubsystemRegistration`），随后由集成程序集在
  `BeforeSceneLoad` 重新注册；连续进入 Play 模式不会残留上一轮的实现或句柄，无需手动清理。
- **Single 加载后的句柄清理**：Single 加载在引擎内部卸掉旧场景（不经过 `BeginUnload`），带句柄缓存的实现会经独立旁路接口
  `ISceneLoadHandlerDiscardListener` 收到被卸场景键的通知并丢弃对应句柄，之后不会对失效句柄发起卸载；自定义实现按需实现该接口，无状态实现无需关心。

## 模块配置（SceneModuleConfigSO）

模块级配置承载于 **`SceneModuleConfigSO`**（单例配置资产）：在 Project 窗口显式创建于
`Assets/Resources/SceneModuleConfig/SceneModuleConfig.asset`，或点菜单
`Tools/Aesir/Modules/Create Module Config Assets` 一键生成（**包导入时不会写用户工程**），之后直接编辑资产即可生效，不要求预放置
`[SceneModule]`。运行时解析顺序：①`SceneModuleConfigSO.RegisterConfigLoader` 注册的加载器（注册后 Resources
兜底不再执行，供彻底放弃 Resources 的项目；重复注册 fail-fast，`UnregisterConfigLoader` 幂等注销）；②Resources 兜底（
`Resources/SceneModuleConfig/SceneModuleConfig`）；③内存默认实例（前两级都没命中时，缺资产也能跑）。

当前承载两项配置：

- **`bootstrapScene`（全局启动场景兜底）** — 预放置实例的序列化字段未赋值时，
  `SceneModule.BootstrapSceneAssetWrapper` 回退读取本值；两者均未配置时返回 null，启动流程由用户代码自行编排（本模块不做自动流转）。
- **`progressCap`（加载进度归一化上限，默认 0.9）** — Unity 的 `AsyncOperation.progress` 在场景激活前停在
  0.9、激活瞬间跳 1，onProgress 回调按本值归一化使进度条可平滑走到 100%；每次加载时读取，消费端钳制到 (0, 1]。

## SceneAssetWrapper

```csharp
// Inspector 拖拽赋值（UI Toolkit 绘制，样式可在 Preferences → Aesir 切换为 Odin 版），或代码构造：
var wrapper = SceneAssetWrapper.FromScenePath("Assets/Scenes/Gameplay.unity");

// 状态校验（加载前判断）
if (wrapper.State == SceneAssetWrapperState.Regular) { /* 可经 BuildSettings 加载 */ }

// 安全读取（不抛异常）
if (wrapper.TryGetScenePath(out var path)) { /* 使用路径 */ }

// fail-fast 读取（空引用/未装包/不可寻址抛专用异常，消息带修复指引）
var name = wrapper.SceneName;
var address = wrapper.Address; // Addressable 场景
```

Inspector 状态提示与一键修复：Addressable 场景青色；引用悬空（路径与 GUID 都定位不到资产，资产被删除或移出工程）红色；未加入
BuildSettings 红色 + "添加到 BuildSettings"按钮；已加入但被禁用黄色 + "启用"按钮；安装了 Addressables
且场景尚不可寻址时另有"加入 Addressables 默认组"按钮。绘制器 `SceneAssetWrapperDrawer` 零 Odin 依赖：UI Toolkit
`CreatePropertyGUI` 为默认呈现，IMGUI `OnGUI` 供 Odin 编辑器窗口 `DrawWithUnity` 让路后使用；装了 Odin 且
`Preferences → Aesir` 的「使用 Odin Inspector 样式」为开时，由 Processor 面板接管（含悬空 Error
信息框），关掉则强制让路给上面的绘制器。

> **引用悬空的判定口径**：对象引用断链但 GUID 能自愈回路径、且资产仍可定位（场景被移动/重命名后的常态）
> **不算悬空**——加载完全可用，建议重新拖拽一次恢复对象引用；只有资产真正消失（删除/移出工程）才红色提示。

## 生命周期与 DDOL

- 预放置为根物体时受 `dontDestroyOnLoad` 字段（默认开）控制 DDOL；关闭时 Inspector 显示警告信息框（运行时不输出日志）——Single
  加载会卸载所有旧场景，关闭 DDOL 的实例将随场景销毁并中断进行中的加载回调。
- 运行时自动创建的实例挂在 `[Aesir Modules]` 宿主下，跟随宿主的 DDOL 决策。
- 重复实例只销毁自身组件（`Destroy(this)`），不连带销毁宿主物体。
- **预放置实例须处于激活状态**：失活物体无法启动加载协程，模块查找到失活预放置时跳过（运行时新建 + 告警）。

## 并发与外部 API 交互

- **Single 加载并发互斥**：进行中的 Single 期间收到同路径请求幂等忽略（告警留痕，回调交给进行中的那次）；异路径请求拒绝并触发
  `onFailed`。
- **路径与裸名双支持**：加载入参同时接受完整资产路径（`Assets/.../Xxx.unity`
  ）与裸场景名（记账取回时按名回退）；推荐完整路径（BuildSettings 粒度即路径，无重名歧义）。
- **外部原生 API 卸载自动对账**：模块订阅引擎 `sceneUnloaded`，原生 `SceneManager` 卸载掉追踪中的场景时自动移出记账并告警——但
  **仍请统一经 SceneModule 加载/卸载**，外部 Single 加载杀掉全部场景时 `LastLoadedScene` 不会更新（对账只覆盖卸载方向）。
- **模块实例被重建时叠加追踪归零**（DDOL 关闭、宿主随场景卸载）：静态事件对象不受影响，但 `_addedScenePaths` /
  `LastLoadedScene` 随旧实例消亡——多场景叠加状态下切换 DDOL 配置会丢失叠加追踪，属已知边界。

## 设计边界

- **Odin Inspector 边界** — Odin 只是面板样式增强：`SceneAssetWrapper` 的 Inspector 拖拽赋值、状态着色与一键修复按钮由零
  Odin 的 `SceneAssetWrapperDrawer` 提供（UI Toolkit 优先 / IMGUI 兜底），装了 Odin 可在 `Preferences → Aesir`
  一键切回 Processor 面板；**运行时类型本身不含任何 Odin 引用**。`SceneModuleConfigSO`（`Resources` 下、随构建分发的运行时配置
  SO）的启动场景与进度上限在两种环境下都可编辑；偏好开关则存在 Editor 专属的 `AesirInspectorStyleSettingsSO`
  中（只在编辑器读取、不进构建）——一个管游戏怎么加载场景，一个管编辑器怎么显示，职责不交叉。纯代码路径（
  `FromScenePath` 构造、TryGet 家族）始终可用。
- **Addressable 场景经 SceneModule 加载的前提** — 工程安装 `com.unity.addressables` 且可选程序集
  `Runestone.AesirModules.Addressables` 已注册实现（自动完成）。未安装/未注册时仍按既有语义拒绝并走失败回调；
  注册后仍可直接调用 Addressables API，两条途径并存不冲突。
- **重复叠加同一路径后果自负** — Unity 会加载两个实例而追踪只记一条，卸载只移除其一；请勿对同一路径重复
  `LoadSceneAdditive`。
- **启动场景分工** — 运行时 `SceneModule` 只持有 `bootstrapScene` 引用供用户代码读取（
  `BootstrapSceneAssetWrapper`：实例序列化字段优先、未赋值时回退配置资产 `SceneModuleConfigSO`
  的全局启动场景），不做自动流转；BuildSettings 序号 0 与进 Play 强制打开 Bootstrap 由编辑器
  `BootstrapSceneHelper` 负责（默认关闭）。
- **不做场景间传参** — 跨场景传数据用框架 MiniEvent 或共享 Model；异步驱动仅在工程包含 UniTask 时经适配程序集提供可
  await 的 API（见「UniTask 适配（可选）」），不内置其他 async 抽象。

## 测试与维护

- 数据层与行为层 EditMode 用例位于 `Tests/Editor/Scene/`（`SceneAssetWrapperTests` 29（含 IsDangling 判定：GUID
  自愈后资产仍存在不算悬空）+ `SceneModuleTests` 28（含静态门面契约：类型不得再暴露公开实例 API、门面转发单例状态；Single
  并发互斥、裸名回退、外部卸载对账）+ 测试场景卫生守护 1，协程经手动 `MoveNext` 驱动模拟；与包级 EditMode 程序集
  `Runestone.AesirModules.Tests.Editor` 合并编译）。测试场景由 SetUp 准备：宿主工程缺失时从包内最小场景夹具（随测试分发）临时复制、TearDown
  按“谁创建谁删除”还原（含空目录），测试不依赖宿主工程恰好存在某个场景；涉及的资产路径一律按文件名经 AssetDatabase
  定位，不写死 Assets 相对路径。
- 加载实现路由与记账由 `Tests/Editor/Scene/SceneModuleSceneLoadHandlerTests.cs` 锁定（核心
  `Runestone.AesirModules.Tests.Editor` 程序集，
  测试替身实现 `ISceneLoadHandler` / `ISceneLoadOperation`，不依赖 Addressables 包）：无实现时 Addressable
  引用仍拒绝、注册后按 wrapper/模式路由、
  手动注册/注销即时生效、进度归一化与事件/追踪/失败回调仍由 `SceneModule` 负责。
- Addressables 集成由 `Tests/Runtime/Integration/Addressables/AddressablesSceneModulePlayModeTests.cs`（程序集
  `Runestone.AesirModules.Tests.Addressables`，`UNITY_INCLUDE_TESTS` + `AESIR_MODULES_ADDRESSABLES`
  双约束——未装包时整体不编译）
  覆盖：Hook 自行注册、能力宏开启、未加载过的 Addressable 场景卸载走失败回调不抛未处理异常。
- 真实加载/卸载成功路径由包根 `Tests/Runtime/SceneModulePlayModeTests.cs`（PlayMode 程序集
  `Runestone.AesirModules.Tests`）覆盖：Single 回调顺序（进度 1.0 归一化 → `SceneLoadedEvent` →
  onCompleted）、激活场景切换与追踪清空、模块 DDOL 存活、Additive 追踪、`UnloadAllAddedScenes`
  全量卸载、广播期间嵌套叠加的快照迭代语义。测试场景为 `TestScenes/` 下两个最小 .unity；BuildSettings 登记走
  `IPrebuildSetup`（进入 Play 前的编辑模式阶段登记 enabled 条目）与 `IPostBuildCleanup`（退出 Play
  后摘除），条目仅存在于本次运行期间——不进玩家构建、不污染宿主工程配置；不能在 PlayMode 内登记（`LoadSceneAsync`
  校验的是进入 Play 时固化的构建场景列表）且 disabled 条目运行时不可加载，均实测；域加载另有兜底清扫，回收被强杀运行遗留的条目。Single
  用例以 `[Order]` 固定末位执行（其会留下唯一已加载场景，先跑会污染后续用例）。
- UniTask 驱动链由包根 `Tests/Runtime/UniTask/SceneModuleUniTaskPlayModeTests.cs`（PlayMode 程序集
  `Runestone.AesirModules.Tests.UniTask`，`UNITY_INCLUDE_TESTS` + `AESIR_MODULES_UNITASK` 双约束——未装 UniTask
  的工程整体不编译）覆盖 8 用例：路径 / wrapper 重载加载、叠加加载不改激活场景、卸载与批量卸载（空追踪 no-op）、无效路径抛
  `InvalidOperationException`、入口即取消、加载中取消（仅中止等待）、宿主销毁（不悬挂）、`onProgress` 单调不减且收尾归一化到
  1.0。该套件自带场景卫生：运行时创建空"锚场景"使 `sceneCount > 1` 恒成立，再按 Scene
  句柄逐个卸载测试场景实例——因此与用例次序、与前序套件遗留彻底解耦（无需 `[Order]`
  约束；按路径卸载在同路径多实例时行为不可控，会留下实例污染"卸载后场景应消失"断言）。
- 单例配置资产由 `Tests/Editor/Scene/SceneModuleConfigSOTests.cs` 锁定（11 用例：Resources 解析与缓存、加载器优先于
  Resources、重复注册 fail-fast、注销恢复兜底、加载器返回 null 落内存默认、CreateDefault
  默认值、启动场景兜底回退矩阵——实例字段优先 / 配置兜底 / 双双未配置返回 null）。
- UniTask 适配的宏维护器由 `Tests/Editor/UniTask/AesirUniTaskDefineKeeperTests.cs` 锁定（9 用例：决策矩阵——UPM
  安装交由 versionDefines 不干预全局 / 程序集在场补宏 / 不在场移除；装配不变量——
  `Runestone.AesirModules.UniTask` 程序集加载状态必须与宏来源（全局宏或 UPM 的 versionDefines）自洽；命名守卫——检测白名单与两处
  asmdef 引用必须命中 UniTask 的真实程序集名，防止把命名空间名 `Cysharp.Threading.Tasks` 误当程序集名使用的回归；门控一致性——凡以
  `AESIR_MODULES_UNITASK` 作 `defineConstraints` 的程序集必须各自声明
  versionDefines（该宏只对声明它的程序集可见，漏声明会被静默排除出编译管线、用例整体消失），且适配程序集与门控测试程序集的加载状态必须一致）。
- 修改 `SceneModule` 加载/卸载协程、UniTask 驱动分支或快照缓冲逻辑时，先跑 `Tests/Editor/Scene` EditMode 套件，再跑
  `Tests/Runtime` PlayMode 套件；UniTask 分支在未安装 UniTask 的工程不参与编译，本仓已按 UPM 包
  `com.cysharp.unitask` 安装（`Packages/manifest.json`），可直接双态验证（移除该依赖即回退协程驱动、门控程序集整体不编译）。

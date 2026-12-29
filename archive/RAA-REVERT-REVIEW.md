# RAA 过度防御撤销 — 独立复核与检查点

**复核人**：claude（非 CodeBuddy 代理），Orca item 3
**工作树**：`/Users/yuumix/orca/workspaces/AesirFramework/raa-revert-abc`
**分支**：`yuumixcode/raa-revert-abc`，基线 `dec6d699`
**日期**：2026-12-08
**范围**：只复核 + 提交 + 留证据。**未做任何源码改动**，未实现 F1/F3/F4/F7，未 push，未开 PR。

---

## 0. 结论摘要

| 项目 | 判定 |
|---|---|
| Worker 1 的三项撤销（A1 / A2 / A3） | **正确、基本完整、整体一致**。有 1 处非字节级还原（见 §3.3），不影响正确性。 |
| EditMode 测试 | **独立复跑确认 948 total / 945 passed / 0 failed / 3 skipped**（Unity 2022.3.62f3c1），与 Worker 1 报告一致。 |
| Worker 2 审计的 F1 / F3 / F4 / F7 | **四项我都独立判定为「是」，确属同一类过度防御**（理由与证据见 §4）。但**未实现**，由你在晨间决定。 |
| 检查点提交 | `be63e558`（撤销本体，10 文件）；本文件与审计报告见 §1.2 的第二个提交。 |
| 晨间必须决定的事 | 5 项，见 §5。其中 1 项是**文档与运行时行为不一致**（A1 撤销后遗留），建议优先看。 |

---

## 1. 提交与测试证据

### 1.1 提交

**提交 1 — 撤销本体（10 文件）**

- 完整哈希：`be63e558dd6d8c3f39afcb6511b336cfd8418003`（短哈希 `be63e558`）
- 标题：`revert(raa): 撤销三项过度防御（审查 A1 / A2 / A3）`
- 统计：`10 files changed, 77 insertions(+), 815 deletions(-)`
- 父提交：`dec6d699`
- **回滚方式**：`git revert be63e558`（或 `git reset --hard dec6d699` 丢弃整条分支的工作）

**提交 2 — 证据文件（本文件 + `RAA-AUDIT-REPORT.md`）**

紧随 `be63e558` 之后的第二个提交，标题 `docs(raa): 留存 A1/A2/A3 撤销复核与过度防御审计证据`。
它的哈希无法写进本文件（自指），请用 `git log --oneline -2` 查看，父提交即 `be63e558`。

### 1.2 测试证据

| 项 | 值 |
|---|---|
| 结果 | **948 total / 945 passed / 0 failed / 3 skipped** |
| 引擎 | Unity **2022.3.62f3c1**（与 `ProjectSettings/ProjectVersion.txt` 的 `m_EditorVersion` 一致） |
| 来源 | **本次复核独立复跑**，非引用 Worker 1 的报告 |
| 命令 | `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -projectPath <worktree> -runTests -testPlatform EditMode -testResults /tmp/raa-editmode-verify.xml -logFile /tmp/raa-unity-verify2.log` |
| 结果文件 | `/tmp/raa-editmode-verify.xml`，`<test-run testcasecount="948" total="948" passed="945" failed="0" skipped="3" inconclusive="0" duration="10.08">` |
| 失败数 | `<failure` 出现次数 = **0** |

**复跑过程中的一个环境注记（不影响结论，但你可能想知道）**：

本工作树的 `Packages/manifest.json` 第 3 行引用本地包
`file:../.codely-cli/extensions/TJGenerators/Packages/cn.tuanjie.ai.generators`，
但该目录**不在本工作树内**（`.codely-cli` 只检出了 `AesirFrameworkGame`；`TJGenerators` 在
`git ls-files` 中 0 条命中，属原仓库的本地未跟踪目录）。因此直接跑 Unity 会以
`Project has invalid dependencies` 失败。复核时临时建了一个指向原仓库的符号链接跑完测试，
**跑完已删除**；`git status` 在测试前后一致，未污染任何被跟踪文件。

> 若你希望在本工作树长期跑测试，需要决定：把 `TJGenerators` 纳入跟踪、或在 worktree 里补软链、
> 或把该本地包从 manifest 摘掉。这是**本复核未触碰**的事项。

---

## 2. 逐文件变更表（全部 10 个文件）

### 2.1 运行时源码（3 个文件）

| # | 文件 | 归属 | 变更内容 | 为什么 |
|---|---|---|---|---|
| 1 | `Runtime/Core/Engine/Context/AbstractContext.cs` | **A1 + A3** | 见下方 1a / 1b | A1、A3 |
| 2 | `Runtime/Core/Engine/Modules/Abstracts/AbstractSubmodule.cs` | **A3** | 见下方 2 | A3 |
| 3 | `Runtime/Modules/Observable/Internal/CloneCollection.cs` | **A2** | 见下方 3 | A2 |

**1a — `AbstractContext.cs` 的 A1 部分（`Initialize` / `InitializePendingModules`）**

- 撤销前（`dec6d699`）：外层 `while (true)` 跨容器收敛循环，每轮先 Model 后 Service 两个容器都跑，
  直到两者都没有新初始化；`InitializePendingModules` 返回 `bool`（`initializedAny` / `roundAny` 双标志）。
- 撤销后（`be63e558`）：`AbstractContext.cs:343-344` 恢复为顺序两阶段
  ```csharp
  InitializePendingModules(_modelLocator);
  InitializePendingModules(_serviceLocator);
  ```
  `InitializePendingModules` 恢复 `void`（`:354`），内部保留**单容器**补齐 `while (true)`（`:357`）——
  这段是 A1 之前就存在的，不是 A1 引入的。
- **为什么撤销**：在模块 `OnInitialize` 中注册新模块，本身就是「注册没放在 `Configure()`」的纪律问题；
  跨容器收敛循环是在为这种正确用法下不会发生的场景兜底。
- 文档同步：`Initialize` 的 remarks 从描述收敛语义改为明确声明
  「**注册一律在 `Configure` 中完成**；模块 `OnInitialize` 中注册新模块不在支持范围内」。

**1b — `AbstractContext.cs` 的 A3 部分（`Dispose`）**

- 撤销前：逐模块 `try/catch`（Context / Service / Model 三处）+ `LogDisposeFailure` 记账
  （写 `exception.Data[AbstractSubmodule.DisposeFailureModuleKey]` + `LogError`）+
  全部模块释放完后 `ExceptionDispatchInfo.Capture(firstException).Throw()`；文件头有
  `using System.Runtime.ExceptionServices;`。
- 撤销后（`AbstractContext.cs:225-273`）：恢复为简单 fail-fast 链
  ```csharp
  try
  {
      OnDispose();
      foreach (var service in _serviceLocator.GetAll().Reverse()) { service.Dispose(); }
      foreach (var model  in _modelLocator.GetAll().Reverse())  { model.Dispose(); }
      _serviceLocator.Dispose();
      _modelLocator.Dispose();
  }
  finally { Initialized = false; if (ReferenceEquals(_instance, this)) _instance = null; }
  ```
  `using System.Runtime.ExceptionServices;` 已移除；`LogDisposeFailure` 整个静态方法已删除。
- **为什么撤销**：模块 `Dispose` 抛异常是调用方 bug；逐模块隔离 + 记账 + 重抛是为它兜底，
  且把「一个模块释放失败」变成「继续释放其余模块」的 fail-safe 语义，与本包其余位置的
  fail-fast 姿态不一致。
- **保留**：`finally` 里的收尾不变量（`Initialized = false` / 解除单例缓存）——这不是 A3 引入的，
  是更早的硬化，撤销 A3 不应连带删掉它。

**2 — `AbstractSubmodule.cs`（A3）**

- 撤销前：`public bool Disposed => _disposed;`、`public const string DisposeFailureModuleKey`、
  以及 `Dispose()` 中给异常打标的 `catch (Exception e) { e.Data[DisposeFailureModuleKey] = GetType().Name; throw; }`。
- 撤销后（`AbstractSubmodule.cs:34-52`）：三项全部移除，`Dispose()` 变为
  ```csharp
  _disposed = true;
  try     { OnDispose(); }
  finally { _context = null; Initialized = false; }
  ```
- **为什么撤销**：`DisposeFailureModuleKey` 是为「释放失败的诊断」新增的**公开 API**，
  `Disposed` 是为「释放失败后仍可识别已释放」新增的**公开 API**——两者都只在模块 `OnDispose` 抛异常
  （调用方 bug）时才有意义。
- **保留**：`finally` 收尾（断开 `_context`、重置 `Initialized`）+ `_disposed` 前置保幂等。
  注意这意味着**本文件不是字节级还原到 `11895e6b^`**（那里没有 `finally`），是按任务口径
  「保留 `finally`」的有意部分保留。`using System;` 仍需要（`[Serializable]`）。

**3 — `CloneCollection.cs`（A2）**

- 撤销前：无论源是否实现 `ICollection<T>` 一律逐项物化、按**实际写入数** `i` 结算；
  自报 `Count` 只作初始租借容量提示；`TryEnsureCapacity` 带 `index == 0 ? 16 : index * 2` 保护。
- 撤销后（`CloneCollection.cs:35-69`）：恢复 `ICollection<T>.CopyTo` 分支并以**源自报 `Count`** 结算
  ```csharp
  if (source.TryGetNonEnumeratedCount(out var count))
  {
      var array = ArrayPool<T>.Shared.Rent(count > 0 ? count : 16);
      if (source is ICollection<T> c) { c.CopyTo(array, 0); }
      else { var i = 0; foreach (var item in source) { array[i++] = item; } }
      this.array = array;
      length = count;              // ← 按自报 Count 结算
  }
  ```
  `TryEnsureCapacity` 恢复 `Rent(index * 2)`（`:86-95`）。
- **为什么撤销**：自报 `Count` 与枚举结果不一致属源集合自身的实现缺陷（调用方错误）。
  按实际数结算是为破坏契约的源兜底。
- **⚠️ 非字节级还原（见 §3.3）**：`Rent(count > 0 ? count : 16)` 这行是 A2 修复引入的、
  撤销时**未回退**的残留；`TryGetNonEnumeratedCount` 分支里的 `foreach` 也没有 `TryEnsureCapacity`
  （这一点与 A2 之前的原状一致，不是残留）。

### 2.2 测试（6 个文件：4 删除 + 2 修改）

| # | 文件 | 归属 | 变更 | 为什么 |
|---|---|---|---|---|
| 4 | `Tests/Editor/AbstractContextDisposeResilienceTests.cs` | A3 | **整文件删除**（229 行，3 个 `[Test]`） | 断言「单模块抛异常不中断兄弟释放 + 错误日志含模块名 + 异常对象携带 `DisposeFailureModuleKey`」——A3 撤销后这些语义不存在，用例必然转红 |
| 5 | `Tests/Editor/AbstractContextDisposeResilienceTests.cs.meta` | A3 | **删除**（11 行） | 与 4 配套；不留孤儿 meta |
| 6 | `Tests/Editor/ObservableBatchQuantityTests.cs` | A2 | **整文件删除**（206 行，11 个 `[TestCase]`） | 断言「自报偏大 / 偏小 / 自报 0 三个方向下按实际元素结算」——A2 撤销后必然转红 |
| 7 | `Tests/Editor/ObservableBatchQuantityTests.cs.meta` | A2 | **删除**（11 行） | 与 6 配套 |
| 8 | `Tests/Editor/ContextLifecycleBoundaryTests.cs` | A1 + A3 | **修改**（168 行 → 保留 2 个用例） | 删除 `Context_Initialize_ServiceRegistersModel_InitializedBeforeReturn`、`Context_Initialize_CrossContainerChain_AllConverge`（A1）、`Context_Dispose_ModuleThrows_SiblingsDisposedAndFirstExceptionRethrown`（A3）及其测试用具（`LateModel` / `ServiceRegisteringService` / `ChainModel` / `ChainService` / `ChainService2` / `GoodModel` / `GoodService` / `FirstThrowingModel`）；`ThrowingDisposeContext.Configure()` 简化为只注册 `SecondThrowingModel`；清理 `using System.Collections.Generic` / `System.Text.RegularExpressions` / `UnityEngine` / `UnityEngine.TestTools`（`LogAssert` 已不再使用）。**保留** `Submodule_Dispose_OnDisposeThrows_DetachesContextAndResetsState` 与 `Submodule_Dispose_RetryAfterThrowingDispose_DoesNotRerunOnDispose`（对应保留下来的 `finally` 收尾） |
| 9 | `Tests/Editor/ObservableListTests.cs` | A2 | **修改**（53 行删除） | 删除 `AddRange_SourceCountMismatch_SettlesByActualElements`（3 个 `[TestCase]`）与 `MisreportedCollection` 测试用具；清理 `using System.Collections` |

### 2.3 文档（1 个文件）

| # | 文件 | 归属 | 变更 | 为什么 |
|---|---|---|---|---|
| 10 | `Assets/Runestone/AesirArchitecture/CHANGELOG.md` | A1+A2+A3 | **修改**（38 行） | `### Changed` 新增「撤销三项过度防御（审查 A1 / A2 / A3）」条目，逐项写明撤销内容与理由；`### Fixed` 中删除原 A1 / A2 / A3 三条修复条目，**只保留**「子模块释放收尾移入 `finally`（审查 A3）」——与代码里保留 `finally` 的事实一致 |

---

## 3. 对 Worker 1 的独立判定

### 3.1 正确性 —— ✅ 通过

逐项对照三个意图，并**回查了引入这三处修复的原始提交**（`11895e6b` 与 `7c7b7262`）确认撤销方向：

- **A1**：`AbstractContext.cs:343-344` 与 `InitializePendingModules`（`:354`，返回 `void`）已恢复为
  `11895e6b^` 的形态。外层跨容器 `while (true)` 收敛循环已删除；**保留的 `:357` 那个 `while (true)`
  是单容器补齐循环，`11895e6b^` 就有，不是 A1 引入的**——保留正确。
- **A2**：`CopyTo` 分支与 `length = count` 已恢复（`CloneCollection.cs:42` / `:54`）。
- **A3**：`Dispose` 已恢复为简单 fail-fast 链；`ExceptionDispatchInfo` / `LogDisposeFailure` /
  逐模块 `try/catch` 全部移除；`AbstractSubmodule` 的 `DisposeFailureModuleKey` / `Disposed` /
  打标 `catch` 全部移除，`finally` 保留。

### 3.2 完整性 —— ✅ 通过（残留引用全清）

全仓 grep（`*.cs` / `*.md` / `*.json` / `*.txt`，排除 `Library/`）：

| 检查项 | 结果 |
|---|---|
| `ExceptionDispatchInfo` | 运行时源码 **0 命中**（仅剩 CHANGELOG 里「已移除」的叙述 + 1 处生成文档，见 §5.1） |
| `DisposeFailureModuleKey` | **0 命中**（仅剩 CHANGELOG 叙述） |
| `LogDisposeFailure` | **0 命中** |
| `AbstractSubmodule.Disposed` 的调用点 | **0 命中**（`.Disposed` 全仓无引用，说明这个公开属性确实无消费者） |
| 外层跨容器收敛 `while (true)` | 已删除；仅剩 `InitializePendingModules` 内部的单容器循环 |
| 按实际元素数结算（`roundAny` / `initializedAny` 双标志） | 已删除 |
| 对被删测试文件的引用 | **0 命中**（无其他文件引用 `ObservableBatchQuantityTests` / `AbstractContextDisposeResilienceTests`） |
| 孤儿 `.meta` | 无（两个被删测试的 `.meta` 已一并删除，`Tests/Editor/` 下无残留） |
| 未使用的 `using` | 已清理（`ContextLifecycleBoundaryTests` 去掉 `UnityEngine` / `UnityEngine.TestTools` / `System.Collections.Generic` / `System.Text.RegularExpressions`；`ObservableListTests` 去掉 `System.Collections`） |
| 编译 / 测试 | 948/945/0/3 独立复跑通过 |

### 3.3 一致性 —— ✅ 通过，附 1 处非字节级还原（不影响正确性）

**`CloneCollection.cs:38` 残留了 A2 修复引入的容量下限保护，未随撤销回退：**

```csharp
// 租借容量不低于 16（自报 0 时倍增公式不成立）
var array = ArrayPool<T>.Shared.Rent(count > 0 ? count : 16);
```

`7c7b7262^` 的原状是 `ArrayPool<T>.Shared.Rent(count)`（无下限）。
按你的口径（框架不为破坏契约的源兜底），**自报 `Count == 0` 却枚举出元素的源同样是调用方错误**，
所以这行严格说也属于 A2 的过度防御残留。影响评估：

- **正确用法下不可达**：`ICollection<T>` 自报 0 时 `CopyTo` 不写任何元素；`IReadOnlyCollection` 自报 0
  且枚举为空时 `foreach` 不进入。两者都不需要这个下限。
- **它唯一防的场景**：`ArrayPool<T>.Shared.Rent(0)` 会返回 `Array.Empty<T>()`（.NET 实现里
  `minimumLength == 0` 直接短路），此时若源真的枚举出元素，`array[i++] = item` 会
  `IndexOutOfRangeException`。也就是说，它把一个 `IndexOutOfRangeException` 换成了「正常跑完但
  `length` 仍为 0（静默丢弃元素）」——**这恰恰是 A2 想避免的幽灵/丢弃语义**。
- **注释已失准**：注释写「自报 0 时倍增公式不成立」，但本分支根本没有倍增（`TryEnsureCapacity` 只在
  `else` 分支被调用），真正的原因如上。

**结论**：这是**一处可讨论但不阻塞的残留**。两种处理都成立——(a) 一并回退成 `Rent(count)`，
让 `Count==0` 的违约源 fail-fast 抛 `IndexOutOfRangeException`；(b) 保留，但把注释改成实际原因。
我倾向 (a)，因为它与 A2 撤销的立场一致。**我没有动它**，留给你决定（见 §5.2）。

### 3.4 未被误伤的检查 —— ✅ 通过

| 检查项 | 结果 |
|---|---|
| `11895e6b` 的「注释精简」重构是否被撤销动作连带还原成啰嗦 XML 文档 | **没有被还原**。`AbstractContext` / `AbstractSubmodule` / `CloneCollection` 三个文件都保持精简后的口径（私有成员用 `//` 行内注释、`Initialized` 无 XML 文档、`TryEnsureCapacity` 一行注释）。撤销只删不还原 |
| `f5a04e2a`（RAM 模块重复实例不再连带销毁宿主物体整树） | **未被触碰**。该提交只改 `Assets/Runestone/AesirModules/**` 与 `.codely-cli/extensions/AesirFrameworkGame/**`，与本次 10 个文件无交集 |
| `980474cc`（按运行时/编辑器职责拆分 Odin 程序集） | **未被触碰**。该提交只改 `docs/**` 与 `tools/**`，无交集 |
| 变更范围是否越界 | **没有**。`git status` 显示改动全部落在 `Assets/Runestone/AesirArchitecture/**`；`Assets/Runestone/AesirModules`、`docs`、`tools`、`.codely-cli` 均无改动 |
| 根 `CHANGELOG.md` | 未改（Worker 1 未动）。子包 CHANGELOG 已记录，根 CHANGELOG 是聚合视图且本次为未发版分支工作，**不构成缺陷**；若你希望同步补一条，见 §5.5 |

---

## 4. 对 Worker 2 审计的独立判定（F1 / F3 / F4 / F7）

审计全文已原样复制为 [`RAA-AUDIT-REPORT.md`](./RAA-AUDIT-REPORT.md)（161 行，12 条发现）。
下面是我**不采信其结论、独立回查代码后**的判定。**四项我均判定为「是」——确属同一类过度防御。**
（我未实现其中任何一项。）

### F1 — `AbstractContext.InitializePendingModules` 单容器补齐循环 —— **是**

- **触发场景**：模块 `OnInitialize` 里调 `RegisterModel` / `RegisterService`。
- **独立核实**：`AbstractContext.cs:354-376` 的 `while (true)` + `if (module.Initialized) continue;` 跳过守卫
  确实存在；`GenericLocator.GetAll()`（`GenericLocator.cs:105-115`）每次调用都 `new List<T>(...)` 物化快照，
  所以该循环在**正常路径**也会多跑一趟「什么都不初始化」的终止轮——即每个容器每次 `Initialize` 多一次
  `List<T>` 分配。这是可测量的、落在初始化冷路径上的成本。
- **与 A1 的关系**：**同一缺陷类，且是 A1 撤销后遗留的半边**。A1 撤销了跨容器收敛，Worker 1 同步把
  `Initialize` 的文档改成「注册一律在 `Configure` 中完成；`OnInitialize` 中注册不在支持范围内」——
  但代码里单容器补齐循环还在，**同一容器内的 `OnInitialize` 注册仍然被静默支持**。
  也就是说：**当前文档比代码更严**。要么把 F1 也撤掉让文档字面为真，要么把文档改软（见 §5.1）。
- **判定**：**是**，与 A1 同类（为纪律可避免的调用方错误兜底）。

### F3 — `AesirTimerState.Uninitialized` 不可达 —— **是**（我独立证明了不可达）

- **触发场景（审计声称两个）**：(a) `totalTicks == 0` 的实例；(b) `[SerializeReference]` 反序列化残影。
- **独立核实 (a)**：
  - `_totalTicks` 是 `readonly int`，只在构造函数 `AbstractTimer.cs:103` 赋值。
  - `_finished = false` 全文件只有**一处**（`:247`，`Restart()`），紧接着 `:255-258` 就是
    `if (_totalTicks == 0) { _finished = true; return; }`。
  - 构造函数 `:111-114` 同样 `if (_totalTicks == 0) { _finished = true; return; }`。
  - `State`（`:456-476`）**先**判 `_finished` 返回 `Finished`，`Uninitialized` 分支在 `:470` 之后。
  - ⇒ 恒有 `_totalTicks == 0 ⟹ _finished == true`，`:470` 分支**不可达**。审计正确。
- **独立核实 (b)**：`AbstractTimer`（`:28` `public abstract class AbstractTimer : IDisposable`）
  **没有** `[Serializable]`；`grep -rn "Serializable\|SerializeReference" Runtime/Modules/Timer/`
  只命中 `AesirTimerState.cs:13` 那句**文档注释**本身。⇒ (b) 也不成立。
- **波及面**：`AesirTimerState.cs:15` 枚举成员、`AbstractTimer.cs:472` 死分支、
  `Editor/Timer/AesirTimerText.cs:36` 专用颜色 + `:80` 的 `default:` 分支、
  `Editor/Timer/AesirTimerSnapshot.cs:24` 的文档区分。
- **判定**：**是**。与 A2「为自报 Count 与枚举不一致的源兜底」是同一形状——为一个构造器已排除的状态
  建了枚举成员、分支、颜色与文档。审计建议里「保留 `HasTimer`（真正可达：null 字段）」我同意。

### F4 — `CapabilityExtensions.GetModel` / `GetService` 的「已注册但未初始化」二线守卫 —— **是**

- **触发场景**：模块在自己的 `OnInitialize` 里取一个**后注册**的依赖。
- **独立核实**：
  - `CapabilityExtensions.cs:32-43`（`GetModel`）与 `:60-75`（`GetService`）确实在
    `self.Context.GetXxx<T>()` 之后额外做 `if (!model.Initialized) throw ...`，异常消息是两大段诊断。
  - `IModel : IContextHolder, ICanSetContext, ICanGetModel, ICanInitialize` —— **确认不含
    `ICanGetService`**。所以标准 Model 根本编译不出 `GetService` 调用；审计关于
    「`GetService` 那一半只能由手动实现 `ICanGetService` 的 Model 触发」的判断正确。
  - `Initialized` 声明在 `ICanInitialize` 上、实现在 `AbstractSubmodule`，因此
    `model.Initialized` 是一次**接口属性读**——审计「落在全包最热路径上（每个 View / Controller /
    Command / Query 的每次 GetModel/GetService）」的判断成立。
- **正确用法能否触发**：不能。`Configure()` 之后 `Initialize` 立刻按注册顺序初始化；上下文初始化完成后
  `RegisterModel` / `RegisterService` 会**立即初始化**新实例（`AbstractContext.cs` 的注册路径）。
  因此「已注册但未初始化」这个状态只出现在「注册顺序写错」或「Model 手动实现 `ICanGetService` 并在
  `OnInitialize` 里取 Service」两种情况——都是纪律问题。
- **判定**：**是**。且这是四项里**最该撤**的一项：成本在全包最热路径，而它服务的对象是已经写错的代码。
  审计附带提醒「撤掉 F4 会让 `ICanInitialize.Initialized` 近乎无消费者，需先确认 F1 的循环是不是它最后
  的真实消费者」——我核实后确认：F1 的跳过守卫（`AbstractContext.cs:361-364`）确实依赖它，
  `AbstractSubmodule` 的 `Initialized` 也被 `ContextLifecycleBoundaryTests` 断言。**所以 F1 与 F4 要一起
  决策，不能单独撤 F4。**

### F7 — `CloneCollection.EnumerableCollection` 的 null 数组分支 —— **是**（低优先级）

- **触发场景**：对 `default(CloneCollection<T>)`（`array` 从未赋值）调 `AsEnumerable()`。
- **独立核实**：`AsEnumerable()` 全仓**只有 2 个调用点**：`ObservableList.cs:83` 与 `:182`，
  两者都在 `using (var clone = new CloneCollection<T>(...))` 块内，`array` 必然已赋值。
  `CloneCollection` 的构造点共 5 处（`ObservableList.cs:80` / `:180` / `:195`、
  `ObservableHashSet.cs:129` / `:161`），全部是 `new`，无 `default` 构造、无字段/数组元素存放。
- **一处对审计的修正**：`CloneCollection.cs:20` 的 `T[]? array` 可空标注**不是**这个分支引入的——
  `Dispose()`（`:97-105`）会把 `array` 置 `null`，所以字段本身必须可空。审计说
  「`T[]?` 标注邀请了『可能为 null』的读法」这一条**不成立**；撤掉该分支时构造函数参数仍需处理
  （`array!` 或保留可空参数），比审计描述的「改参数为非可空 + 删分支」要多一步。
- **判定**：**是**，但优先级最低——它是**惰性死代码，不产生行为**（与 F3 的死枚举成员同类）。
  审计自己给的「revert 或 document-only」我同意；作为晨间决策，它的性价比最低。

### 我对审计整体的两点保留

1. **审计的基线是 `4a671202`（v0.36.2），不含 `11895e6b` / `7c7b7262` / `f5a04e2a`**——报告 §0 自己
   声明了这点并做了排除，**这一点做得对**，我核实其结论在当前工作树上依然成立（上面四项的回查都是在
   `be63e558` 的代码上做的）。
2. **审计的 12 条里我同意 4 条该撤、其余保留/仅文档**。特别是它把 F5（`ResetStaticsAssistant` 逐回调
   `try/catch`）、F6（`Dispose` 的 `finally`）、F8（PlayerLoop 自愈注入）、F12（`Instance` 重入守卫）
   判为**保留**——这与本次 A3 撤销**保留了 `finally`** 的口径一致，判断是自洽的。
   **F12 尤其正确**：`StackOverflowException` 不可捕获、直接杀进程，把「不可诊断的进程崩溃」转成
   「可操作的异常」是 fail-fast 而非 fail-safe，不属过度防御。

---

## 5. 晨间需要你决定的事项

### 5.1 【建议优先】A1 撤销后，文档比代码更严 —— 二选一

`AbstractContext.Initialize` 的 remarks 现在写着「注册一律在 `Configure` 中完成；模块 `OnInitialize`
中注册新模块不在支持范围内」，但 `InitializePendingModules`（`:354-376`）的单容器补齐循环**仍然支持
同一容器内的 `OnInitialize` 注册**（`Service` 的 `OnInitialize` 里 `RegisterService` 仍会被补齐）。

- **(a)** 连 F1 一起撤掉（单趟 `foreach`），让文档字面为真、同时省掉每容器一次 `List<T>` 分配；
- **(b)** 保留 F1，把文档改软成「跨容器注册不受支持」。

我没有动，等你决定。

### 5.2 `CloneCollection.cs:38` 的 `Rent(count > 0 ? count : 16)` 残留（见 §3.3）

(a) 一并回退成 `Rent(count)`（与 A2 立场一致，违约源 fail-fast），还是 (b) 保留但修注释。

### 5.3 Worker 2 的 F1 / F3 / F4 / F7 是否动手

我已独立判定四项都属同一类过度防御（§4）。**注意 F1 与 F4 必须一起决策**（F1 的跳过守卫依赖
`ICanInitialize.Initialized`，F4 是它的另一个消费者）。F7 优先级最低。

### 5.4 生成文档站有一页仍在描述已撤销的 A3 / A1 行为

`docs/architecture/scripting-api/Runestone/AesirArchitecture/AbstractContext-of-T.md`：

- `:166` 仍写「释放链路逐模块隔离异常……随后经 `ExceptionDispatchInfo` 重抛首个异常」
- `:182` 仍写「外层循环每轮跑两个容器……覆盖跨容器注册」

这两段现在**与运行时行为相反**。这是 Script Doc Generator 的产物（CHANGELOG 里已注明「文档站 RAA API 页
本轮未同步重生成」），修法是重新生成而非手改。**我没有改**（属源码/文档改动，超出本次授权）。
另注意：`AbstractSubmodule` 的 `Disposed` / `DisposeFailureModuleKey` 在生成文档里**没有**对应页，
说明这两处公开 API 从未进入文档站——即撤销它们没有文档站层面的连带影响。

### 5.5 本工作树无法直接跑 Unity 测试（环境问题，非代码问题）

`Packages/manifest.json:3` 引用的本地包 `cn.tuanjie.ai.generators` 不在本工作树（见 §1.2 注记）。
我复跑时用的是临时软链，跑完已删。是否要把 `TJGenerators` 纳入跟踪 / 补软链 / 摘掉该依赖，
需要你决定。**这一项与本次撤销无关，但会挡住任何在本工作树跑测试的人。**

### 5.6 根 `CHANGELOG.md` 未同步

Worker 1 只改了子包 `Assets/Runestone/AesirArchitecture/CHANGELOG.md`。根 CHANGELOG 是聚合视图、
且本次是未发版分支工作，**我判定不构成缺陷**，未改。若你希望同步补一条 `[architecture]` 条目，
晨间一句话即可。

---

## 附：文件清单

| 文件 | 说明 |
|---|---|
| `RAA-REVERT-REVIEW.md` | 本文件 |
| `RAA-AUDIT-REPORT.md` | Worker 2 审计报告全文原样复制（161 行，12 条发现） |

**本次复核未修改任何源码。** 除上表两个新增证据文件外，工作树相对 `dec6d699` 的唯一差异就是
`be63e558` 这一次提交。

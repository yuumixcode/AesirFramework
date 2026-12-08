# RAA 过度防御全量实施证据（F1 / F3 / F4 / F7 + 遗留项）

- **分支**：`yuumixcode/raa-revert-abc`（工作树 `/Users/yuumix/orca/workspaces/AesirFramework/raa-revert-abc`）
- **基线**：`7dd227c8`（A1/A2/A3 撤销复核与审计证据）
- **授权**：owner 读复核后回复「全部实施」
- **范围**：只做清单内的 F1 / F3 / F4 / F7 + `CloneCollection:38` 字节级恢复 + 文档站 `AbstractContext<T>` 页重生成 + 根 `CHANGELOG.md` 同步。**未 push、未开 PR、未做清单外改动。**

---

## 1. 提交清单

| # | 哈希 | 内容 |
|---|---|---|
| 1 | `35611f08` | F1 + F4 及其测试更新（`AbstractContext` / `CapabilityExtensions` / 两个测试文件） |
| 2 | `6abe57e7` | F3 计时器幽灵态删除（4 个文件） |
| 3 | `62639203` | F7 + `CloneCollection` 租借字节级恢复（1 个文件） |
| 4 | `f5a55ad3` | 文档站 `AbstractContext-of-T.md` 重生成 + 根 `CHANGELOG.md` 同步 |
| 5 | 本文件所在提交 | 证据文件 |

每条提交信息都写明了「改了什么 / 为什么」，可仅凭 `git log` 复核。

---

## 2. 逐项表

「旧行号」指基线 `7dd227c8` 中的位置，「新行号」指当前 `HEAD` 中的位置。

| 项 | 移除 / 变更内容 | 文件:行 | 为什么属过度防御（按 owner 判据） | 提交 |
|---|---|---|---|---|
| **F1** | 删除 `while (true)` 重复取快照循环与 `if (module.Initialized) continue;` 跳过守卫，`InitializePendingModules` 恢复为对 `GetAll()` 物化快照的单趟 `foreach` | `Runtime/Core/Engine/Context/AbstractContext.cs`：旧 357–375 → 新 354–363（`Initialize` 调用点 343–344 不变） | 被防御的场景是「模块在 `OnInitialize` 中注册新模块」——不受支持的用法；已撤销的 A1 文档本就写明「注册一律在 `Configure` 中完成」。撤销后该文档字面为真，同时省掉每容器一次多余的 `List<T>` 快照分配 | `35611f08` |
| **F1（文档）** | `GetModel` / `GetService` 的 remarks 删去「"已注册但未初始化"的次级防护由 `CapabilityExtensions` 补充」 | 同上：旧 169 / 186 → 新 169 / 186（仅注释） | 该防护已随 F4 撤销，注释不再成立 | `35611f08` |
| **F4** | `GetModel` / `GetService` 删除 `if (!model.Initialized)` / `if (!service.Initialized)` 二线守卫与两段式诊断消息，恢复为直接返回 `IContext.GetXxx` 的结果（表达式体）；`<returns>` / `<exception>` 注释同步收窄；`using System;` 随之删除（cref 改全限定） | `Runtime/Core/Engine/Capabilities/CapabilityExtensions.cs`：旧 33–41 / 59–69 → 新 24 / 32 | 在既有抛出（`IContext.GetModel/GetService` 未注册即抛）之上再叠第二道诊断，且落在热路径；它与 F1 的跳过守卫是 `ICanInitialize.Initialized` 仅有的两个运行时消费者，故与 F1 一并撤销。未注册时的清晰异常仍由 `IContext` 抛出，未新增任何守卫 | `35611f08` |
| **F1/F4 测试** | 删除 `ModelWithServiceCapability_DuringInit_ThrowsWithTwoPhaseHint` 及其夹具 `ServiceHungryModel` / `NeverInitializedService` / `HungryContext`（旧 128–145、237–261）；`Context_Initialize_RegisterDuringOnInitialize_InitializedInSameCall` 改名为 `..._NotInitializedInSameCall` 并改为断言 `OrderLog == "R0.Init"`（旧 159–175 → 新 159–174） | `Tests/Editor/CapabilityExtensionsTests.cs`、`Tests/Editor/OrderingAndLifecycleTests.cs` | 前者断言的正是被删除的诊断（撤销后 `HungryContext.Instance` 不再抛异常），必须删；后者断言的是被删除的补齐循环，改为锁定新契约。未注册抛出仍由 `AbstractContextInitializationTests.GetModel_NotRegistered_*` / `GetService_NotRegistered_*` 覆盖 | `35611f08` |
| **F3** | 删除 `AesirTimerState.Uninitialized` 枚举成员及其文档；删除 `AbstractTimer.State` 的 `if (_totalTicks == 0) return Uninitialized;`；删除 `AesirTimerText.UninitializedColor` 与 `DescribeState` / `StateColor` 的 `default:` 分支（两处 switch 改为穷尽 switch 表达式）；删除 `AesirTimerSnapshot` 中「`default` 与 `Uninitialized` 是两件事」的文档区分与 `State` 字段注释中的「未初始化」 | `Runtime/Modules/Timer/AesirTimerState.cs` 旧 12–15 → 新 5–11；`Runtime/Modules/Timer/AbstractTimer.cs` 旧 470–473 → 新 470；`Editor/Timer/AesirTimerText.cs` 旧 36、38–59、62–82 → 新 37–52、54–69；`Editor/Timer/AesirTimerSnapshot.cs` 旧 22–25、32 → 新 23、31 | 该状态不可达：具体计时器类型全部 `internal` 构造且无 `[Serializable]` / `[SerializeReference]` 使用方，Unity 无法反序列化出「从未真正构造」的残影实例；允许执行次数为 0 的实例同样无法构造。为不可能状态维护枚举成员 + 运行时分支 + 编辑器配色 + 文案属防御不可能场景。**`HasTimer` 保留**——它守卫真实可达的空字段 | `6abe57e7` |
| **F7** | `EnumerableCollection` 构造函数删除 `array == null` 退化为空集合的分支（参数改 `T[]`）；字段保持可空（`Dispose` 置空），调用点用 `array!` | `Runtime/Modules/Observable/Internal/CloneCollection.cs`：旧 113–125 → 新 112–116；调用点旧 22 → 新 22 | 全部 `AsEnumerable()` 调用点（`ObservableList.cs:83`、`:182`）都在 `using` 块内、`Dispose` 之前，`null` 只可能出现在 `Dispose` 之后——为「已释放的克隆再被枚举」兜底属对调用方错误的防御 | `62639203` |
| **CloneCollection:38** | `ArrayPool<T>.Shared.Rent(count > 0 ? count : 16)` 恢复为字节级 `ArrayPool<T>.Shared.Rent(count)`，删除已不准确的注释「租借容量不低于 16（自报 0 时倍增公式不成立）」 | 同上：旧 37–38 → 新 37 | 与 A2 撤销后的 fail-fast 口径一致：源自报 `Count` 与实际枚举数不一致属源自身的实现缺陷，框架不为破坏契约的源兜底 | `62639203` |
| **Docs** | 用项目自带 Script Doc Generator 的静态 API 在 batchmode 下重生成 `docs/architecture/scripting-api/Runestone/AesirArchitecture/AbstractContext-of-T.md` | 该页旧 166（`ExceptionDispatchInfo` 重抛）、旧 182（跨容器收敛）两段已消失 | 两段描述的是已撤销的 A3 / A1 行为，与运行时相反。**是重生成、不是手改**：`## Additional Notes` 手写段由增量合并保留 | `f5a55ad3` |
| **CHANGELOG** | 根 `CHANGELOG.md` 的 `[Unreleased]` 补一条 `[architecture]` 聚合条目（A1/A2/A3 + F1/F3/F4/F7） | `CHANGELOG.md:37–47` | 根 CHANGELOG 是聚合视图，此前 `[Unreleased]` 为空（子包 CHANGELOG 已有 A1/A2/A3 条目） | `f5a55ad3` |

---

## 3. 测试结果（实测，非引用）

| 项 | 值 |
|---|---|
| 命令 | `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -projectPath <worktree> -runTests -testPlatform EditMode -testResults /tmp/raa-full-editmode-final.xml -logFile /tmp/raa-full-unity-final.log` |
| 引擎 | Unity **2022.3.62f3c1**（与 `ProjectSettings/ProjectVersion.txt` 一致） |
| 结果 | **947 total / 944 passed / 0 failed / 3 skipped**（`duration="9.3482599"`，Unity 退出码 0） |
| `<failure` 出现次数 | **0** |
| 与基线对比 | 基线复核为 948 / 945 / 0 / 3；本次 −1 用例 = 删除的 `ModelWithServiceCapability_DuringInit_ThrowsWithTwoPhaseHint`（F1 用例是改名 + 改断言，仍在） |
| 关键用例 | `OrderingAndLifecycleTests.Context_Initialize_RegisterDuringOnInitialize_NotInitializedInSameCall` → **Passed**；`CapabilityExtensionsTests` 剩余 9 个用例全部 **Passed** |
| 运行次数 | 两次：第一次在代码改动后、提交前（947 / 944 / 0 / 3）；第二次在全部改动与提交完成后（同一数字，即上表）。两次结果文件分别为 `/tmp/raa-full-editmode.xml` 与 `/tmp/raa-full-editmode-final.xml` |

**环境注记**：`Packages/manifest.json:3` 引用的本地包 `cn.tuanjie.ai.generators` 不在本工作树。测试与文档重生成期间临时建了
`.codely-cli/extensions/TJGenerators` → 原仓库同目录的符号链接，**跑完已删除**（该路径被 `.gitignore` 覆盖）。
文档重生成另用了一个临时 Editor 脚本 `Assets/Runestone/AesirModules/Editor/ScriptDocGenerator/OdinInspector/TempDocRegenRunner.cs`
（`ScriptDocGeneratorAPI.GenerateDocsForType(typeof(AbstractContext<>), ZensicalSettings, "docs/architecture/scripting-api")`），**跑完已连同 `.meta` 删除**。
`manifest.json` 与 `packages-lock.json` 未改动；`git status` 在全部操作后干净。

---

## 4. 残留引用 grep

在 `Assets/`（排除第三方 `Assets/Plugins/`）与 `docs/` 中检索被移除的 API / 标志：

| 检索串 | 命中 |
|---|---|
| `Uninitialized`（`Assets/**/*.cs`，排除 `Assets/Plugins/`） | **0** |
| `UninitializedColor` | **0** |
| `AesirTimerState.Uninitialized`（`Assets/`） | **0** |
| `module.Initialized`（F1 跳过守卫） | **0** |
| `service.Initialized`（F4 Service 守卫） | **0** |
| `count > 0 ? count : 16` | **0** |
| `ServiceHungryModel` / `HungryContext` / `NeverInitializedService` / `ModelWithServiceCapability` | **0** |
| `while (true)`（`AbstractContext.cs`） | **0** |
| `array == null`（`CloneCollection.cs`） | **0** |

`model.Initialized` 在 `Assets/` 中仍有 3 处命中，全部在**测试**里（`AbstractContextUnregisterTests.cs:42,47`、`ContextLifecycleBoundaryTests.cs:36`），
断言的是 `AbstractSubmodule` 保留的公开 `Initialized` 标志（接口 API，按要求保留），与被撤销的守卫无关。

**已知残留（生成文档，未在本次授权范围内，故未改）**：

| 文件 | 残留内容 |
|---|---|
| `docs/architecture/scripting-api/Runestone/AesirArchitecture/AesirTimerState.md:31,43,79,82` | 仍列出已删除的 `Uninitialized` 成员 |
| `docs/architecture/scripting-api/Runestone/AesirArchitecture/Editor/AesirTimerSnapshot.md:31` | 仍写「`default` 与 `Uninitialized` 是两件事」 |
| `docs/architecture/scripting-api/Runestone/AesirArchitecture/CapabilityExtensions.md:40,41,66,95` | 仍描述已删除的「已注册但尚未初始化」异常 |

这三页与 `AbstractContext-of-T.md` 同属 Script Doc Generator 产物，同一轮重生成即可修好；本次授权只点名了 `AbstractContext-of-T.md`，故未动。

---

## 5. 请 owner 复核 / 决定的事项

1. **F1 用例是「改」而非「删」**：`OrderingAndLifecycleTests` 的初始化期注册用例改为断言新契约（`OnInitialize` 中注册的模块不在本轮快照内、不被初始化），
   用来锁住「注册必须在 `Configure` 中完成」。若你认为不受支持的用法不值得留用例，删掉这一个 `[Test]` 即可（夹具 `RegisteringModel` / `RegisteredLaterModel` / `RegisteringContext` 随之无用）。
2. **子包 CHANGELOG 未扩展**：本次授权只要求同步根 `CHANGELOG.md`。`Assets/Runestone/AesirArchitecture/CHANGELOG.md` 因此没有 F1/F3/F4/F7 条目；
   且其中 A2 条目写的「租借容量不低于 16」在本轮字节级恢复后已不再由代码保证（`ArrayPool.Shared` 最小桶恰好是 16，行为上仍成立，但代码不再显式夹取）。
3. **文档站另有 3 页已过期**：见 §4 表格，重生成即可。
4. **`AbstractContext-of-T.md` 的改动大于两段**：`git diff` 显示 34 增 / 43 删，其中包含此前几轮「注释精简」（`11895e6b` 起）带来的生成器忠实输出
   （`Initialized` 与若干参数说明显示为 `—`、类级备注换成现行源码文本）。这些都不是手改，是生成器对当前源码的输出；子包 CHANGELOG 早已预告「下次运行 Script Doc Generator 时会显示为空（—）」。
5. **`Initialize` 备注里那句「落在另一容器的新模块不会被本轮初始化覆盖」**：F1 撤销后同容器的新注册模块同样不被本轮覆盖，该句在同容器方向上不再完整。
   文字属已撤销的 A1 文档，按「只做清单内」未改；如需补半句请告知。
6. **`ICanInitialize.Initialized` 保留但运行时已无消费者**：`AbstractSubmodule` 仍维护该标志（`Initialize` 置位、`Dispose` 在 `finally` 重置），测试仍断言它。
   这是接口 API，按要求保留。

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
| 6 | `3eb4a39d` | 文档站三页过期 API 页重生成（`AesirTimerState` / `Editor/AesirTimerSnapshot` / `CapabilityExtensions`） |
| 7 | `2b2d0855` | 子包 `CHANGELOG.md` 补 F1/F3/F4/F7 条目 + 修正失实的 A2 租借描述 |
| 8 | 本文件所在提交 | 收尾轮证据（§6） |

每条提交信息都写明了「改了什么 / 为什么」，可仅凭 `git log` 复核。F1 用例复核结论为「正确、未改动」，故本轮没有测试提交。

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
2. **子包 CHANGELOG 未扩展**：~~本次授权只要求同步根 `CHANGELOG.md`~~ —— **已在收尾轮补齐**，见 §6.1。
3. **文档站另有 3 页已过期**：~~见 §4 表格~~ —— **已在收尾轮重生成**，见 §6.1 / §6.2。
4. **`AbstractContext-of-T.md` 的改动大于两段**：`git diff` 显示 34 增 / 43 删，其中包含此前几轮「注释精简」（`11895e6b` 起）带来的生成器忠实输出
   （`Initialized` 与若干参数说明显示为 `—`、类级备注换成现行源码文本）。这些都不是手改，是生成器对当前源码的输出；子包 CHANGELOG 早已预告「下次运行 Script Doc Generator 时会显示为空（—）」。
5. **`Initialize` 备注里那句「落在另一容器的新模块不会被本轮初始化覆盖」**：F1 撤销后同容器的新注册模块同样不被本轮覆盖，该句在同容器方向上不再完整。
   文字属已撤销的 A1 文档，按「只做清单内」未改；如需补半句请告知。
6. **`ICanInitialize.Initialized` 保留但运行时已无消费者**：`AbstractSubmodule` 仍维护该标志（`Initialize` 置位、`Dispose` 在 `finally` 重置），测试仍断言它。
   这是接口 API，按要求保留。

---

## 6. 收尾轮（owner「全部实施」后的 3 项遗留）

- **授权**：owner 读 §5 后回复「全部实施」，并把方式选择权交出；coordinator 选定「全部收尾」。
- **范围**：只做三项遗留（文档站 3 页重生成 / 子包 CHANGELOG / F1 用例复核）+ 验证。**未 push、未开 PR、未做清单外改动。**
- **提交**：`3eb4a39d`（文档重生成）、`2b2d0855`（子包 CHANGELOG）、本文件所在提交（证据）。
  F1 用例复核结论为「正确」，**未改动测试，故本轮没有测试提交**。

### 6.1 逐项表

| 项 | 文件:行（旧 → 新） | 改了什么 | 为什么 | 提交 |
|---|---|---|---|---|
| **文档页 1** | `docs/architecture/scripting-api/Runestone/AesirArchitecture/AesirTimerState.md`：旧 31（remarks 提「异常态（Uninitialized）排在最后」）、旧 43（字段表 `Uninitialized` 行）、旧 79–82（`Uninitialized` 成员段）→ 新 27–62 只剩四个成员、描述全为 `—` | 重生成后已删除的 `Uninitialized` 成员与提及全部消失；类级 summary / remarks 与四个成员的描述一并消失 | 成员已随 F3 从源码删除，生成器不再产出。描述消失是因为源码本轮已把这些 XML 文档降级为行内 `//`（`AesirTimerState.cs` 全文现在只有 `//` 注释），生成器读不到 XML 文档即输出 `—`——**是生成器对当前源码的忠实输出，不是手改** | `3eb4a39d` |
| **文档页 2** | `docs/architecture/scripting-api/Runestone/AesirArchitecture/Editor/AesirTimerSnapshot.md`：31（同一行原地改写） | 「`default` 与「实例存在但从未被真正构造」（`Uninitialized`）是两件事，用 `HasTimer` 区分」→「`default` 表示"字段没有持有实例"，此时其余字段全为默认值，由 `HasTimer` 区分」 | 现行源码（`AesirTimerSnapshot.cs` 的 remarks）已随 F3 改成后者，文档页此前滞留旧文案 | `3eb4a39d` |
| **文档页 3** | `docs/architecture/scripting-api/Runestone/AesirArchitecture/CapabilityExtensions.md`：旧 40 / 41（方法表两行）、旧 66（`GetModel` 段）、旧 95（`GetService` 段）→ 新 38 / 39、64、93 | 已随 F4 撤销的「已注册但尚未初始化」两段式诊断（含「抛出注册顺序错误或循环依赖异常」「属两阶段初始化的必然约束」）全部消失；`GetModel` / `GetService` 摘要收敛为「获取已注册的 Model / Service。」；`<returns>` 由「已注册且已初始化完成」改为「已注册」。同页 `ExecuteQuery` / `ExecuteCommand` 的 summary / remarks / 参数与返回值说明显示为 `—` | 诊断消息已从源码删除。其余 `—` 同为本轮注释精简（`11895e6b` 起，能力接口簇 remarks 上收为类级一份）的生成器忠实输出，子包 CHANGELOG 早已预告该现象 | `3eb4a39d` |
| **CHANGELOG 新条目** | `Assets/Runestone/AesirArchitecture/CHANGELOG.md`：54–81（`### Changed` 新增一条，含 F1 / F3 / F4 / F7 四个子项 + 用例调整 + 文档页同步） | 逐项写明删了什么、为什么属过度防御（F1 防御不受支持的用法；F3 不可达状态；F4 热路径上的第二道诊断；F7 对调用方错误的防御），并记下 `HasTimer` 保留、未注册抛出仍由 `IContext` 覆盖 | 子包 CHANGELOG 此前只有 A1/A2/A3，没有 F1/F3/F4/F7，用户读子包日志看不到这批撤销 | `2b2d0855` |
| **CHANGELOG 失实修正** | 同上：46–49（A2 子项） | 「（集合契约保证 `CopyTo` 写入 `Count` 个元素；**租借容量不低于 16**）」→「直接按自报 `Count` 向 `ArrayPool<T>.Shared` 租借，**不再对 0 或不足值做夹取**」，并补「租借容量不足时由 `CopyTo` / 逐项写入直接抛出（fail-fast）」 | 代码已字节级恢复为 `ArrayPool<T>.Shared.Rent(count)`（`CloneCollection.cs:37`），「不低于 16」不再由代码保证，属失实描述 | `2b2d0855` |
| **F1 用例复核** | `Assets/Runestone/AesirArchitecture/Tests/Editor/OrderingAndLifecycleTests.cs`：159–174（**未改动**） | 复核结论：正确，保留原样 | 见 §6.3（含变异验证：临时恢复旧行为后该用例确实失败） | —（无提交） |

### 6.2 文档重生成方式（重生成，非手改）

| 项 | 值 |
|---|---|
| 命令 | `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -projectPath <worktree> -executeMethod Runestone.AesirModules.ScriptDocGenerator.Editor.TempDocRegenRunner.Run -quit -logFile /tmp/raa-docregen2.log`（Unity 退出码 0） |
| API | `ScriptDocGeneratorAPI.GenerateDocsForTypes(types, ScriptDocGeneratorAPI.ZensicalSettings, "<worktree>/docs/architecture/scripting-api")`——与 `f5a55ad3` 同一套静态 API 与 Zensical 预设 |
| 目标类型 | `Runestone.AesirArchitecture.AesirTimerState`、`Runestone.AesirArchitecture.Editor.AesirTimerSnapshot`、`Runestone.AesirArchitecture.CapabilityExtensions`（前两者是 `internal`，临时脚本按全名反射解析，不依赖 `InternalsVisibleTo`） |
| 日志实证 | `[TempDocRegen] 脚本文档生成结果：3 个文档 → …/docs/architecture/scripting-api（设置：ZensicalScriptingAPI (ZensicalScriptingAPISettingsSO)）` + 三条「写入 …」 |
| 增量合并 | 三页的 Front Matter 与 `## Additional Notes` 手写段均保留（逐页核对文件首尾） |
| 临时产物 | `Assets/Runestone/AesirModules/Editor/ScriptDocGenerator/OdinInspector/TempDocRegenRunner.cs`（含 `.meta`）**跑完已删除**；`.codely-cli/extensions/TJGenerators` 符号链接**验证全部跑完后已删除**（该路径被 `.gitignore:129` 覆盖） |
| 清单 | `Packages/manifest.json` 与 `packages-lock.json` **未改动** |

### 6.3 F1 用例复核（结论：正确，未改动）

用例 `OrderingAndLifecycleTests.Context_Initialize_RegisterDuringOnInitialize_NotInitializedInSameCall`
（`OrderingAndLifecycleTests.cs:159–174`）断言 `OrderLog == "R0.Init"`。

- **断言的是 F1 之后的契约**：`InitializePendingModules` 现为对 `GetAll()` 物化快照的单趟 `foreach`
  （`AbstractContext.cs:354–363`）；`RegisterModel` 在 `Initialized == false` 时只登记不初始化
  （`AbstractContext.cs:123–128`）；`GenericLocator.GetAll()` 返回物化快照（`GenericLocator.cs:105–113`）。
  因此 `OnInitialize` 中注册的 `RegisteredLaterModel` 不在本轮快照内，`R1.Init` 不出现——正是 F1 撤销后的行为。
- **不是假绿**：见下表的变异验证。

| 步骤 | 结果 |
|---|---|
| 正常态运行（`/tmp/raa-leftover-editmode.xml`） | `Context_Initialize_RegisterDuringOnInitialize_NotInitializedInSameCall` → **Passed** |
| **变异**：临时把 `InitializePendingModules` 换回 F1 撤销前的 `while (true)` 重复取快照 + `if (module.Initialized) continue;` 循环（按 `35611f08` 的 diff 逐字还原），只跑该用例（`/tmp/raa-mutation-editmode.xml`） | **Failed**（`total=1 passed=0 failed=1`，Unity 退出码 2），断言消息：`Expected: "R0.Init" But was: "R0.Init,R1.Init"` |
| 还原 | `git checkout -- …/AbstractContext.cs`，`git status` 干净 |

即：旧行为一旦回归，该用例立即变红。**未删除任何覆盖真实可达行为的用例**——
「初始化期注册」本身是不受支持的用法，用例锁的是「注册必须在 `Configure` 中完成」这一契约。

### 6.4 测试结果（实测）

| 项 | 值 |
|---|---|
| 命令 | `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -projectPath <worktree> -runTests -testPlatform EditMode -testResults /tmp/raa-leftover-editmode.xml -logFile /tmp/raa-leftover-unity.log` |
| 引擎 | Unity **2022.3.62f3c1**（与 `ProjectSettings/ProjectVersion.txt` 一致） |
| 结果 | **947 total / 944 passed / 0 failed / 3 skipped**（`duration="7.2725749"`，Unity 退出码 0） |
| `<failure` 出现次数 | **0** |
| 与上一轮对比 | 上一轮为 947 / 944 / 0 / 3，**完全一致**（本轮只改文档与 CHANGELOG，代码零改动） |
| 关键用例 | `OrderingAndLifecycleTests`（9 用例）全部 **Passed** |

### 6.5 残留引用 grep（本轮收尾后）

在 `Assets/`（排除第三方 `Assets/Plugins/`）与 `docs/` 中检索被移除的 API / 标志：

| 检索串 | 范围 | 命中 |
|---|---|---|
| `Uninitialized` | `Assets/**/*.cs`（排除 `Assets/Plugins/`） | **0** |
| `Uninitialized` | `docs/`（含三页重生成后的 API 页） | **0** |
| `UninitializedColor` / `AesirTimerState.Uninitialized` | `Assets/`、`docs/` | **0** |
| `module.Initialized` / `service.Initialized` | `Assets/**/*.cs` | **0** |
| `count > 0 ? count : 16` | `Assets/`、`docs/` | **0** |
| `ServiceHungryModel` / `HungryContext` / `NeverInitializedService` / `ModelWithServiceCapability` | `Assets/**/*.cs` | **0** |
| `while (true)`（`AbstractContext.cs`） | — | **0** |
| `array == null`（`CloneCollection.cs`） | — | **0** |
| 「已注册但尚未初始化 / 已注册但未初始化 / 两阶段初始化 / 注册顺序错误或循环依赖」 | `Assets/**/*.cs`、`docs/` | 见下方「例外」 |

**例外（非源码残留，逐条说明）**：

| 位置 | 性质 | 处理 |
|---|---|---|
| `Assets/Runestone/AesirArchitecture/CHANGELOG.md:57,61,67,75,76` | 本轮**新写的条目本身**在描述「删除了什么」，按定义要提到这些标识符 | 有意保留 |
| `Assets/Runestone/AesirArchitecture/CHANGELOG.md:1069,1483,1484`、`docs/changelog.md:624,625` | **历史版本条目**（0.31.0 / 0.33.0 等），记录当时的事实 | 有意保留（改动历史日志会失真） |
| **`docs/architecture/concepts.md:69`** | **手写文档页**的失败语义表仍写「获取已注册但尚未初始化的模块 → 抛异常，提示注册顺序错误或循环依赖」——**这是已随 F4 撤销的行为，现行代码不再成立** | **已在补记轮修正**，见 §7.1（提交 `4712379d`） |

### 6.6 未做 / 需 owner 决定

1. **`docs/architecture/concepts.md:69` 仍描述已撤销的 F4 行为**（手写页）—— **已在补记轮修正，见 §7.1**（提交 `4712379d`）。
2. **§5 第 5 条仍成立**：`AbstractContext.Initialize` 备注里「落在另一容器的新模块不会被本轮初始化覆盖」在同容器方向上不完整，未改。
3. `AesirTimerState.md` 重生成后类级描述与四个成员描述全为 `—`（源码已改用行内 `//`）。若希望文档站保留这几句，
   需把它们改回 XML 文档注释——属源码改动，不在本轮授权内。

---

## 7. 收尾轮补记（concepts.md 手写页）

- **授权**：owner「全部收尾」+ 方式选择权交出后，coordinator 追加授权修掉 §6.6 第 1 条这一行手写文档。
- **范围**：只改 `docs/architecture/concepts.md` 一行 + 本证据。**无源码改动、未跑测试（纯文档）、未 push、未开 PR。**

### 7.1 逐项表

| 项 | 文件:行 | 改了什么 | 为什么 | 提交 |
|---|---|---|---|---|
| **手写页失实行** | `docs/architecture/concepts.md:69`（「注册与获取的失败语义」表第 2 行，原地改写） | 「获取已注册但尚未初始化的模块 → 抛异常,提示注册顺序错误或循环依赖」→「不校验初始化状态,直接返回已注册实例 —— 注册顺序由调用方负责(注册一律在 `Configure()` 中完成)」 | 该行描述的是已随 F4 删除的 `CapabilityExtensions` `Initialized` 二线守卫与两段式诊断；现行 `GetModel` / `GetService` 直接返回 `IContext.GetXxx` 的结果。**保留而非删除该行**：场景本身仍可达（注册顺序错误时，Model 阶段取到尚未初始化的 Service），只是不再是失败模式，如实写出比删掉更能提醒读者行为已变 | `4712379d` |

### 7.2 `docs/architecture/` 手写页残留检索（排除生成页 `scripting-api/**`）

对 `concepts.md` / `features.md` / `getting-started.md` / `index.md` / `mode-decisions.md` / `modules.md` /
`observable-collections.md` / `observable.md` / `updater.md` 九页检索五类已撤销行为：

| 已撤销行为 | 检索串 | 命中 | 结论 |
|---|---|---|---|
| F4「已注册未初始化」二线守卫 | `已注册但` / `尚未初始化` / `未初始化` / `注册顺序错误` / `循环依赖` / `两阶段` | `concepts.md:69`（本轮已修）、`concepts.md:16`（仅列 `ICanInitialize` 的 `Initialize()` / `Initialized` 接口成员，仍成立） | **无其它残留** |
| F1 初始化期注册补齐循环 | `重复取快照` / `补齐` / `初始化期注册` / `OnInitialize 中注册` / `动态注册` | `updater.md:46`（「按同 tag 校验补齐文件清单」，与 F1 无关） | **无残留** |
| F3 `Uninitialized` 幽灵态 | `Uninitialized` / `幽灵` | 无 | **无残留** |
| A3 释放链逐模块异常隔离 | `ExceptionDispatchInfo` / `逐模块` / `异常隔离` / `DisposeFailureModuleKey` / `释放链` | 仅「隔离」命中 4 处，均指程序集 / 命名空间 / 条件编译隔离（`modules.md:10,103`、`observable-collections.md:85`、`features.md:21,125`），与释放链无关 | **无残留** |
| A2 自报 `Count` 下限夹取 | `不低于 16` / `自报` / `租借` / `CloneCollection` / `ArrayPool` | 无 | **无残留** |

另：`concepts.md:55`「`Dispose()` 时逆序销毁:Service → Model」与 `modules.md:158`「按注册顺序初始化 Model → Service、逆序 Dispose」
经核对仍是现行行为（A3 只删了异常隔离，未改顺序），不算残留。

### 7.3 未做 / 仍需 owner 决定

1. **与本轮撤销无关的既有失实**（**未改**，超出本次授权）：`docs/architecture/features.md:92` 写 AesirTimer「设计边界:没有 `Start` / `Pause` / `Resume` / `Tick`」，
   但 `Pause()` / `Resume()` / `Restart()` / `RemainingExecutions` 自 0.33.0 起已存在（见子包 CHANGELOG `[0.33.0]`）。属另一条线的文档滞后，未在本次触碰。
2. §6.6 第 2 条仍成立：`AbstractContext.Initialize` 备注里「落在另一容器的新模块不会被本轮初始化覆盖」在同容器方向上不完整，未改。
3. §6.6 第 3 条仍成立：`AesirTimerState.md` 重生成后描述全为 `—`，若要恢复需把源码里的行内 `//` 改回 XML 文档注释，属源码改动。

---

## 8. 收尾轮补记（features.md:92 手写页，Orca item 6）

- **授权**：修掉 §7.3 第 1 条留下的 `docs/architecture/features.md:92` 既有失实行。
- **范围**：只改该一行 + 本证据。**无源码改动、未跑测试（纯文档）、未 push、未开 PR。**
- **提交**：`dfeab214a6ec711c334a42e44976acc576e0eafc`

### 8.1 改动前后

**旧行**（`docs/architecture/features.md:92`）：

> 设计边界:没有 `Start` / `Pause` / `Resume` / `Tick`(工厂方法即开始,暂停靠 `Time.timeScale`);不提供正计时秒表(用 `Time.time` 差值,永不结束的计时器是泄漏源);不做对象池,也不做每帧重复回调的 `Repeat`(到期回调里重建即可)。

**新行**：

> 设计边界:没有 public `Start` / `Tick`(工厂方法创建即开始,推进由 `AesirPlayerLoop.BeforeUpdate` 承担);暂停分两层——全局靠 `Time.timeScale = 0`(`unscaled` 实例不受影响),实例级靠 `Pause()` / `Resume()`,另有 `Restart()` / `Cancel()` / `Dispose()`;提供正计时秒表 `AesirTimer.Stopwatch()`,但它不会自动结束,持有方必须自行 `Cancel` / `Dispose`(永不结束的计时器是泄漏源;只想读当前时间戳仍直接用 `Time.time` 差值);不做对象池;重复形态按间隔触发(`Every` / `Interval` / `Frequency`,每次结算最多回调一次、卡顿不补发),没有每帧回调形态。

### 8.2 逐子句核对（grep / read 实测，非记忆）

| 子句 | 结论 | 证据（file:line） |
|---|---|---|
| 没有 public `Start` | **仍成立** | `AbstractTimer.cs` 成员清单无 `Start`；`AesirTimer.cs` 仅有静态工厂与 internal 引擎委托 |
| 没有 public `Tick` | **仍成立** | `AbstractTimer.cs:367` `internal static void TickOnce(...)`；`AesirTimer.cs:82` 同为 internal |
| 工厂方法即开始 | **仍成立** | `AbstractTimer.cs:117-118` 构造器 `EnsureScheduled(); Register();`；`AesirTimer.cs:10` 「创建即开始」 |
| 推进来源 | 补充 | `AbstractTimer.cs:21-22` 经 `AesirPlayerLoop` 的 `BeforeUpdate`（`order = int.MinValue`） |
| **没有 `Pause` / `Resume`** | **失实 → 已改** | `AbstractTimer.cs:267` `public void Pause()`；`AbstractTimer.cs:284` `public void Resume()`；`AbstractTimer.cs:216` `public bool IsPaused`；子包 `CHANGELOG.md:188-191`（`[0.33.0]`） |
| **暂停靠 `Time.timeScale`** | **失实 → 已改** | `AbstractTimer.cs:18`：「暂停有两层：全局靠 `Time.timeScale = 0`（`unscaled` 实例不受影响），实例级靠 `Pause` / `Resume`，两者可叠加」 |
| **不提供正计时秒表** | **失实 → 已改** | `AesirTimer.cs:60-61` `public static StopwatchTimer Stopwatch(bool unscaled = false)`；`StopwatchTimer.cs:17-22`（`Elapsed`）；子包 `CHANGELOG.md:162`（`[0.34.0]` 六形态拆分） |
| 「永不结束的计时器是泄漏源」 | **保留（改写为现行责任）** | `StopwatchTimer.cs:12-14`：持有方必须 `Cancel` / `Dispose`；只想读时间戳仍用 `Time.time`；`AesirTimer.cs:60`「不会自动结束，需持有引用」 |
| 不做对象池 | **仍成立** | `AbstractTimer.cs:25`：「每个计时器一次 Gen0 堆分配，不做对象池」 |
| **不做每帧重复回调的 `Repeat`** | **部分失实 → 已改** | 全模块无名为 `Repeat` 的方法（`grep -E "(public|internal|protected)[^=]*\bRepeat\s*\("` 零命中；只有 `RepeatingTimer` 类，由 `Every` 工厂创建）；实际重复形态为 `AesirTimer.cs:51` `Every` / `:65` `Interval` / `:73` `Frequency`，均按间隔触发，且 `RepeatingTimer.cs:10-11`、`FrequencyTimer.cs:12`「每次结算最多回调一次、卡顿不补发」。故「没有每帧回调形态」仍成立，但 API 名与「到期回调里重建即可」的说法已不准确 |

### 8.3 未做 / 仍需 owner 决定

1. **`docs/product/features.md:101` 有同类失实**（未改，超出本次授权范围）：「只保留 `AesirTimer`（一次性延时 / 冷却进度 / 下一帧）;不做正计时秒表、每帧重复回调的 `Repeat`、对象池与暂停单个计时器」
   —— 「不做正计时秒表」「不暂停单个计时器」两点与 `AesirTimer.cs:61`、`AbstractTimer.cs:267` 冲突；「不做对象池」仍成立。
2. §6.6 第 2 条、§6.6 第 3 条仍成立（未改）。

## 9. 收尾轮补记（product/features.md:101 手写页，Orca item 7）

- **授权**：修掉 §8.3 第 1 条留下的 `docs/product/features.md:101` 同类失实行。
- **范围**：只改该一行 + 本证据。**无源码改动、未跑测试（纯文档）、未 push、未开 PR。**周围的「明确不做」清单与标题未动。
- **提交**：`7be4e1e604b92e68416350907074d1c66b9e8c4d`

### 9.1 改动前后

**旧行**（`docs/product/features.md:101`）：

> - **时间调度的完整形态** —— 只保留 `AesirTimer`(一次性延时 / 冷却进度 / 下一帧);不做正计时秒表、每帧重复回调的 `Repeat`、对象池与暂停单个计时器

**新行**：

> - **时间调度的完整形态** —— 只保留 `AesirTimer`(一次性延时 / 冷却进度 / 下一帧 / 正计时秒表 / 按间隔重复的 `Every` · `Interval` · `Frequency`,实例可 `Pause()` / `Resume()`);不做对象池,也没有每帧回调形态

### 9.2 逐子句核对（grep / read 实测，非记忆）

| 子句 | 结论 | 证据（file:line） |
|---|---|---|
| 一次性延时 | **仍成立** | `AesirTimer.cs:45-47` `public static CountdownTimer Countdown(float seconds, Action onFinished = null, bool unscaled = false)` |
| 冷却进度 | **仍成立** | `AbstractTimer.cs:196-207` `public virtual float Progress`；`AesirTimer.cs:19-20` 示例注释「技能冷却 + UI 进度」 |
| 下一帧 | **仍成立** | `AesirTimer.cs:58` `public static NextFrameTimer NextFrame(Action onFinished)` |
| 形态清单只有这三项 | **不完整 → 已补** | `AesirTimer.cs:51` `Every`、`:61` `Stopwatch`、`:65` `Interval`、`:73` `Frequency`，均为 public 静态工厂；只列三项会让读者以为重复 / 秒表不存在 |
| **不做正计时秒表** | **失实 → 已改** | `AesirTimer.cs:60-61` `public static StopwatchTimer Stopwatch(bool unscaled = false)`；`StopwatchTimer.cs:22` 的 `Elapsed` |
| **不做暂停单个计时器** | **失实 → 已改** | `AbstractTimer.cs:267` `public void Pause()`；`AbstractTimer.cs:284` `public void Resume()`；`AbstractTimer.cs:216` `public bool IsPaused`；`AbstractTimer.cs:18` 「暂停有两层……实例级靠 `Pause` / `Resume`」 |
| **不做每帧重复回调的 `Repeat`** | **部分失实 → 已改** | 模块内没有名为 `Repeat` 的方法（`grep -rn "Repeat" Runtime/` 只命中 `RepeatingTimer` 类名与注释）；重复形态为 `Every` / `Interval` / `Frequency`，均按间隔触发，`RepeatingTimer.cs:10-11`「每次结算最多回调一次……不补发」，`RepeatingTimer.cs:14-15` 指明每帧逻辑应改用 `MonoLifecycleProxy`。故「没有每帧回调形态」仍成立，但 API 名与「不做 Repeat」的写法已不准确 |
| 不做对象池 | **仍成立** | `AbstractTimer.cs:25`：「每个计时器一次 Gen0 堆分配，不做对象池」 |

### 9.3 与架构页的一致性

与 `dfeab214` 修正后的 `docs/architecture/features.md:92` 表述对齐：形态清单、实例级 `Pause()` / `Resume()`、正计时秒表、不做对象池、没有每帧回调形态五点一致；产品页保持「明确不做」清单的语体，只写边界，不复述实现细节。

### 9.4 未做 / 仍需 owner 决定

1. `docs/product/features.md:67`（计时器小节）只提 `Countdown` / `NextFrame` / `unscaled`，未提秒表与重复形态；该行没有失实陈述（未声称"只有"），本次授权范围外，**未改**。
2. §6.6 第 2 条、§6.6 第 3 条仍成立（未改）。

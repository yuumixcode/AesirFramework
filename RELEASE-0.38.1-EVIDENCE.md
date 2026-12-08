# RELEASE 0.38.1 — 发版证据

> 执行日期：2026-12-08。依据 SOP：`.codely-cli/skills/aesir-version-sync/SKILL.md`（11 步）。
> 负责人裁决：Issue #6 为补丁级修复，目标版本 **0.38.1**（0.38.0 已发布且 tag 不可变，发版后补内容一律 bump patch）。
> 本次在功能分支 `yuumixcode/ram-ui-inspector-ui-sortingorder` 完成，**尚未推送 main、未创建 tag、未发布 Release**。

## 版本

| 项 | 值 |
|---|---|
| 版本号 | `0.38.0` → `0.38.1`（两包同号） |
| 变更范围 | Issue #6：面板 Inspector 的 UI 层下拉无法输入自定义整数 sortingOrder |
| 归属 | RAM 有代码变更；RAA 仅同步版本号 |

## 改了什么、为什么改

| 文件 | 改动 | 原因 |
|---|---|---|
| `Assets/Runestone/AesirModules/Editor/UI/OdinInspector/AesirBasePanelAttributeProcessor.cs` | 预设下拉加 `AppendNextDrawer = true`（宽下拉收成小按钮，右侧保留可编辑整数抽屉）；补 Odin 侧 `TooltipAttribute` | Issue #6：运行时支持任意整数层，Inspector 却只能从 100 / 200 / 300 / 400 四个预设中选 |
| `Assets/Runestone/AesirModules/Runtime/UI/AesirBasePanel.cs` | `layer` 字段 `[Tooltip]` 补「可填任意整数，面板推荐 401–999」 | Odin 与原生 Inspector 都能看到自定义区间提示，不依赖特性顺序；仅文案变更，运行时行为零变化 |
| `Assets/Runestone/AesirModules/Tests/Editor/OdinInspector/AesirBasePanelAttributeProcessorTests.cs` | 新增 EditMode 回归用例 2 例：①直接跑属性处理器断言注入的 `ValueDropdownAttribute.AppendNextDrawer == true` 且预设取值入口未失效；②建 Odin 属性树断言实际属性带可输入下拉与提示文案 | 缺陷回归（一缺陷一例族），锁定 Issue #6 |
| `Assets/Runestone/AesirModules/Tests/Editor/OdinInspector/Runestone.AesirModules.Tests.Editor.OdinInspector.asmdef` | `precompiledReferences` 补 `Sirenix.OdinInspector.Editor.dll`（`Sirenix.Reflection.Editor` 未被用例使用，不引入） | 用例需要 `PropertyTree` / `InspectorProperty`（属性树断言），字段反射走 `System.Reflection` |
| `Assets/Runestone/AesirModules/package.json` / `Assets/Runestone/AesirArchitecture/package.json` | `version` 0.38.0 → 0.38.1 | 步骤 3 |
| `Assets/Runestone/AesirModules/CHANGELOG.md` | 新增 `## [0.38.1] - 2026-12-08`（Fixed：Issue #6） | 步骤 4 |
| `Assets/Runestone/AesirArchitecture/CHANGELOG.md` | 新增 `## [0.38.1] - 2026-12-08`（同步版本号，无运行时变更） | 步骤 4 |
| `CHANGELOG.md` | 当前版本表两行；新增 0.38.1 段（`### [modules]` / `### [architecture]`，`---` 分隔） | 步骤 5；auto-release.yml 从该段抽取 Release 说明 |
| `README.md` / `README_EN.md` | 版本表两行；钉版示例 `#v0.38.0` → `#v0.38.1` | 步骤 6 |
| `Assets/Runestone/AesirArchitecture/README.md` / `README_EN.md` | 版本徽章；钉版示例 | 步骤 7 |
| `Assets/Runestone/AesirModules/README.md` / `README_EN.md` | 版本徽章；RAA 依赖 `>= 0.38.0` → `>= 0.38.1`（各两处）；补面板层 Inspector 交互说明 | 步骤 7 + 行为说明 |
| `Assets/Runestone/AesirModules/Documentation~/ui-module.md` | 「整数层与动态建层」补 Inspector 交互口径（预设下拉按钮 + 整数输入框） | 行为文档同步 |
| `docs/modules/ui.md` | 「自定义整数层」补同一口径 | 行为文档同步 |
| `docs/changelog.md` / `docs/product/releases.md` / `docs/index.md` | 版本落点 + 0.38.1 摘要段 | 步骤 11 |
| `CODELY.md` | 包列表版本表；「当前状态与待办」新增 0.38.1 落地内容；门禁基线刷新 | 步骤 8 |
| `.codely-cli/extensions/AesirFrameworkGame/skills/aesir-ui/SKILL.md` | 层级条目补 Inspector 交互口径 | 用户写法变了要同步 AI 技能 |

## 门禁实测（2026-12-08，Orca 工作树 batchmode）

| 项 | 结果 |
|---|---|
| 编译预热（`Unity -batchmode -quit`） | **0 error** |
| EditMode batchmode | **959 total / 956 pass / 0 fail / 3 skip**（skip = Addressables 自适应 ×2 + batchmode 未保存场景下的预期 Ignore）；新增 `AesirBasePanelAttributeProcessorTests` 2 例在列 |
| PlayMode batchmode | **44/44 pass** |
| `sync_samples.py --check` | 无漂移 |
| 扩展 `validate.py` | 0 错误 0 警告 |
| 文档站 `zensical build --strict` | 0 issue |

> 与 0.38.0 记录的基线（EditMode 947 / 944 / 0 / 3，PlayMode 43/43）相比，新增 0.38.0 的用例 + 本次 2 例，合计 959 / 44。
>
> 提交前从 Odin 测试程序集移除了未被任何用例使用的 `Sirenix.Reflection.Editor` 预编译引用（仅引用清理，用例代码未变），按负责人指示未重跑门禁。

## 未改动项（有意）

- `.github/update-info.json`：由 CI 回写。
- 各 CHANGELOG 的历史版本段落：只新增 0.38.1 段，不重写历史。
- `Runtime` 行为、`UIRoot`、序列化字段与 `Documentation~/ui-module.md` 之外的包内文档：本次仅编辑器侧显示行为变化；`AesirBasePanel.cs` 只改了字段 `[Tooltip]` 文案，运行时行为零变更。
- `docs/modules/scripting-api/**`：公开 API 未变，SDG 页面无需重生成。
- 未推送、未打 tag、未发布 Release——tag 由 `sync-to-cnb.yml` 在 main 推送后创建。

## 发布验收（合并 main 并推送后复查）

- `git ls-remote --tags origin 'v0.38.1'` 存在
- `gh release view v0.38.1 --json assets` 应有 RAA / RAM / RAF 三份 unitypackage
- CNB 侧 Release：`https://api.cnb.cool/runestone-game/AesirFramework/-/releases`（带 `Accept: application/json`）

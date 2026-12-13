# 依赖门禁：探测判据与安装操作（展开参考）

> `../SKILL.md` 的展开参考：会话启动 hook 未注入装包结论、或需要手工复验安装状态时读本文。三步门禁的骨架与失效矩阵在 SKILL.md。

### ① 触发条件：先探测工程实际装了什么

命中任一条即算已装（不要只凭用户口述）：

- `Packages/manifest.json` 或 `Packages/packages-lock.json` 里有包 ID 或 `Aesir*-latest` 的 Git URL；
- `Packages/cn.runestone.aesir.*/package.json` 或 `Library/PackageCache/cn.runestone.aesir.*/` 存在；
- 内联安装（unitypackage 形态）：`Assets/Runestone/AesirArchitecture/`、`Assets/Runestone/AesirModules/` 存在；
- 能写出一行 `using Runestone.AesirArchitecture;` / `using Runestone.AesirModules;` 且编译通过。

| 工程实际有 | 可用 | 失效（禁止加载与执行，也不许用原生 API 顶替） |
|---|---|---|
| RAA + RAM | 全部 13 个 `aesir-*` + `odin-inspector` | — |
| 只有 RAA | 架构/工程技能 + `aesir-events`（事件自 0.39.0 起归 RAA）+ `odin-inspector` | `aesir-ui` / `aesir-audio` / `aesir-scene` / `aesir-save`——依赖 RAM |
| 只有 RAM | 仅 `odin-inspector` | 全部 13 个 `aesir-*`——RAM 缺 RAA 连编译都过不了；菜单 `Tools/Aesir/Modules/Install Dependencies` 补装 |
| 都没有 | 仅 `odin-inspector`（通用技能） | 全部 13 个 `aesir-*`——它们调用框架 API，在普通工程里无效 |

> 门禁按技能前缀分级：`aesir-*` 需 AesirFramework，`odin-inspector` 不需要。`aesir-project-structure` 虽不依赖包，也归 Aesir 技能——无框架工程里其模板同样无效。

缺包时的禁止项：改用原生 `SceneManager`、自建 Canvas 栈、`AudioSource.PlayOneShot`、`static event` 总线顶替，或凭印象编造框架 API。正确做法是走 ② ③。

### ③ 询问与安装：没有明确禁止就必须问

用选择题（`ask_user`）问，问句里必须说清三件事：**装哪个包**、**从哪里装**、**装完会改什么**（写 `Packages/manifest.json` 并从网络下载）。**线路顺序是 GitHub 优先、CNB 兜底**——先试 GitHub，连不上或获取不到再走 CNB。

| 包 | GitHub（首选） | CNB 国内直连（兜底） |
|---|---|---|
| RAA | `https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest` | `https://cnb.cool/runestone-game/AesirFramework.git#AesirArchitecture-latest` |
| RAM | `https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest` | `https://cnb.cool/runestone-game/AesirFramework.git#AesirModules-latest` |

- 两个都缺且开发者同意 → **先 RAA 后 RAM**（RAM 编译依赖 RAA）。
- 只缺 RAA 但已装 RAM → 不要手写 manifest 依赖（RAM 的 `package.json` 不声明 RAA，UPM 不支持包内 Git 依赖），走官方菜单 `Tools/Aesir/Modules/Install Dependencies`。
- 装完等域重载结束，按 ① 的探测方法复验，再把结论写进工程记忆（"已装 RAA+RAM" / "开发者明确只要 RAA"），避免下次重复询问。
- 开发者拒绝安装 → 停留在他已有包的能力范围内，明确告知哪些需求做不了、为什么。


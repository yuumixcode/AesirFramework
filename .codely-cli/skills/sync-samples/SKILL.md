---
name: sync-samples
description: >-
  Sync authoring samples at Assets/Samples/<package>/ to the package's UPM mirror Samples~/.
  Triggers when the user says "同步 Samples", "统一 Samples", "sync samples",
  "同步示例", "update package samples", "sync Samples~", or after editing anything
  under Assets/Samples/*/ that must be mirrored to a package's Samples~/.
---

# Sync Samples（`Assets/Samples/<包>/` → `<包>/Samples~/`）

自 0.39.0 起，示例**编写主位被移出包目录**，放到工程根；包内只保留 `Samples~/` 镜像供 UPM 的
`package.json.samples[]` 分发。两份必须**逐字节一致**（含 `.meta`，GUID 保持一致）：

| 目录 | 角色 | AssetDatabase | 随 unitypackage 导出 |
|------|------|---------------|---------------------|
| `Assets/Samples/<包目录名>/` | **编写主位**（可见、可直接运行；`<包目录名>` 为 `AesirArchitecture` / `AesirModules`） | 可见 | 否（不在包目录内） |
| `Assets/Runestone/<包>/Samples~/` | **发布镜像**（UPM 经 Package Manager 按需导入） | 不可见 | 否 |

默认同步方向：**`Assets/Samples/<包>/` → `<包>/Samples~/`**。包目录内**没有 `Samples/`**（只有 `Samples~`）。

> 历史口径（已作废）：早期主位在包内 `<包>/Samples/`；更早的方向 `Assets/Samples/<包>/<版本>/` → `Samples~/`
> 指 Package Manager 导入副本的回写。两者均已作废——现在 `Assets/Samples/` 是**正式编写主位**，
> 不再带 `<版本>` 层，也不是导入副本。脚本 / 文档里若还把 `Assets/Samples/` 说成"过时"或"导入副本"，即为过时内容。

## 工作流

### 1. 先判断方向（关键步骤，别跳过）

```bash
python3 scripts/sync_samples.py --check
```

逐文件看差异**性质**：

- **常见情况**：主位更新（Rider 格式化、成员顺序、`using` 清理、新增内容、场景补对象）→ 主位覆盖镜像。
- **反例（务必警惕）**：镜像可能才是正确的一侧。历史事故两例：
  - `9188839` 把 AesirModules 的 `BinderTag` ×3、`MenuProbe` 探针对象、HUD 上的 Binder 代码生成器
    （`TargetNamespace=Game` / `ScriptName=HUDPanel`）污染写进了 PlaneWar 场景——Architecture 无 Modules
    依赖，独立安装时这些组件是 Missing Script；
  - `4bbe260` 把 PlaneWar `GameManager` 的显式非序列化字段（`_score` / `_isGameOver` + 只读属性）
    改回了自动属性，违反「MonoBehaviour 运行状态字段一律用显式非序列化字段」铁律。

  遇到"主位像是回退/污染"的文件，先查历史确认再决定：

  ```bash
  git log --oneline -3 -- <文件路径>
  git log --oneline -S"<关键符号>" -- <文件路径>   # 定位引入/移除某成员的提交
  ```

  **按正确的一侧修正后再统一**，不要凭方向约定硬覆盖；例外情况在 commit message 里写明。

### 2. 执行同步

```bash
python3 scripts/sync_samples.py --dry-run   # 预览动作
python3 scripts/sync_samples.py             # 覆盖镜像 + 删除镜像多余项 + 补齐顶层目录 .meta
```

### 3. 校验

```bash
diff -rq Assets/Samples/<包>/ Assets/Runestone/<包>/Samples~   # 应无输出
python3 scripts/sync_samples.py --check                         # 应全部 OK
```

### 4. 编译与回归

- 主位 `Assets/Samples/<包>/` 下的脚本/场景改动需要 Unity refresh 重新导入编译（0 错 0 警）。
- 跑 EditMode 测试；**改了场景**再补一次 Play Mode 冒烟（用 `exec_runtime_script` 返回结构化事实，
  不必录像）。

### 5. 提交

中文 commit message，注明同步范围；若存在"按镜像修正主位"的例外，逐条列出原因。

## 脚本行为

```bash
python3 scripts/sync_samples.py [--project-root .] [--package NAME] [--check | --dry-run]
```

- 发现 `Assets/Runestone/*/` 下含 `Samples~/` 镜像、且工程根有 `Assets/Samples/<包名>/` 主位的包（`--package` 可限定单个包目录名）。
- 逐示例目录同步：覆盖同名文件、删除镜像中多余的文件与空目录（跳过 `.DS_Store` 等 junk）。
- 补齐 `Assets/Samples/<包>/*.meta` → `<包>/Samples~/*.meta`（**顶层目录级 `.meta` 最容易漏**——0.14.0 起曾缺失 12 个）。
- 顺带校验 `package.json` 的 `samples` 清单：每条 `path`（形如 `Samples~/Counter-Mvc-Quick`）在包内镜像与主位 `Assets/Samples/<包>/` 下都存在，且镜像下没有未登记的示例程序集目录。
- `--check` 只读报告（含每个差异文件的 `+新增/-删除` 行数，便于判断方向）；`--dry-run` 预览动作；两者都不写文件。

## 注意

- 镜像对 AssetDatabase 不可见：**同步镜像不需要 Unity refresh**，只有主位 `Assets/Samples/<包>/` 改动才需要。
- `.meta` 必须一起同步（GUID 是 UPM 导入链路稳定的前提）；新增/删除示例目录时，两处的**目录级 `.meta`** 要一起增删。
- 示例脚本是**运行时程序集 + 整文件 `#if UNITY_EDITOR` 包裹**（构建整体剔除）；不要改回 Editor-only asmdef——
  那样 MonoBehaviour 会被判定为"编辑器脚本"而无法挂载到场景物体。
- `package.json` 的 `path` 是相对**包根**的镜像路径（形如 `Samples~/Counter-Mvc-Quick`），指向 `Samples~` 而非工程根主位。
- 删除某个功能模块时，记得连带删除主位与镜像两处示例目录及 `.meta`，并清理 `package.json` 的 `samples` 条目。
- **案例包**（`Aesir<包>-Samples-v<版本>.unitypackage`）从工程根主位 `Assets/Samples/<包>/` 打包——不能用 `Samples~`
  （`build_unitypackage.py` 的 `_is_ignored_name` 会过滤 `~` 结尾目录成空包）。

# Orca 工作树 setup 脚本：引入证据

本文件记录 Orca 工作树（worktree）setup 方案从 TileTheWay 移植到 AesirFramework 的过程：
每个文件来自哪里、做了哪些适配、验证结果如何。目的是让这次改动可以审查、可以回退。

- 首个提交：`9ba6b974bc9351a64e02e6f83c54ee36f1678214`
  `chore: 引入 Orca 工作树 setup 脚本（含团结 SmartMerge 合并驱动）`
- 本文件在紧随其后的第二个提交里加入（哈希见该提交本身，避免自引用）
- 第三个提交把合并驱动的工具查找改为 Unity 优先并统一了措辞（见「合并驱动的 Unity 优先适配」，
  哈希见该提交本身）
- 验证日期：2026-12-08，分支 `main`，未 push
- 来源仓库：`/Users/yuumix/Projects/Tuanjie/TileTheWay`

## 一句话结论

六个文件已加入仓库并通过语法检查与实跑验证；setup 脚本在本仓库执行返回 0，
没有修改任何受控文件，所有者原有的 6 个未提交文件保持原样。

## 新增文件与来源

| 文件 | 来源 | 与原件的差异 |
| --- | --- | --- |
| `orca.yaml` | `TileTheWay/orca.yaml` | 逐字节一致（原件没有任何 TileTheWay 专属措辞） |
| `tools/setup-orca-worktree.sh` | `TileTheWay/Tools/setup-orca-worktree.sh` | 见下文「setup 脚本的适配」 |
| `tools/setup-git-merge-driver.sh` | `TileTheWay/Tools/setup-git-merge-driver.sh` | `Tools/` → `tools/`（1 行用法注释 + 驱动路径的 2 行代码）；措辞改为 Unity / 团结通用；注册名改为 `Unity SmartMerge` |
| `tools/unity-merge-driver.sh` | `TileTheWay/Tools/unity-merge-driver.sh` | 路径引用 `Tools/` → `tools/`；工具查找改为 Unity 优先；注释与报错措辞改为 Unity / 团结通用。合并与回退逻辑未改 |
| `tools/setup-git-merge-driver.ps1` | `TileTheWay/Tools/setup-git-merge-driver.ps1` | 逐字节一致，保留 UTF-8 BOM 与可执行权限位 |
| `.gitattributes` | 新建 | 只含 5 条合并策略行，见下文 |
| `SETUP-SCRIPT-EVIDENCE.md` | 新建 | 本文件 |

三个 `.sh` 文件在 git 索引中的模式均为 `100755`（可执行位已保留）。

## 两处与任务原话不同的决定

### 1. 脚本目录用小写 `tools/`，不是 `Tools/`

本仓库已经有一个受控的小写 `tools/` 目录（`tools/docs-site/` 下 4 个文件），
而任务要求放到 `Tools/`。两者只差大小写：

- 在 macOS / Windows（大小写不敏感）上，写到 `Tools/` 会落进同一个物理目录，但 git 索引里会
  同时出现 `tools/docs-site/...` 和 `Tools/setup-orca-worktree.sh` 两种写法；
- 在 Linux 等大小写敏感的文件系统上检出时，会分裂成 `tools/` 和 `Tools/` 两个目录。

因此改用现有的 `tools/` 目录，并把脚本内部所有 `Tools/` 路径引用同步改成 `tools/`
（包括 `setup-git-merge-driver.sh` 里定位主工作树驱动副本的那 2 行代码，
否则在大小写敏感的平台上会找不到文件）。`orca.yaml` 里的路径随之是
`bash tools/setup-orca-worktree.sh`。

如果更希望用 `Tools/`，只需 `git mv tools/setup-*.sh tools/unity-merge-driver.sh Tools/`
并把上面三处路径引用改回去；但那样就要连同 `tools/docs-site` 一起考虑大小写问题。

### 2. `.gitattributes` 只声明合并策略，不复制 LFS 行

AesirFramework 不使用 Git LFS，已核实：

- `git lfs ls-files` 输出为空（0 个 LFS 文件）
- 仓库里原先没有 `.gitattributes`，也没有 `.git/info/attributes`

因此没有复制 TileTheWay 的 `*.png filter=lfs ...` 等行，也没有复制它的 `* text=auto eol=lf`。
加入 `filter=lfs` 而本仓库没有对应的 LFS 对象，会让 git 把资产当成需要走 LFS 滤镜的文件，
破坏资产处理。最终文件内容：

```
# 团结/Unity 文本资产合并策略（需先注册驱动：macOS/Linux 跑 tools/setup-git-merge-driver.sh，Windows 跑 tools/setup-git-merge-driver.ps1）
# 本仓库不使用 Git LFS，因此这里没有任何 filter=lfs 声明，请不要照搬其他仓库的 LFS 行。
*.unity merge=unityyamlmerge eol=lf
*.scene merge=unityyamlmerge eol=lf
*.prefab merge=unityyamlmerge eol=lf
*.asset merge=unityyamlmerge eol=lf
*.meta merge=unityyamlmerge eol=lf
```

`eol=lf` 不会造成“幽灵改动”：添加前用 `git ls-files --eol` 核对，仓库里 1173 个受控的
`.unity / .scene / .prefab / .asset / .meta` 文件全部是 `i/lf w/lf`（索引与工作区都是 LF），
添加后 `git status` 也没有出现新的改动。

## setup 脚本的适配（`tools/setup-orca-worktree.sh`）

只改了注释和提示文字，没有改任何逻辑：

1. 路径引用 `Tools/` → `tools/`。
2. 去掉对 `docs/tech/工作树开发.md` 的引用（AesirFramework 没有这个文档），改为指向本文件。
3. 第 1 步的注释补一句说明：本仓库未使用 Git LFS，这一步只是预防性检查。
4. 第 3 步的磁盘成本数字改为本仓库实测值：

| 项目 | TileTheWay 原值 | AesirFramework 实测值 |
| --- | --- | --- |
| 工作树 git 侧增量 | 约 784 MB | 约 20 MB（2346 个受控文件） |
| `Library/` | 约 3.0 GB、30527 个文件 | 约 2.3 GB、28729 个文件 |

说明：磁盘上的 `.codely-cli/` 约 973 MB，但其中只有约 1 MB 受控，其余（`UnityInsight/`、
`extensions/` 的部分内容、`auto-saves/` 等）被 `.gitignore` 排除，不会随工作树检出。

## setup 脚本的行为

`bash tools/setup-orca-worktree.sh` 做三件事，全部幂等，始终返回 0：

1. 检查 git-lfs 是否可用（只读，最多打印警告）。
2. 调用 `tools/setup-git-merge-driver.sh` 注册合并驱动。
3. 打印 Unity `Library/` 的磁盘成本与使用边界提示（纯输出）。

它不做的事：不安装依赖、不碰 `Assets/`、不生成 `Library/`、不启动引擎、不修改任何受控文件。

驱动注册写入的是**仓库级** git 配置（`git config --local`，落在 `.git/config`），
本仓库所有工作树共用，不污染全局配置。本机执行后的实际结果：

```
merge.unityyamlmerge.name Unity SmartMerge
merge.unityyamlmerge.driver "/Users/yuumix/Projects/Unity/AesirFramework/tools/unity-merge-driver.sh" merge -p %O %A %B %A
merge.unityyamlmerge.recursive binary
```

驱动路径指向主工作树里的副本，而不是某个可能被删除的工作树。

## 合并工具在本机存在

本机已安装以下工具，驱动注册有实际意义：

- `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/Tools/UnityYAMLMerge`
- `/Applications/Tuanjie/Hub/Editor/2022.3.62t17/Tuanjie.app/Contents/Tools/TuanjieYAMLMerge`
- `/Applications/Tuanjie/Hub/Editor/2022.3.62t19/Tuanjie.app/Contents/Tools/TuanjieYAMLMerge`

本仓库 `ProjectSettings/ProjectVersion.txt` 的版本是 `2022.3.62f3c1`，驱动按版本精确匹配后
选用的是第一项 `UnityYAMLMerge`（不是版本号更高的 Tuanjie 工具）。查找规则见下一节。

## 合并驱动的 Unity 优先适配

AesirFramework 是 Unity 工程，不是团结引擎工程，而 TileTheWay 原件是按团结引擎写的。
第三个提交对驱动做了两处适配，合并与回退逻辑没有改动：

1. **工具查找改为 Unity 优先。** 查找顺序是：
   - 环境变量 `UNITY_YAMLMERGE`，其次 `TUANJIE_YAMLMERGE`（兼容原名）；
   - 按 `ProjectVersion.txt` 的版本号精确匹配，先在 Unity Hub 的安装目录里找
     `Unity.app/Contents/Tools/UnityYAMLMerge`，再在团结 Hub 的安装目录里找
     `Tuanjie.app/Contents/Tools/TuanjieYAMLMerge`；
   - 都没有时回退：Unity 安装里版本号最大的，没有再取团结的。

   原件先搜团结目录、后搜 Unity 目录，回退时把 Unity 与团结的版本号混在一起取最大值。
   对本仓库，原件的精确匹配其实也能命中 Unity 的工具（Unity 目录原本就在搜索范围内）；
   但在没有 `ProjectVersion.txt` 或版本对不上的情况下，回退可能选中团结的工具。
   改为 Unity 优先后，这两种情况都落在 Unity 的工具上。团结引擎工程的版本号（形如
   `2022.3.62t17`）在 Unity 目录下匹配不到，仍然会落到团结的工具上，所以脚本对两类工程都可用。

2. **措辞改为 Unity / 团结通用。** 注释与报错信息里的 `TuanjieYAMLMerge` 改为
   `UnityYAMLMerge`（或并列写出两者），`merge.unityyamlmerge.name` 由 `Tuanjie SmartMerge`
   改为 `Unity SmartMerge`。

本机实测的查找结果：

| 场景 | 解析到的工具 |
| --- | --- |
| 工程版本 `2022.3.62f3c1`（本仓库） | `/Applications/Unity/Hub/Editor/2022.3.62f3c1/Unity.app/Contents/Tools/UnityYAMLMerge` |
| 设置了 `TUANJIE_YAMLMERGE` | 该环境变量指定的可执行文件 |
| 同时设置了 `UNITY_YAMLMERGE` 与 `TUANJIE_YAMLMERGE` | `UNITY_YAMLMERGE` 指定的可执行文件 |
| 没有 `ProjectVersion.txt`（回退） | Unity 安装里版本号最大的一个，本机即 `2022.3.62f3c1` |
| 团结工程版本 `2022.3.62t17` | `/Applications/Tuanjie/Hub/Editor/2022.3.62t17/Tuanjie.app/Contents/Tools/TuanjieYAMLMerge` |

五个场景在 bash 3.2.57 下全部符合预期。

## 验证结果

| 检查 | 结果 |
| --- | --- |
| `bash -n` 三个 `.sh` | 全部通过 |
| `/bin/bash -n`（Orca 实际使用的系统 bash 3.2.57） | 通过 |
| `bash tools/setup-orca-worktree.sh` 第 1 次 | 退出码 0 |
| 再执行一次（幂等性） | 退出码 0，输出一致 |
| 隐藏 git-lfs 后执行（只保留 git 等基础命令的 PATH） | 退出码 0，仅打印警告，未中断 |
| 执行后 `git status` | 仍只有 6 个所有者文件 + 本任务新增文件，没有其他改动 |
| `git check-attr` | `.unity/.prefab/.asset/.meta/.scene` 均为 `merge: unityyamlmerge`、`eol: lf`；`.png` 不受影响 |
| 合并驱动实跑（临时仓库，自动清理） | 3 个用例全部通过，见下 |

合并驱动实跑是在 `/tmp` 下新建的一次性 git 仓库里做的（复制了本仓库的 `ProjectVersion.txt`
以走同样的工具查找路径），没有触碰本仓库：

| 用例 | 场景 | 结果 |
| --- | --- | --- |
| A | 两个分支各自给同一个场景添加不同的对象 | 自动合并成功，退出码 0，两个对象都在，没有冲突标记 |
| B | 两个分支把同一个属性改成不同的值 | 驱动退出非零，文件保持未合并状态，带冲突标记，双方改动都保留 |
| C | `.meta` 文件冲突 | 驱动改用 git 文本合并（diff3 标记），退出非零，文件保持未合并状态 |

三个用例在 Unity 优先适配之后重跑了一遍（系统 `/bin/bash` 3.2.57，Orca 实际使用的 shell），全部通过。

## 所有者需要知道的事

1. **Orca 需要批准才会执行 setup。** 仓库级 `orca.yaml` 的 `scripts.setup` 要在 Orca 界面里
   批准（信任）后才运行；以后改动脚本内容需要重新批准，否则会被跳过。
2. **驱动注册是每台机器一次的本地配置。** `.git/config` 不随仓库传播，所以新克隆的仓库要
   手工跑一次 `bash tools/setup-orca-worktree.sh`（或等 Orca 新建工作树时自动跑），
   否则 `.gitattributes` 里的 `merge=unityyamlmerge` 不会生效，冲突会退化为文本行合并。
3. **没装 git-lfs 的机器上会有一条多余的警告。** 第 1 步会提示“未检测到 git-lfs，美术 /
   音频资源会是 130 字节的指针文本”，紧接着又打印“LFS 资源已全部实体化”。对本仓库来说
   这两条都不适用（仓库没有 LFS 文件），脚本不会因此失败。保留这一步是为了与 TileTheWay
   的脚本保持一致；如果想去掉，删掉第 1 步的 `if` 块即可。
4. **Windows 版 `.ps1` 与 `.sh` 版行为不同，且仍只支持团结引擎**，这是原件就有的差异，本次未改：
   `.ps1` 写的是全局配置（`--global`），注册名仍是 `Tuanjie SmartMerge`，只在
   `C:\Program Files\Tuanjie\Hub\Editor` 下查找，且直接指向 `TuanjieYAMLMerge.exe` 而不经过
   `unity-merge-driver.sh`（因此没有“补扩展名”和“失败时退回文本合并”的处理）。
   本仓库是 Unity 工程，在 Windows 上使用 `.ps1` 需要自行把查找路径改为 Unity Hub 的安装目录。
   本机是 macOS，`.ps1` 未经实跑验证。
5. **未 push。** 三个提交都只在本地 `main` 上。

## 回退方式

三个提交是紧挨着的普通提交，可以整体撤销（按从新到旧的顺序）：

```sh
git revert --no-commit <Unity 优先适配的提交> <本文件所在提交> 9ba6b974bc9351a64e02e6f83c54ee36f1678214 && git commit
```

回退后，本机 `.git/config` 里的 `merge.unityyamlmerge.*` 三个键不会自动消失。
它们在没有 `.gitattributes` 的情况下不会生效，想彻底清理可以执行：

```sh
git config --local --unset-all merge.unityyamlmerge.name
git config --local --unset-all merge.unityyamlmerge.driver
git config --local --unset-all merge.unityyamlmerge.recursive
```

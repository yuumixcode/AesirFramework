---
description: "在 Unity 或团结引擎中安装 AesirFramework,导入第一个示例,按安装方式更新或卸载。"
---

# 安装与升级

**第一次使用,只装 Aesir Architecture 即可运行计数器。** 它也包含事件和计时器。需要 UI 管理、音频、场景或存档时,再装同版本的 Aesir Modules。Modules 不能单独运行。

准备 Unity / 团结引擎 2022.3+。计数器和 Modules 的 UI 使用 Unity UI (uGUI),不需要 Odin Inspector。其他集成见[兼容性](compatibility.md)。

| 你想做什么 | 选择 | 示例从哪里来 |
| --- | --- | --- |
| 在现有项目里试用或开发 | [Package Manager](#upm)(推荐) | 对应包的 Samples |
| 离线导入或直接修改源码 | [Release 安装包](#assets) | 同一版 Release 的案例包 |
| 阅读源码、跑仓库测试或贡献代码 | [克隆开发仓库](#clone) | 工程里的 `Assets/Samples/` |

同一个包只选一种安装方式,避免在 `Assets` 和 `Packages` 中重复引入程序集。

## 用 Package Manager 安装 {#upm}

1. 确认命令行能运行 `git --version`。如果刚安装 Git,请重启 Unity Hub 和编辑器。
2. 打开 **Window → Package Manager → + → Add package from git URL...**。粘贴下面的 Architecture 地址,点 **Add**,等待编译完成。

    ```text
    https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
    ```

3. 需要 Modules 时,再执行一次 **Add package from git URL...**,单独粘贴:

    ```text
    https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
    ```

4. 在 **In Project → Aesir Architecture → Samples** 找到 `Counter-MVP-Quick（快捷档）`,点 **Import**。也可以用 **Tools → Aesir → Getting Started**:未导入时点「导入 Sample」,导入后点「定位」。

GitHub 无法连接时,把地址中的 `github.com/yuumixcode` 换成 `cnb.cool/runestone-game`,保留 `.git` 后面的全部内容。

### 固定版本或跟踪开发分支 {#pin}

`latest` 是分支名,不是自动更新开关。Unity 会锁定本次解析到的提交。团队需要固定版本时,用[已发布的 tag](https://github.com/yuumixcode/AesirFramework/releases)替换下面的 `v<版本>`。不同于上面的包分支,tag 指向整个仓库,需要用 `?path=` 指明包目录。

```text
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v<版本>
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirModules#v<版本>
```

去掉 `#v<版本>` 就从默认分支 `main` 解析,可能包含未发布的修改。两包都需要时,分别添加,不要把两行一起粘贴。

## 用 Release 安装包导入 {#assets}

打开 [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) 或 [CNB 国内下载](https://cnb.cool/runestone-game/AesirFramework/-/releases)。在**同一个版本**下选择文件,通过 **Assets → Import Package → Custom Package...** 依次导入:

| 目标 | 先导入框架 | 编译完成后再导入示例 |
| --- | --- | --- |
| 计数器 | `AesirArchitecture-v<版本>.unitypackage` | `AesirArchitecture-Samples-v<版本>.unitypackage` |
| UI 面板 | `AesirFramework-v<版本>.unitypackage`(两包合并) | `AesirModules-Samples-v<版本>.unitypackage` |

已有同版 Architecture 时,只需追加 `AesirModules-v<版本>.unitypackage` 即可使用 Modules。**合并包也不含示例**。代码位于 `Assets/Runestone/`,案例包导入到 `Assets/Samples/<包目录名>/`。

这种安装方式下,Getting Started 的「获取案例链接」打开的是**最新**发布页,不会直接导入。使用旧版时请回到对应 Release 找案例包。更多说明见[版本与下载](../product/releases.md)。

## 克隆开发仓库 {#clone}

[克隆仓库](https://github.com/yuumixcode/AesirFramework)后,**首次打开工程前**先按[环境还原说明](https://github.com/yuumixcode/AesirFramework/blob/main/.codely-cli/RESTORE.md)安装工作区扩展 TJGenerators。宿主工程的 `Packages/manifest.json` 引用了这个本地目录,普通装包用户不需要它。

打开工程后直接使用 `Assets/Samples/AesirArchitecture/` 或 `Assets/Samples/AesirModules/` 下的场景,无需重复导入。贡献者请看[开发指南](https://github.com/yuumixcode/AesirFramework/blob/main/CONTRIBUTING.md)。

## 确认安装成功 {#check}

- Console 没有编译错误。在 Project 搜索 `SampleForCounterMvpQuick`,打开同名场景并按 Play。点击 `+1` 后数字应从 0 变成 1。继续[手写计数器](../architecture/getting-started.md)。
- 如果导入的是 UI 示例,搜索 `SampleForUIBasic` 并按 Play,应看到控制面板和日志 HUD。继续[制作第一个面板](../modules/getting-started.md)。
- 只安装了 Modules 而找不到 Architecture? [UPM 不允许在包清单内声明 Git URL 依赖](https://docs.unity3d.com/2022.3/Documentation/Manual/upm-git.html)。可按上面的路径补齐同版 Architecture。使用 Git 分支且菜单可用时,也可选 **Tools → Aesir → Modules → Install Dependencies**,确认后会从 GitHub 添加 Architecture 的 `latest` 分支。

## 升级与卸载 {#maintenance}

升级前先备份本地修改,阅读[更新日志](../changelog.md)。升级两包时保持版本一致,示例副本需要单独更新。

| 来源 | 升级 | 卸载 |
| --- | --- | --- |
| UPM | 在 Package Manager 选中包,用 **Update** (如有) 或[重新添加同一 Git URL](https://docs.unity3d.com/2022.3/Documentation/Manual/upm-ui-giturl.html)。固定版本则换成新的 tag | 选中包并点 **Remove** |
| `.unitypackage` | **Tools → Aesir → Check for Updates** 或手动导入新版。只想保留 Architecture 时选单包更新,见[更新器](../architecture/updater.md) | 备份定制代码后在 Project 删除对应的 `Assets/Runestone/<包目录名>` |
| 开发仓库 | 用 Git 更新源码,不要用包内更新器覆盖工作区 | 不涉及给其他工程装包 |

纯 UPM 工程看不到包内更新器是正常的。卸载前先处理依赖这些包的业务代码、场景和已导入的示例;两个包都要删时,先移除 Modules,再移除 Architecture。

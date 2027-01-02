---
description: "选择 AesirFramework 安装包与对应的示例,查看版本和升级说明。"
---

# 版本与下载

[GitHub 最新发布](https://github.com/yuumixcode/AesirFramework/releases/latest){ .md-button .md-button--primary }
[CNB 国内下载](https://cnb.cool/runestone-game/AesirFramework/-/releases){ .md-button }

## 该下载哪个文件? {#downloads}

在 Release 的 **Assets** 列表中选择文件。基础包和案例包分开提供,请选择**同一版本**。如果通过 Package Manager 安装,直接用 **Samples** 导入示例,不需要下载这些文件。

| 文件 | 适用情况 |
| --- | --- |
| `AesirArchitecture-v<版本>.unitypackage` | 只用架构、事件、计时器,或先试计数器 |
| `AesirModules-v<版本>.unitypackage` | 已有同版本 Architecture,再加装 UI、音频、场景和存档等模块 |
| `AesirFramework-v<版本>.unitypackage` | 一次装上两个包,无需再导入上面两份 |
| `AesirArchitecture-Samples-v<版本>.unitypackage` | 运行计数器等 Architecture 示例,需先安装 Architecture |
| `AesirModules-Samples-v<版本>.unitypackage` | 运行 UI、音频和存档示例,需先安装两个包 |

**只想试计数器?** 导入第一份和第四份即可。案例包不包含框架本身。具体步骤见[安装与升级](../start/installation.md#assets)和[示例总览](samples.md)。

## 当前文档对应版本 {#versions}

| 包 | 包名 | 版本 | 日期 |
| --- | --- | --- | --- |
| Aesir Architecture | `cn.runestone.aesir.architecture` | **0.40.1** | 2027-01-02 |
| Aesir Modules | `cn.runestone.aesir.modules` | **0.40.1** | 2027-01-02 |

文档和源码可能先于附件更新。已发布版本以 [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) 为准。

- **查本地版本**:UPM 看 Package Manager 中选中包的版本;通过 `.unitypackage` 导入的副本看 `Assets/Runestone/<包目录名>/package.json` 的 `version`。
- **固定版本**:两包同号发布,已发布的 tag 保持不变。需要可复现的安装时[按 tag 安装](../start/installation.md#pin),而非使用滚动分支。
- **升级前**:`0.x` 版本可能包含破坏性变更,请查阅[更新日志](../changelog.md)或[完整历史](https://github.com/yuumixcode/AesirFramework/blob/main/CHANGELOG.md),再按[安装来源升级](../start/installation.md#maintenance)。

# Aesir Modules

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.40.0-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![English](https://img.shields.io/badge/README-English-blue.svg)](./README_EN.md)

为 Unity / 团结引擎项目添加 UI、音频、场景管理和存档。需要 [Aesir Architecture](https://github.com/yuumixcode/AesirFramework/tree/main/Assets/Runestone/AesirArchitecture) `>= 0.40.0`，推荐两包使用同一版本。事件模块在 Architecture 中。

UI 示例使用 Unity UI（uGUI），无需 Odin Inspector，也无需预先创建模块配置。

## 运行 UI 示例

**用 Git 安装**：准备好 Git，在 **Window → Package Manager → + → Add package from git URL...** 中粘贴下面的地址。先添加 Architecture，等编译完成后再单独添加 Modules。

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

```text
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

选中 **Aesir Modules → Samples**，在 `UI Module - Basic Usage` 旁点 **Import**。GitHub 连接受限时，可将地址中的 `github.com/yuumixcode` 替换为 `cnb.cool/runestone-game`。

**其他来源**（与 Git 安装二选一）：

- [GitHub Release](https://github.com/yuumixcode/AesirFramework/releases) 或 [CNB 国内下载](https://cnb.cool/runestone-game/AesirFramework/-/releases)：先导入 `AesirFramework-v<版本>.unitypackage`，再导入同版 `AesirModules-Samples-v<版本>.unitypackage`。示例需要单独下载。
- [克隆仓库](https://github.com/yuumixcode/AesirFramework)：首次打开开发工程前先按[环境还原说明](https://github.com/yuumixcode/AesirFramework/blob/main/.codely-cli/RESTORE.md)安装 TJGenerators，场景已在 `Assets/Samples/AesirModules/UI/01_BasicUsage/Scene/` 下。

在 Project 搜索 `SampleForUIBasic`，打开场景并按 **Play**。应看到控制面板和日志 HUD。打开设置窗口，再点窗口外的蒙版关闭它，查看 HUD 中的记录。

## UI 模块

在新场景中显示一块蓝色面板。将下面两个脚本分别保存到 `Assets/Scripts/`。自定义 `.asmdef` 需引用 `Runestone.AesirArchitecture` 和 `Runestone.AesirModules`。

```csharp
// 1. MainMenuPanel.cs — 继承默认激活回调，不覆写 OnShow / OnHide
using Runestone.AesirModules;

public sealed class MainMenuPanel : AesirBasePanel
{
}
```

```csharp
// 2. MenuBootstrap.cs — 序列化面板预制体引用，先注册再显示
using Runestone.AesirModules;
using UnityEngine;

public sealed class MenuBootstrap : MonoBehaviour
{
    [SerializeField] MainMenuPanel panelPrefab;

    void Start()
    {
        UIModule.RegisterPrefab<MainMenuPanel>(panelPrefab);
        UIModule.Show<MainMenuPanel>();
    }
}
```

1. 创建 **UI → Image**，命名为 `MainMenuPanel`。颜色选不透明蓝色，锚点居中，位置归零，尺寸 `320 × 160`。
2. 给 Image 挂 `MainMenuPanel`，把 **Image 本身**拖进 Project 存为预制体，不要包含外层 Canvas。删除场景中制作时的实例，以及不再使用的临时 Canvas 和 EventSystem。
3. 在场景根节点新建空物体，挂 `MenuBootstrap`。将 Project 中的预制体拖入 **Panel Prefab**，按 Play。屏幕中央应显示蓝色矩形。

框架会自动创建 `UIRoot`。若要预先编辑布局，可选 **GameObject → Aesir Modules → UI → Create UIRoot**。

- `OnShow` / `OnHide` 默认激活和停用面板。覆写时保留基类调用，避免面板始终不可见。
- 事件解绑放在 `OnDestroy` 并调用 `base.OnDestroy()`。外部销毁不会触发 `OnClose`。
- 未注册预制体时需显式传入 Resources 相对路径。自定义加载器必须同步返回预制体。

## 其他功能

| 入口 | 用途 |
| --- | --- |
| `UIModule.Open<T>()` | 显示带独立 Canvas 的窗口和蒙版 |
| `AudioModule` | 播放 2D 音效、背景音乐淡入淡出、音量设置 |
| `SceneModule` | 单场景及叠加加载，可选 UniTask 和 Addressables 支持 |
| `SaveModule` | 存档槽、自动保存、备份回退与版本迁移 |
| Binder、Script Doc Generator | 组件绑定与 API 文档生成，均需 Odin Inspector |

**缺少依赖？** 请确认已安装 Architecture `>= 0.40.0`。如需补装滚动分支，可用 **Tools → Aesir → Modules → Install Dependencies**。UPM 锁定提交，升级时分别更新两个包，或重新添加相同的 Git URL。

## 文档与许可

中文文档：[指南](https://yuumixcode.github.io/AesirFramework/modules/) · [示例](https://yuumixcode.github.io/AesirFramework/product/samples/) · [安装与升级](https://yuumixcode.github.io/AesirFramework/start/installation/) · [常见问题](https://yuumixcode.github.io/AesirFramework/faq/) · [API](https://yuumixcode.github.io/AesirFramework/modules/scripting-api/)

UPM 包中也有 `Documentation~/` 手册。通过 `.unitypackage` 导入时请查阅在线文档。 [可选 AI 技能](https://github.com/yuumixcode/AesirFramework/tree/main/.codely-cli/extensions/RunestoneGameStudio) · [问题反馈](https://github.com/yuumixcode/AesirFramework/issues)

许可：[MIT](./LICENSE.md)。`SceneAssetWrapper` 的功能设计参考 [Eflatun.SceneReference](https://github.com/starikcetin/Eflatun.SceneReference)；详见 [Third Party Notices](./Third%20Party%20Notices.md)。

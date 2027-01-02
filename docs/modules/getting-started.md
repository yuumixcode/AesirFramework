---
description: "运行 Aesir Modules 的 UI 示例,再用一个可见的预制体和两个脚本显示第一个面板。"
---

# Aesir Modules 快速开始

先[安装 Aesir Architecture,再安装同版本的 Aesir Modules](../start/installation.md)。下面使用 Unity UI (uGUI),无需 Odin Inspector、Binder 或预先创建配置资产。

## 运行现成的 UI 示例 {#sample}

1. 按安装方式取得示例:

    - **UPM**:Window → Package Manager → Aesir Modules → Samples → `UI Module - Basic Usage` → Import。
    - **安装包**:导入同版 `AesirModules-Samples-v<版本>.unitypackage`。[合并安装包](../product/releases.md)也不含示例。
    - **开发仓库**:直接打开 `Assets/Samples/AesirModules/UI/01_BasicUsage/Scene/` 下的场景。

2. 在 Project 搜索 `SampleForUIBasic`,打开同名场景,按 **Play**。应看到控制面板和日志 HUD。
3. 用控制面板打开设置窗口,再点窗口外的蒙版关闭它。留意 HUD 中的记录。`SampleUIBoot.Start()` 负责注册预制体和显示初始面板,`SampleUIControlPanel` 负责响应按钮。

## 自己做一个面板 {#build}

新建一个场景,目标是按 Play 后让屏幕中央出现一块蓝色面板。这个练习不用导入示例。将下面两个文件放在 `Assets/Scripts/` 等运行时目录中。如果使用自定义 `.asmdef`,请引用 `Runestone.AesirArchitecture` 和 `Runestone.AesirModules`。

### 1. 创建面板类型 {#panel}

将以下内容保存为 `MainMenuPanel.cs`:

```csharp
using Runestone.AesirModules;

public sealed class MainMenuPanel : AesirBasePanel
{
}
```

这里故意不覆写 `OnShow` 和 `OnHide`:基类已经负责激活和停用面板。

### 2. 制作可见的预制体 {#prefab}

1. 在 Hierarchy 通过 **UI → Image** 创建图像,命名为 `MainMenuPanel`。把颜色设为不透明的蓝色,Rect Transform 的锚点设为居中,位置归零,宽高设为 `320 × 160`。
2. 把 `MainMenuPanel` 组件挂在这个 Image 上,保留默认层 Normal。将 **Image 物体本身**拖进 Project,保存为 `MainMenuPanel.prefab`。不要把外层 Canvas 一起做成面板预制体。
3. 从 Hierarchy 删除制作时的图像实例。若刚才自动创建了临时 Canvas 和 EventSystem,且没有其他 UI 使用它们,也一并移除。保留 Project 中的预制体资产。

### 3. 注册并显示 {#show}

将以下内容保存为 `MenuBootstrap.cs`:

```csharp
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

1. 在场景根节点创建空物体 `MenuBootstrap`,挂上同名脚本。
2. 从 **Project** 把 `MainMenuPanel.prefab` 拖到脚本的 **Panel Prefab** 字段。
3. 按 **Play**。屏幕中央应出现蓝色矩形。展开运行时的 UIRoot,可在 Normal 层下找到面板实例。

`RegisterPrefab` 告诉模块该用哪个预制体,`Show` 创建并显示实例。场景中没有 UIRoot 时框架会自动创建。如果希望编辑布局,也可以提前用 **GameObject → Aesir Modules → UI → Create UIRoot** 创建它。

## 面板没有出现? {#troubleshooting}

| 现象 | 先检查 |
| --- | --- |
| 预制体拖不进字段 | 脚本是否编译通过? `MainMenuPanel` 是否挂在预制体根节点? |
| 提示未注册或缺少路径 | 确认 **Panel Prefab** 指向预制体资产,`RegisterPrefab` 先于 `Show`。若改用默认 Resources 加载器,需显式传入相对路径,不会从类名猜路径 |
| 已有实例但物体处于停用状态 | 若自行覆写了回调,请保留 `base.OnShow(payload)` 和 `base.OnHide()` 的默认行为,或自行管理激活状态 |
| 实例已激活但看不到 | 检查 Image 的透明度、Rect Transform 的位置和尺寸,以及 UIRoot 的 UI 相机与 Canvas |

## 下一步 {#next}

- 用 `UIModule.Hide<MainMenuPanel>()` 隐藏面板。默认会销毁实例;要保留实例供下次复用,在预制体上取消 **Destroy On Hide**。
- 需要蒙版、弹窗或世界空间血条? 看 [UI 框架](ui.md)。
- 不做 UI 也可以直接使用[音频](audio.md)、[场景](scene.md)或[存档](save.md)。只需要[事件](../architecture/events.md)时,Architecture 就够了。

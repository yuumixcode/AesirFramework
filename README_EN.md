# Aesir Modules

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.40.0-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![中文](https://img.shields.io/badge/README-中文-red.svg)](./README.md)

Add UI, audio, scene management, and saved games to Unity or Tuanjie Engine projects. Requires [Aesir Architecture](https://github.com/yuumixcode/AesirFramework/blob/main/Assets/Runestone/AesirArchitecture/README_EN.md) `>= 0.40.0`. Use matching versions of the two packages. Events are part of Architecture.

The UI sample uses Unity UI (uGUI). You don’t need Odin Inspector or any configuration assets to run it.

## Run the UI sample

**Install with Git.** With Git installed, open **Window → Package Manager → + → Add package from git URL...**. Add Architecture first. Wait for compilation to finish, then add Modules in a separate step.

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

```text
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

Select **Aesir Modules → Samples** and click **Import** next to `UI Module - Basic Usage`. If GitHub is unavailable, replace `github.com/yuumixcode` in the URL with `cnb.cool/runestone-game`.

**Already using a different install method?** Skip the Git steps above.

- [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) or [CNB mirror](https://cnb.cool/runestone-game/AesirFramework/-/releases): import `AesirFramework-v<version>.unitypackage`, then `AesirModules-Samples-v<version>.unitypackage` from the same release. Samples are a separate download.
- [Repository checkout](https://github.com/yuumixcode/AesirFramework): install TJGenerators using the [workspace setup guide](https://github.com/yuumixcode/AesirFramework/blob/main/.codely-cli/RESTORE.md) before opening the development project. The scene is already in `Assets/Samples/AesirModules/UI/01_BasicUsage/Scene/`.

Search the Project window for `SampleForUIBasic`, open the scene, and press **Play**. You should see a control panel and a log HUD. Open the settings window, then click its backdrop to close it and check the log.

## UI module

To show a blue panel in a new scene, save these two scripts under `Assets/Scripts/`. For a custom `.asmdef`, reference both `Runestone.AesirArchitecture` and `Runestone.AesirModules`.

```csharp
// 1. MainMenuPanel.cs — inherit the default activation callbacks; do not override OnShow / OnHide
using Runestone.AesirModules;

public sealed class MainMenuPanel : AesirBasePanel
{
}
```

```csharp
// 2. MenuBootstrap.cs — serialize the panel prefab reference, register then show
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

1. Create a **UI → Image** named `MainMenuPanel`. Make it opaque blue, center the anchors, set its position to zero, and size it to `320 × 160`.
2. Attach `MainMenuPanel` to the Image. Drag **the Image itself**, not its Canvas, into the Project window to create a prefab. Remove the scene instance and any temporary Canvas and EventSystem you no longer use.
3. Create an empty object at the scene root, attach `MenuBootstrap`, and drag the prefab from Project into **Panel Prefab**. Press Play. A blue rectangle should appear in the center.

The framework creates `UIRoot` automatically. To edit the layout in advance, choose **GameObject → Aesir Modules → UI → Create UIRoot**.

- `OnShow` and `OnHide` activate and deactivate the panel. Call the base implementations when overriding them.
- Unsubscribe in `OnDestroy` and call `base.OnDestroy()`. External destruction skips `OnClose`.
- Without a registered prefab, pass an explicit Resources path. Custom loaders must return a prefab synchronously.

## Other features

| Entry point | Use it for |
| --- | --- |
| `UIModule.Open<T>()` | Windows with their own Canvas and backdrop |
| `AudioModule` | 2D sound effects, music fades, and volume settings |
| `SceneModule` | Single and additive loading, with optional UniTask and Addressables support |
| `SaveModule` | Save slots, autosaves, backup recovery, and data migration |
| Binder and Script Doc Generator | Component binding and API documentation. Both require Odin Inspector. |

**Missing a dependency?** Check that Architecture `>= 0.40.0` is installed. To add its rolling branch, use **Tools → Aesir → Modules → Install Dependencies**. UPM locks commits. To upgrade, update both packages or add the same Git URLs again.

## Documentation and license

Documentation site (Chinese): [Guide](https://yuumixcode.github.io/AesirFramework/modules/) · [Samples](https://yuumixcode.github.io/AesirFramework/product/samples/) · [Installation](https://yuumixcode.github.io/AesirFramework/start/installation/) · [FAQ](https://yuumixcode.github.io/AesirFramework/faq/) · [API](https://yuumixcode.github.io/AesirFramework/modules/scripting-api/)

UPM users can also read `Documentation~/` in the package. For `.unitypackage` installs, use the online guides. [Optional AI skills](https://github.com/yuumixcode/AesirFramework/tree/main/.codely-cli/extensions/RunestoneGameStudio) · [Report an issue](https://github.com/yuumixcode/AesirFramework/issues)

License: [MIT](./LICENSE.md). `SceneAssetWrapper`'s functional design references [Eflatun.SceneReference](https://github.com/starikcetin/Eflatun.SceneReference); see [Third Party Notices](./Third%20Party%20Notices.md).

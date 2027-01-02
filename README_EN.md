# AesirFramework

[中文](./README.md) · [Documentation (Chinese)](https://yuumixcode.github.io/AesirFramework/) · [Downloads](https://github.com/yuumixcode/AesirFramework/releases/latest) · [CNB mirror](https://cnb.cool/runestone-game/AesirFramework/-/releases) · [MIT](./LICENSE)

**AesirFramework is a client-side framework and toolkit for indie games built with Unity or Tuanjie Engine.**

Start with a counter. The button reports a click, plain C# code changes the count, and the UI reflects the new value. Keep your scenes and prefabs. Introduce interfaces, commands, and queries only when the game needs them.

## Which package do I need?

| What you need | Package | Package ID | Version |
| --- | --- | --- | --- |
| Game logic, observable state, events, timers | [Aesir Architecture](./Assets/Runestone/AesirArchitecture/README_EN.md) | `cn.runestone.aesir.architecture` | `0.40.0` |
| UI, audio, scenes, saved games, API documentation tools | [Aesir Modules](./Assets/Runestone/AesirModules/README_EN.md) | `cn.runestone.aesir.modules` | `0.40.0` |

**The counter only needs Architecture.** Modules requires Architecture. Install Architecture first, then add the matching version of Modules. Odin Inspector is optional unless you use Binder or Script Doc Generator.

## Quick start: run the counter

Use Unity or Tuanjie Engine 2022.3+ with Unity UI (uGUI) and Git installed. Go to **Window → Package Manager → + → Add package from git URL...**, paste the following URL, and click **Add**:

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

1. Once compilation finishes, select **Aesir Architecture → Samples**. Click **Import** next to `Counter-MVP-Quick（快捷档）`.
2. Search the Project window for `SampleForCounterMvpQuick`, open the scene, and press **Play**.
3. Click `+1`, `+1`, `-1`, then `Reset`. The display should read **0 → 1 → 2 → 1 → 0**.

Buttons not responding? If your project uses only the new Input System, replace `StandaloneInputModule` on the scene's EventSystem with `InputSystemUIInputModule` and assign the UI actions.

### What happens when you click?

Open the [four counter scripts](./Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scripts/) and start at `OnIncreaseClicked` in the Presenter. **MVP Quick**, the default pattern, splits the work into three roles:

- The **View** forwards clicks and displays the number it receives. It's the only script you attach to a scene object.
- The **Presenter** increments `Count.Value`, listens for changes, and sends each new value to the View.
- The **Model** holds the count. Whether you increment, decrement, or reset it, `ObservableValue<int>` notifies listeners when the value changes.

[Architecture guide](./Assets/Runestone/AesirArchitecture/README_EN.md) · [Compare the MVP and MVC samples](./Assets/Samples/AesirArchitecture/)

### Add the optional modules

Use **Add package from git URL...** again with this URL:

```text
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

Import `UI Module - Basic Usage` from **Aesir Modules → Samples**. Open `SampleForUIBasic` and press Play. Use the control panel to open the settings window, click the backdrop to dismiss it, and check the HUD log.

### Other ways to install

- **Offline or editable source:** Download the files from [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) or [CNB](https://cnb.cool/runestone-game/AesirFramework/-/releases). For the counter, import `AesirArchitecture-v<version>.unitypackage`, then `AesirArchitecture-Samples-v<version>.unitypackage` from the same release. Even the combined `AesirFramework-v<version>.unitypackage` excludes samples. The UI demo needs the separate Modules sample pack.
- **Pin a version:** The `latest` branch moves, but installed projects stay on a locked commit until you update them. Choose a published tag from Releases and use this URL format: `https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.40.0`.
- **Clone this repository:** Before opening the development project, install TJGenerators using the [workspace setup instructions](./.codely-cli/RESTORE.md). The scenes are already in [Assets/Samples](./Assets/Samples/). You don't need this extension to use either package in your own project.

[Installation and updates (Chinese)](https://yuumixcode.github.io/AesirFramework/start/installation/) · [Compatibility and input settings (Chinese)](https://yuumixcode.github.io/AesirFramework/start/compatibility/) · [Changelog](./CHANGELOG.md)

## Where to go next

The two package guides are available in English. The documentation site is in Chinese.

| Goal | Start here |
| --- | --- |
| Update the UI when health, scores, or inventory change | [Architecture guide](./Assets/Runestone/AesirArchitecture/README_EN.md) · [Observable collections sample](./Assets/Samples/AesirArchitecture/ObservableCollections/) |
| Broadcast events or implement cooldowns | [Event samples](./Assets/Samples/AesirArchitecture/Events/) · [Timer sample](./Assets/Samples/AesirArchitecture/AesirTimer/) |
| Display a panel, dialog, or world-space health bar | [Modules guide](./Assets/Runestone/AesirModules/README_EN.md) · [UI sample](./Assets/Samples/AesirModules/UI/01_BasicUsage/) |
| Manage a game session | [Audio](https://yuumixcode.github.io/AesirFramework/modules/audio/) · [Scenes](https://yuumixcode.github.io/AesirFramework/modules/scene/) · [Saved games](https://yuumixcode.github.io/AesirFramework/modules/save/) |
| Get AI coding assistance | [Runestone Game Studio](./.codely-cli/extensions/RunestoneGameStudio/) (optional: 13 Aesir skills and one general Odin skill) · [Setup](./Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md) |

## Help and contributions

Check the [FAQ (Chinese)](https://yuumixcode.github.io/AesirFramework/faq/) or open a [GitHub issue](https://github.com/yuumixcode/AesirFramework/issues) with your editor version, package version, and reproduction steps. To contribute code or documentation, read the [contributing guide](./CONTRIBUTING.md) and [code of conduct](./CODE_OF_CONDUCT.md).

Maintained by [Runestone Yuumix](https://github.com/yuumixcode) under the [MIT license](./LICENSE). Thanks to [QFramework](https://github.com/liangxiegame/QFramework) and the other projects that inspired this work. [PlaneWar](./Assets/PlaneWar/README.md) is a repository-only MonoBehaviour example using sprites by Goldmetal. See [credits and references](https://yuumixcode.github.io/AesirFramework/product/acknowledgments/).

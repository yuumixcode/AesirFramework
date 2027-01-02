# Aesir Architecture

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.40.1-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![中文](https://img.shields.io/badge/README-中文-red.svg)](./README.md)

Keep game rules and state in plain C# and use Unity components for input and display. Aesir Architecture works on its own and includes events, observable state, timers, and frame callbacks. Start with **MVP Quick**, or choose MVC.

The counter uses Unity UI (uGUI). You don’t need Aesir Modules or Odin Inspector.

## Run the counter sample

**Install with Git.** With Git installed, open **Window → Package Manager → + → Add package from git URL...**.

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

Select **Aesir Architecture → Samples** and click **Import** next to `Counter-MVP-Quick（快捷档）`. If GitHub is unavailable, replace `github.com/yuumixcode` in the URL with `cnb.cool/runestone-game`.

**Already using a different install method?** Skip the Git steps above.

- [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) or [CNB mirror](https://cnb.cool/runestone-game/AesirFramework/-/releases): import `AesirArchitecture-v<version>.unitypackage`, then `AesirArchitecture-Samples-v<version>.unitypackage` from the same release. Samples are a separate download.
- [Repository checkout](https://github.com/yuumixcode/AesirFramework): install TJGenerators using the [workspace setup guide](https://github.com/yuumixcode/AesirFramework/blob/main/.codely-cli/RESTORE.md) before opening the development project. The scene is already in `Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scene/`.

Search the Project window for `SampleForCounterMvpQuick`, open the scene, and press **Play**. Click `+1`, `+1`, `-1`, then `Reset`. You should see **0 → 1 → 2 → 1 → 0**.

## Build a one-button counter

Start with a new scene. Save these four scripts as separate files under `Assets/Scripts/`. Only `CounterPanel` is a scene component. If you use a custom `.asmdef`, reference `Runestone.AesirArchitecture`.

```csharp
// 1. CounterModel.cs — holds the count (Quick tier lets the Presenter write the value directly)
using System;
using Runestone.AesirArchitecture;

[Serializable]
public sealed class CounterModel : AbstractModel
{
    public ObservableValue<int> Count { get; } = new ObservableValue<int>(0);
}
```

```csharp
// 2. CounterContext.cs — assembles the Model (register only inside Configure)
using Runestone.AesirArchitecture;

public sealed class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure() => RegisterModel(new CounterModel());
}
```

```csharp
// 3. CounterPanel.cs — the only component attached to the scene; forwards clicks and shows the number
using System;
using Runestone.AesirArchitecture;
using UnityEngine;
using UnityEngine.UI;

public sealed class CounterPanel : AesirMonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;
    CounterPresenter _presenter;
    public event Action IncreaseClicked;

    void Awake() => _presenter = new CounterPresenter(this);
    void OnEnable() => increaseButton.onClick.AddListener(RaiseClick);
    void OnDisable() => increaseButton.onClick.RemoveListener(RaiseClick);
    void OnDestroy() => _presenter.Dispose();

    void RaiseClick() => IncreaseClicked?.Invoke();
    public void SetCount(int count) => countText.text = count.ToString();
}
```

```csharp
// 4. CounterPresenter.cs — plain C#, connects input and data
using Runestone.AesirArchitecture;

public sealed class CounterPresenter : IPresenter<CounterContext>
{
    readonly CounterPanel _view;
    readonly CounterModel _model;
    AutoRemoveListenerHandle _countHandle;

    public CounterPresenter(CounterPanel view)
    {
        _view = view;
        _model = this.GetModel<CounterModel>();
        _countHandle = _model.Count.AddListenerAndInvoke(_view.SetCount);
        _view.IncreaseClicked += Increase;
    }

    void Increase() => _model.Count.Value++;

    public void Dispose()
    {
        _view.IncreaseClicked -= Increase;
        _countHandle.Dispose();
    }
}
```

1. Create a **UI → Canvas** and make sure the scene has one active EventSystem. Add a **UI → Legacy → Text** and a Button under the Canvas. Move the text above the button and label the button `+1`.
2. Attach `CounterPanel` to the Canvas. Drag the separate `UnityEngine.UI.Text` (not TMP or the button label) into **Count Text** and the Button into **Increase Button**.
3. Press Play and click twice. You should see **0 → 1 → 2**. If you use only the new Input System, make sure the EventSystem uses `InputSystemUIInputModule` with UI actions assigned.

The Presenter uses `AddListenerAndInvoke` to display the initial value and subscribe to changes. It unsubscribes in `Dispose()`. Register models and services only in `Configure()`, and use the same type for registration and lookup. Never access `Instance` inside `Configure()`.

## Where to go next

| Goal | Start here |
| --- | --- |
| Centralize validation | Standard exposes read-only values and write methods. Strict uses commands for writes and queries for reads, then explicitly refreshes the View. |
| Observe changes | `ObservableValue<T>`, `ObservableList<T>`, `ObservableDictionary<TKey, TValue>`, `ObservableHashSet<T>` |
| Handle events | `MiniEvent` for local callbacks; `EventModule` for priorities, filters, cancellation, and diagnostics across modules |
| Schedule work | `AesirTimer` for countdowns, repeated calls, and stopwatches; `AesirPlayerLoop` for frame callbacks |
| Manage panels, audio, scenes, or saved games | Add the matching version of [Aesir Modules](https://github.com/yuumixcode/AesirFramework/blob/main/Assets/Runestone/AesirModules/README_EN.md). |

Use these APIs on the Unity main thread. For more on MVP and MVC, see [Unity’s tutorial](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns) and the [pattern selection guide (Chinese)](https://yuumixcode.github.io/AesirFramework/architecture/mode-decisions/).

**Updates:** UPM locks the resolved commit. To refresh `latest`, click Update if available or add the same URL again. To pin a published tag, include the package path, for example `https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.40.1`.

## Documentation and license

Documentation site (Chinese): [Guide](https://yuumixcode.github.io/AesirFramework/architecture/) · [Samples](https://yuumixcode.github.io/AesirFramework/product/samples/) · [Installation](https://yuumixcode.github.io/AesirFramework/start/installation/) · [FAQ](https://yuumixcode.github.io/AesirFramework/faq/) · [API](https://yuumixcode.github.io/AesirFramework/architecture/scripting-api/)

UPM users can also read `Documentation~/` in the package. For `.unitypackage` installs, use the online guides. [Optional AI skills](https://github.com/yuumixcode/AesirFramework/tree/main/.codely-cli/extensions/RunestoneGameStudio) · [Report an issue](https://github.com/yuumixcode/AesirFramework/issues)

License: [MIT](./LICENSE.md). Timer layering was inspired by [adammyhre/Unity-Improved-Timers](https://github.com/adammyhre/Unity-Improved-Timers), collection naming references [Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections) (MIT), and Getting Started stylesheet organization references [HinataYoki/YokiFrame](https://github.com/HinataYoki/YokiFrame) (MIT); see [Third Party Notices](./Third%20Party%20Notices.md).

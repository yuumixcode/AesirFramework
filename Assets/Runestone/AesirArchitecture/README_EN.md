# Aesir Architecture

> A progressive MVC / MVP architecture framework for **Tuanjie Engine** / **Unity**, treating Unity native features
> as first-class citizens.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.40.0-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![Install via Git URL](https://img.shields.io/badge/UPM-Git%20URL-blueviolet.svg)](#installation)
[![中文](https://img.shields.io/badge/README-中文-red.svg)](./README.md)

> 📦 **This package is part of the [AesirFramework](https://github.com/yuumixcode/AesirFramework) monorepo.**
> This package does **NOT depend on** any other Aesir sub-package (standalone installable).
>
> Related:
> - **[Aesir Modules](https://github.com/yuumixcode/AesirFramework)** (depends on Architecture)

> **Odin Inspector is an optional enhancement** (Inspector presentation and debugging experience), not a
> runtime prerequisite — the core architecture loop (Context registration → initialization → Command/Query →
> ObservableValue notification) runs fully without Odin.

## Overview

AesirArchitecture (RAA) is an architecture framework built on a **Unity-native-first** philosophy. It does not
build a parallel system to the engine; instead, it deeply integrates with Unity native capabilities such as
PlayerLoop, ScriptableObject, and the Editor API — keeping things lightweight while providing a clear MVC /
MVP layering for small to medium-large projects. The framework defaults to **MVP** (MVP Quick for AI coding:
passive View + plain C# Presenter) and `IPresenter` is the recommended entry point; `IController` (MVC) is the
alternative (hand-written or pure pass-through panels) — MVP and MVC are exactly the patterns taught by Unity's
official best practices
([official tutorial](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)).
**MVVM is intentionally not provided for now**: its core increment is a data-binding engine, which conflicts
with the lightweight, Unity-native-first positioning, and `ObservableValue<T>` already covers state
notification.
See [Mode Selection Decisions](https://cnb.cool/runestone-game/AesirFramework/-/blob/main/.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md)
for the full rationale and re-evaluation triggers.

### Core Features

- **MVP default / MVC alternative** — `IPresenter` (MVP, passive View) is the default organization; `IController`
  + `ICommand` command pattern + `IQuery<TResult>` query pattern (CQRS) is the MVC alternative entry point, with
  Controller as the MVC core entry point that directly modifies Model
- **Native PlayerLoop lifecycle** — Inject custom subsystems into Unity's PlayerLoop via `AesirPlayerLoop`,
  providing `BeforeUpdate` / `AfterUpdate` frame callbacks without MonoBehaviour
- **Capability interface composition** — Compose `IModel` / `IService` / `IView` / `IController` /
  `IPresenter` from fine-grained capability marker interfaces (`ICanGetModel`, `ICanExecuteCommand`, etc.) —
  expose only what you need
- **Command pattern** — `ICommand` handles write operations, executed synchronously
- **Query pattern** — `IQuery<TResult>` handles read operations, returns data without side effects
- **`ObservableValue<T>` reactive property** — Quick tier: Model exposes writable `ObservableValue<T>`
  directly (presentation writes directly); Standard tier onward: narrowed to covariant
  `IReadOnlyObservableValue<out T>` + write methods; Strict tier: interface registration + Command writes on
  top
- **Observable collections (a lean built-in subset of ObservableCollections)** — three high-frequency
  collections (List / Dictionary / HashSet), a single-track change notification `AddListener` (no-ops stay
  silent, range operations notify per item, Sort / Reverse / Clear go through Reset, Move is a single event),
  listener handles that can bind to Unity lifecycle for auto-removal, and an inline Odin debug panel. For
  queues, other collection shapes and heavy features (synchronized views / R3 / ring buffers / XAML binding)
  use the upstream library.
  See [Observable Collections](#observable-collections-a-lean-built-in-subset-of-observablecollections)
- **Runtime error logging** — `GetModel<T>()` / `GetService<T>()` throws exceptions with caller-type and
  target-type info (plus near-miss hints) when unregistered, replacing pre-flight validation; registration
  happens only in `Configure()`, no runtime replacement
- **`AbstractSubmodule` unified submodule lifecycle** — Shared lifecycle logic for Model and Service is
  extracted into `AbstractSubmodule` base class, eliminating code duplication
- **`GenericLocator<T>` generic locator** — Type-keyed registration/query locator replacing the legacy
  Container, preserving registration order
- **Domain Reload safety** — Static variables explicitly reset via `[RuntimeInitializeOnLoadMethod]`; no
  residue across Play Mode entry/exit
- **Pure C# core + MonoBehaviour adapter** — Framework core is pure C#; the Engine layer does NOT depend on
  any Component layer type. `AesirView<T>` / `MonoView<T>` / `AesirViewController<T>` serve as MonoBehaviour
  adapters
- **MVP + MVC dual modes** — `IPresenter` (MVP, default, AI coding default: passive View, Presenter pushes) is
  the recommended mode; `IController` (MVC, alternative) suits hand-written or pure pass-through panels — one
  class fewer. MVVM is intentionally
  not provided for now
  (see [Mode Selection Decisions](https://cnb.cool/runestone-game/AesirFramework/-/blob/main/.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md))

## Installation

### Via UPM (Git URL)

Install via UPM with a Git URL anchored to the evergreen `latest` branch — the branch name is permanently
fixed, so the URL entered once keeps delivering updates (the branch root is the package content):

```
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

Track the latest development version on `main`:

```
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture
```

UPM identifies this package via the `name` field in `package.json` (`cn.runestone.aesir.architecture`).

### Manual Installation

Copy this package directory into your project's `Packages/` folder.

### unitypackage Import

Download `AesirArchitecture-v<version>.unitypackage` (or the combined
`AesirFramework-v<version>.unitypackage`)
from [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) and import it. Packages
installed this way live under `Assets/Runestone/` and can be checked and updated via the Unity menu
`Tools → Aesir → Check for Updates` — the **in-package updater**:

- **Version detection** falls back through three tiers for mainland connectivity (direct GitHub → mirror
  sites → jsDelivr CDN relay; results are 100% real-time whenever a direct connection works). The window shows
  the "local → remote" changelog plus per-tier detection details.
- **Two update entries**: the per-row "Update" button updates a single package, for projects that only use one
  of them (when the other known package is present and outdated, the confirmation dialog warns about the
  paired-version risk); "Update All" brings the whole framework to the remote version — outdated packages are
  updated and missing Aesir packages are installed, with fresh installs clearly marked in the confirmation
  dialog.
- **Downloads fall back to mirror-site proxies when the direct link fails**; if every route fails, the dialog
  offers a manual-download guide. The download progress bar can be cancelled at any time — already imported
  packages stay valid.
- Stale entries are removed by the exact diff of "previous install manifest − new manifest" after the import
  succeeds (old files stay untouched when an import fails), without touching user-added files. With Odin
  Inspector installed, the updater uses an Odin-based UI.

> Copies installed via Git URL (UPM) are outside the updater's scope — under a pure UPM installation the
> `Check for Updates` menu is hidden entirely. Package Manager shows no update prompt for Git URL packages: to
> upgrade, remove the old package and re-add it with the same URL (the `latest` branch name is permanently
> fixed, so no per-release edits are needed; to pin an older release, use a Release tag such as
> `?path=Assets/Runestone/AesirArchitecture#v0.40.0`).
>
> **The Runestone folder can be freely moved anywhere inside the project**: the `AesirPathLookup.asset` anchor
> asset at each package root shows the way (same mechanism as Odin Inspector's counterpart — the .meta GUID
> survives folder moves, and the path locator resolves the new location by GUID). The in-package updater, the
> Getting Started window and the sample-scene build filter all follow the moved installation. The anchor asset
> is an internal file — do not delete it. Note that the updater always imports back to the default location
> `Assets/Runestone` (inherent to how unitypackages work); if you have moved Runestone, clean up the old copy
> yourself.

## Quick Start

### 1. Define a Context

```csharp
using Runestone.AesirArchitecture;

// [InternalContext]: marks the Context as framework-internal so it does not show up in
// user-workflow Context selectors (e.g. the AesirModules Binder "Context Type" dropdown skips marked types).
// Business projects usually do NOT add this attribute; it is for sample / test Contexts.
public class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure()
    {
        // Lesson 1: register by concrete class (no interface abstraction)
        RegisterModel(new CounterModel());
    }
}
```

### 2. Define a Model

```csharp
using System;
using UnityEngine;
using Runestone.AesirArchitecture;

[Serializable]
public sealed class CounterModel : AbstractModel
{
    // Private field + read-only property exposing the writable ObservableValue
    // (Quick-tier Presenters may modify it directly — without the encapsulation regression of a public field)
    [SerializeField] ObservableValue<int> count = new ObservableValue<int>(0);

    public ObservableValue<int> Count => count;
}
```

### 3. Define a Passive View (AesirMonoBehaviour)

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;
using Runestone.AesirArchitecture;

public class CounterPanel : AesirMonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;

    CounterPresenter _presenter;

    public event Action IncreaseClicked;

    void Awake() => _presenter = new CounterPresenter(this);
    void OnDestroy() => _presenter.Dispose();

    void OnEnable() => increaseButton.onClick.AddListener(RaiseIncreaseClicked);
    void OnDisable() => increaseButton.onClick.RemoveListener(RaiseIncreaseClicked);
    void RaiseIncreaseClicked() => IncreaseClicked?.Invoke();

    // Mechanical display assignment only — never touches the Model
    public void SetCount(int count) => countText.text = count.ToString();
}
```

### 4. Define a Presenter (plain C#)

```csharp
using Runestone.AesirArchitecture;

public sealed class CounterPresenter : IPresenter<CounterContext>
{
    readonly CounterPanel _view;
    readonly CounterModel _model;
    AutoRemoveListenerHandle _countHandle;

    public CounterPresenter(CounterPanel view)
    {
        _view = view;
        // Cache the model to avoid a dictionary lookup every call
        _model = this.GetModel<CounterModel>();
        // Subscribe to Model changes; the handle is disposed in Dispose()
        _countHandle = _model.Count.AddListener(OnCountChanged);
        _view.IncreaseClicked += OnIncreaseClicked;
        // Sync the initial value so the UI does not show stale text
        OnCountChanged(_model.Count.Value);
    }

    void OnCountChanged(int count) => _view.SetCount(count);

    // Quick-tier style: the Presenter modifies the ObservableValue directly
    void OnIncreaseClicked() => _model.Count.Value++;

    public void Dispose()
    {
        _countHandle.Dispose();
        _view.IncreaseClicked -= OnIncreaseClicked;
    }
}
```

Attach the four scripts to scene objects and press Play. See the `Counter-Mvp-Quick` sample for the full
version (default mode). The MVC alternative is `Counter-Mvc-Quick` (`MonoViewController<T>` doubles as View and
Controller — one script fewer).

> **Three-tier progressive path** (Model exposure narrows tier by tier, write paths converge tier by tier;
> start at Quick and upgrade only when a trigger fires; file counts are script counts):
> - **Lesson 1 (Quick tier, default)**: MVP ~4 scripts / MVC ~3 scripts. Context + Model (writable ObservableValue
>   behind a read-only property) + passive View + plain C# Presenter (`IPresenter<T>` subscribes to the Model and
>   pushes), see `Counter-Mvp-Quick` sample; MVC uses a `MonoViewController<T>` panel (View doubles as Controller,
>   writes directly), see `Counter-Mvc-Quick` sample;
> - **Lesson 2 (Standard tier, MVP ~5 scripts / MVC ~4 scripts)**: Model narrowed to read-only interface exposure +
>   write methods; MVP Views implement an `IXxxView` contract while the Presenter calls write methods directly and
>   reads the Model; MVC Views split into `MonoView`, separated from the Controller instance while sharing the same
>   Model (write methods called directly, no Command), see `Counter-Mvp-Standard` / `Counter-Mvc-Standard` samples;
> - **Lesson 3 (Strict tier, ~10–11 scripts)**: Model registered by interface; writes go through Commands issued via
>   Context, processed reads go through Query, Views hold Presenters / Controllers via narrow business interfaces,
>   see `Counter-Mvp-Strict` / `Counter-Mvc-Strict` samples.
>   MVC and MVP strict tiers are structurally symmetrical — the Model exposure is identical at each tier; the only
>   difference is the refresh path: MVC Views subscribe to the Model themselves, MVP Views are passive and refreshed
>   by the Presenter.

### Going further: Standard and Strict tiers

The example below shows the MVC side (the MVP side is structurally identical — the View is passive and the Presenter
subscribes to the Model and pushes updates; from the Standard tier the View is exposed as an `IXxxView` contract,
see `Counter-Mvp-Standard` / `Counter-Mvp-Strict`). From the Standard tier onward the Model narrows to **read-only
exposure + write methods** (View splits into `MonoView<T>`, separated from the Controller); the Strict tier
additionally **registers by interface**, routes writes through **Commands** and processed reads through **Queries**:

```csharp
public interface ICounterModel : IModel
{
    IReadOnlyObservableValue<int> Count { get; }
    void Increase();
    void Decrease();
    void Reset();
}

public sealed class CounterModel : AbstractModel, ICounterModel
{
    [SerializeField] ObservableValue<int> count = new ObservableValue<int>(0);

    public IReadOnlyObservableValue<int> Count => count;
    public void Increase() => count.Value++;
    public void Decrease() => count.Value--;
    public void Reset() => count.Value = 0;

    protected override void OnInitialize() { }
}

// Strict tier: register by interface (Register and Get must use the same type argument)
RegisterModel<ICounterModel>(new CounterModel());
```

The Strict-tier View switches to `MonoView<T>` (read-only capability) and holds a plain C# Controller via a
narrow business interface:

```csharp
public class UICounterMvcPanel : MonoView<CounterContext>
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;

    ICounterModel _model;
    CounterController _ctrl;

    void Start()
    {
        _model = this.GetModel<ICounterModel>();
        _model.Count.AddListenerAndInvoke(UpdateCountText)
            .RemoveListenerWhenGameObjectOnDestroyed(gameObject);
        _ctrl = new CounterController();
    }

    void OnEnable() => increaseButton.onClick.AddListener(_ctrl.Increase);
    void OnDisable() => increaseButton.onClick.RemoveListener(_ctrl.Increase);

    public void UpdateCountText(int count) => countText.text = count.ToString();
}
```

### 4. Use a Command

```csharp
// Define a command
public class AddScoreCommand : AbstractCommand
{
    protected override void OnExecute()
    {
        var model = this.GetModel<IScoreModel>();
        model.AddScore(10);
    }
}

// Execute a command
this.ExecuteCommand<AddScoreCommand>();
```

## Samples

> **Aesir Getting Started window** (menu `Tools → Aesir → Getting Started`, since 0.24.0): a navigation hub
> that browses and jumps straight into every sample of both Aesir packages — the overview page shows cards of
> installed packages (with download guidance for missing ones) and package pages list samples grouped by
> teaching order; clicking a sample card selects its folder in the Project window, and samples with a scene
> provide an "Open Scene" button that switches over directly (saving the current scene once beforehand), with
> results reported via a Toast in the bottom-right corner of the window. For not-yet-imported samples of UPM
> (Git URL) / embedded installs, clicking a card shows a guidance Toast, and the "Import Sample" button opens
> a
> confirmation dialog (with the sample description and destination path, cancellable) that imports the sample
> straight into Assets/Samples/ via the Package Manager Sample API and refreshes the list automatically.
> Without
> Odin an IMGUI fallback window is used; with Odin installed the animated Odin window takes over
> automatically.

> The window's UI Toolkit stylesheet organization (design-token layering / BEM naming / micro-interactions)
> was inspired by the open-source project [HinataYoki/YokiFrame](https://github.com/HinataYoki/YokiFrame)
> (MIT,
> credited as a learning source). Only the organization is borrowed — the palette stays with Unity's native
> editor theme (its dark-blue branding is not used), and the UI and implementation are this framework's own,
> not
> a port or copy.

The package provides 16 importable samples (Package Manager → Aesir Architecture → Samples). The counter
family follows a **three-tier progressive** layout, with **MVP as the default mode** and MVC as the alternative;
MVC and MVP mirror each other tier by tier — the Model exposure is identical at each tier; the only difference is
the refresh path (MVC: Views subscribe to the Model; MVP: Views are passive, the Presenter pushes).

### MVP family (View passive, Presenter pushes; default mode)

| Sample                 | Tier                | Model exposure                                                            | Write / read path                                      |
|------------------------|---------------------|---------------------------------------------------------------------------|--------------------------------------------------------|
| `Counter-Mvp-Quick`    | Lesson 1 · Quick    | Concrete-class registration, writable `ObservableValue` modified directly | Presenter writes / reads directly and pushes           |
| `Counter-Mvp-Standard` | Lesson 2 · Standard | Concrete-class registration, read-only exposure + write methods           | Presenter calls write methods / reads Model and pushes |
| `Counter-Mvp-Strict`   | Lesson 3 · Strict   | Interface registration, read-only exposure + write methods                | Command writes / Query pulls and pushes                |

### MVC family (View subscribes itself; alternative)

| Sample                 | Tier                | Model exposure                                                            | Write / read path                                            |
|------------------------|---------------------|---------------------------------------------------------------------------|--------------------------------------------------------------|
| `Counter-Mvc-Quick`    | Lesson 1 · Quick    | Concrete-class registration, writable `ObservableValue` modified directly | View-as-Controller writes / reads directly                   |
| `Counter-Mvc-Standard` | Lesson 2 · Standard | Concrete-class registration, read-only exposure + write methods           | Controller calls write methods / View read-only subscription |
| `Counter-Mvc-Strict`   | Lesson 3 · Strict   | Interface registration, read-only exposure + write methods                | Controller issues Commands / processed reads via Query       |

> **MVP View boundary**: all three MVP Views are plain `MonoBehaviour` (passive views carry no Context
> capability); the Quick tier has no interface abstractions at all (the Presenter holds the concrete panel
> class), from the Standard tier onward the View contract exists as an `IXxxView` interface, and the Strict
> tier
> View additionally holds the Presenter via a narrow business interface (`IXxxPresenter`, lifecycle methods
> only).

### Utility samples

| Sample                      | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Dependency     |
|-----------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|----------------|
| `ObservableValue`           | Custom Drawer demo: how simple and compound serializable types render in the Inspector                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Odin Inspector |
| `ObservableCollections`     | Observable collections: single-track change notifications, mutations and set operations triggered via ContextMenu                                                                                                                                                                                                                                                                                                                                                                                                                                  | None           |
| `Events` (5 samples)        | Event module: KeyPress basics, Filters precise delivery, SOAsset + UnityEvent bridge, Cancellation propagation, Diagnostics API self-built HUD                                                                                                                                                                                                                                                                                                                                                                                                     | None           |
| `MiniEvent`                 | Parameterless / single-parameter event usage; multi-parameter payloads are best wrapped in a struct as a single-parameter event                                                                                                                                                                                                                                                                                                                                                                                                                    | None           |
| `AesirTimer`                | Timer usage: six shapes — `Countdown` delay and cooldown, `NextFrame`, `Every` finite/infinite repeats, `Stopwatch`, `Interval`, `Frequency`, plus `Pause` / `Resume` / `Restart` / `Cancel`; the on-screen panel only reads `Remaining` / `Progress` / `RemainingExecutions` to draw progress bars (no driving code), plus a pure C# cooldown model that is not a MonoBehaviour; actions are triggered by buttons in a custom Inspector (`ContextMenu` calls the same methods), and the runtime panel and the Inspector share one row data source | None           |
| `RuntimeInitializeLoadType` | Firing-order demo of the five initialization phases (SubsystemRegistration / AfterAssembliesLoaded / BeforeSplashScreen / BeforeSceneLoad / AfterSceneLoad); its settings window is not in the menu — open it from the "初始化时机设置" button on this sample's card in `Tools → Aesir → Getting Started`                                                                                                                                                                                                                                          | None           |

> **PlaneWar is not part of the package**: the complete vertical-shooter game case has moved out to the host
> project's `Assets/PlaneWar/` (visible in the source repository only — not shipped with the package, not in
> the
> sample list or the Getting Started window). See `Assets/PlaneWar/README.md` in the repository root.

## Timers (AesirTimer / AbstractTimer)

Timers are a built-in **functional module** (alongside Observable / Event / Locator), letting pure-C# Model /
Service / Command code delay, cooldown and fire on a cadence without MonoBehaviour or coroutines. The single
entry point is the static factory `AesirTimer`; returned instances derive from the abstract base
`AbstractTimer`. Hold a reference to query progress, cancel or restart — or drop it (instances auto-dequeue on
expiry, no leak).

**Six shapes** (`AesirTimer` factory → concrete class):

| Factory                                      | Concrete class   | Purpose                                                               |
|----------------------------------------------|------------------|-----------------------------------------------------------------------|
| `Countdown(seconds, cb, unscaled)`           | `CountdownTimer` | One-shot countdown (delay / cooldown)                                 |
| `NextFrame(cb)`                              | `NextFrameTimer` | Fire once on the next settle pass                                     |
| `Every(interval, cb, repeatCount, unscaled)` | `RepeatingTimer` | Repeat at a fixed interval, finite or infinite                        |
| `Interval(total, interval, cb, unscaled)`    | `IntervalTimer`  | Fire every fixed interval within a total span (e.g. every 1s for 10s) |
| `Frequency(ticksPerSecond, cb, unscaled)`    | `FrequencyTimer` | Fire N times per second                                               |
| `Stopwatch(unscaled)`                        | `StopwatchTimer` | Count up from zero to measure elapsed time, read `Elapsed`            |

**Architecture**: `AbstractTimer` fixes the scheduling engine with the template-method pattern (registry /
PlayerLoop injection / two-phase settling / statistics) and delegates "how to advance, when due" to six
single-purpose concrete classes (OCP / SRP). Shared behaviour lives on `AbstractTimer`: `Duration` /
`Remaining` / `Progress` / `RemainingExecutions` queries and `Pause` / `Resume` / `Restart` / `Cancel` /
`Dispose` control; the `unscaled` time source ignores `Time.timeScale`. Settling reuses `AesirPlayerLoop`
(`BeforeUpdate` + `order: int.MinValue`), same-pass expiries fire strictly in creation order, and hitches
never trigger catch-up. The `Tools → Aesir → Architecture → Timer Debugger` window shows live snapshots.

> The **abstract-base + concrete-timer layering** was inspired by the open-source
> project [adammyhre/Unity-Improved-Timers](https://github.com/adammyhre/Unity-Improved-Timers) (credited as a
> learning source). The concrete shapes, settling semantics and debug tooling are this framework's own
> implementation, not a port or copy of that project.

## Observable Collections (a lean built-in subset of ObservableCollections)

> The collection type names
> reference [Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections) (MIT) so
> upstream
> documentation stays easy to compare against. This module is a **high-frequency subset** of upstream (a lean,
> indie-game-oriented scope), not a full port; the change notification is this project's own convention (a
> single-track event, **not aligned with upstream semantics**). Full details live in [
> `Documentation~/observable-collections.md`](Documentation~/observable-collections.md).

**Collection family**: `ObservableList<T>`, `ObservableDictionary<TKey, TValue>`, `ObservableHashSet<T>` — all
implementing `IObservableCollection<T>` (`AddListener` / `RemoveListener`). For queues and other collection
shapes, use the upstream [Cysharp.ObservableCollections](https://github.com/Cysharp/ObservableCollections)
directly.

**Single-track change notification**:

```csharp
// One change event (carried by MiniEvent — zero allocation on Invoke; the payload is a plain readonly struct you can store anywhere)
var handle = list.AddListener(e =>
{
    switch (e.Action)
    {
        case NotifyCollectionChangedAction.Add:     // e.NewItem / e.NewStartingIndex
        case NotifyCollectionChangedAction.Replace: // e.NewItem + e.OldItem (the old value)
        case NotifyCollectionChangedAction.Reset:   // Clear / Sort / Reverse — treat as "rebuild the view"
            break;
    }
});
handle.Dispose(); // or bind to the Unity lifecycle for auto-removal
list.AddListener(OnChanged).RemoveListenerWhenGameObjectOnDisable(this);
```

**Notification semantics**: no-ops stay silent (same-value assignment / removing a missing item / clearing an
empty collection); range operations notify per item; dictionary value updates surface as Replace (old value in
OldItem); `Move` is a single Move event.

**Optional enhancement**: with Odin Inspector installed, collection fields show an inline summary in the
Inspector (element count / listener count / element preview). Without Odin the panel is excluded from
compilation and the plain-code API keeps working.

**Heavy needs go upstream**: synchronized views and filters, R3 reactive integration, ring buffers / stacks /
alternate index list, `INotifyCollectionChanged` (WPF-style) binding, writable views —
use [Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections) directly (the two are
not meant to be mixed).

**Coexists with upstream**: assembly, UPM package name and namespace are fully isolated on three layers, so
both libraries can be installed in the same project (assembly `ObservableCollections` vs
`Runestone.AesirArchitecture`); when a single source file `using`s both namespaces and references a same-named
type bare (the three collections and related interfaces), CS0104 occurs — resolve with a using alias or full
qualification. See "Coexisting with upstream" in `Documentation~/observable-collections.md`.

## Event Module (EventModule) {#event-moduleeventmodule}

A Script-subscription event system under `Runtime/Modules/Event/`, namespace `Runestone.AesirArchitecture`:

- `AddListener<T>` registers a delegate and returns an `AutoRemoveListenerHandle`; `Dispose` / `using`
  unsubscribes precisely. Four priority tiers are kept sorted at registration time.
- Dispatch iterates a registry snapshot and supports cross-instance reentrancy; re-publishing the same
  argument instance is rejected (fail-fast).
- `AesirEventArgs.WithFilter` declares subscriber filters; `Cancel` stops High/Medium propagation while
  `First` / `Last` still run.
- `AesirEventArgsSO` + `UnityEventOnAesirEvent` enable Inspector assetization and zero-code bridging.
- Public diagnostics `AesirEventDiagnostics` exposes subscription and trace snapshots; there are no built-in
  windows — build your own HUD on the API.
- `InvokeEvent` no longer drops events silently when the module is absent: it logs one error per event type
  per "missing-module period". Application shutdown and scene unload are silent (no log, no exception);
  logging resumes after the unload completes.

See [Documentation~/event-module.md](./Documentation~/event-module.md) for details.

## Architecture Overview

```
┌─────────────────────────────────────────────────┐
│               AbstractContext<T>                 │
│     (Generic static singleton + Domain Reset)    │
│                                                  │
│  ┌──────────┐  ┌──────────┐                    │
│  │  Models  │  │ Services │                    │
│  │          │  │          │                    │
│  └──────────┘  └──────────┘                    │
│  ┌──────────────────────────────────────────────┐│
│  │       GenericLocator<T> (type locator)       ││
│  └──────────────────────────────────────────────┘│
└──────────────────┬──────────────────────────────┘
                   │ Capability interface composition
     ┌─────────────┼─────────────┐
     ▼             ▼             ▼
┌─────────┐ ┌───────────┐ ┌────────────┐
│  IView  │ │IController│ │ IPresenter │
│         │ │  (MVC)    │ │   (MVP)    │
└─────────┘ └───────────┘ └────────────┘
     │             │             │
     ▼             ▼             ▼
┌──────────────────────────────────────┐
│  MonoView<T> / MonoViewController<T>  │
│  AesirView<T> / AesirViewController<T>│
│  (Odin-enhanced; use Mono* without Odin)│
│        (MonoBehaviour adapter layer)   │
└──────────────────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────┐
│     AesirPlayerLoop       │
│  (Native PlayerLoop injection)        │
└──────────────────────────────────────┘
```

### Capability Matrix

| Module          | GetModel | GetService | ExecuteCommand | ExecuteQuery | Initialize | Dispose |
|-----------------|:--------:|:----------:|:--------------:|:------------:|:----------:|:-------:|
| **IModel**      |    ✓    |            |                |              |     ✓     |   ✓    |
| **IService**    |    ✓    |     ✓     |                |              |     ✓     |   ✓    |
| **IView**       |    ✓    |     ✓     |                |              |            |         |
| **IController** |    ✓    |     ✓     |       ✓       |      ✓      |            |         |
| **IPresenter**  |    ✓    |     ✓     |       ✓       |      ✓      |            |   ✓    |

## Project Structure

```
cn.runestone.aesir.architecture/
├── package.json
├── AesirPathLookup.asset             # Install-location anchor asset (Runestone can be moved anywhere; do not delete)
├── README.md                       # Chinese
├── README_EN.md                    # This file
├── Documentation~/                 # Usage docs (trailing '~': invisible to the AssetDatabase, not shipped in the unitypackage)
│   └── observable-collections.md   # Observable collections: semantics and upstream differences
├── TuanjieCowork~/                # AI skills entry point (invisible to the AssetDatabase, not in the unitypackage)
│   └── README.md                  # Skills now live in the repo-root extension .codely-cli/extensions/RunestoneGameStudio/ — how to download & install
├── CHANGELOG.md
├── LICENSE.md
├── Runtime/
│   ├── Runestone.AesirArchitecture.asmdef
│   ├── Core/                      # Core: Context + MVC/MVP architecture
│   │   ├── Component/             # MonoBehaviour adapter layer
│   │   │   ├── View/              # AesirView, MonoView
│   │   │   └── ViewController/    # AesirViewController, MonoViewController
│   │   └── Engine/                # Pure C# core (no MonoBehaviour dependency)
│   │       ├── Capabilities/      # ICan* interfaces + CapabilityExtensions
│   │       ├── Context/           # IContext, AbstractContext<T>
│   │       └── Modules/          # Architecture role modules: IModel, IService, IView, IController, IPresenter + Abstract bases
│   │           ├── Interfaces/
│   │           └── Abstracts/
│   ├── Modules/                   # Built-in feature modules (standalone tools, usable without the MVC core)
│   │   ├── Event/                 # MiniEvent zero-alloc events (Invoke path) + auto-remove triggers
│   │   ├── CustomLifecycle/       # MonoLifecycleProxy lifecycle proxy
│   │   ├── Locator/               # GenericLocator type-keyed locator
│   │   ├── Observable/            # ObservableValue + observable collections (three collections / single-track change notification)
│   │   └── Utilities/             # PlayerLoopUtility
│   ├── Common/                    # Framework infrastructure
│   │   ├── AesirArchitecture.cs   # Framework MonoBehaviour singleton entry
│   │   ├── AesirMonoBehaviour.cs  # Odin-adapted base class
│   │   ├── AesirScriptableObject.cs
│   │   ├── AesirArchitectureDebug.cs
│   │   ├── AesirPlayerLoop.cs  # PlayerLoop injection
│   │   ├── AssemblyInfo.cs
│   │   └── ResetStaticsAssistant.cs
├── Editor/
│   ├── Runestone.AesirArchitecture.Editor.asmdef
│   ├── Common/
│   │   ├── EnsureAesirArchitectureDefine.cs  # Compile symbol management
│   │   ├── AesirSamplesBuildFilter.cs       # Sample-scene build filter hook
│   │   ├── AesirPathLookup.cs               # Install-location anchor asset type
│   │   ├── AesirPathLookupAssetEditor.cs    # Anchor asset inspector (anti-delete notice)
│   │   └── AesirAssetPaths.cs               # Install-root locator: default root → anchor GUID → type search
│   ├── Utilities/
│   │   └── ScriptingSymbolEditorUtility.cs   # Scripting define symbol tool (Utilities convention: Editor-only tools end with EditorUtility)
│   ├── MenuItems/
│   │   └── QuickCreateSOMenuItem.cs          # Context-menu quick SO creation (yields to Aesir Inspector when present)
│   ├── GetStarted/                           # Getting Started window (Tools → Aesir → Getting Started)
│   │   ├── AesirGetStartedService.cs          # Data layer: package discovery, sample list parsing & grouping, scene opening, UPM sample import
│   │   └── AesirGetStartedWindow.cs           # IMGUI fallback window (routes to the Odin window when Odin is installed)
│   ├── UpdateChecker/                        # In-package updater (Tools → Aesir → Check for Updates)
│   │   ├── AesirUpdateService.cs             # Data layer: install scanning, multi-source version check, manifest diff, changelog parsing, update execution
│   │   ├── AesirUpdateController.cs          # Sole orchestration source (confirmation dialogs, busy gating, progress callbacks, shared by both windows)
│   │   └── AesirUpdateWindow.cs              # Updater window (IMGUI fallback; menu entry, routes to the Odin window when Odin is installed)
│   └── OdinInspector/            # Odin Inspector integration (optional)
│       ├── Runestone.AesirArchitecture.Editor.OdinInspector.asmdef
│       ├── AttributeProcessors/
│       │   ├── AesirArchitectureAttributeProcessor.cs
│       │   ├── RemoveListenerOnSceneUnloadedTriggerAttributeProcessor.cs
│       │   └── ObservableValueAttributeProcessor.cs
│       ├── GetStarted/
│       │   └── AesirGetStartedWindowOdin.cs  # Getting Started window (Odin-based UI)
│       └── UpdateChecker/
│           └── AesirUpdateWindowOdin.cs      # Updater window (Odin-based UI)
├── Tests/ (moved to repo root Assets/Tests/AesirArchitecture/)
│   ├── Runtime/
│   │   └── Runestone.AesirArchitecture.Tests.asmdef
│   └── Editor/
│       └── Runestone.AesirArchitecture.Tests.Editor.asmdef
├── Samples/ (moved to repo root Assets/Samples/AesirArchitecture/; only Samples~ mirror remains in package)
│   ├── Counter-Mvc-Quick/         # MVC-1 quick tier (MVC alternative; MonoViewController writes writable ObservableValue directly, lesson 1)
│   ├── Counter-Mvc-Standard/      # MVC-2 standard tier (read-only exposure + write methods, View/Controller separated sharing Model, lesson 2)
│   ├── Counter-Mvc-Strict/        # MVC-3 strict tier (interface registration + Command writes + Query processed reads, lesson 3)
│   ├── Counter-Mvp-Quick/         # MVP-1 quick tier (default mode; Presenter writes writable ObservableValue directly, lesson 1)
│   ├── Counter-Mvp-Standard/      # MVP-2 standard tier (read-only exposure + write methods, Presenter calls write methods directly, lesson 2)
│   ├── Counter-Mvp-Strict/        # MVP-3 strict tier (Command writes + Query reads, View holds Presenter via narrow interface, lesson 3)
│   ├── ObservableValue/           # ObservableValue Inspector demo (Odin Inspector)
│   ├── ObservableCollections/     # Observable collections (List / Dictionary / HashSet) usage examples
│   ├── MiniEvent/                 # MiniEvent usage examples
│   └── RuntimeInitializeLoadType/ # RuntimeInitializeLoadType phase-reset demo (Editor-only tool, opened from the Getting Started sample card button)
├── Samples~/                      # Sample source mirror (import on demand via Package Manager after Git URL install; excluded from builds)
└── Third Party Notices.md          # Third-party license notices
```

> **Note**: the two `Modules/` folders in the tree mean different things — `Runtime/Core/Engine/Modules/`
> holds the **architecture role modules** (role interfaces such as IModel / IView / IController plus their
> abstract bases — "who you are" in the architecture), while `Runtime/Modules/` holds the **built-in feature
> modules** (standalone tools such as MiniEvent and ObservableValue — "what you use"; not bound to the MVC
> core,
> usable on their own).

## Design Boundaries

> The framework stays minimal: low-probability issues, or issues caused by discouraged coding patterns, are
> prevented up front by the conventions in this section — not by defensive runtime code.

### Not Provided

- **Event bus / EventChannel** — Cross-module communication uses GetModel + ObservableValue subscriptions, or
  direct MiniEvent references
- **Multiple Context instances** — `AbstractContext<T>` is a CRTP generic singleton, one instance per concrete
  context type; model multi-save / multi-room scenarios at the business layer
- **Command/Query pooling, async, queues, Undo/Redo** — `ExecuteCommand` / `ExecuteQuery` stay synchronous and
  uncached; wrap at the business layer for allocation-sensitive hot paths
- **Delayed execution for pure C# layers** — the framework deliberately ships **no** frame-level scheduler.
  When a pure C# class needs per-frame callbacks use `MonoLifecycleProxy` (`ICustomUpdate` /
  `ICustomFixedUpdate` / `ICustomLateUpdate` — no scene object, the DDOL host is created for you); when it
  needs a coroutine, put the driver on a GameObject. Both are Unity-native mental models, so a third
  scheduling API is unnecessary
- **View lifecycle scaffolding** — The View layer stays thin; panel lifecycle is handled by UIModule in Aesir
  Modules
- **Full observable-collection suite** — a **high-frequency subset**
  of [Cysharp.ObservableCollections](https://github.com/Cysharp/ObservableCollections) (MIT, see
  `Third Party Notices.md`) ships in-package: three collections (List / Dictionary / HashSet) with a
  single-track change notification. Queues and other collection shapes, synchronized views with filters, R3
  reactive extensions, ring buffers / stacks / alternate index list, the `INotifyCollectionChanged` binding
  layer and writable views are **not** provided — use the upstream library for those (the two are not meant to
  be mixed; see `Documentation~/observable-collections.md`)
- **Thread safety** — All framework types are main-thread only; dispatch back to the main thread before
  touching the framework from async code (e.g. `Task.Run`)

### Coding Conventions (violations fail fast; the framework does not compensate)

| Convention                                                                                   | Consequence of violation                                                                                                                                                                                                                                                                                                          |
|----------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Listener callbacks must not throw                                                            | Exceptions propagate and interrupt subsequent callbacks of the same event (native C# event semantics); Unity logs the error                                                                                                                                                                                                       |
| Never access `Instance` inside `Configure()` or module initialization                        | A second context instance is created recursively (the singleton is not published yet)                                                                                                                                                                                                                                             |
| `Register` and `Get` must use the same type argument                                         | Exact-key matching: querying an interface-keyed registration by implementation type returns null / throws not-registered (with near-miss hint)                                                                                                                                                                                    |
| Registration happens only in `Configure()`; no external assembly or runtime replacement     | `RegisterModel` / `RegisterService` are protected; change runtime state via Model's observable values; isolate tests with `Dispose()` then re-access `Instance`                                                                                                                                                                        |
| Call `AesirPlayerLoop.EnsureInjected()` once after a third-party SDK rewrites the PlayerLoop | BeforeUpdate / AfterUpdate hooks silently stop firing (`Register` self-heals on callback registration)                                                                                                                                                                                                                            |
| **Write-discipline tiers**                                                                   | Quick tier: direct writes to the writable ObservableValue are legal; Standard tier: Model narrowed to read-only interface + write methods (Controller calls write methods directly); Strict tier: writes must go through Command + interface registration; Services may write directly. Recommended: start from the Standard tier |

## Design Principles

1. **Unity-native first** — Use Unity engine capabilities (PlayerLoop, ScriptableObject, Editor API) rather
   than building a parallel system
2. **Domain Reload compatible (iron rule)** — Static variables must be explicitly reset; no residue across
   Play Mode entry/exit
3. **Low MonoBehaviour dependency** — Core framework is pure C#; MonoBehaviour is only the adapter layer
4. **Progressive** — Use lightly in small projects, scale up gradually for large projects; no forced full
   adoption
5. **SO and pure code dual channels (planned)** — Each SO capability has a pure C# alternative
6. **Tuanjie Engine first** — Tuanjie is a first-class citizen
7. **Inspector austerity (AI-first)** — Odin enhances debuggability; core configuration lives in code and
   asset files (AI-readable, versionable); the Inspector is a debugging aid, not a configuration surface —
   non-essential content stays off the panel
8. **Odin three iron rules** — The core architecture loop never depends on Odin (Context registration →
   initialization → Command/Query → ObservableValue notification runs fully without Odin);
   experience-optimizing tools (e.g. the Context Debugger) may use Odin; presentation and logic stay separate
   (ObservableValue is the canonical example: logic runs without Odin, Inspector presentation is enhanced by
   an Odin AttributeProcessor)

## Roadmap

- [x] Core MVC / MVP layering (MVP default / MVC alternative)
- [x] MVVM evaluated — intentionally not adopted for now (2026-11-16;
  see [Mode Selection Decisions](https://cnb.cool/runestone-game/AesirFramework/-/blob/main/.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md)
  for rationale and re-evaluation triggers)
- [x] Native PlayerLoop lifecycle injection
- [x] Command pattern (sync)
- [x] Query pattern (CQRS read)
- [x] `ObservableValue` reactive property
- [x] `GenericLocator` generic locator
- [x] `AbstractSubmodule` unified submodule lifecycle
- [x] Runtime error logging (replacing pre-flight validation)
- [x] Engine layer decoupled from Component layer (pure C#)
- [x] Domain Reload safety
- [x] Observable collection family (lean built-in subset of ObservableCollections: three collections / inline
  Odin panel)
- [x] In-package updater (Aesir Updater)
- [ ] ScriptableObject visualization config layer
- [ ] Editor toolchain (SO Inspector / MVP scaffold / module visualization)
- [ ] RuntimeSet

## License

[MIT](./LICENSE.md)

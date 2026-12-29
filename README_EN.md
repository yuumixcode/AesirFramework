# AesirFramework · Aesir Series Unity Packages

> A progressive MVC / MVP architecture and UI framework collection for Tuanjie Engine / Unity. Each sub-package can be installed separately via Git URL and used on demand.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![Tuanjie](https://img.shields.io/badge/Tuanjie-2022.3%2B-blueviolet.svg)](#)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](./CONTRIBUTING.md)
[![Code of Conduct](https://img.shields.io/badge/Contributor%20Covenant-2.1-4baaaa.svg)](./CODE_OF_CONDUCT.md)
[![中文](https://img.shields.io/badge/README-中文-red.svg)](./README.md)

> 🏠 **Primary repository**: [GitHub](https://github.com/yuumixcode/AesirFramework) (source of commits, PRs, tags, and pipelines; the community entry) · [CNB](https://cnb.cool/runestone-game/AesirFramework) is the mainland-China download repository (direct access, synced automatically by GitHub CI). Please file Issues / PRs on GitHub.

---

## ✨ Two Sub-Packages, Independently Installable

> **Key point: all sub-packages are published from the same Git repository.** Aesir Modules **depends on** Aesir Architecture; both can be installed standalone.

| Sub-Package | Purpose | Package ID | Version |
|---|---|---|---|
| **Aesir Architecture** | Progressive MVC / MVP architecture (capability composition, Command/Query, PlayerLoop lifecycle, reactive properties, event module) | `cn.runestone.aesir.architecture` | `0.39.1` |
| **Aesir Modules** | UI framework (single facade + multiple registries, preset and custom integer Canvas layers, panel lifecycle, Canvas-root windows with masks) + audio management + scene management tools + script documentation generator (requires Odin) | `cn.runestone.aesir.modules` | `0.39.1` |

> 📝 **Namespaces**: All sub-packages use `Runestone.*` namespaces (brand: "Runestone" / 符文石).

---

## 🏛️ Aesir Architecture (RAA) — Architecture Framework

**RAA is a progressive MVC / MVP architecture built on a "Unity-native-first" philosophy.** It does not build a parallel system to the engine; instead it deeply integrates with Unity's PlayerLoop, ScriptableObject, and Editor API — staying lightweight while providing clear layering for small to medium-large projects. The framework defaults to **MVP** (MVP Quick for AI coding: passive View + plain C# Presenter) and `IPresenter` is the recommended entry point; `IController` (MVC) is the alternative (hand-written or pure pass-through panels) — MVP and MVC are exactly the patterns taught by Unity's official best practices ([official tutorial](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)). **MVVM is intentionally not provided for now**: its core increment is a data-binding engine, which conflicts with the framework's lightweight, Unity-native-first positioning, and `ObservableValue<T>` already covers state notification — this is an evaluated architecture decision; see [Mode Selection Decisions](./.codely-cli/extensions/RunestoneGameStudio/skills/aesir-decisions/references/mode-decisions.md) for the full rationale and re-evaluation triggers.

### Architecture Roles & Capability Interfaces

The framework uses **capability interface composition** — each role exposes only what it needs by combining fine-grained capability interfaces, instead of inheriting a monolithic base interface:

| Role | Interface | Capabilities | Responsibility |
|------|-----------|--------------|----------------|
| **Model** | `IModel` → `AbstractModel` | GetModel | Data layer; holds `ObservableValue<T>`, modifications only via write methods |
| **Service** | `IService` → `AbstractService` | GetModel, GetService | Cross-module coordination; may write Models directly, cannot execute Command/Query |
| **View** | `IView` | GetModel, GetService (read-only) | Presentation; under MVC subscribes to Model notifications, under MVP (default) it is a passive View |
| **Controller** | `IController` | GetModel, GetService, **ExecuteCommand**, **ExecuteQuery** | MVC entry point (MVC alternative) |
| **Presenter** | `IPresenter` | All Controller + IDisposable | MVP pattern (default, AI coding default); mediates Model ↔ View, View is passive |
| **Command** | `ICommand` → `AbstractCommand` | Execute() | Write operations (synchronous, no return value) |
| **Query** | `IQuery<TResult>` | Execute() → TResult | Read operations (no side effects), CQRS-style |

`AbstractContext<T>` (CRTP generic static singleton) is the architecture root: subclasses register Models/Services in `Configure()`; the first access to `Instance` triggers initialization (Models then Services in registration order); unregistered types throw descriptive exceptions instead of returning null.

### The Three-Tier Progressive Path (Core Design)

RAA's most distinctive feature is **tiered progression** — from the minimal concept set to a fully decoupled strict layering, one core increment per tier. MVC and MVP each have three tiers that mirror each other lesson by lesson:

| Tier | Model exposure | MVC (View self-subscribes) | MVP (View passive, Presenter pushes) |
|------|---------------|----------------------------|--------------------------------------|
| **Lesson 1 · Quick** | Concrete-class registration, writable `ObservableValue` | `MonoViewController<T>` writes directly | Presenter writes directly and pushes |
| **Lesson 2 · Standard** | Read-only exposure + write methods | Controller calls write methods | Presenter calls write methods |
| **Lesson 3 · Strict** | Interface registration + read-only + write methods | Command writes + Query processed reads | Command writes + Query reads |

Start at the Quick tier (direct writes are legal, great for prototypes); move to the Standard tier (read-only exposure + write methods) when modification entry points need encapsulating; move to the Strict tier when full read/write decoupling or runtime implementation replacement is needed. At the Strict tier, Views hold Controllers/Presenters via **narrow business interfaces** (framework capabilities like `ExecuteCommand` are unreachable at the type level) — read/write separation is enforced by the type system. The package ships 6 counter samples + five advanced samples (ObservableValue / ObservableCollections / MiniEvent / AesirTimer / RuntimeInitializeLoadType), importable lesson by lesson (start from Counter-Mvp-Quick if this is your first contact; MVC alternative from Counter-Mvc-Quick); a complete game case lives outside the package at `Assets/PlaneWar/` (vertical shooter, playable inside the host project).

### Core Mechanics at a Glance

- **`ObservableValue<T>` reactive property** — Models hold writable instances; Views subscribe read-only via `IReadOnlyObservableValue<T>`; `AddListenerAndInvoke` synchronizes the initial value on subscription
- **Observable collection family** — `ObservableList<T>` / `ObservableDictionary<TKey,TValue>` / `ObservableHashSet<T>` expose a single-track change notification API: `AddListener(Action<CollectionChangedEventArgs<T>>)` covering Add / Remove / Replace / Move / Reset semantics (no notification on no-op writes, per-item notification for batch operations, Sort / Reverse / Clear collapse to Reset); queues and other collection shapes are covered by the upstream library
- **`MiniEvent` / `MiniEvent<T>`** — Zero-allocation lightweight events (direct multicast invocation, native C# fail-fast semantics); returns `AutoRemoveListenerHandle` for automatic cleanup, with auto-unsubscribe on GameObject destroy / scene unload
- **Native PlayerLoop lifecycle** — `AesirPlayerLoop` injects `BeforeUpdate` / `AfterUpdate` frame callbacks without MonoBehaviour; `EnsureInjected()` self-heals after third-party SDKs rewrite the PlayerLoop
- **Explicit DDOL decision** — Root singletons expose a serialized `dontDestroyOnLoad` field governing both pre-placed and runtime-created instances (persistent by default; when disabled the instance dies with its scene — Inspector warning + runtime reminder, additive multi-scene loading is up to you)
- **Domain Reload safety (iron rule)** — All statics explicitly reset (RIOLM inside non-generic classes / `ResetStaticsAssistant` for generic ones); no residue across Play Mode re-entry
- **Pure C# core + MonoBehaviour adapters** — The Engine layer has zero MonoBehaviour dependencies; `MonoView<T>` / `MonoViewController<T>` etc. serve as adapters; Odin is an optional enhancement, never a runtime prerequisite

### Design Philosophy

1. **Unity-native first** — Use engine capabilities (PlayerLoop / SO / Editor API); no parallel homegrown systems
2. **Minimal boundaries** — No event bus, no multi-Context instances, no Command pooling / async / Undo; low-probability issues are prevented up front via documented conventions and edit-time hints (InfoBox), not runtime defensive code
3. **Presentation/logic separation** — Inspector presentation is injected mainly via Odin AttributeProcessors; runtime assemblies carry only a few styling attributes gated by `#if ODIN_INSPECTOR` (e.g. `SceneModule`'s `[DetailedInfoBox]` / `[LabelText]`), leaving zero residue when Odin is absent

---

### Event Module (EventModule)

A Script-subscription event system: `AddListener<T>(subscriber, callback)` registers a delegate returning an `AutoRemoveListenerHandle` for precise unbinding, with stable sorting across 4 priority levels and reflection-free direct delegate calls; supports cancellation propagation, subscriber filters, dead-reference cleanup, SO-asset publishing, a public diagnostics API (`AesirEventDiagnostics`). The Event Log / Monitor / Tester editor windows were removed; see [`AesirArchitecture/Documentation~/event-module.md`](./Assets/Runestone/AesirArchitecture/Documentation~/event-module.md) for details.

## 🧱 Aesir Modules (RAM) — Functional Module Package

**RAM is the functional module collection built on top of Architecture**, currently providing a UI framework, an audio module, a scene module, a save module, and a script documentation generator (requires Odin).

### UI Framework

- **`UIModule` (single-facade singleton with multiple registries, no sub-manager hierarchy)** — Static shortcut API: `UIModule.Show<T>()` / `Hide<T>()` / `Get<T>()` / `Prewarm<T>()` / `RegisterPrefab<T>()`; panel state machine: active → deactivated cache → destroyed
- **`UIRoot` preset and custom Canvas layers** — One-click construction of Background / Normal / Popup / Top layered Canvases + UICamera + EventSystem; panel layers use integer sortingOrder values, and `EnsureLayer` or `Show` creates custom layers automatically; layer Canvas references are serialized and persisted
- **Panel lifecycle** — `IUIPanel` contract `Initialize → Show(payload) → Hide → DestroyPanel`; `AesirBasePanel` offers virtual `OnInit` / `OnShow` / `OnHide` / `OnClose`; `DestroyOnHide` decides whether hiding destroys the panel or caches it for reuse
- **World-space UI Canvas preset** — attach `WorldSpaceUICanvas` to a scene object for a `RenderMode.WorldSpace` root that follows the object / can face the camera (health bars, nameplates, interaction hints); create at runtime via `UIRoot.CreateWorldSpaceCanvas(target)`, configured through a separate chain (`UIRoot.WorldSpaceCanvasConfig`), outside the UIModule registry
- **Pluggable asset loading** — `ResourcesUILoader` by default (Resources folder); implement `IUIAssetLoader` to swap in Addressables or anything else
- **Prewarming** — `Prewarm<T>()` pre-instantiates frame by frame; `PrewarmAll()` spreads out first-open instantiation cost
- **Binder component binding (Odin optional)** — `BinderAssistant` / `BinderTag` auto-bind UI elements to panel scripts
- **Input System adaptation** — A separate assembly automatically swaps in `InputSystemUIInputModule` when the Input System is enabled

### Scene Module & Editor Tools

- **`SceneModule`** — The bootstrap scene is collected by name into a serialized reference / global config SO via the editor `BootstrapSceneHelper`; at runtime it is read by user code to orchestrate startup (no automatic search or loading), plus additive scene load tracking. With `com.unity.addressables` installed, the optional `Runestone.AesirModules.Addressables` assembly self-registers a handler so the same API loads Addressable scenes (without the package they are still rejected through the failure callback)
- **Editor tools** — `SceneManagerWindow` scene management window, `BootstrapSceneHelper` one-click bootstrap scene registration, `SceneAssetWrapper` serializable scene reference

---

## 🕸️ Dependency Graph

```
┌──────────────────────┐
│  Aesir Architecture  │
│  MVC architecture    │
│  (core package)      │
└──────────────────────┘
            ▲
            │ depends on
            │
┌──────────────────────┐
│   Aesir Modules      │
│   UI framework       │
└──────────────────────┘
```

**Key constraints**:

- **Aesir Architecture** — does NOT depend on any Aesir sub-package; can be installed standalone
- **Aesir Modules** — depends on `cn.runestone.aesir.architecture`

---

## 📦 Installation

### Option 1: Evergreen `latest` Branch (Recommended)

In the Unity Package Manager window, click `+` in the top-left → `Add package from git URL...` and paste the corresponding sub-package URL:

| Sub-Package | Git URL (evergreen branch — enter once, updates forever) |
|---|---|
| Aesir Architecture | `https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest` |
| Aesir Modules | `https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest` |
| Aesir Architecture (mainland China) | `https://cnb.cool/runestone-game/AesirFramework.git#AesirArchitecture-latest` |
| Aesir Modules (mainland China) | `https://cnb.cool/runestone-game/AesirFramework.git#AesirModules-latest` |

> **Mainland China acceleration**: GitHub is the primary repository and CNB is the mainland-China download repository — both routes serve identical content; users in mainland China are recommended to use the CNB route (direct access, no proxy needed). Every GitHub Git URL in this document has a CNB equivalent: replace `github.com/yuumixcode` with `cnb.cool/runestone-game`, keeping the branch / tag / `?path=` parameters unchanged (same for Options 3 and 4).
>
> The `latest` branches are rolled forward automatically by CI on every push to `main` via a per-package subtree split (the package content is the branch root), and **the branch names are permanently fixed** — you enter the Git URL once and never need to edit it again. Package Manager shows no update prompt for Git URL packages: **to upgrade, remove the package and re-add it with the same URL** (or delete its entry in `packages-lock.json` and let UPM re-resolve). To pin an older release, use a Release tag instead: `https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.39.1` (swap `path` for the desired package directory; **version tags are immutable once published and kept forever**; a new tag is created only on the first push after a version bump — pin published stable versions).
>
> **Both packages must be added separately**: UPM does not support Git URL dependencies inside a package (official Unity limitation). Adding only Aesir Modules leaves its core assembly uncompilable without Aesir Architecture — you can install Aesir Modules first and add Aesir Architecture later via the menu `Tools → Aesir → Modules → Install Dependencies`.

### Option 2: unitypackage Import + In-Package Updater (mainland / offline friendly)

Download the matching unitypackage from [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) (international) or [CNB Releases](https://cnb.cool/runestone-game/AesirFramework/-/releases) (direct access from mainland China, recommended there) and drop it into your project — assets on both sides are identical:

| Asset | Content |
|---|---|
| `AesirArchitecture-v<version>.unitypackage` | Aesir Architecture only |
| `AesirModules-v<version>.unitypackage` | Aesir Modules only (no dependencies; if Architecture is missing, the menu `Tools → Aesir → Modules → Install Dependencies` installs it in one click) |
| `AesirFramework-v<version>.unitypackage` | Both packages combined |

Packages installed this way live under `Assets/Runestone/` (code editable), and **updating requires no manual re-download**: open the in-package updater via `Tools → Aesir → Check for Updates` for "detect new version → review changelog → confirm → silent import → diff-based stale cleanup" (Odin-based UI when Odin Inspector is installed). Updates come in two entries: the per-row "Update" button updates a single package (for projects that only use one of them; when the other known package is present and outdated, the confirmation dialog warns about the paired-version risk); "Update All" brings the whole framework to the remote version — outdated packages are updated and missing Aesir packages are installed (fresh installs are clearly marked in the confirmation dialog). unitypackage downloads fall back to mirror-site proxies when the direct GitHub link fails, and if every route fails the dialog offers a manual-download guide; the download progress bar can be cancelled at any time, and already imported packages stay valid. Version detection falls back through three tiers — direct GitHub (Releases API → 302 probe → raw repo content) → GitHub mirrors → CDN relay — with a 5-second per-source timeout before dropping to the next tier. The window reports whether GitHub was reachable this run (direct = 100% up to date) and which route produced the result, warning about multi-hour delays only when the CDN relay was used.

> Copies installed via Git URL (UPM) are outside the updater's scope — under a pure UPM installation the `Check for Updates` menu is hidden entirely; to update, remove the old package and re-add it with the same Git URL (see the upgrade note under Option 1).

### Option 3: Track main (Development Preview)

```
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture
https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirModules
```

### Option 4: Via `manifest.json`

Add the following to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "cn.runestone.aesir.architecture": "https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest",
    "cn.runestone.aesir.modules": "https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest"
  }
}
```

Add only the sub-packages you need — note, however, that UPM does not support Git URL dependencies inside a package (official Unity limitation): adding only Aesir Modules leaves its core assembly uncompilable without Aesir Architecture. You can install Aesir Modules first and add Aesir Architecture later via the menu `Tools → Aesir → Modules → Install Dependencies`. Both URLs are permanently fixed (the `latest` branches roll forward automatically): to upgrade, remove the package and re-add it with the same URL — no per-release edits needed (Package Manager shows no update prompt for Git URL packages).

### Installing Samples

- **Browsing / downloading this repository directly**: sample authoring root is `Assets/Samples/<package>/`, ready to view and run.
- **Git URL install**: Package Manager → select the package → `Samples` tab → import on demand; the sample sources are also kept in each package's hidden `Samples~/` folder.
- **unitypackage import**: samples ship inside the package and run right after import.

> **Samples never enter player builds**: sample scripts are wrapped in `#if UNITY_EDITOR` (stripped at compile time); even if you add sample scenes to Build Settings, Aesir sample scenes are automatically removed from each build via a pre-build hook, with a `[Aesir Build]` removal log printed to the console (the Build Settings list itself is untouched; custom build scripts that call `BuildPipeline.BuildPlayer` directly bypass this hook).

---

## 🚀 Quick Start

> Pick the sub-package you're most interested in for the full guide. Below is a "smell test" only.

### Run Your First Sample in 5 Minutes (Start Here)

1. After installing, open **Package Manager → Aesir Architecture → Samples → import Counter-Mvp-Quick** (lesson 1, Quick tier, default mode)
2. Open `Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scene/SampleForCounterMvpQuick.unity`
3. Press **Play** and click the panel buttons — the counter changing is the framework's complete loop: View click → Presenter writes Model → `ObservableValue` notifies → Presenter pushes View refresh

### Aesir Architecture — Five Minimal Concepts (Learn the Rest When You Need It)

| Concept | In one sentence |
|---------|-----------------|
| **Context** | Module container — register Models/Services in `Configure()`, access via `Instance` |
| **Model** | Data layer — holds `ObservableValue` reactive properties; only write commands modify it |
| **ObservableValue** | A property that auto-notifies subscribers when its value changes (the Presenter subscribes) |
| **View** | A passive MonoBehaviour panel — raises input events and applies display updates (cannot reach the Model under the default MVP mode) |
| **Presenter** | Business entry point — subscribes to the Model, handles View events and writes the Model (Controller in the MVC alternative) |

```csharp
using Runestone.AesirArchitecture;

// Lesson 1 (Quick tier): register the concrete class directly — fewest concepts to get data flowing
public class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure() => RegisterModel(new CounterModel());
}
```

The Standard tier (read-only Model exposure + write methods) and Strict tier (interface registration + Command writes + Query reads) progress one concept at a time — see the package README and the 6 counter samples (Package Manager → Samples); source code between tiers maps one-to-one.

> **Note**: sample scripts are wrapped in `#if UNITY_EDITOR` (compiled in-editor, stripped from player builds) — do not copy sample scripts into runtime assemblies.

Full guide: [`Assets/Runestone/AesirArchitecture/README_EN.md`](./Assets/Runestone/AesirArchitecture/README_EN.md) (English) / [`README.md`](./Assets/Runestone/AesirArchitecture/README.md) (中文).

### Aesir Modules — Show a Panel with `Show<T>()`

```csharp
UIModule.RegisterPrefab<MainMenuPanel>(prefab);
UIModule.Show<MainMenuPanel>();
UIModule.Show<ConfirmDialogPanel, ConfirmData>(new ConfirmData { message = "Confirm?" });
```

The UI framework provides a single-facade singleton (multiple registries), four preset Canvas layers plus arbitrary integer custom layers (`UILayers` + `UIRoot.EnsureLayer`), panel lifecycle (active → deactivated cache → destroyed), a pluggable asset loader (Resources by default, Addressables-ready), and Canvas-root windows with masks — a second UI form beside panels (`AesirBaseWindow`, `UIModule.Open<T>()` / `Close<T>()`, prefab root carries its own Canvas mounted directly under UIRoot with default `sortingOrder` 2000 above the recommended custom panel range; the `Mask` child blocks all input below with single/stacked scheduling and close-on-click).

Full guide: [`Assets/Runestone/AesirModules/README_EN.md`](./Assets/Runestone/AesirModules/README_EN.md) (English) / [`README.md`](./Assets/Runestone/AesirModules/README.md) (中文).

---

## 🗺️ Documentation Map

| Document | Location |
|---|---|
| Architecture tutorial (中文 / English) | Each package's `README.md` / `README_EN.md` |
| AI skill pack "Runestone Game Studio" (installable into any Unity project: 14 skills — 13 Aesir skills (router / 5 architecture / project structure / boot-scene / UI·Events·Audio·Scene·Save) + general-purpose Odin Inspector skill + 2 hands-on templates; without AesirFramework only the Odin skill activates) | [`.codely-cli/extensions/RunestoneGameStudio/`](./.codely-cli/extensions/RunestoneGameStudio/) (download & install: [`TuanjieCowork~/README.md`](./Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md)) |
| Event module detailed manual | [`AesirArchitecture/Documentation~/event-module.md`](./Assets/Runestone/AesirArchitecture/Documentation~/event-module.md) |
| Changelogs (repo-level aggregate / per-package) | Root [`CHANGELOG.md`](./CHANGELOG.md) and each package's `CHANGELOG.md` |

> Usage docs live only under `Documentation~/` (`~`-suffixed folders are invisible to the AssetDatabase, never ship in the unitypackage and never enter player builds) — unitypackage users should read the documentation site or clone the repository; the English guide sits at the package root as `README_EN.md`.
> AI skills live only in the repository-root extension `.codely-cli/extensions/RunestoneGameStudio/` (never imported by the AssetDatabase, never in the unitypackage) — each package's `TuanjieCowork~/` keeps a single `README.md` explaining how to download and install it.

---

## 🗂️ Repository Layout

> This is a **multi-package monorepo** — both sub-packages live here, each installable independently via Git URL.

```
AesirFramework/                            # this repo
├── README.md                              # 中文
├── README_EN.md                           # this file
├── LICENSE                                # MIT
├── CHANGELOG.md                           # repo-level changelog (aggregates both packages)
├── CONTRIBUTING.md                        # contributing guide
├── CODE_OF_CONDUCT.md                     # community guidelines
├── CODELY.md                              # detailed architecture docs
├── Assets/Scripts/Editor/                 # repo-local editor tooling (package export etc., not shipped with packages)
└── Assets/Runestone/
    ├── AesirArchitecture/                 # does NOT depend on other Aesir packages
    │   ├── Runtime/  Editor/  (samples/tests moved to repo root)
    │   ├── Samples/                       # sample authoring root (repo root, directly visible & runnable)
    │   ├── Samples~/                      # sample sources (import on demand after Git URL install)
    │   ├── Documentation~/                # usage docs (invisible to the AssetDatabase, not in the unitypackage)
    │   ├── TuanjieCowork~/README.md       # how to download & install the AI skills (skills live in the repo-root extension)
    │   └── README.md  README_EN.md  CHANGELOG.md  package.json
    └── AesirModules/                      # depends on Architecture
        ├── Runtime/  Editor/
        ├── Samples/                       # samples (directly visible & runnable in this repo)
        ├── Samples~/                      # sample sources (import on demand after Git URL install)
        ├── Documentation~/                # usage docs (invisible to the AssetDatabase, not in the unitypackage)
        ├── TuanjieCowork~/README.md       # same (points at the same all-in-one extension)
        └── README.md  README_EN.md  CHANGELOG.md  package.json
```

---

## ✅ Quality & CI

- **Tests** — 818 EditMode tests (in-package updater, Context, the Observable family, etc.); PlayMode tests cover MonoLifecycleProxy snapshot semantics, lifecycle event ordering, the Scene module's real load/unload paths, and more; CLI usage below in [Development Setup](#️-development-setup)
- **CI (GitHub Actions)** —
  - `auto-release.yml`: every push to `main` publishes a GitHub Release (three unitypackages plus the update-info.json / files-manifest used by the in-package updater)
  - `auto-publish-branches.yml`: per-package subtree split rolling the evergreen branches `AesirArchitecture-latest` / `AesirModules-latest` forward (enter the Git URL once and it keeps updating), plus automatic cleanup of obsolete version branches

---

## 🛠️ Development Setup

> - **Unity / Tuanjie**: 2022.3.62f3c1 (or equivalent LTS)
> - **Render Pipeline**: URP 14.0.12
> - **Dependency**: [Odin Inspector](https://odininspector.com/) 3.3.x+ — optional enhancement; Aesir Architecture / Modules use `#if ODIN_INSPECTOR` conditional compilation and are excluded automatically when Odin is absent

On first open, Unity resolves dependencies from `Packages/manifest.json` automatically.

### Pre-warm Package Cache Without GUI

```bash
Unity -batchmode -quit -projectPath . -nographics -logFile /dev/null
```

### CLI Tests

```bash
# Edit mode
Unity -batchmode -projectPath . \
       -testPlatform editmode -runTests \
       -testResults TestResults.xml -logFile test.log

# Play mode — replace editmode with playmode
```

---

## 🤝 Contributing

Contributions of all kinds are welcome — bug reports, feature requests, doc improvements, and code.

- Read [`CONTRIBUTING.md`](./CONTRIBUTING.md) for the workflow
- Follow [`CODE_OF_CONDUCT.md`](./CODE_OF_CONDUCT.md)
- Branch from `main`; commit messages follow [Conventional Commits](https://www.conventionalcommits.org/)

---

## 📄 License

This repository and both sub-packages are released under the **MIT License**.

```
MIT License

Copyright (c) 2026 Yuumix
```

See root [`LICENSE`](./LICENSE) for details.

---

## 🔗 Recommended Links

- **Aesir Inspector** — separate public repository, a learning toolkit for [Odin Inspector](https://odininspector.com/) developers: [yuumixcode/AesirInspector](https://github.com/yuumixcode/AesirInspector)
- **ObservableCollections** — high-performance observable collections and synchronized views by Cysharp (MIT). Aesir Architecture ships a **high-frequency subset** of it (four collections / `CollectionChanged` — see `Documentation~/observable-collections.md`); for synchronized views, R3 reactive integration, ring buffers, XAML binding and other full capabilities use upstream directly: [Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections)
- **Eflatun.SceneReference** — strongly typed, robust and reliable scene references for Unity (MIT). `SceneAssetWrapper` in the Aesir Modules Scene module absorbed its functional design (GUID-anchor self-healing, state-machine validation, the `TryGet` safe-read family, etc.): [starikcetin/Eflatun.SceneReference](https://github.com/starikcetin/Eflatun.SceneReference)
- **QFramework** — a Unity game development framework by liangxiegame (MIT): capability interface composition, Command/Query, events and tooling in one package, with full tutorials and case studies. Both the layered architecture of Aesir Architecture and its in-package updater (inspired by its PackageKit's "version record travels with the package", enhanced with precise diff cleanup) owe their design to it: [liangxiegame/QFramework](https://github.com/liangxiegame/QFramework)
- **Vertical 2D Shooting (Goldmetal)** — a vertical-scrolling 2D shooting sprite pack bundled with Goldmetal's BE4 basics course (free to use, including commercially, as long as Goldmetal is credited). The complete game case at `Assets/PlaneWar/` in this repository contains a self-contained copy of these sprites (not shipped with the package): [Goldmetal Studio](https://www.goldmetal.co.kr)
- **Author homepage**: [yuumixcode](https://github.com/yuumixcode)



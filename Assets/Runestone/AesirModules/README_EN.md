# Aesir Modules

Functional module package for Aesir Architecture (RAA). Currently provides a UI framework (single facade +
multiple registries), an event module, audio management, scene management tooling, a save module, and a script
documentation generator.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.38.1-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![Install via Git URL](https://img.shields.io/badge/UPM-Git%20URL-blueviolet.svg)](#installation)
[![中文](https://img.shields.io/badge/README-中文-red.svg)](./README.md)

> 📦 **This package is part of the [AesirFramework](https://github.com/yuumixcode/AesirFramework) monorepo.**
> This package **depends on**:
> - **[Aesir Architecture](https://github.com/yuumixcode/AesirFramework)** (`>= 0.38.1`)

## Modules

| Module             | Status                      | Description                                                                                                                                                                                                                                                                                                                                                                                                         |
|--------------------|-----------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| UI                 | Implemented                 | `UIModule` singleton (Panel/Window partial facades + multiple registries) + `UIRoot` preset and custom integer Canvas layers + lifecycles + batch-close whitelists + complete read-only snapshots + single/stacked masks + pluggable asset loading |
| Event              | Implemented                 | `EventModule` Script subscription (precise handle unbinding) + 4 priority levels with stable sorting + snapshot/re-entrant-safe dispatch + direct delegate calls (no reflection) + subscriber filters (precise delivery) + dead-reference cleanup + SO assetization + cancellation propagation + public diagnostics API (`AesirEventDiagnostics`) + Monitor/Log/Tester debug windows (UI Toolkit / Odin dual-track) |
| Audio              | Implemented                 | `AudioModule` singleton (minimal 2D audio facade) + SFX round-robin exclusive sources + BGM crossfade + 3-channel volume/mute persistence                                                                                                                                                                                                                                                                           |
| Scene              | Implemented                 | `SceneModule` static facade (scene load/additive/unload/activate + scene lifecycle events, call `SceneModule.xxx` directly) + UniTask adapter assembly (optional, define auto-maintained: with UniTask the coroutine implementation is replaced by UniTask-driven flow and awaitable APIs are provided) + `SceneAssetWrapper` serializable reference + editor tools (BootstrapSceneHelper / Scene Module Settings)  |
| Save               | Implemented                 | `SaveModule` static facade (save-slot Save/Load + transactional crash-safe writes + CRC32 checksum with backup fallback) + batch atomic session (multiple named entries in one transaction) + default-value load + save timestamp + three serializer tracks (JsonUtility default / Odin / Newtonsoft optional) + four extension points (serializer / storage / save manager / transform chain; implement `ISaveManager` to plug in custom schemes such as cloud saves) + version migration + auto-save (interval + pause/quit hooks) |
| ScriptDocGenerator | Implemented (requires Odin) | Reflection-based C# type analysis generating structured API docs (incremental, preserves hand-written content) + Summary tool (syncs XML `<summary>` and the `[Summary]` attribute, attribute-first)                                                                                                                                                                                                                |

> Two additional optional capabilities: **Binder component binding** (component skeleton in
> `Runtime/UI/OdinInspector/Binder/`, editor toolchain in `Editor/UI/OdinInspector/Binder/`, requires Odin
> Inspector) and **Input System input module adaptation** (`Runtime/Integration/InputSystem/`, separate
> assembly, active automatically when the Input System is enabled).

## Dependencies

- **Aesir Architecture (RAA)** `cn.runestone.aesir.architecture` >= 0.38.1 (required)
- **Odin Inspector** (optional): participates only via `#if ODIN_INSPECTOR` conditional compilation;
  auto-excluded when not installed. Odin is a panel styling enhancement only: the Scene module's
  `SceneAssetWrapper` drag-assign, coloring and one-click fix buttons are provided by the Odin processor panel
  when Odin is installed, and by a native PropertyDrawer fallback (equivalent information) when not;
  `SceneModuleConfigSO` settings are editable in both environments (native CustomEditor fallback without
  Odin). The pure-code path (`FromScenePath` construction / `SceneAsset` code assignment / TryGet family)
  always works.

## Directory Layout

The package uses the standard Unity custom package root layout: `Runtime/` and `Editor/` are the two
root-level folders, and functional modules live as subfolders within the corresponding layer (e.g.
`Runtime/UI/` and `Editor/UI/`); the shared foundation lives in `Runtime/Common/`, and third-party
integrations (Odin Inspector, Addressables) live in `Integration/`.

Assembly organization:

- **Core assemblies** are anchored at the layer roots (`Runtime/Runestone.AesirModules.asmdef`,
  `Editor/Runestone.AesirModules.Editor.asmdef`) — module main code under a layer joins the corresponding core
  assembly automatically, no asmref needed
- **Fine-grained assemblies** are third-party adapters/integrations, anchored under `Integration/` (Odin
  runtime `Runtime/Integration/OdinInspector/`, Odin editor `Editor/Integration/OdinInspector/`, Addressables
  glue `Editor/Integration/Addressables/`); a module's matching dedicated code sits in its own
  `OdinInspector/` / `Addressables/` subfolder and is joined via an **Assembly Definition Reference (asmref)**
- **Deleting a module** = deleting `Runtime/<module>/` and `Editor/<module>/` (if present), without affecting
  the compilation of any other module

## Installation

### UPM (Git URL, recommended)

In the Unity Package Manager window, click `+` → `Add package from git URL...` — add one URL per package:

```
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

Or edit `Packages/manifest.json`:

```json
{
  "dependencies": {
    "cn.runestone.aesir.architecture": "https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest",
    "cn.runestone.aesir.modules": "https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest"
  }
}
```

To track the latest development version on `main`, replace the two URLs with
`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture` and
`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirModules` respectively.

> **Both packages must be added separately**: the Unity Package Manager does not support Git URL dependencies
> inside a package's `package.json` (they may only be declared in the project's manifest.json — an official
> Unity limitation), so this package ships no dependency declaration for Aesir Architecture. Adding only this
> package still installs it, but the core assembly fails to compile without Aesir Architecture — at that point
> the menu `Tools → Aesir → Modules → Install Dependencies` appears and installs Aesir Architecture in one click
> (see below).

Packages installed this way are managed by the Package Manager: the `latest` branches roll forward permanently
and the URLs never change, so to update, **remove the package and re-add it with the same URL**; the
in-package updater `Tools → Aesir → Check for Updates` does not apply to them — under a pure UPM installation
the menu is hidden entirely (the updater only manages Assets-form copies).

### unitypackage Import

Download `AesirModules-v<version>.unitypackage` (or the combined `AesirFramework-v<version>.unitypackage`)
from [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) and import it. Packages
installed this way live under `Assets/Runestone/` and can be checked and updated in one click via the Unity
menu `Tools → Aesir → Check for Updates` (shipped with Aesir Architecture).

> **The Runestone folder can be freely moved anywhere inside the project**: the `AesirPathLookup.asset` anchor
> asset at each package root shows the way (the locating mechanism is provided by Aesir Architecture, mirroring
> Odin Inspector's counterpart asset). The in-package updater, the Getting Started window and the sample-scene
> build filter all follow the moved installation. The anchor asset is an internal file — do not delete it. Note
> that the updater always imports back to the default location `Assets/Runestone`; if you have moved Runestone,
> clean up the old copy yourself.

> **One-click dependency install when missing**: whenever Aesir Architecture is missing after this package is
> installed (unitypackage import without Aesir Architecture, or UPM adding only this package), this package's
> core assembly cannot compile (the Console reports the missing `Runestone.AesirArchitecture` assembly). In that
> case the menu `Tools → Aesir → Modules → Install Dependencies` appears (the menu lives in a zero-dependency
> assembly, so it stays available while every other assembly fails to compile): after a confirmation dialog
> listing the package name and the Git URL to be installed, it installs Aesir Architecture via its Git URL (the
> evergreen `latest` branch — always the newest release, version-locked with this package) — into `Packages/`,
> managed by the Package Manager — and the core assembly compiles again. Future updates of that dependency =
> remove it in the Package Manager and re-add it with the same URL. The menu hides itself once Aesir
> Architecture is installed.

## UI Module

### Core Types

| Type                                   | Layer     | Description                                                                                                                                                                                                                                                                                                                                                        |
|----------------------------------------|-----------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `UIModule`                             | Component | UI manager singleton: Panel/Window partial classes, registration/show/hide/prewarm, batch-close whitelists, complete read-only state and static shortcuts |
| `UIRoot`                               | Component | UI root node: builds four preset Canvas layers (100 / 200 / 300 / 400) + UICamera + EventSystem; `EnsureLayer(int)` idempotently creates custom sorting layers; provides the world-space Canvas creation entry and config reference |
| `WorldSpaceUICanvas`                   | Component | World-space UI Canvas preset: attach to a scene object for a `RenderMode.WorldSpace` root that follows the object / can face the camera; outside the UIModule registry                                                                                                                                                                                             |
| `IUIPanel`                             | Engine    | Panel contract: lifecycle `Initialize → Show(payload) → Hide → DestroyPanel`; properties `Layer` / `IsOpen` (read-only) and `DestroyOnHide` (read/write at runtime)                                                                                                                                                                                                                                      |
| `AesirBasePanel`                       | Component | Abstract panel base: virtual `OnInit` / `OnShow` / `OnHide` / `OnClose`, serialized fields `layer` / `destroyOnHide`, convenience `HideSelf()`                                                                                                                                                                                                                     |
| `AesirBasePanelView<T>`                | Component | MVP-mode panel view base: inherits `AesirBasePanel` and binds to a Context type (`IView`), accessing Models / Services via the Context                                                                                                                                                                                                                             |
| `AesirBasePanelViewController<T>`      | Component | MVC-mode panel controller base: inherits `AesirBasePanel` and binds to a Context type (`IController`), accessing Models / Services via the Context and executing Commands / Queries                                                                                                                                                                                |
| `IUIWindow`                            | Engine    | Canvas-root window contract: same lifecycle shape as panels (`Initialize → Show(payload) → Hide → DestroyWindow`); properties `SortingOrder` / `IsOpen` (read-only) and `DestroyOnHide` (read/write at runtime), plus mask scheduling via `SetMaskVisible`                                                                                                                                                |
| `AesirBaseWindow`                      | Component | Abstract window base: lifecycle virtuals mirroring `AesirBasePanel`; serialized fields `sortingOrder` (default 2000, above the recommended custom panel range) / `destroyOnHide` / `closeOnMaskClick`; mask-click virtual `OnMaskClicked()`; convenience `CloseSelf()`                                                                                                         |
| `AesirBaseWindowView<T>`               | Component | MVP-mode window view base: inherits `AesirBaseWindow` and binds to a Context type (`IView`)                                                                                                                                                                                                                                                                        |
| `AesirBaseWindowViewController<T>`     | Component | MVC-mode window controller base: inherits `AesirBaseWindow` and binds to a Context type (`IController`), executing Commands / Queries                                                                                                                                                                                                                              |
| `UIMaskMode`                           | Engine    | Window mask scheduling mode: single (only the topmost visible window's mask is active) / stacked (each window's mask follows its own visibility); initial value configured on `UIModuleConfigSO`, switchable at runtime                                                                                                                                            |
| `IUIAssetLoader` / `ResourcesUILoader` | Engine    | Pluggable asset loading contract and default implementation (Resources folder). The contract is **synchronous**: suitable for Resources, synchronous caches and similar pipelines; async pipelines such as Addressables must be preloaded and returned synchronously                                                                                               |
| `UIModuleConfigSO`                     | Asset     | UI module singleton config asset: mask scheduling mode plus all Canvas settings (render mode / scaling / density / Raycaster); `ApplyToCanvas` configures screen-space layer/window roots, `ApplyToWorldSpaceCanvas` configures world-space Canvases, `CreateWorldSpaceDefault()` builds the in-memory world-space preset. Create it explicitly under Resources (`UIModuleConfig/UIModuleConfig`) or register a custom loader; falls back to an in-memory default when absent |
| `UILayers`                             | Engine    | Preset layer sortingOrder constants: Background 100 / Normal 200 / Popup 300 / Top 400; panel layers accept arbitrary integers. In Odin the preset dropdown (labels like Popup-300) is paired with a "use custom layer" toggle + conditional integer field; checking the toggle overrides the preset with the custom integer and greys out the preset dropdown                                                                                                                                                                                                                                                                                                                      |

### Quick Start

1. Create the UI root node with the full hierarchy via `GameObject → Aesir Modules → Create UIRoot` (or
   pre-place an object with `UIRoot` in the scene).
2. Create a panel prefab whose root node has a script inheriting from `AesirBasePanel` (inherit
   `AesirBasePanelView<TContext>` for the MVP pattern).
3. Register the prefab and show the panel:

```csharp
// Register the panel prefab
UIModule.RegisterPrefab<MainMenuPanel>(prefab);

// Show the panel
UIModule.Show<MainMenuPanel>();

// Show with a strongly-typed payload
UIModule.Show<ConfirmDialogPanel, ConfirmData>(new ConfirmData { message = "Confirm?" });

// Switch the close policy at runtime (affects this instance only, not the prefab asset)
var panel = UIModule.Get<ConfirmDialogPanel>();
if (panel != null) panel.DestroyOnHide = false;

// Hide the panel (DestroyOnHide decides destroy vs. cache for reuse)
UIModule.Hide<ConfirmDialogPanel>();

// Prewarm: pre-instantiate and hide; the first Show reuses it directly
UIModule.Prewarm<MainMenuPanel>();
```

A panel's `layer` field is the sortingOrder of its parent layer Canvas. In Odin the preset layer is drawn by a preset dropdown (labels like Popup-300), while a custom integer (401–999 recommended) is carried by a "use custom layer" toggle plus a conditional integer field: checking the toggle makes `Layer` take the custom value and greys out the preset dropdown; unchecking keeps the typed value but ignores it. `Show` / `Prewarm` creates the layer automatically without registration. You can also call `UIRoot.Instance.EnsureLayer(450)` in advance. After upgrading, run `Tools → Aesir → Modules → Migrate UI Layers to Sorting Orders`, then `Tools → Aesir → Modules → Migrate Custom Panel Layers to Custom Field` (moves legacy custom values into `customLayer` and checks the toggle).

To use custom asset loading, replace the default loader:

```csharp
UIModule.Instance.RegisterAssetLoader(new MyAddressablesLoader());
```

> **Loading contract**: `IUIAssetLoader.Load` is synchronous — suitable for Resources, synchronous caches and
> similar pipelines. Async pipelines such as Addressables cannot express waiting through this interface — they
> must be preloaded and returned synchronously (`Handle.Result` carries WebGL deadlock and main-thread blocking
> risks; evaluate carefully).

4. Panel lifecycle (all driven by `UIModule`):

```csharp
public class MainMenuPanel : AesirBasePanel
{
    protected override void OnInit() { }               // Called once after first instantiation
    protected override void OnShow(object payload) { } // Called on each show (including the first)
    protected override void OnHide() { }               // Called on hide (defaults to SetActive(false))
    protected override void OnClose() { }              // Called before controlled destroy (HidePanel with DestroyOnHide=true)
}
```

> **Lifecycle details**: panels are instantiated in an inactive state (Awake / OnEnable are deferred until
> activation inside Show, so OnEnable can safely access references that only get values after OnInit), driven in
> the order attach-to-layer → `Initialize` → `Show`; panel registration is keyed by the instance's **actual
> type** — when the prefab's root script is a *derived* class of the registered type, calling via the base type
> hits the key-semantics diagnostics (a repeated Show is rejected with an error; Hide / Get warn instead of
> failing silently). **Register, show, hide and get panels through the same type consistently** (`HideSelf()`
> inside a panel always uses the actual type and is always safe). `OnClose` is only invoked on the controlled
> destroy path (`HidePanel` with `DestroyOnHide=true`); **uncontrolled destroys (scene unload, external
> `Destroy`) only trigger `OnDestroy`** — put event unsubscription and cleanup in `OnDestroy` (or both), writing
> them only in `OnClose` leaks on scene transitions.

5. Windows (Canvas-root UI) and masks — for screens needing an independent Canvas, an independent
   sortingOrder, or blocking all input below (modal popups, fullscreen flow pages), use the window form, a
   sibling of the panel form:

```csharp
// Register the window prefab (shares the prefab registry with panels; types are separated naturally)
UIModule.RegisterWindowPrefab<SettingWindow>(prefab);

// Open the window (re-tops and re-fires OnShow if already present; pass a payload)
UIModule.Open<SettingWindow>("Settings");

// Close the window (DestroyOnHide decides destroy vs. cache for reuse)
UIModule.Close<SettingWindow>();

// Get the window instance / prewarm
UIModule.GetWindow<SettingWindow>();
UIModule.PrewarmWindow<SettingWindow>();
```

The window lifecycle mirrors the panel exactly (`AesirBaseWindow` virtuals
`OnInit / OnShow / OnHide / OnClose` + `CloseSelf()`); the differences are the root node and the attach point:
a window prefab's **root node carries its own Canvas** (an independent render root), and opening attaches it
**directly under UIRoot** (not under panel layer Canvases), sorted by its declared `sortingOrder` (default
2000) — above the recommended custom panel range (401–999). Prefab structure convention:

```
SettingWindow (root: Canvas + CanvasScaler + GraphicRaycaster + window script)
├── Mask        Mask: fullscreen-stretched Image (blocks all raycasts below it) + optional Button (receives clicks)
└── Content     Actual UI element container (untouched by the framework)
```

Masks are scheduled centrally by `UIModule` (initial value configured on the `UIModuleConfigSO` singleton
asset — create it explicitly under `Assets/Resources/UIModuleConfig/` or via the menu
`Tools/Aesir/Modules/Create Module Config Assets`; **importing the package never writes to your project**; no
pre-placed `[UIModule]` required; projects abandoning Resources entirely can register a custom loader via
`UIModuleConfigSO.RegisterConfigLoader`; with neither present an in-memory default is used; switchable at
runtime via `UIModule.Instance.MaskMode`): **single** (default) = only the topmost visible window's mask is
active, so stacked windows do not stack opacity; **stacked** = each window's mask independently follows its
own visibility. Mask clicks are wired automatically through the Button and call the `OnMaskClicked()`
virtual — by default `closeOnMaskClick` (default false) decides whether the window closes. Windows without a
`Mask` child (e.g. opaque fullscreen loading pages) simply do not participate in masking.

For scene transitions and loading screens, close the old UI in one batch while retaining the types needed for this call:

```csharp
var hidden = UIModule.HideAll(typeof(LoadingPanel));
var closed = UIModule.CloseAll(typeof(LoadingWindow));

var module = UIModule.Instance;
var panels = module.RegisteredPanels;         // independent read-only snapshots
var windows = module.RegisteredWindows;
var prefabs = module.RegisteredPrefabs;
var paths = module.PrefabSourcePaths;
```

The instance-side names are `HideAllPanels` / `CloseAllWindows`. Whitelists accept base classes and interfaces; the return value counts only open instances actually closed. A batch snapshots type-instance pairs, so replacements created by lifecycle callbacks are not closed by mistake. Window masks are settled once for the batch. Static batch calls return 0 without creating hosts when no module exists.

Read-only state also covers `AssetLoader`, `Root`, `DontDestroyOnLoadEnabled`, `HasInstance`, `TryGetExisting`, and complete Get/TryGet queries. Registry collections are snapshots rather than internal dictionaries: callers cannot cast them back and mutate module state, and later UI callbacks cannot invalidate an enumeration. Snapshot reads allocate O(n) and are intended for diagnostics/scene-transition cold paths; use Get/TryGet for per-frame single-instance access. See the [UI module guide](./Documentation~/ui-module.md).

**Panel vs. Window**: for persistent HUDs and co-existing non-modal info/list panels, use **Panel** (shared
layer Canvas, batching-friendly; the default form for most projects); for modal popups, fullscreen flow pages
(settings / pause / results / loading), and overlays needing independent sorting or render isolation, use
**Window**. The two forms have symmetric APIs and lifecycles and can be mixed as needed; a project usually picks one primary form. Full comparison
in [Documentation~/ui-module.md](./Documentation~/ui-module.md).

6. World-space UI (health bars / nameplates / interaction hints) — use the `WorldSpaceUICanvas` preset when a
   Canvas must follow a world-space object (**a third sibling form, outside the UIModule registry**):

```csharp
// Create a world-space Canvas above a character (attached under the target, follows its world transform)
var nameplate = UIRoot.Instance.CreateWorldSpaceCanvas(character.transform, "Nameplate");
nameplate.PositionOffset = new Vector3(0f, 2f, 0f);  // local offset
nameplate.FaceCamera = true;                         // face the UI camera (on by default)
nameplate.Billboard = WorldSpaceUICanvas.WorldSpaceBillboardMode.CameraFacingYLocked;

// Or add Component → Aesir Modules → UI → World Space UI Canvas to a scene object;
// leaving FollowTarget empty means "follow the parent". Awake auto-wires Canvas / RectTransform / Scaler / Raycaster.
```

World-space config follows: component config → `UIRoot.WorldSpaceCanvasConfig` → in-memory
default `UIModuleConfigSO.CreateWorldSpaceDefault()`. World-space UI lives with its host scene object; use the
Panel / Window forms for Show / Hide and mask scheduling.
See [Documentation~/ui-module.md](./Documentation~/ui-module.md#世界空间-ui-canvas-预设).

### Directory Structure

```
Runtime/UI/                        # joins the core runtime assembly (layer-root anchor)
├── UIModule.cs                    # UI manager shared core (singleton, prefabs, loader)
├── UIModule.Panel.cs              # Panel registry, lifecycle, batch close and read-only snapshots
├── UIModule.Window.cs             # Window registry, lifecycle, batch close and mask scheduling
├── UIRoot.cs                      # UI root node (preset/custom layers + world-space Canvas creation entry/config)
├── IUIPanel.cs                    # Panel contract
├── AesirBasePanel.cs              # Panel base class
├── AesirBasePanelView.cs          # MVP panel view base (Context-bound)
├── AesirBasePanelViewController.cs # MVC panel controller base (Context + Command/Query capabilities)
├── IUIWindow.cs                   # Canvas-root window contract
├── AesirBaseWindow.cs             # Window base class (mask-click wiring + CloseSelf)
├── AesirBaseWindowView.cs         # MVP window view base (Context-bound)
├── AesirBaseWindowViewController.cs # MVC window controller base (Context + Command/Query capabilities)
├── UIMaskMode.cs                  # Mask scheduling mode enum (single/stacked)
├── UILayers.cs                    # Preset layer sortingOrder constants
├── WorldSpaceUICanvas.cs          # World-space UI Canvas preset (follow / billboard / wiring)
├── UIModuleConfigSO.cs            # UI module singleton config asset (mask mode + all Canvas settings, Resources fallback + custom loader)
├── UIAssetLoader/                 # IUIAssetLoader + ResourcesUILoader
└── OdinInspector/Binder/          # Binder component skeleton (joined into the all-platform Odin assembly via asmref, ships with the player build)
Runtime/Integration/InputSystem/   # Input System input module adaptation (separate optional assembly)
Editor/UI/                         # joins the core editor assembly (layer-root anchor)
├── UIModuleMenuItems.cs           # Create UIRoot / UIModuleConfig menu items
├── UILayerMigrationMenuItems.cs   # One-time migration menu for legacy enum-layer serialized data
├── UIModuleConfigAssetInitializer.cs # explicit, idempotent UIModuleConfig creation entry point (not run on import; menu lives in Editor/Common/ModuleConfigAssetsMenuItem.cs)
└── OdinInspector/                 # Odin AttributeProcessors + Binder editor toolchain (joined into the editor-only Odin assembly via asmref)
```

> **Design boundaries**:
> - **The layer identifier is its sortingOrder** — Background / Normal / Popup / Top are created as four presets
>   (100 / 200 / 300 / 400). Panels can declare arbitrary integer layers, created automatically by Show / Prewarm.
>   The 401–999 custom range is a recommendation, not a hard limit; projects must plan ordering relative to Windows / WorldSpace themselves.
> - **Panel roots attach directly under the layer Canvas (no per-panel Canvas)** — panels of the same layer
>   share the layer Canvas: batching-friendly for same-atlas UI, at the cost of batch interruption on
>   interleaved panels and no per-panel Canvas / independent sortingOrder surface. For an independent Canvas
>   (animation isolation, render effects), add a child Canvas inside the panel prefab yourself (not managed by
>   `UIModuleConfigSO`); a **whole screen** needing an independent Canvas, independent sorting or a
>   click-blocking mask should be promoted to the window form (Canvas-root UI, default sortingOrder 2000).
>   In-layer rendering order is decided solely by the Show order (`SetAsLastSibling`).
> - **World-space UI is outside the registry** — `WorldSpaceUICanvas` only provides a render root that follows
>   world objects; its lifetime is tied to the host scene object and it is not part of UIModule Show / Hide /
>   mask scheduling. Use the Panel / Window forms for the full lifecycle.
> - **Masks serve the window form only** — single/stacked scheduling only touches the window's `Mask` child;
>   panels have no mask — convert an input-blocking panel to the window form instead. Window navigation
>   stacks/back navigation and SmartShowHide pseudo-hiding (next-cycle candidate) are not implemented.
> - **The loading contract is synchronous** — see the "Loading contract" note above; no async interface.
> - **`OnClose` only runs on the controlled destroy path** — see the lifecycle details above; uncontrolled
>   destroys (scene unload / external Destroy) only trigger `OnDestroy`.
> - **Exclude the UI layer from your main camera** — the UICamera cullingMask only contains UI(5) and
>   TransparentFX(1), but a main game camera that also includes the UI layer will render the UI twice; exclude
>   it in your own camera setup.

See [Documentation~/ui-module.md](./Documentation~/ui-module.md) for the detailed module documentation.

## Event Module

An event system based on Script subscription: `AddListener<T>(subscriber, callback)` registers a delegate and
returns an `AutoRemoveListenerHandle` for precise unsubscription, with stable sorting across 4 priority levels
(registration order within the same level). The former `[AesirListener]` attribute reflection subscription has
been removed (see `Documentation~/event-module.md` for why).

Dispatch iterates over a registry snapshot — unsubscribing/subscribing inside a callback only affects later
dispatches; re-entrant publishing of **a different args instance** inside a callback uses isolated buffers
reused per nesting depth; re-entrant publishing of **the same args instance** is rejected (fail-fast) — use a
fresh instance for event chains, or defer via `AesirTimer.NextFrame`. Built-in subscriber filters (precise
delivery: tag / priority tier / same scene / Collider2D bounds / same hierarchy family), automatic
dead-reference cleanup, and an optional execution-time warning. SO assetization (`AesirEventArgsSO`) plus a
UnityEvent bridge component let non-programmers configure events in the Inspector.

### Core Types

| Type                     | Description                                                                                                                                                                                                                              |
|--------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `AesirEventArgs`         | Abstract base class for event args. All custom event args inherit from it and flow through EventModule as data carriers; supports chained `WithFilter` delivery filters, `Cancel` propagation cancellation and `NonCancellable` immunity |
| `EventModule`            | MonoBehaviour singleton managing the subscription registry and event dispatch; auto-cleans destroyed subscribers during dispatch, optional `executionMsLimit` warning                                                                    |
| `ISubscriberFilter`      | Subscriber-filter strategy interface; built-ins: `WithTag` / `WithPriority` / `SameSceneAsEmitter` / `OnlySelf` / `InsideCollider2D`                                                                                                     |
| `SubscriberPriority`     | Subscription priority enum (4 levels: First/High/Medium/Last)                                                                                                                                                                            |
| `AesirEventArgsSO`       | ScriptableObject wrapper for event args — save events as .asset resources, configure and raise them in the Inspector                                                                                                                     |
| `UnityEventOnAesirEvent` | UnityEvent bridge component letting non-programmers chain event callbacks in the Inspector                                                                                                                                               |
| `SubclassSelector`       | UI Toolkit PropertyDrawer providing a subclass dropdown for `[SerializeReference]` fields                                                                                                                                                |
| `AesirEventUtility`      | Unity null detection and GameObject resolution (for custom filters)                                                                                                                                                                      |
| `AesirEventDiagnostics`  | Public diagnostics facade: subscription-tree queries + trace snapshots (`TraceProduced` push / ring buffer / capacity & toggle), zero Odin dependency, for building custom monitor panels                                                |

### Quick Start

1. Define event args:

```csharp
using Runestone.AesirModules;

public class OnPlayerScored : AesirEventArgs
{
    public int points;
    public string playerName;
}
```

2. Script subscription (the only subscription form):

```csharp
using UnityEngine;
using Runestone.AesirArchitecture;
using Runestone.AesirModules;

public class ScoreController : MonoBehaviour
{
    AutoRemoveListenerHandle _handle;

    void OnEnable() =>
        _handle = EventModule.AddListener<OnPlayerScored>(this, e =>
            Debug.Log($"Score: {e.points}"));

    void OnDisable() => _handle.Dispose();
}
```

3. Publish an event:

```csharp
new OnPlayerScored { points = 10, playerName = "Player1" }.Invoke(this);
```

4. Subscriber filters (precise delivery, chained at publish time):

```csharp
// Only subscribers tagged "Enemy" receive it
new OnExplosion().WithFilter(new WithTag("Enemy")).Invoke(this);

// Combined filters: enemies inside the explosion radius
new OnExplosion()
    .WithFilter(new InsideCollider2D())
    .WithFilter(new WithTag("Enemy"))
    .Invoke(this);
```

Built-in filters: `WithTag` / `WithPriority` / `SameSceneAsEmitter` (multi-scene additive workflows) /
`OnlySelf` (self, subtree or parent chain) / `InsideCollider2D` (spatial broadcast). Implement
`ISubscriberFilter` for custom filters.

5. SO assetization (non-programmers configure events in the Inspector):

- Right-click in Project `Create → Aesir → Event Module → AesirEventArgsSO` to create an event asset; pick the
  args subclass via the `SubclassSelector` dropdown and configure its payload; click "触发事件（Raise）" in the
  Inspector at runtime or call `asset.Raise()` from code
- Add the `UnityEventOnAesirEvent` component, pick the event type, and bind UnityEvent callbacks in On Raised

### API Cheat Sheet

```csharp
// Script subscription (returns AutoRemoveListenerHandle)
var handle = EventModule.AddListener<MyEventArgs>(this, e => { ... });
handle.Dispose();  // unsubscribe (preferred, precise O(1))

// Unsubscribe without a handle (external unbinding): one event / all events
EventModule.RemoveListener<MyEventArgs>(subscriber);
EventModule.RemoveListener(subscriber);

// With priority
EventModule.AddListener<MyEventArgs>(this, e => { ... }, SubscriberPriority.First);

// Publish
new MyEventArgs().Invoke(this);              // chained call
EventModule.InvokeEvent(sender, eventArgs);   // direct call

// Cancellation: First/Last tiers unaffected, High/Medium skipped after cancel
new MyEventArgs().Invoke(this);  // a subscriber calls e.Cancel(this)

// Subscriber filters (chained, all must pass for delivery)
new MyEventArgs().WithFilter(new WithTag("Enemy")).Invoke(this);

// Raise an SO asset (sender = the SO asset itself)
myEventArgsSO.Raise();

// Diagnostics: subscription queries + trace snapshots (public API, build custom panels)
AesirEventSubscriptionSnapshot[] subs = AesirEventDiagnostics.GetSubscriptions();
AesirEventDiagnostics.TraceProduced += snap => { ... };
```

> **Design boundaries**: dispatch iterates over a registry snapshot and supports cross-instance re-entrancy
> (publishing a different args instance synchronously inside a callback); re-entrant publishing of the same args
> instance is rejected (fail-fast) — use a fresh instance or defer by one frame. Destroyed subscribers left
> unsubscribed are auto-cleaned during dispatch (dead-reference cleanup); all diagnostic data is exposed through
> the public `AesirEventDiagnostics` facade with zero Odin dependency. The `[AesirListener]` attribute
> reflection subscription has been removed —
> see [Documentation~/event-module.md](./Documentation~/event-module.md).

### Directory Structure

```
Runtime/Events/                    # joins the core runtime assembly (layer-root anchor)
├── AesirEventArgs.cs              # Event args base class (Sender + WithFilter chain API)
├── AesirEventArgsSO.cs            # ScriptableObject wrapper (CreateAssetMenu + Raise)
├── AesirEventDiagnostics.cs       # Diagnostics facade (subscription queries + trace snapshots + ring buffer)
├── AesirEventUtility.cs           # Static utility
├── BindingInfo.cs                 # Binding info (internal): base + ScriptBindingInfo<T>
├── ISubscriberFilter.cs           # Filter strategy interface
├── SubscriberFilters.cs          # Built-in filters (WithTag/WithPriority/SameSceneAsEmitter/OnlySelf/InsideCollider2D)
├── SubclassSelectorAttribute.cs   # Subclass-dropdown attribute for [SerializeReference] fields
├── Component/
│   ├── EventModule.cs             # Event module singleton (dead-ref cleanup + filters + perf monitoring)
│   └── UnityEventOnAesirEvent.cs  # UnityEvent bridge component
└── SubscriberPriority.cs          # Priority enum (4 levels)

Editor/Events/                     # joins the core editor assembly
├── SubclassSelectorDrawer.cs      # Subclass dropdown PropertyDrawer (UI Toolkit)
└── AesirEventArgsSOEditor.cs      # SO custom inspector (runtime-only Raise button)
```

Detailed docs: [Documentation~/event-module.md](./Documentation~/event-module.md).

## Audio Module

A minimal 2D audio facade (`AudioModule` singleton, all public APIs are static members — call and go):

- **SFX** — fixed-size round-robin exclusive audio sources (default 8, configurable): zero per-play
  instantiation overhead, per-play local volume and pitch applied independently, oldest source pre-empted when
  all are busy; `pitchJitter` randomizes pitch to avoid a mechanical feel
- **BGM** — dedicated looping source; idempotent when the same clip is already playing (re-entering a scene
  does not interrupt the music); switching supports coroutine crossfade (`unscaledDeltaTime`, slow motion does
  not detune)
- **Volume & mute** — Master / BGM / SFX three-channel multiplicative chain + three mute switches (Master as
  the master gate); settings take effect immediately and persist via PlayerPrefs (auto-restored on restart,
  key prefix configurable)
- **Pause** — `PauseAll` / `ResumeAll` pair, fits pause menus and app-backgrounding
- **Configuration** — zero-config usable; optional `AudioConfigSO` manages default volumes, persistence toggle
  and the PlayerPrefs key prefix

```csharp
using Runestone.AesirModules;

// SFX: fire-and-forget, ±0.1 pitch jitter
AudioModule.PlaySfx(clickClip, pitchJitter: 0.1f);

// BGM: immediate play; idempotent when the same clip is playing
AudioModule.PlayBgm(bgmClip);

// Switch track: fade out the old one over 1.5s → fade in the new one over 1.5s
AudioModule.PlayBgm(sceneB, fadeSeconds: 1.5f);

// Volume: effective and persisted on set
AudioModule.SfxVolume = 0.5f;
AudioModule.MasterMute = true;
```

> **Design boundaries**: 2D audio only — use the native `AudioSource.PlayClipAtPoint` for 3D spatial sounds;
> no AudioMixer integration; `PlaySfx` is fire-and-forget with no per-sound stop or completion callbacks (use
> MiniEvent for callbacks). See [Documentation~/audio-module.md](./Documentation~/audio-module.md) for details.

### Directory Structure

```
Runtime/Audio/                    # joins the core runtime assembly (layer-root anchor)
├── AudioModule.cs                # Audio manager singleton (SFX round-robin / BGM crossfade / volume persistence)
└── AudioConfigSO.cs              # Config asset (default volumes / persistence toggle / PlayerPrefs key prefix)
Editor/Audio/                     # joins the core editor assembly (layer-root anchor)
├── AudioModuleMenuItems.cs       # GameObject pre-placement menu
└── OdinInspector/                # AudioModule Processor (joined into the Odin editor assembly via asmref)
```

## Scene Module

`SceneModule` (MonoBehaviour singleton) manages scene loading, additive tracking and unload recycling, aligned
with the native Unity `LoadSceneMode` semantics:

### Core Types

| Type                                                       | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
|------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SceneModule`                                              | Scene management singleton: Single/Additive loading (completion/failure/progress callbacks), unloading, reload, active-scene switching, `SceneLoadedEvent` / `SceneUnloadedEvent` lifecycle broadcast, DDOL serialized setting                                                                                                                                                                                                                                                                                                      |
| `SceneModuleConfigSO`                                      | Module-global config asset (singleton): global bootstrap-scene fallback + load-progress normalization cap; create it explicitly under Resources (`SceneModuleConfig/SceneModuleConfig`, menu `Tools/Aesir/Modules/Create Module Config Assets`) or register a custom loader; falls back to an in-memory default when absent                                                                                                                                                                                                         |
| `SceneAssetWrapper`                                        | Serializable scene reference: GUID-anchor self-healing (rename/move immune, broken-ref recovery), state-machine validation (`State` / `UnsafeReason`), `TryGet` safe-read family; address-query capability extends automatically when Addressables is installed. Inspector experience (drag-assign, coloring, one-click fixes): Odin processor panel when Odin is installed, native PropertyDrawer fallback otherwise. Functional design references [Eflatun.SceneReference](https://github.com/starikcetin/Eflatun.SceneReference) |
| `SceneAssetWrapperState` / `SceneAssetWrapperUnsafeReason` | Reference state (Regular/Addressable/Unsafe) and unsafe-reason enums                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `SceneAssetWrapperAddressablesBridge`                      | Addressables editor capability static bridge (zero Addressables dependency in the core assembly; hidden automatically when the package is absent)                                                                                                                                                                                                                                                                                                                                                                                   |
| `SceneAssetWrapperException` family                        | Four dedicated exceptions (empty reference / creation failure / package absent / not addressable), each message carries "fix / avoid" guidance                                                                                                                                                                                                                                                                                                                                                                                      |

Main `SceneModule` API (the public API is all static — call `SceneModule.xxx` directly, no `Instance` needed):

```csharp
// Loading (path & SceneAssetWrapper overloads; onProgress reports per-frame 0-1
// progress, normalized against the configured activation cap — SceneModuleConfigSO.progressCap,
// default 0.9 — so bars can reach 100%)
SceneModule.LoadSceneSingle(scenePath,
    onCompleted: () => { },
    onFailed:    () => { },
    onProgress:  p => { });
SceneModule.LoadSceneAdditive(scenePath);

// Unloading (module-additive scenes leave tracking automatically; batch unload
// skips a failed scene with a warning instead of failing everything)
SceneModule.UnloadScene(scenePath);
SceneModule.UnloadAllAddedScenes();

// Active-scene switching (multi-scene workflow: decides lighting source and
// the default Instantiate landing scene); pure static, never instantiates the module
SceneModule.SetActiveScene(scenePath);

// Reload the active scene (async Single semantics)
SceneModule.ReloadScene();

// Scene lifecycle broadcast (MiniEvent, path payload; AddListener returns an auto-remove handle)
SceneModule.SceneLoadedEvent.AddListener(path => Debug.Log($"Loaded {path}"));
SceneModule.SceneUnloadedEvent.AddListener(path => Debug.Log($"Unloaded {path}"));

// Queries: AddedScenePaths (additive tracking) / LastLoadedScene / BootstrapSceneAssetWrapper
// (instance field wins; falls back to the config asset's global bootstrap scene when unset)
```

### UniTask Adaptation (optional, automatic)

When the game project contains UniTask (UPM package `com.cysharp.unitask` takes effect via versionDefines;
unitypackage / DLL installs are handled by the editor define keeper `AesirUniTaskDefineKeeper`, which
adds/removes the `AESIR_MODULES_UNITASK` symbol automatically): the internal load/unload flow switches to
UniTask-driven automatically (semantics identical to the coroutine path), and the adapter assembly
`Runestone.AesirModules.UniTask` compiles in and provides awaitable APIs; without UniTask the adapter assembly
is excluded entirely and the coroutine path stays.

```csharp
// Failure throws InvalidOperationException (cause logged to Console by SceneModule);
// CancellationToken only cancels the wait, the underlying flow keeps running to completion
await SceneModuleUniTask.LoadSceneSingleAsync(scenePath, onProgress: p => { });
await SceneModuleUniTask.LoadSceneAdditiveAsync(sceneRef);
await SceneModuleUniTask.UnloadSceneAsync(scenePath);
await SceneModuleUniTask.UnloadAllAddedScenesAsync();
```

### Quick Start

1. Pre-place (recommended): attach `SceneModule` to an object in the bootstrap scene (or skip pre-placement —
   the first static API call auto-creates the module under the `[Aesir Modules]` host). For a root-object
   pre-placement, DDOL follows the `dontDestroyOnLoad` field (default on) — **keep it on**: a Single load
   unloads every old scene, and an instance without DDOL is destroyed along with its scene, aborting in-flight
   load callbacks.

2. Declare scene references with `SceneAssetWrapper` and drag-assign in the Inspector (requires Odin):

```csharp
using Runestone.AesirModules;
using UnityEngine;

public class LevelFlow : MonoBehaviour
{
    [SerializeField] SceneAssetWrapper gameplayScene; // drag-assign in Inspector (requires Odin)

    void Start()
    {
        // Invalid refs (empty / not in Build Settings) and Addressable scenes route to onFailed, never throw
        SceneModule.LoadSceneSingle(gameplayScene,
            onCompleted: () => Debug.Log("Level entered"),
            onProgress: p => Debug.Log($"Loading {p:P0}"));

        // Without Odin: constructing a reference in code works exactly the same
        // var sceneRef = SceneAssetWrapper.FromScenePath("Assets/Scenes/Gameplay.unity");
    }
}
```

3. Editor validation: wrapper fields ship with tri-state coloring (Addressable cyan / dangling &
   missing-from-build red / disabled yellow / normal white) and one-click fix buttons (add to Build Settings /
   enable / make Addressable). With Odin installed these come from the Odin processor panel; without Odin a
   native PropertyDrawer fallback provides the same capability.

### Design Boundaries

- **Odin Inspector boundary** — Odin is a panel styling enhancement only: `SceneAssetWrapper` Inspector
  effects (drag-assign, coloring, one-click fixes) come from the Odin processor panel when installed, and from
  the native PropertyDrawer fallback (`SceneAssetWrapperDrawer`) otherwise; `SceneModuleConfigSO` settings
  remain editable in both environments (native `SceneModuleConfigSOEditor` fallback without Odin). The
  pure-code path (`FromScenePath` construction, `SceneAsset` code assignment, TryGet family) always works.
- **Addressable scenes are not loaded by SceneModule** — with Addressables installed the wrapper provides the
  address (`Address` / `TryGetAddress`); load and unload directly through the Addressables API
  (`Addressables.LoadSceneAsync(wrapper.Address)`).
- **Do not additive-load the same path twice** — Unity loads two scene instances while tracking records one
  path; `UnloadScene` unloads only one of them and the leftover instance escapes tracking.
- **Bootstrap split of duties** — at runtime `SceneModule` only holds the `bootstrapScene` reference for user
  code to read (`BootstrapSceneAssetWrapper`: the instance serialized field wins; when unset it falls back to
  the global bootstrap scene on the `SceneModuleConfigSO` config asset) and performs no automatic flow; Build
  Settings index 0 and force-opening the Bootstrap scene on Play are handled by the editor
  `BootstrapSceneHelper` (enabled in `Tools → Aesir → Modules → Scene Module Settings`, off by default).
- **No cross-scene payload** — pass data across scenes via framework MiniEvents or a shared Model; async
  driving is provided only through the adapter assembly when the project contains UniTask (see "UniTask
  Adaptation"), no other async abstractions are built in.

### Directory Structure

```
Runtime/Scene/                     # joins the core runtime assembly (layer-root anchor)
├── SceneModule.cs                 # Scene management singleton (static facade + coroutine/UniTask dual-driving: load / unload / reload / activate / events / DDOL)
├── SceneModuleConfigSO.cs         # Module-global config asset (singleton: bootstrap-scene fallback + progress cap, Resources fallback + custom loader)
├── SceneAssetWrapper.cs           # Serializable scene reference (GUID anchor + state machine)
├── SceneAssetWrapperState.cs      # Reference state machine
├── SceneAssetWrapperUnsafeReason.cs
├── SceneAssetWrapperAddressablesBridge.cs  # Addressables capability static bridge
└── Exceptions/                    # Dedicated exception family
Runtime/Integration/UniTask/       # UniTask adapter assembly (Runestone.AesirModules.UniTask, gated by the AESIR_MODULES_UNITASK define)
└── SceneModuleUniTask.cs          # Awaitable scene load/unload adaptation API
Editor/Scene/                      # joins the core editor assembly (layer-root anchor)
├── SceneEditorSettings.cs         # Editor settings singleton (Bootstrapper toggles & paths; display attributes wrapped in #if ODIN_INSPECTOR — zero Odin dependency in the data layer)
├── SceneModuleSettingsWindow.cs    # Scene Module Settings window (native IMGUI fallback, holds the menu entry, routes via OdinWindowOpener)
├── OdinInspector/                  # Folded into the Odin editor assembly
│   └── SceneModuleSettingsWindowOdin.cs  # Odin-flavoured settings window (InlineEditor of the settings singleton; joined via asmref, excluded entirely without Odin)
├── BootstrapSceneHelper.cs        # Bootstrap scene registration tool (off by default)
├── SceneModuleConfigAssetInitializer.cs  # explicit, idempotent SceneModuleConfig creation entry point (not run on import; menu lives in Editor/Common/ModuleConfigAssetsMenuItem.cs)
├── SceneEditorSettings.cs         # Editor persisted settings
├── Tests/                         # EditMode tests (SceneAssetWrapper 27 cases + SceneModule 24 cases, incl. the static-facade contract); real load success paths covered by the PlayMode suite in the package-root Tests/Runtime
├── OdinInspector/                 # SceneAssetWrapper Processor (joined via asmref)
└── Addressables/                  # Addressables glue implementation (joined via asmref)
Editor/UniTask/
└── AesirUniTaskDefineKeeper.cs    # AESIR_MODULES_UNITASK define keeper (adds/removes the global symbol based on assembly presence; UPM installs are left to versionDefines)
```

## Binder Component Binding (Odin optional)

The component skeleton (`BinderAssistant` / `BinderTag` / `BinderInfo` / `[BinderBaseType]`) lives in
`Runtime/UI/OdinInspector/Binder/` and joins the all-platform `Runestone.AesirModules.OdinInspector` via asmref,
shipping with the player build; code generation, validation and the Inspector toolchain live in
`Editor/UI/OdinInspector/Binder/` and join the editor-only `Runestone.AesirModules.Editor.OdinInspector` via
asmref, so they never enter the player build (requires Odin Inspector; without it both assemblies are excluded
entirely). Its type selectors (component/base-class ValueDropdowns) strongly depend on Odin Inspector.

- `BinderTag` marks child objects that need bound references (1 component bound by default); its "bound
  component count" declares how many components to bind on that object. The hierarchy context menu
  `GameObject/Aesir/` attaches `BinderAssistant` / `BinderTag` to selected objects in one click.
- `BinderAssistant` sits on the panel root. "Build Binding Units" incrementally maintains the binding list
  from the tags (each entry records component type, field name, and binding path). Two generation modes are
  supported (default "Same-Script Incremental"): "Same-Script Incremental" only replaces the
  `#region 绑定字段（自动生成）` block (fields + `BindComponents` method, fully-qualified and self-contained)
  inside the target `*.cs`, leaving everything outside the region to the developer — a scaffold is created
  automatically when the file does not exist; "Partial Class" produces the hand-written partial `*.cs`
  (generated once) and an auto-maintained file (suffix selectable, default `.designer.cs` — collapsed by
  default in Rider, recommended for Rider users). Generated bound fields are grouped under a `TitleGroup` (
  "绑定字段（自动生成）") marking them as Binder-maintained. Both modes auto-attach the generated component and
  bind once after compilation.
- The generated script's base class is selectable from a dropdown: built-in `MonoBehaviour`, the pre-selected
  Aesir panel/window family (`AesirBasePanel`, `AesirBasePanelView<T>`, `AesirBasePanelViewController<T>`,
  `AesirBaseWindow`, `AesirBaseWindowView<T>`, `AesirBaseWindowViewController<T>` — the core assembly cannot
  reference the Odin assembly back to carry the attribute, so the Binder pre-selects them via typeof; on a
  Canvas-root object the default base is `AesirBaseWindow` and the default script name gets the `Window`
  suffix, while panel roots keep `Panel`), and user classes marked with `[BinderBaseType]` (requires
  referencing `Runestone.AesirModules.OdinInspector`); for the Aesir generic panel/window bases, pick a
  concrete Context type from the "Context 类型" dropdown (project-wide AbstractContext derivatives; the
  placeholder is never emitted into generated code).
- The default namespace and the partial suffix candidate list are persisted in-editor via ScriptableSingleton.
- Code generation is pure text assembly, covered by the EditMode test assembly
  `Runestone.AesirModules.Tests.Editor.OdinInspector` (package-root `Tests/Editor/OdinInspector/`; the Binder
  depends on Odin types, so its tests compile with that Odin-gated assembly); `IComponentBinder` remains the
  extension point for custom binders.

## Script Doc Generator Module (requires Odin)

The reflection analysis layer and editor tooling live in `Editor/ScriptDocGenerator/OdinInspector/` (including
`Reflection/`) and join the editor-only `Runestone.AesirModules.Editor.OdinInspector` via asmref, so they never
enter the player build; the user-facing `[Summary]` / `[ReferenceLinkURL]` attributes live in
`Runtime/ScriptDocGenerator/OdinInspector/Attributes/` and join the all-platform
`Runestone.AesirModules.OdinInspector` via asmref, shipping with the player build. **Hard dependency on Odin
Inspector** — without it both assemblies are auto-excluded entirely. Namespace
`Runestone.AesirModules.ScriptDocGenerator` (.Editor).

- **Script Doc Generator** — analyzes C# type information via reflection to generate structured API
  documentation: fully offline, millisecond-fast for single types, incremental generation (preserves
  hand-written content after `## Additional Notes` and any Front Matter), Markdown output ready for AI
  knowledge bases; parameter/returns/remarks/typeparam description columns end to end (Zensical generator);
  customizable output path (defaults to `<project root>/ScriptDocGenerator/`, outside Assets so no .meta
  files) / namespace subfolders / file extension / four type-source granularities (single type, multiple
  types, single assembly, multiple assemblies — the assembly dropdown lists script assemblies only),
  extensible via `DocGeneratorSettingsSO`, `IAnalysisDataFactory`, and `IAttributeFilter`. Entry point:
  `Tools → Aesir → Modules → Script Doc Generator`; a UI-free static API is also available outside the panel
  (`ScriptDocGeneratorAPI.GenerateDocsForType/ForTypes/ForAssembly/ForFolder`, accepting assembly names and
  folder paths, with optional Default / Zensical / custom settings) for automation scripts and AI assistants
  to call directly.
- **Summary Tool** — Project window context menu (`Assets → Script Doc Generator → Process Summary`) syncs XML
  `<summary>` comments and the `[Summary]` attribute with the attribute as the authoritative source
  (attribute-first, XML fallback): Sync (aligns both, keeps both) / Replace (collapses to a single
  attribute) / Remove (removes attributes, with confirmation) modes, batch processing with a single asset
  refresh, quote escaping, line-ending preservation, preprocessor-directive aware, auto-adds the `using`
  directive.
- **Custom attributes** — `[Summary]` (readable at runtime via `GetSummary()`), `[ReferenceLinkURL]` (attaches
  documentation links to types).

See [Documentation~/script-doc-generator.md](./Documentation~/script-doc-generator.md) (Chinese) for full
documentation.

## AI Skill Pack (Tuanjie Cowork / Codely CLI)

All Aesir AI skills now live in one all-in-one extension at the repository root: [
`.codely-cli/extensions/AesirFrameworkGame/`](../../../.codely-cli/extensions/AesirFrameworkGame/) (shared by
`AesirArchitecture` and `AesirModules`), and no longer ship inside a single package. The five module skills
relevant here are `aesir-ui` (panels / windows / masks / world-space UI), `aesir-events` (Script
subscription / priorities / filters), `aesir-audio` (SFX / BGM / volume persistence), `aesir-scene` (scene
switching / progress / additive tracking) and `aesir-save` (save slots / transactional writes / backup
fallback / version migration); the same extension also carries the architecture skills they build
on plus the `aesir-router` entry point. **Dependency gate**: when RAM or RAA is missing, the AI reads memory

See [`TuanjieCowork~/README.md`](./TuanjieCowork~/README.md) for download and install instructions.

> Skills live under `.codely-cli/` and `~`-suffixed folders — invisible to the AssetDatabase, never in the
> unitypackage, so AI content does not land in any Unity project.

## Samples

- **Browsing / downloading this repository directly**: samples live in the package's `Samples/` folder, ready
  to view and run.
- **Git URL install**: Package Manager → select this package → `Samples` tab → import on demand (sources are
  kept in the package's hidden `Samples~/` folder, excluded from builds).
- **unitypackage import**: samples ship inside the package and run right after import.

Currently provided:

| Sample                | Description                                                                                                                                                                                                                                     |
|-----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Events/01_KeyPress`  | Basic event-module publish-subscribe sample: a key press publishes an event, Script subscription + handle unbinding                                                                                                                             |
| `Events/02_Filters`   | Subscriber-filter sample: Space publishes an alarm with chained `WithTag` + `InsideCollider2D` filters, R publishes an `OnlySelf` family order; in-scene contrast groups (inside/outside/untagged, family/unrelated) visualize precise delivery |
| `Events/03_SOAsset`   | SO assetization sample: `ScoreEventAsset.asset` configures the event payload (SubclassSelector dropdown); the `UnityEventOnAesirEvent` bridge component chains UnityEvent callbacks in the Inspector with zero code                             |
| `Audio/01_BasicUsage` | Audio module basic-usage sample: SFX playback (with pitch jitter), BGM crossfade switching, 3-channel volume and mute persistence                                                                                                               |
| `UI/01_BasicUsage`    | UI module basic-usage sample: panels and Canvas-root windows cooperating, runtime single/stacked mask switching comparison, close-on-mask-click, fullscreen loading window with payload auto-close                                              |

## License

MIT


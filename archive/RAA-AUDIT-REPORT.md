# RAA Over-Defensive Programming Audit — Orca item 2

**Scope:** `Assets/Runestone/AesirArchitecture/Runtime/**` (primary), `Assets/Runestone/AesirModules/Runtime/**` (secondary, labeled RAM).
**Baseline:** `4a671202` (v0.36.2 = `origin/main`), branch `yuumixcode/raa-audit`. Read-only; no files modified.

## 0. Critical baseline fact — the three flagged commits are NOT in this tree

`git merge-base --is-ancestor` returns **NO** for all three against HEAD. They exist only on local `main`:

| Commit | Subject | In this worktree? |
|---|---|---|
| `11895e6b` | refactor(raa): 精简 Runtime 注释并加固 Context 生命周期边界 | **NO** |
| `7c7b7262` | fix(observable): 批量操作按实际物化元素数结算，不再信任源自报 Count | **NO** |
| `f5a04e2a` | fix(ram): 模块重复实例不再连带销毁宿主物体整树 | **NO** |

Consequently **no finding below is one of those three commits**, and nothing here double-counts them. Their subjects are, notably, *the same shape* as the two examples the owner already reverted (Context lifecycle hardening; not trusting a source's self-reported Count) — which is useful calibration: this audit found the *same instincts* surviving in older code, in the same files, just not in those commits. I verified the reverts landed by diffing HEAD against each commit; the `Destroy(gameObject)` at `AesirModules.cs:83` and `SaveModule.cs:137` is still the pre-`f5a04e2a` form, and `CloneCollection.cs:42-61` still trusts `TryGetNonEnumeratedCount`.

## 1. Ranked findings

### F1 — `AbstractContext.InitializePendingModules` re-snapshots until quiescent
**`AbstractContext.cs:475-497`** (loop), doc at `:438-443`. Confidence: **high**. Not a recent commit (`4fe0aa15`).

- **Triggering scenario:** a module's `OnInitialize` calls `RegisterModel`/`RegisterService`. The framework's own doc at `:439-442` describes exactly this and designs the loop around it.
- **Why discipline should prevent it:** registration belongs in `Configure` — this is the owner's own stated rule, and it is the *same* defect class as the reverted "Service registering a Model during initialization". Registration during init also silently violates the two-phase contract: `Initialized` is still `false`, so `RegisterModel` early-returns at `:175-178` and the new module is never initialized in that pass. **Zero production or sample code does this** — I grepped `OnInitialize` across `Samples/` and `AesirModules/Runtime/`: no hits that register.
- **What defense was added:** a `while (true)` outer loop that re-calls `locator.GetAll()` until a full pass initializes nothing; plus `ICanInitialize.Initialized` being consulted as a skip-guard at `:483` purely to make that loop terminate.
- **Cost:** complexity in the most safety-critical method in the package; an extra full `GetAll()` pass (a `List<T>` materialization, `GenericLocator.cs:152`) on *every* context initialization even in the normal case — the loop always runs one terminating pass. It also makes "modules may register during init" look like a supported contract in the public XML docs, which is misleading.
- **Recommendation: revert** to a single `foreach` over one snapshot. Keep `Initialized` as a public read-only flag (it is part of `ICanInitialize`), but drop the skip-guard and the loop.

### F2 — `GenericLocator.GetAll()` materializes a snapshot to survive mutation during enumeration
**`GenericLocator.cs:150-159`**, contract in `IGenericLocator.cs:74-79`. Confidence: **medium-high**. Not a recent commit (`4fe0aa15`).

- **Triggering scenario:** a consumer enumerates `GetAll()` while registering/unregistering. The interface doc at `:76` names the case explicitly: "模块初始化过程中动态注册新模块，不会抛'集合已修改'异常".
- **Why discipline should prevent it:** it is the same caller bug as F1 — registering from `OnInitialize`. Nothing else in the package enumerates and mutates concurrently; `GetAll` has exactly two runtime callers (`AbstractContext.cs:304`, `:309`, both in `Dispose`, which mutates only *after* both loops), plus `InitializePendingModules` at `:481`.
- **What defense was added:** a `new List<T>(capacity)` copy per call, and a documented "modification-safe snapshot" contract on the public interface.
- **Cost:** an allocation per call on the init/shutdown cold path (acceptable per the doc), but the real cost is the **public contract**: `IGenericLocator<T>` now promises mutation-during-enumeration safety, so any future implementation must honor a guarantee no correct caller needs. Also note `GetAllEntries()` at `:173` duplicates the same promise for a diagnostics-only member.
- **Recommendation: document-only / keep the copy, drop the promise.** The allocation is cheap and `Dispose`'s `Reverse()` needs a stable sequence anyway. Reword `IGenericLocator.cs:74-79` to "snapshot at call time" without framing mutation-during-enumeration as supported. Revert only if you also revert F1 and want the allocation gone.

### F3 — `AesirTimerState.Uninitialized` is unreachable; the whole state exists for a phantom
**`AbstractTimer.cs:523-526`** (dead branch), `AesirTimerState.cs:24-28`, `AesirTimerText.cs:56-57` + `:79-80`, `AesirTimerSnapshot.cs:23-24`. Confidence: **high**. Not a recent commit.

- **Triggering scenario:** the doc claims two: (a) an instance with `totalTicks == 0`, and (b) "a `[SerializeReference]`-deserialized residual that was never really constructed".
- **Why discipline should prevent it — both are impossible:**
  - (a) `totalTicks == 0` sets `_finished = true` in the constructor (`AbstractTimer.cs:141-145`) *and* in `Restart` (`:297-301`). `State` checks `_finished` **first** (`:513-516`) and returns `Finished`. The `_totalTicks == 0` branch at `:523` is therefore unreachable — I verified the ordering and both writers.
  - (b) Neither `AbstractTimer` (`:41`) nor `AesirTimer` (`AesirTimer.cs:45`) carries `[Serializable]` (confirmed: the only attributes in the whole `Timer/` folder are the two `[RuntimeInitializeOnLoadMethod]`s), and every concrete constructor is `internal` (`CountdownTimer.cs:18`, `RepeatingTimer.cs:25`, `NextFrameTimer.cs:21`, `StopwatchTimer.cs:21`, `IntervalTimer.cs:35`, `FrequencyTimer.cs:24`). Unity cannot deserialize a non-`[Serializable]` type, and no external code can construct one. `AesirTimerDrawer.cs:12-17` independently confirms the drawer never sees a managed reference for a plain field.
- **What defense was added:** an enum member, a branch, a dedicated color (`AesirTimerText.cs:36`), two `default:` switch arms, and a `HasTimer`-vs-`Uninitialized` distinction documented as "two different things" (`AesirTimerSnapshot.cs:23-24`).
- **Cost:** dead code across four files; a misleading doc that tells future maintainers a phantom state is real; a `default:` arm that silently absorbs it instead of failing.
- **Recommendation: revert.** Delete `Uninitialized`, the `:523-526` branch, `UninitializedColor`, and the `default:` arms' phantom rationale. Keep `HasTimer` — that one guards a genuinely reachable case (a null field, `AesirTimerSnapshot.cs:87-88`).

### F4 — `CapabilityExtensions.GetModel`/`GetService` second-line "registered but not initialized" guard
**`CapabilityExtensions.cs:36-42` and `:66-75`**, doc at `AbstractContext.cs:229-231` / `:251-253`. Confidence: **high for the guard, medium for the message**. Not a recent commit.

- **Triggering scenario:** a module calls `GetModel<T>()`/`GetService<T>()` during its own `OnInitialize` for a dependency registered later (or, for `GetService`, any Model-phase call).
- **Why discipline should prevent it:** it is a registration-order mistake in `Configure` — pure human discipline, and `AbstractContext.Initialize`'s own doc at `:422` already states the rule ("开发者需保证注册顺序满足依赖关系"). For the `GetService` half the trigger is *doubly* unreachable by correct code: `IModel` does not inherit `ICanGetService` (`IModel.cs:11`), so a standard Model cannot even compile the call. The only way to reach it is a Model that deliberately opts into `ICanGetService` — which is what the test at `CapabilityExtensionsTests.cs:239` (`ServiceHungryModel : AbstractModel, ICanGetService`) does. That test is a synthetic broken input no correct caller produces, and the file's own remark at `:133-136` admits it.
- **What defense was added:** an `Initialized` check plus a two-paragraph diagnostic (`:70-74` enumerates two causes with fix instructions) on top of `IContext.GetModel`'s existing "not registered" throw.
- **Cost:** an extra branch + interface property read on the **hottest path in the package** — every `GetModel`/`GetService` from every View, Controller, Command and Query. Plus a large exception message that is only ever seen by code that is already wrong.
- **Recommendation: revert the guard, keep a one-line throw.** If you want the ordering error to be loud, let `AbstractContext.GetModel`'s existing "not registered" exception stand, or throw a *short* message. Delete `ModelWithServiceCapability_DuringInit_ThrowsWithTwoPhaseHint` (`CapabilityExtensionsTests.cs:138-146`) along with it, and `ServiceHungryModel` at `:239`. Note: reverting this makes `ICanInitialize.Initialized` nearly vestigial — check whether F1's loop is its last real consumer before removing it.

### F5 — `ResetStaticsAssistant` isolates every reset callback with try/catch
**`ResetStaticsAssistant.cs:76-85`**, rationale at `:59-64`. Confidence: **medium** (lean keep). Not a recent commit.

- **Triggering scenario:** a generic singleton's reset callback throws — the doc names "Disable Domain Reload 下 `OnDispose` 访问已被上一局销毁的 MonoBehaviour".
- **Why discipline should prevent it:** an `OnDispose` that dereferences a destroyed `MonoBehaviour` is a caller bug. But this one sits close to the "Unity runtime reality" carve-out: with Domain Reload disabled, correct-looking teardown code genuinely can touch an object the engine already destroyed. `AbstractContext.cs:71-73` makes the same argument.
- **What defense was added:** per-callback `try/catch` that logs a Warning and continues, so one failure cannot leave every other singleton stale.
- **Cost:** near zero on the normal path (domain-load cold path, one `try` per callback). The real cost is that it **converts a fail-fast into a Warning**, which can mask a genuine teardown bug — and it contradicts the package's own stated fail-fast posture elsewhere (`MiniEvent.cs:66-67`, `AbstractTimer.cs:413`, `AesirPlayerLoop.cs:353`).
- **Recommendation: keep, but document-only.** The Domain-Reload-off case is a legitimate Unity reality and the blast radius (every other singleton left stale) is worse than a swallowed exception. Flag it as the one place RAA deliberately does *not* fail fast, so the inconsistency reads as intentional rather than accidental.

### F6 — `AbstractContext.Dispose` `finally` block for teardown invariants
**`AbstractContext.cs:318-327`**, rationale at `:285-291`. Confidence: **medium-high (keep)**. Not a recent commit — and note `11895e6b` went *further* here (per-module isolation + `ExceptionDispatchInfo` rethrow), which is now reverted. HEAD is the moderate version.

- **Triggering scenario:** a module's `Dispose` or `OnDispose` throws, leaving the singleton pointing at a half-disposed context.
- **Why discipline should prevent it:** a throwing `Dispose` is a caller bug. Same Domain-Reload nuance as F5.
- **What defense was added:** `finally` that forces `Initialized = false` and clears `_instance` (guarded by `ReferenceEquals`, `:323`).
- **Cost:** negligible; a `try/finally` on a shutdown cold path. `ReferenceEquals` correctly avoids clobbering a newer instance.
- **Recommendation: keep.** This is the cheap, correct half of the hardening — it prevents a zombie singleton without swallowing anything. Worth contrasting with the reverted `11895e6b` version, which added per-module `try/catch` + `ExceptionDispatchInfo` and *did* swallow: that is the line between legitimate and over-defensive.

### F7 — `CloneCollection.EnumerableCollection` null-array branch
**`CloneCollection.cs:134-146`**. Confidence: **medium**. Not a recent commit.

- **Triggering scenario:** `AsEnumerable()` called on a `default(CloneCollection<T>)` (array never assigned).
- **Why discipline should prevent it:** `AsEnumerable()` has exactly two callers, `ObservableList.cs:129` and `:281`, both on a value freshly constructed by `new CloneCollection<T>(...)` inside a `using` — `array` is always assigned there. `CloneCollection` is `internal struct` with no other construction path.
- **What defense was added:** a null branch substituting `Array.Empty<T>()` and `count = 0`.
- **Cost:** one branch in a cold constructor; a `T[]?` nullable annotation that invites the "maybe null" reading. It also hides the real failure: a `default` clone would silently enumerate as empty instead of throwing.
- **Recommendation: revert** (make the parameter non-nullable and drop the branch) **or document-only**. Low priority — it is inert, not harmful. Note `7c7b7262` rewrote this same constructor; if that commit is ever re-landed, re-check this branch.

### F8 — `AesirPlayerLoop` self-healing injection + per-frame throttle
**`AesirPlayerLoop.cs:123-143` (`EnsureInjected`), `:187-197` (throttle), `:79` (`_lastEnsureFrame`), `:244-245` (reset).** Confidence: **medium — this is the borderline case; I lean keep.** Not a recent commit (`4fe0aa15`).

- **Triggering scenario:** a third-party SDK calls `PlayerLoop.SetPlayerLoop` with its own cached copy, wiping RAA's injected subsystems and silently disabling every hook.
- **Why discipline should prevent it:** it cannot — this is squarely the "PlayerLoop overwritten by third-party SDKs" carve-out the owner named. Correct RAA code has no way to prevent it.
- **What defense was added:** `ContainsSystem<T>` detection before each insert, re-checked at domain load and on `Register`; a `Time.frameCount` throttle so N registrations in one frame cost one detection rather than 2N full-tree marshals; `_lastEnsureFrame = -1` on `Reset` so tests and domain reload get a fresh check.
- **Cost:** `Register` — a startup cold path, but the doc at `:113-121` concedes it breaks the "zero allocation" promise for steady-state per-frame registration without the throttle. Two static fields. The throttle means a wipe is healed at the *next* frame's first `Register`, not immediately — a bounded, documented window.
- **Recommendation: keep.** This is a genuine external-world hazard, not a caller bug, and the cost is well-argued and well-bounded. The one thing worth trimming is the throttle's `Reset` coupling at `:244-245` if `Reset` ever stops being called on domain load.

### F9 — `MonoLifecycleProxy.RegisterAuto` returns `default` for null
**`MonoLifecycleProxy.cs:237-240`**. Confidence: **medium (inconsistent, low cost)**. Not a recent commit.

- **Triggering scenario:** `RegisterAuto(null)`.
- **Why discipline should prevent it:** passing null is a caller bug — and the sibling `AddListener` at `:170-173` throws `ArgumentNullException` for exactly this.
- **What defense was added:** a silent early-return of `default`, which the caller then treats as a live handle.
- **Cost:** near zero, but it is an **asymmetry**: `AddListener(null)` throws, `RegisterAuto(null)` returns a handle that silently unsubscribes nothing. `RemoveListener` (`:203-222`) also has no null check, unlike `AesirPlayerLoop.Unregister` (`:214-217`) which does.
- **Recommendation: revert to `throw new ArgumentNullException(nameof(obj))`** for consistency with `:170-173`, or document-only if you want `RegisterAuto` to stay total. Also reconcile `RemoveListener`'s missing null check with `AesirPlayerLoop.Unregister:214-217`.

### F10 — `AbstractSubmodule._disposed` idempotency flag
**`AbstractSubmodule.cs:22`, `:51-62`.** Confidence: **low-medium (keep)**. Not a recent commit.

- **Triggering scenario:** `Dispose` called twice — framework teardown plus a manual call.
- **Why discipline should prevent it:** double-dispose is a caller bug. But `AbstractContext.Dispose` (`:300-327`) can legitimately re-enter if a module disposes a peer, and `UnregisterModel` (`:339-346`) disposes then removes, after which a later `Context.Dispose` would not see it — so the paths are already mostly disjoint.
- **What defense was added:** a `bool _disposed` early-return, plus `Initialized = false` on dispose (`:61`) with the rationale at `:29-31` that a replaced instance must not claim to be initialized.
- **Cost:** one bool per module. Negligible.
- **Recommendation: keep.** `IDisposable` idempotency is a normal .NET contract and the flag is one byte. The `Initialized = false` reset is the more interesting half — it exists so `CapabilityExtensions`' guard (F4) reports correctly after a dynamic replacement; if F4 is reverted, revisit whether `:61` is still needed.

### F11 — `IGenericLocator.GetAllEntries()` exists only for a near-miss diagnostic
**`IGenericLocator.cs:81-93`, `GenericLocator.cs:173-174`, `AbstractContext.cs:405-418`.** Confidence: **medium (lean keep)**. Not a recent commit.

- **Triggering scenario:** `Register<Concrete>` then `Get<IInterface>` — key mismatch. `BuildNearMissHint` walks all entries to say "you registered under X but queried Y".
- **Why discipline should prevent it:** pure caller bug, and already documented at `IGenericLocator.cs:17-19`.
- **What defense was added:** a **public** interface member (`GetAllEntries`) whose entire purpose is a nicer exception message on an already-failing path.
- **Cost:** public API surface on `IGenericLocator<T>` that every implementor must provide, for a diagnostic. Zero normal-path cost — `AbstractContext.cs:402` confirms it runs only inside the throw.
- **Recommendation: keep.** This is the cheapest possible form of the pattern: no normal-path cost, no behavior change, and it converts a genuinely confusing failure into an actionable one. Worth noting as the *good* version of defensive work, in contrast to F4 which puts its cost on the hot path.

### F12 — `AbstractContext` instance reentrancy guard
**`AbstractContext.cs:57`, `:113-132`.** Confidence: **medium-high (keep)**. Not a recent commit.

- **Triggering scenario:** `Configure` or a module's `Initialize` accesses `Instance`, recursing until `StackOverflowException`.
- **Why discipline should prevent it:** documented as forbidden at `:93-95`. But `StackOverflowException` is **uncatchable and kills the process** — there is no diagnostic, no stack trace, no log. That is categorically worse than any other caller bug in this audit.
- **What defense was added:** a static `bool _initializing` with `try/finally` reset, throwing an `InvalidOperationException` carrying the fix instructions.
- **Cost:** one static bool, a branch on the *first-access* path only (`:108` returns early once cached). Zero steady-state cost.
- **Recommendation: keep.** Converting an unkillable process crash into an actionable exception is the highest value-per-byte defense in the package. This is fail-fast, not fail-safe — it adds no fallback path.

## 2. Strongest legitimate defenses I deliberately did NOT flag

For calibration — these looked defensive on a first pass and I judged them correct:

1. **`CloneCollection` materializing before write** (`CloneCollection.cs:40-94`, `ObservableList.cs:126-131`, `:279-284`, `ObservableHashSet.cs:194`, `:234`). `AddRange(this)` / `InsertRange(i, this)` on a collection that is its own source is legal, ordinary BCL usage, and without the clone it throws "collection was modified". Correct callers hit this. **Note:** the *specific* `TryGetNonEnumeratedCount` trust at `:42-61` is the reverted `7c7b7262` topic, not flagged here.
2. **`GenericLocator` insertion-order list** (`GenericLocator.cs:31-33`, `:150-159`). Relying on `Dictionary` enumeration order has no .NET contract. This is correctness, not defense.
3. **`FindObjectsInactive.Include` in the singleton getters** (`AesirArchitecture.cs:83`, `MonoLifecycleProxy.cs:498`, `RemoveListenerOnSceneUnloadedTrigger.cs:53`, `AesirModules.cs:65`). An inactive pre-placed instance never runs `Awake`; `Exclude` would create a duplicate and silently discard the Inspector config. Real Unity behavior.
4. **`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` static resets** (`AesirArchitecture.cs:147-151`, `MonoLifecycleProxy.cs:130-134`, `RemoveListenerOnSceneUnloadedTrigger.cs:112-116`, `AbstractTimer.cs:355-356`, `ResetStaticsAssistant.cs:66`). Domain Reload disabled is an explicit Unity setting; the docs at `MonoLifecycleProxy.cs:126-128` correctly explain why fake-null alone is insufficient.
5. **`AbstractTimer.Reset` re-marking live instances** (`AbstractTimer.cs:363-381`). With Domain Reload off, managed timer objects survive across Play sessions; without the `_registered`/`_createdPassId`/`_paused` reset, `Restart` silently no-ops. Documented at `:360-362`.
6. **`IntervalTimer.EndEpsilon`** (`IntervalTimer.cs:25`, `:61-66`). Float accumulation residual, not a caller bug — a real numeric hazard, with a real consequence (timer never leaves the registry).
7. **`AesirPlayerLoop` pending-command deferral** (`AesirPlayerLoop.cs:169-176`, `:219-226`, `:294-302`, `:358-365`) and **`MonoLifecycleProxy` pending-change queue** (`:182-190`, `:205-209`, `:353-375`). Registering/unregistering a hook from inside a hook is legitimate and common; snapshot semantics match native C# multicast delegates.
8. **`RemoveListenerOnSceneUnloadedTrigger.ClearState` on destroy** (`:92-101`). With DDOL off, the host dies with its scene while other scenes' buckets still hold handles; skipping the flush leaks listeners permanently.
9. **`AutoRemoveListenerHandle.Dispose` nulling its callback** (`AutoRemoveListenerHandle.cs:44-48`). It is a `struct` — copies share no state, so idempotency is the only way `using` + manual calls can coexist.
10. **Public-entry null checks** — `MiniEvent.AddListener` (`:47-50`, `:125-128`), `AesirPlayerLoop.Register` (`:161-164`) and `Unregister` (`:214-217`), `GenericLocator.Register` (`:50-53`, `:74-82`), `ObservableList.AddRange`/`InsertRange`/`ForEach` (`:120-123`, `:239-242`, `:257-260`, `:274-277`, `:363-366`), `AbstractContext.RegisterModel`/`RegisterService` (`:159-162`, `:200-203`). Boundary validation at public API entry, explicitly carved out as legitimate.
11. **`AesirArchitectureDebug` `[Conditional]` stripping** (`AesirArchitectureDebug.cs:46`, `:57`, `:66`, `:77`, `:113`, `:128`). Compile-time removal, zero runtime cost.
12. **RAM: `EventModule` per-subscriber catch** (`EventModule.cs:194-202`). One misbehaving Script subscriber should not abort dispatch to the rest — external user code, and the log carries subscriber identity + event name.
13. **RAM: `TransactionalSaveManager` catch filters** (`:85`, `:168-175`). Narrow `when` filters on `IOException` / `CryptographicException` / `FormatException` around real file I/O and untrusted on-disk bytes — textbook boundary defense, and they return typed `SaveResult`/`LoadResult` rather than swallowing.
14. **RAM: `SceneModule` `OperationCanceledException` swallows** (`:887-890`, `:914-917`, `:958-961`). Host destroyed mid-await; the `finally` at `:891-897` does the actual cleanup. Cancellation is a normal control-flow signal here, not an error.
15. **RAM: `AesirModules.OnDestroy` / `AudioModule.OnDestroy` instance guards** (`AesirModules.cs:99`, `AudioModule.cs:273`). `_instance != null && _instance == this` — the `!= null` is redundant given `== this`, but it is one comparison on a destroy path.

## 3. RAM (secondary) — separate section

Beyond items 12-15 above (all judged legitimate), RAM's older code is **cleaner than RAA's** on this axis. Two small notes:

- **`AesirModules.cs:83` and `SaveModule.cs:137` still `Destroy(gameObject)`** for a duplicate instance, destroying the whole host tree including user scripts. This is the pre-`f5a04e2a` form. It is a *real* bug, not over-defense, and it is already covered by that commit — **flagged only so it is not double-counted**, and to note that `UIModule.cs:141`, `UIRoot.cs:194`, `AudioModule.cs:254`, `SceneModule.cs:431`, `EventModule.cs:364` are the other five duplicate-instance sites worth checking for the same shape.
- **`AesirModulesDebug.cs:31`** — `_ => throw new ArgumentOutOfRangeException` in a switch over the private 4-value `Tags` enum (`:110-116`) with all four cases covered. Unreachable, costs nothing, but it is a dead arm. **Recommendation: document-only / leave.** Confidence: low.

No over-defensive pattern in RAM rises to the level of F1-F4. RAM's `try/catch` usage is concentrated at genuine external boundaries (file I/O, user Script subscribers, async cancellation), and its null guards are at public entry points.

## 4. Overall judgment

RAA's older code has **isolated cases, not a systemic over-defense problem** — but the isolation is uneven, and the pattern is concentrated in exactly one subsystem. Of twelve findings, only four (F1, F3, F4, and to a lesser degree F2/F7) are ones I would actually revert; the rest are cheap, cold-path, or guard against genuine Unity realities, and several (F6, F11, F12) are better described as well-engineered fail-fast than as defensive bloat. The real signal is that the same three instincts keep recurring in `AbstractContext`/`GenericLocator`/`AbstractTimer`: (i) treating "module registers during initialization" as a supported contract rather than a caller bug (F1, F2), (ii) building state and branches for states that the constructor makes unreachable (F3, and the `Initialized` half of F10), and (iii) layering a second diagnostic guard on top of an existing throw, and paying for it on the hot path (F4). Notably, F1 and F4 are the *same* defect class as the two examples the owner already reverted, and F3's phantom-state reasoning is the same shape as the reverted "self-reported Count disagrees with enumeration" — which suggests the reverts were correct calls on a genuine recurring habit rather than one-off over-reactions. The habit does not extend to RAM, whose defensive code sits at real boundaries. My recommendation is a narrow cleanup: revert F1, F3, F4 (and F2/F7 as documentation or dead-branch trims), keep F5/F6/F8/F11/F12 with their existing rationale, and fix F9's asymmetry. None of this requires new runtime guards, new public API, or new tests — the fix is deletion.

---
title: UIModule
description: "Runestone.AesirModules.UIModule 的 API 文档"
---

# `UIModule`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

**继承链:** `System.Object` → `UnityEngine.Object` → `UnityEngine.Component` → `UnityEngine.Behaviour` → `UnityEngine.MonoBehaviour` → `Sirenix.OdinInspector.SerializedMonoBehaviour` → `Runestone.AesirArchitecture.AesirMonoBehaviour` → `UIModule`

**实现接口:** `Sirenix.Serialization.ISupportsPrefabSerialization`，`UnityEngine.ISerializationCallbackReceiver`

## 声明

``` csharp
[DisallowMultipleComponent]
[DefaultExecutionOrder]
public class UIModule : Runestone.AesirArchitecture.AesirMonoBehaviour, 
Sirenix.Serialization.ISupportsPrefabSerialization, 
UnityEngine.ISerializationCallbackReceiver
```

UI 管理器（MonoBehaviour 单例）。Panel 与 Window 生命周期分别由对应 partial 文件实现， 本文件持有共享单例、预制体、资源加载器与 UIRoot 状态。

**备注**

是否加入 DontDestroyOnLoad 场景由序列化字段 dontDestroyOnLoad 控制， 仅在本物体为根物体（场景预放置）时生效；运行时自动创建的实例挂载在 AesirModules 宿主下， 实际是否 DDOL 跟随宿主的 dontDestroyOnLoad 决策。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`UIModule()`](#constructor-uimodule) | — |

</div>

### UIModule() {#constructor-uimodule}

``` csharp
public UIModule()
```

## 属性

**声明的属性**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`UICamera`](#property-uicamera) | UI 专用相机。正交、depth=1、cullingMask=含 UI 层 (5) 和 TransparentFX 层 (1)。 |
| [`RegisteredPrefabs`](#property-registeredprefabs) | — |
| [`RegisteredPanels`](#property-registeredpanels) | — |
| [`RegisteredWindows`](#property-registeredwindows) | — |
| [`PrefabSourcePaths`](#property-prefabsourcepaths) | — |
| [`AssetLoader`](#property-assetloader) | — |
| [`MaskMode`](#property-maskmode) | — |
| [`Root`](#property-root) | 当前模块使用的 UIRoot；首次访问时按既有规则发现或创建。 |
| [`DontDestroyOnLoadEnabled`](#property-dontdestroyonloadenabled) | 序列化的 DDOL 配置。只读访问不会修改场景或配置资产。 |
| [`Instance`](#property-instance) | 全局单例入口。 优先在已加载场景中查找预放置的实例；未找到时在 AesirModules（DDOL）下创建子物体。 |
| [`HasInstance`](#property-hasinstance) | — |

</div>

**继承的属性**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `destroyCancellationToken` | — | `MonoBehaviour` |
| `gameObject` | — | `Component` |
| `hideFlags` | — | `Object` |
| `transform` | — | `Component` |
| `enabled` | — | `Behaviour` |
| `isActiveAndEnabled` | — | `Behaviour` |
| `runInEditMode` | — | `MonoBehaviour` |
| `useGUILayout` | — | `MonoBehaviour` |
| `name` | — | `Object` |
| `tag` | — | `Component` |
| `animation` | — | `Component` |
| `audio` | — | `Component` |
| `camera` | — | `Component` |
| `collider` | — | `Component` |
| `collider2D` | — | `Component` |
| `constantForce` | — | `Component` |
| `hingeJoint` | — | `Component` |
| `light` | — | `Component` |
| `networkView` | — | `Component` |
| `particleSystem` | — | `Component` |
| `renderer` | — | `Component` |
| `rigidbody` | — | `Component` |
| `rigidbody2D` | — | `Component` |

</div>

### UICamera {#property-uicamera}

UI 专用相机。正交、depth=1、cullingMask=含 UI 层 (5) 和 TransparentFX 层 (1)。

**备注**

UIRoot 缺失或已销毁时返回 null：显式 == null 走 Unity 假 null 语义， 避免 ?. 绕过 Object 的重载 == 而返回已销毁对象的相机。

``` csharp
public Camera UICamera { get; }
```

### RegisteredPrefabs {#property-registeredprefabs}

``` csharp
public IReadOnlyDictionary<Type, GameObject> RegisteredPrefabs { get; }
```

### RegisteredPanels {#property-registeredpanels}

``` csharp
public IReadOnlyDictionary<Type, IUIPanel> RegisteredPanels { get; }
```

### RegisteredWindows {#property-registeredwindows}

``` csharp
public IReadOnlyDictionary<Type, IUIWindow> RegisteredWindows { get; }
```

### PrefabSourcePaths {#property-prefabsourcepaths}

``` csharp
public IReadOnlyDictionary<Type, string> PrefabSourcePaths { get; }
```

### AssetLoader {#property-assetloader}

``` csharp
public IUIAssetLoader AssetLoader { get; }
```

### MaskMode {#property-maskmode}

``` csharp
public UIMaskMode MaskMode { get; set; }
```

### Root {#property-root}

当前模块使用的 UIRoot；首次访问时按既有规则发现或创建。

``` csharp
public UIRoot Root { get; }
```

### DontDestroyOnLoadEnabled {#property-dontdestroyonloadenabled}

序列化的 DDOL 配置。只读访问不会修改场景或配置资产。

``` csharp
public bool DontDestroyOnLoadEnabled { get; }
```

### Instance {#property-instance}

全局单例入口。 优先在已加载场景中查找预放置的实例；未找到时在 AesirModules（DDOL）下创建子物体。

``` csharp
public static UIModule Instance { get; }
```

### HasInstance {#property-hasinstance}

``` csharp
public static bool HasInstance { get; }
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetPrefab(Type)`](#method-getprefab-type) | 获取面板或窗口类型对应的已注册预制体；未注册或类型为空时返回 null。 |
| [`GetPanel(Type)`](#method-getpanel-type) | — |
| [`ShowPanel(Type, object, string)`](#method-showpanel-type-object-string) | — |
| [`GetWindow(Type)`](#method-getwindow-type) | — |
| [`OpenWindow(Type, object, string)`](#method-openwindow-type-object-string) | — |
| [`GetPanel()`](#method-getpanel) | — |
| [`OpenWindow(object, string)`](#method-openwindow-object-string) | — |
| [`ShowPanel(object, string)`](#method-showpanel-object-string) | — |
| [`ShowPanel(TPayload, string)`](#method-showpanel-tpayload-string) | — |
| [`ContainPrefabAsset()`](#method-containprefabasset) | — |
| [`ContainWindowPrefabAsset(Type)`](#method-containwindowprefabasset-type) | — |
| [`PrewarmPanel(Type, string)`](#method-prewarmpanel-type-string) | — |
| [`PrewarmPanel(string)`](#method-prewarmpanel-string) | — |
| [`PrewarmWindow(Type, string)`](#method-prewarmwindow-type-string) | — |
| [`TryGetPanel(Type, ref IUIPanel)`](#method-trygetpanel-type-ref-iuipanel) | — |
| [`TryGetPrefab(Type, ref GameObject)`](#method-trygetprefab-type-ref-gameobject) | 尝试获取面板或窗口类型对应的已注册预制体，不输出键语义诊断。 |
| [`TryGetPrefabSourcePath(Type, ref string)`](#method-trygetprefabsourcepath-type-ref-string) | 尝试获取 path 加载条目的来源路径；引用注册、未注册或类型为空时返回 false。 |
| [`TryGetWindow(Type, ref IUIWindow)`](#method-trygetwindow-type-ref-iuiwindow) | — |
| [`CloseAllWindows(Type[])`](#method-closeallwindows-type) | — |
| [`HideAllPanels(Type[])`](#method-hideallpanels-type) | — |
| [`CloseWindow(Type)`](#method-closewindow-type) | — |
| [`CloseWindow()`](#method-closewindow) | — |
| [`HidePanel(Type)`](#method-hidepanel-type) | — |
| [`HidePanel()`](#method-hidepanel) | — |
| [`PrewarmAll(Action)`](#method-prewarmall-action) | 预热所有已注册的面板与窗口，逐帧实例化以分摊性能开销。 |
| [`RegisterAssetLoader(IUIAssetLoader)`](#method-registerassetloader-iuiassetloader) | 替换默认的面板/窗口资源加载器。 |
| [`RegisterPanelPrefab(Type, GameObject)`](#method-registerpanelprefab-type-gameobject) | — |
| [`RegisterPanelPrefab(GameObject)`](#method-registerpanelprefab-gameobject) | — |
| [`RegisterWindowPrefab(Type, GameObject)`](#method-registerwindowprefab-type-gameobject) | — |
| [`Get()`](#method-get) | — |
| [`GetWindow()`](#method-getwindow) | — |
| [`Open(object, string)`](#method-open-object-string) | — |
| [`Open(string)`](#method-open-string) | — |
| [`Show(object, string)`](#method-show-object-string) | — |
| [`Show(string)`](#method-show-string) | — |
| [`Show(TPayload, string)`](#method-show-tpayload-string) | — |
| [`ContainPrefab()`](#method-containprefab) | — |
| [`ContainWindowPrefab()`](#method-containwindowprefab) | — |
| [`Prewarm(string)`](#method-prewarm-string) | — |
| [`PrewarmWindow(string)`](#method-prewarmwindow-string) | — |
| [`TryGetExisting(ref UIModule)`](#method-trygetexisting-ref-uimodule) | 非创建式单例获取：实例不存在时返回 false，不触发懒创建。 适用于只读诊断及场景卸载/销毁阶段的关闭操作。 |
| [`CloseAll(Type[])`](#method-closeall-type) | — |
| [`HideAll(Type[])`](#method-hideall-type) | — |
| [`Close()`](#method-close) | — |
| [`Hide()`](#method-hide) | — |
| [`RegisterPrefab(GameObject)`](#method-registerprefab-gameobject) | — |
| [`RegisterPrefab(T)`](#method-registerprefab-t) | — |
| [`RegisterWindowPrefab(GameObject)`](#method-registerwindowprefab-gameobject) | — |

</div>

**继承的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `GetComponent(Type)` | — | `Component` |
| `GetComponent(string)` | — | `Component` |
| `GetComponentInChildren(Type)` | — | `Component` |
| `GetComponentInChildren(Type, bool)` | — | `Component` |
| `GetComponentInParent(Type)` | — | `Component` |
| `GetComponentInParent(Type, bool)` | — | `Component` |
| `GetComponents(Type)` | — | `Component` |
| `GetComponentsInChildren(Type)` | — | `Component` |
| `GetComponentsInChildren(Type, bool)` | — | `Component` |
| `GetComponentsInParent(Type)` | — | `Component` |
| `GetComponentsInParent(Type, bool)` | — | `Component` |
| `StartCoroutine(IEnumerator)` | — | `MonoBehaviour` |
| `StartCoroutine(string)` | — | `MonoBehaviour` |
| `StartCoroutine(string, object)` | — | `MonoBehaviour` |
| `GetComponent()` | — | `Component` |
| `GetComponentInChildren()` | — | `Component` |
| `GetComponentInChildren(bool)` | — | `Component` |
| `GetComponentInParent()` | — | `Component` |
| `GetComponentInParent(bool)` | — | `Component` |
| `GetComponents()` | — | `Component` |
| `GetComponentsInChildren()` | — | `Component` |
| `GetComponentsInChildren(bool)` | — | `Component` |
| `GetComponentsInParent()` | — | `Component` |
| `GetComponentsInParent(bool)` | — | `Component` |
| `GetType()` | — | `object` |
| `CompareTag(string)` | — | `Component` |
| `IsInvoking()` | — | `MonoBehaviour` |
| `IsInvoking(string)` | — | `MonoBehaviour` |
| `TryGetComponent(Type, ref Component)` | — | `Component` |
| `TryGetComponent(ref T)` | — | `Component` |
| `GetComponentIndex()` | — | `Component` |
| `GetInstanceID()` | — | `Object` |
| `Equals(object)` | — | `Object` |
| `GetHashCode()` | — | `Object` |
| `ToString()` | — | `Object` |
| `BroadcastMessage(string)` | — | `Component` |
| `BroadcastMessage(string, SendMessageOptions)` | — | `Component` |
| `BroadcastMessage(string, object)` | — | `Component` |
| `BroadcastMessage(string, object, SendMessageOptions)` | — | `Component` |
| `CancelInvoke()` | — | `MonoBehaviour` |
| `CancelInvoke(string)` | — | `MonoBehaviour` |
| `GetComponents(Type, List<Component>)` | — | `Component` |
| `GetComponents(List<T>)` | — | `Component` |
| `GetComponentsInChildren(List<T>)` | — | `Component` |
| `GetComponentsInChildren(bool, List<T>)` | — | `Component` |
| `GetComponentsInParent(bool, List<T>)` | — | `Component` |
| `Invoke(string, float)` | — | `MonoBehaviour` |
| `InvokeRepeating(string, float, float)` | — | `MonoBehaviour` |
| `SendMessage(string)` | — | `Component` |
| `SendMessage(string, SendMessageOptions)` | — | `Component` |
| `SendMessage(string, object)` | — | `Component` |
| `SendMessage(string, object, SendMessageOptions)` | — | `Component` |
| `SendMessageUpwards(string)` | — | `Component` |
| `SendMessageUpwards(string, SendMessageOptions)` | — | `Component` |
| `SendMessageUpwards(string, object)` | — | `Component` |
| `SendMessageUpwards(string, object, SendMessageOptions)` | — | `Component` |
| `StopAllCoroutines()` | — | `MonoBehaviour` |
| `StopCoroutine(Coroutine)` | — | `MonoBehaviour` |
| `StopCoroutine(IEnumerator)` | — | `MonoBehaviour` |
| `StopCoroutine(string)` | — | `MonoBehaviour` |
| `MemberwiseClone()` | — | `object` |
| `Finalize()` | — | `object` |
| `OnAfterDeserialize()` | — | `SerializedMonoBehaviour` |
| `OnBeforeSerialize()` | — | `SerializedMonoBehaviour` |
| `StartCoroutine_Auto(IEnumerator)` | — | `MonoBehaviour` |

</div>

### GetPrefab(Type) {#method-getprefab-type}

获取面板或窗口类型对应的已注册预制体；未注册或类型为空时返回 null。

``` csharp
public GameObject GetPrefab(Type uiType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `uiType` | `Type` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `GameObject` | — |

</div>

### GetPanel(Type) {#method-getpanel-type}

``` csharp
public IUIPanel GetPanel(Type panelType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `IUIPanel` | — |

</div>

### ShowPanel(Type, object, string) {#method-showpanel-type-object-string}

``` csharp
public IUIPanel ShowPanel(Type panelType, object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `IUIPanel` | — |

</div>

### GetWindow(Type) {#method-getwindow-type}

``` csharp
public IUIWindow GetWindow(Type windowType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `IUIWindow` | — |

</div>

### OpenWindow(Type, object, string) {#method-openwindow-type-object-string}

``` csharp
public IUIWindow OpenWindow(Type windowType, object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `IUIWindow` | — |

</div>

### GetPanel() {#method-getpanel}

``` csharp
public T GetPanel<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### OpenWindow(object, string) {#method-openwindow-object-string}

``` csharp
public T OpenWindow<T>(object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### ShowPanel(object, string) {#method-showpanel-object-string}

``` csharp
public T ShowPanel<T>(object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### ShowPanel(TPayload, string) {#method-showpanel-tpayload-string}

``` csharp
public TPanel ShowPanel<TPanel, TPayload>(TPayload payload, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `TPayload` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TPanel` | — |

</div>

### ContainPrefabAsset() {#method-containprefabasset}

``` csharp
public bool ContainPrefabAsset<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### ContainWindowPrefabAsset(Type) {#method-containwindowprefabasset-type}

``` csharp
public bool ContainWindowPrefabAsset(Type windowType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### PrewarmPanel(Type, string) {#method-prewarmpanel-type-string}

``` csharp
public bool PrewarmPanel(Type panelType, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### PrewarmPanel(string) {#method-prewarmpanel-string}

``` csharp
public bool PrewarmPanel<T>(string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### PrewarmWindow(Type, string) {#method-prewarmwindow-type-string}

``` csharp
public bool PrewarmWindow(Type windowType, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### TryGetPanel(Type, ref IUIPanel) {#method-trygetpanel-type-ref-iuipanel}

``` csharp
public bool TryGetPanel(Type panelType, out ref IUIPanel panel)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |
| `panel` | `ref IUIPanel` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### TryGetPrefab(Type, ref GameObject) {#method-trygetprefab-type-ref-gameobject}

尝试获取面板或窗口类型对应的已注册预制体，不输出键语义诊断。

``` csharp
public bool TryGetPrefab(Type uiType, out ref GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `uiType` | `Type` | — |
| `prefab` | `ref GameObject` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### TryGetPrefabSourcePath(Type, ref string) {#method-trygetprefabsourcepath-type-ref-string}

尝试获取 path 加载条目的来源路径；引用注册、未注册或类型为空时返回 false。

``` csharp
public bool TryGetPrefabSourcePath(Type uiType, out ref string sourcePath)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `uiType` | `Type` | — |
| `sourcePath` | `ref string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### TryGetWindow(Type, ref IUIWindow) {#method-trygetwindow-type-ref-iuiwindow}

``` csharp
public bool TryGetWindow(Type windowType, out ref IUIWindow window)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |
| `window` | `ref IUIWindow` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### CloseAllWindows(Type[]) {#method-closeallwindows-type}

``` csharp
public int CloseAllWindows(params Type[] exceptTypes)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `exceptTypes` | `Type[]` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `int` | — |

</div>

### HideAllPanels(Type[]) {#method-hideallpanels-type}

``` csharp
public int HideAllPanels(params Type[] exceptTypes)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `exceptTypes` | `Type[]` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `int` | — |

</div>

### CloseWindow(Type) {#method-closewindow-type}

``` csharp
public void CloseWindow(Type windowType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |

</div>

### CloseWindow() {#method-closewindow}

``` csharp
public void CloseWindow<T>()
```

### HidePanel(Type) {#method-hidepanel-type}

``` csharp
public void HidePanel(Type panelType)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |

</div>

### HidePanel() {#method-hidepanel}

``` csharp
public void HidePanel<T>()
```

### PrewarmAll(Action) {#method-prewarmall-action}

预热所有已注册的面板与窗口，逐帧实例化以分摊性能开销。

``` csharp
public void PrewarmAll(Action onComplete = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `onComplete` | `Action` | 全部预热完成后的回调（可为空）。 |

</div>

### RegisterAssetLoader(IUIAssetLoader) {#method-registerassetloader-iuiassetloader}

替换默认的面板/窗口资源加载器。

``` csharp
public void RegisterAssetLoader(IUIAssetLoader loader)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `loader` | `IUIAssetLoader` | 同步资源加载器；为空时记录错误并保留现有加载器。 |

</div>

### RegisterPanelPrefab(Type, GameObject) {#method-registerpanelprefab-type-gameobject}

``` csharp
public void RegisterPanelPrefab(Type panelType, GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `panelType` | `Type` | — |
| `prefab` | `GameObject` | — |

</div>

### RegisterPanelPrefab(GameObject) {#method-registerpanelprefab-gameobject}

``` csharp
public void RegisterPanelPrefab<T>(GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `GameObject` | — |

</div>

### RegisterWindowPrefab(Type, GameObject) {#method-registerwindowprefab-type-gameobject}

``` csharp
public void RegisterWindowPrefab(Type windowType, GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `windowType` | `Type` | — |
| `prefab` | `GameObject` | — |

</div>

### Get() {#method-get}

``` csharp
public static T Get<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### GetWindow() {#method-getwindow}

``` csharp
public static T GetWindow<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Open(object, string) {#method-open-object-string}

``` csharp
public static T Open<T>(object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Open(string) {#method-open-string}

``` csharp
public static T Open<T>(string path)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Show(object, string) {#method-show-object-string}

``` csharp
public static T Show<T>(object payload = null, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `object` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Show(string) {#method-show-string}

``` csharp
public static T Show<T>(string path)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Show(TPayload, string) {#method-show-tpayload-string}

``` csharp
public static TPanel Show<TPanel, TPayload>(TPayload payload, string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `payload` | `TPayload` | — |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TPanel` | — |

</div>

### ContainPrefab() {#method-containprefab}

``` csharp
public static bool ContainPrefab<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### ContainWindowPrefab() {#method-containwindowprefab}

``` csharp
public static bool ContainWindowPrefab<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### Prewarm(string) {#method-prewarm-string}

``` csharp
public static bool Prewarm<T>(string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### PrewarmWindow(string) {#method-prewarmwindow-string}

``` csharp
public static bool PrewarmWindow<T>(string path = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `path` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### TryGetExisting(ref UIModule) {#method-trygetexisting-ref-uimodule}

非创建式单例获取：实例不存在时返回 false，不触发懒创建。 适用于只读诊断及场景卸载/销毁阶段的关闭操作。

``` csharp
public static bool TryGetExisting(out ref UIModule module)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `module` | `ref UIModule` | 找到时输出现有实例；否则输出 null |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | 存在可用实例则返回 true |

</div>

### CloseAll(Type[]) {#method-closeall-type}

``` csharp
public static int CloseAll(params Type[] exceptTypes)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `exceptTypes` | `Type[]` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `int` | — |

</div>

### HideAll(Type[]) {#method-hideall-type}

``` csharp
public static int HideAll(params Type[] exceptTypes)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `exceptTypes` | `Type[]` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `int` | — |

</div>

### Close() {#method-close}

``` csharp
public static void Close<T>()
```

### Hide() {#method-hide}

``` csharp
public static void Hide<T>()
```

### RegisterPrefab(GameObject) {#method-registerprefab-gameobject}

``` csharp
public static void RegisterPrefab<T>(GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `GameObject` | — |

</div>

### RegisterPrefab(T) {#method-registerprefab-t}

``` csharp
public static void RegisterPrefab<T>(T prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `T` | — |

</div>

### RegisterWindowPrefab(GameObject) {#method-registerwindowprefab-gameobject}

``` csharp
public static void RegisterWindowPrefab<T>(GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `GameObject` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

### 批量关闭与只读快照

实例侧 `HideAllPanels` / `CloseAllWindows` 对应静态短门面 `HideAll` / `CloseAll`。它们服务于场景切换、Loading 过场与退出玩法时的“关闭旧 UI、保留指定 Loading UI”需求。白名单支持实际类型、基类和接口；返回实际发起关闭的开放实例数，已隐藏、仅预热、已销毁和豁免实例不计数。无模块时静态入口返回 0，不创建宿主。

批次采用调用时“类型 + 实例”快照，关闭回调中重建的同类型新实例不会被误关。窗口蒙版整批统一结算，生命周期异常 fail-fast 并在 finally 中完成蒙版收尾。

`RegisteredPanels` / `RegisteredWindows` / `RegisteredPrefabs` / `PrefabSourcePaths` 返回独立 `ReadOnlyDictionary` 快照。不能直接暴露内部 `Dictionary`：即使接口声明为 `IReadOnlyDictionary`，调用方仍可强转回可写类型绕过模块修改状态；实时字典在外部枚举期间被 UI 回调修改还会抛 `InvalidOperationException`。快照固定观察时点并隔离写操作，代价是读取时 O(n) 分配；诊断与场景清理适用，逐帧单实例读取应使用 Get/TryGet。

完整使用说明见 [UI 框架](../../../ui.md#batch-close-readonly)。

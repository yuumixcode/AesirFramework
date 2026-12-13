---
title: IUIService
description: "Runestone.AesirModules.IUIService 的 API 文档"
---

# `IUIService`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface IUIService
```

UI 模块的门面级服务接口。Aesir 默认实现由 UIModule 承载， 可通过 SetService 在首次使用前替换为自定义 UI 服务。

**备注**

接口与 UIModule 的公开静态快捷 API 一一对应；替换后静态门面全部转发到替换实例。 面板 / 窗口基类、IUIAssetLoader 与 UIRoot 契约保持不变。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`HasInstance`](#property-hasinstance) | — |

</div>

### HasInstance {#property-hasinstance}

``` csharp
public bool HasInstance { get; }
```

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Get()`](#method-get) | 获取已注册面板；无实例时返回 null。 |
| [`GetWindow()`](#method-getwindow) | 获取已注册窗口；无实例时返回 null。 |
| [`Open(object, string)`](#method-open-object-string) | 打开窗口。 |
| [`Open(string)`](#method-open-string) | 按资源路径打开窗口。 |
| [`Show(object, string)`](#method-show-object-string) | 打开面板。 |
| [`Show(string)`](#method-show-string) | 按资源路径打开面板。 |
| [`Show(TPayload, string)`](#method-show-tpayload-string) | 打开面板（强类型 payload）。 |
| [`ContainPrefab()`](#method-containprefab) | 面板预制体是否已注册。 |
| [`ContainWindowPrefab()`](#method-containwindowprefab) | 窗口预制体是否已注册。 |
| [`Prewarm(string)`](#method-prewarm-string) | 预热面板。 |
| [`PrewarmWindow(string)`](#method-prewarmwindow-string) | 预热窗口。 |
| [`CloseAll(Type[])`](#method-closeall-type) | 批量关闭窗口，返回关闭数量。 |
| [`HideAll(Type[])`](#method-hideall-type) | 批量关闭面板，返回关闭数量。 |
| [`Close()`](#method-close) | 关闭窗口。 |
| [`Hide()`](#method-hide) | 关闭面板。 |
| [`RegisterPrefab(GameObject)`](#method-registerprefab-gameobject) | 注册面板预制体。 |
| [`RegisterPrefab(T)`](#method-registerprefab-t) | 注册面板预制体（按实例类型）。 |
| [`RegisterWindowPrefab(GameObject)`](#method-registerwindowprefab-gameobject) | 注册窗口类型对应的预制体。 |

</div>

### Get() {#method-get}

获取已注册面板；无实例时返回 null。

``` csharp
public abstract T Get<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### GetWindow() {#method-getwindow}

获取已注册窗口；无实例时返回 null。

``` csharp
public abstract T GetWindow<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Open(object, string) {#method-open-object-string}

打开窗口。

``` csharp
public abstract T Open<T>(object payload = null, string path = null)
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

按资源路径打开窗口。

``` csharp
public abstract T Open<T>(string path)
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

打开面板。

``` csharp
public abstract T Show<T>(object payload = null, string path = null)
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

按资源路径打开面板。

``` csharp
public abstract T Show<T>(string path)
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

打开面板（强类型 payload）。

``` csharp
public abstract TPanel Show<TPanel, TPayload>(TPayload payload, string path = null)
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

面板预制体是否已注册。

``` csharp
public abstract bool ContainPrefab<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### ContainWindowPrefab() {#method-containwindowprefab}

窗口预制体是否已注册。

``` csharp
public abstract bool ContainWindowPrefab<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### Prewarm(string) {#method-prewarm-string}

预热面板。

``` csharp
public abstract bool Prewarm<T>(string path = null)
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

预热窗口。

``` csharp
public abstract bool PrewarmWindow<T>(string path = null)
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

### CloseAll(Type[]) {#method-closeall-type}

批量关闭窗口，返回关闭数量。

``` csharp
public abstract int CloseAll(params Type[] exceptTypes)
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

批量关闭面板，返回关闭数量。

``` csharp
public abstract int HideAll(params Type[] exceptTypes)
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

关闭窗口。

``` csharp
public abstract void Close<T>()
```

### Hide() {#method-hide}

关闭面板。

``` csharp
public abstract void Hide<T>()
```

### RegisterPrefab(GameObject) {#method-registerprefab-gameobject}

注册面板预制体。

``` csharp
public abstract void RegisterPrefab<T>(GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `GameObject` | — |

</div>

### RegisterPrefab(T) {#method-registerprefab-t}

注册面板预制体（按实例类型）。

``` csharp
public abstract void RegisterPrefab<T>(T prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `T` | — |

</div>

### RegisterWindowPrefab(GameObject) {#method-registerwindowprefab-gameobject}

注册窗口类型对应的预制体。

``` csharp
public abstract void RegisterWindowPrefab<T>(GameObject prefab)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `prefab` | `GameObject` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

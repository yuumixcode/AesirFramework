---
title: ISceneService
description: "Runestone.AesirModules.ISceneService 的 API 文档"
---

# `ISceneService`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface ISceneService
```

场景模块的门面级服务接口。Aesir 默认实现由 SceneModule 承载， 可通过 SetService 在首次使用前替换为自定义场景加载后端。

**备注**

接口与 SceneModule 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。 默认实现保留"只读状态查询不创建模块"的语义。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`AddedScenePaths`](#property-addedscenepaths) | — |
| [`SceneLoadedEvent`](#property-sceneloadedevent) | — |
| [`SceneUnloadedEvent`](#property-sceneunloadedevent) | — |
| [`LastLoadedScene`](#property-lastloadedscene) | — |
| [`BootstrapSceneAssetWrapper`](#property-bootstrapsceneassetwrapper) | — |

</div>

### AddedScenePaths {#property-addedscenepaths}

``` csharp
public IReadOnlyList<string> AddedScenePaths { get; }
```

### SceneLoadedEvent {#property-sceneloadedevent}

``` csharp
public MiniEvent<string> SceneLoadedEvent { get; }
```

### SceneUnloadedEvent {#property-sceneunloadedevent}

``` csharp
public MiniEvent<string> SceneUnloadedEvent { get; }
```

### LastLoadedScene {#property-lastloadedscene}

``` csharp
public Scene LastLoadedScene { get; }
```

### BootstrapSceneAssetWrapper {#property-bootstrapsceneassetwrapper}

``` csharp
public SceneAssetWrapper BootstrapSceneAssetWrapper { get; }
```

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`SetActiveScene(SceneAssetWrapper)`](#method-setactivescene-sceneassetwrapper) | 把已加载场景设为激活场景（场景引用）。 |
| [`SetActiveScene(string)`](#method-setactivescene-string) | 把已加载场景设为激活场景。 |
| [`LoadSceneAdditive(SceneAssetWrapper, Action, Action, Action<float>)`](#method-loadsceneadditive-sceneassetwrapper-action-action-action-float) | Additive 模式加载场景（场景引用）。 |
| [`LoadSceneAdditive(string, Action, Action, Action<float>)`](#method-loadsceneadditive-string-action-action-action-float) | Additive 模式加载场景。 |
| [`LoadSceneSingle(SceneAssetWrapper, Action, Action, Action<float>)`](#method-loadscenesingle-sceneassetwrapper-action-action-action-float) | Single 模式加载场景（场景引用）。 |
| [`LoadSceneSingle(string, Action, Action, Action<float>)`](#method-loadscenesingle-string-action-action-action-float) | Single 模式加载场景。 |
| [`ReloadScene(Action, Action)`](#method-reloadscene-action-action) | — |
| [`UnloadAllAddedScenes(Action)`](#method-unloadalladdedscenes-action) | — |
| [`UnloadScene(SceneAssetWrapper, Action, Action)`](#method-unloadscene-sceneassetwrapper-action-action) | — |
| [`UnloadScene(string, Action, Action)`](#method-unloadscene-string-action-action) | — |

</div>

### SetActiveScene(SceneAssetWrapper) {#method-setactivescene-sceneassetwrapper}

把已加载场景设为激活场景（场景引用）。

``` csharp
public abstract bool SetActiveScene(SceneAssetWrapper sceneRef)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sceneRef` | `SceneAssetWrapper` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### SetActiveScene(string) {#method-setactivescene-string}

把已加载场景设为激活场景。

``` csharp
public abstract bool SetActiveScene(string scenePath)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### LoadSceneAdditive(SceneAssetWrapper, Action, Action, Action<float>) {#method-loadsceneadditive-sceneassetwrapper-action-action-action-float}

Additive 模式加载场景（场景引用）。

``` csharp
public abstract void LoadSceneAdditive(SceneAssetWrapper sceneRef, Action onCompleted = null, Action onFailed = null, Action<float> onProgress = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sceneRef` | `SceneAssetWrapper` | — |
| `onCompleted` | `Action` | — |
| `onFailed` | `Action` | — |
| `onProgress` | `Action<float>` | — |

</div>

### LoadSceneAdditive(string, Action, Action, Action<float>) {#method-loadsceneadditive-string-action-action-action-float}

Additive 模式加载场景。

``` csharp
public abstract void LoadSceneAdditive(string scenePath, Action onCompleted = null, Action onFailed = null, Action<float> onProgress = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |
| `onCompleted` | `Action` | — |
| `onFailed` | `Action` | — |
| `onProgress` | `Action<float>` | — |

</div>

### LoadSceneSingle(SceneAssetWrapper, Action, Action, Action<float>) {#method-loadscenesingle-sceneassetwrapper-action-action-action-float}

Single 模式加载场景（场景引用）。

``` csharp
public abstract void LoadSceneSingle(SceneAssetWrapper sceneRef, Action onCompleted = null, Action onFailed = null, Action<float> onProgress = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sceneRef` | `SceneAssetWrapper` | — |
| `onCompleted` | `Action` | — |
| `onFailed` | `Action` | — |
| `onProgress` | `Action<float>` | — |

</div>

### LoadSceneSingle(string, Action, Action, Action<float>) {#method-loadscenesingle-string-action-action-action-float}

Single 模式加载场景。

``` csharp
public abstract void LoadSceneSingle(string scenePath, Action onCompleted = null, Action onFailed = null, Action<float> onProgress = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |
| `onCompleted` | `Action` | — |
| `onFailed` | `Action` | — |
| `onProgress` | `Action<float>` | — |

</div>

### ReloadScene(Action, Action) {#method-reloadscene-action-action}

``` csharp
public abstract void ReloadScene(Action onCompleted = null, Action onFailed = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `onCompleted` | `Action` | — |
| `onFailed` | `Action` | — |

</div>

### UnloadAllAddedScenes(Action) {#method-unloadalladdedscenes-action}

``` csharp
public abstract void UnloadAllAddedScenes(Action onAllUnloaded = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `onAllUnloaded` | `Action` | — |

</div>

### UnloadScene(SceneAssetWrapper, Action, Action) {#method-unloadscene-sceneassetwrapper-action-action}

``` csharp
public abstract void UnloadScene(SceneAssetWrapper sceneRef, Action onUnloaded = null, Action onFailed = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sceneRef` | `SceneAssetWrapper` | — |
| `onUnloaded` | `Action` | — |
| `onFailed` | `Action` | — |

</div>

### UnloadScene(string, Action, Action) {#method-unloadscene-string-action-action}

``` csharp
public abstract void UnloadScene(string scenePath, Action onUnloaded = null, Action onFailed = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |
| `onUnloaded` | `Action` | — |
| `onFailed` | `Action` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

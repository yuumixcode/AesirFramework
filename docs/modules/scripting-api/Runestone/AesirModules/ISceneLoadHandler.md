---
title: ISceneLoadHandler
description: "Runestone.AesirModules.ISceneLoadHandler 的 API 文档"
---

# `ISceneLoadHandler`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface ISceneLoadHandler
```

场景加载/卸载实现入口。职责严格限定为「加载和卸载一个场景」这一个入口， 场景记账（追踪列表、最后加载场景、事件、Single/Additive 语义、进度收尾与失败回调）全部留在 SceneModule。
核心程序集提供默认实现 SceneManagerSceneLoadHandler；可选程序集 Runestone.AesirModules.Addressables 在加载时注册自己的实现接管 Addressable 场景。 未注册任何实现时走默认实现，行为与注册前完全一致——不存在「必须在首次使用前注册」的顺序约束。

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string)`](#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string) | 发起一次场景加载。返回 null 表示无法发起（由 SceneModule 记录错误并走失败回调）。 |
| [`BeginUnload(string, SceneAssetWrapper, ref string)`](#method-beginunload-string-sceneassetwrapper-ref-string) | 发起一次场景卸载。返回 null 表示无法发起（由 SceneModule 记录错误并走失败回调）。 |

</div>

### BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string) {#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string}

发起一次场景加载。返回 null 表示无法发起（由 SceneModule 记录错误并走失败回调）。

``` csharp
public abstract ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | 场景路径；Addressable 场景可为地址。 |
| `sceneRef` | `SceneAssetWrapper` | 场景引用；路径加载时为 null。 |
| `mode` | `LoadSceneMode` | Unity 原生加载模式。 |
| `resolvedKey` | `ref string` | 实现解析出的场景标识键，供事件、追踪列表与进度回调使用。 |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | — |

</div>

### BeginUnload(string, SceneAssetWrapper, ref string) {#method-beginunload-string-sceneassetwrapper-ref-string}

发起一次场景卸载。返回 null 表示无法发起（由 SceneModule 记录错误并走失败回调）。

``` csharp
public abstract ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | 场景路径；Addressable 场景可为地址。 |
| `sceneRef` | `SceneAssetWrapper` | 场景引用；路径卸载时为 null。 |
| `resolvedKey` | `ref string` | 实现解析出的场景标识键，用于卸载记账与事件。 |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

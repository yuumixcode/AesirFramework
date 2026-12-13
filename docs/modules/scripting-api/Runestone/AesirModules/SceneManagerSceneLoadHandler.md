---
title: SceneManagerSceneLoadHandler
description: "Runestone.AesirModules.SceneManagerSceneLoadHandler 的 API 文档"
---

# `SceneManagerSceneLoadHandler`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

**继承链:** `System.Object` → `SceneManagerSceneLoadHandler`

**实现接口:** `Runestone.AesirModules.ISceneLoadHandler`

## 声明

``` csharp
public sealed class SceneManagerSceneLoadHandler : Runestone.AesirModules.ISceneLoadHandler
```

默认场景加载实现：纯 SceneManager 逻辑，与引入本接口之前的行为逐字一致。 核心程序集未安装任何可选包时使用本实现。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`SceneManagerSceneLoadHandler()`](#constructor-scenemanagersceneloadhandler) | — |

</div>

### SceneManagerSceneLoadHandler() {#constructor-scenemanagersceneloadhandler}

``` csharp
public SceneManagerSceneLoadHandler()
```

## 字段

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Instance`](#field-instance) | — |

</div>

### Instance {#field-instance}

``` csharp
public static readonly SceneManagerSceneLoadHandler Instance;
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string)`](#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string) | — |
| [`BeginUnload(string, SceneAssetWrapper, ref string)`](#method-beginunload-string-sceneassetwrapper-ref-string) | — |

</div>

**继承的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `GetType()` | — | `object` |
| `Equals(object)` | — | `object` |
| `GetHashCode()` | — | `object` |
| `ToString()` | — | `object` |
| `MemberwiseClone()` | — | `object` |
| `Finalize()` | — | `object` |

</div>

### BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string) {#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string}

``` csharp
public ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |
| `sceneRef` | `SceneAssetWrapper` | — |
| `mode` | `LoadSceneMode` | — |
| `resolvedKey` | `ref string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | — |

</div>

### BeginUnload(string, SceneAssetWrapper, ref string) {#method-beginunload-string-sceneassetwrapper-ref-string}

``` csharp
public ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | — |
| `sceneRef` | `SceneAssetWrapper` | — |
| `resolvedKey` | `ref string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

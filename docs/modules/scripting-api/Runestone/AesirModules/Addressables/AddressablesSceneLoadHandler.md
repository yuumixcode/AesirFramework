---
title: AddressablesSceneLoadHandler
description: "Runestone.AesirModules.Addressables.AddressablesSceneLoadHandler 的 API 文档"
---

# `AddressablesSceneLoadHandler`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules.Addressables`
    - **程序集:** `Runestone.AesirModules.Addressables`

**继承链:** `System.Object` → `AddressablesSceneLoadHandler`

**实现接口:** `Runestone.AesirModules.ISceneLoadHandler`

## 声明

``` csharp
public sealed class AddressablesSceneLoadHandler : Runestone.AesirModules.ISceneLoadHandler
```

基于 Addressables 的场景加载实现。位于可选程序集 `Runestone.AesirModules.Addressables`，仅当工程安装 Addressables 包时参与编译。
Addressable 场景经 `Addressables.LoadSceneAsync` / `UnloadSceneAsync` 加载卸载；常规 BuildSettings 场景委托核心的默认 `SceneManagerSceneLoadHandler`，因此安装本程序集不改变既有路径加载行为。场景记账仍由 `SceneModule` 负责。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`AddressablesSceneLoadHandler()`](#constructor-addressablessceneloadhandler) | — |

</div>

### AddressablesSceneLoadHandler() {#constructor-addressablessceneloadhandler}

``` csharp
public AddressablesSceneLoadHandler()
```

## 字段

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Instance`](#field-instance) | 共享实例：编辑器注册与运行时注册复用同一个句柄表。 |

</div>

### Instance {#field-instance}

``` csharp
public static readonly AddressablesSceneLoadHandler Instance;
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string)`](#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string) | — |
| [`BeginUnload(string, SceneAssetWrapper, ref string)`](#method-beginunload-string-sceneassetwrapper-ref-string) | — |

</div>

### BeginLoad(string, SceneAssetWrapper, LoadSceneMode, ref string) {#method-beginload-string-sceneassetwrapper-loadscenemode-ref-string}

``` csharp
public ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | 场景路径；Addressable 场景可为地址。 |
| `sceneRef` | `SceneAssetWrapper` | 场景引用；路径加载时为 `null`。 |
| `mode` | `LoadSceneMode` | Unity 原生加载模式。 |
| `resolvedKey` | `ref string` | 实现解析出的场景标识键，供事件、追踪列表与进度回调使用。 |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | 加载操作；无法发起时返回 null。 |

</div>

### BeginUnload(string, SceneAssetWrapper, ref string) {#method-beginunload-string-sceneassetwrapper-ref-string}

``` csharp
public ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef, out ref string resolvedKey)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `scenePath` | `string` | 场景路径；Addressable 场景可为地址。 |
| `sceneRef` | `SceneAssetWrapper` | 场景引用；路径卸载时为 `null`。 |
| `resolvedKey` | `ref string` | 实现解析出的场景标识键，用于卸载记账与事件。 |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ISceneLoadOperation` | 卸载操作；句柄缺失或无法发起时返回 null。 |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

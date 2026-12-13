---
title: SceneManagerLoadOperation
description: "Runestone.AesirModules.SceneManagerLoadOperation 的 API 文档"
---

# `SceneManagerLoadOperation`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

**继承链:** `System.Object` → `SceneManagerLoadOperation`

**实现接口:** `Runestone.AesirModules.ISceneLoadOperation`

## 声明

``` csharp
internal sealed class SceneManagerLoadOperation : Runestone.AesirModules.ISceneLoadOperation
```

SceneManager 异步操作的适配：仅转发进度与完成状态，场景按路径回查。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`LoadedScene`](#property-loadedscene) | — |
| [`IsDone`](#property-isdone) | — |
| [`Succeeded`](#property-succeeded) | — |
| [`Progress`](#property-progress) | — |

</div>

### LoadedScene {#property-loadedscene}

``` csharp
public Scene LoadedScene { get; }
```

### IsDone {#property-isdone}

``` csharp
public bool IsDone { get; }
```

### Succeeded {#property-succeeded}

``` csharp
public bool Succeeded { get; }
```

### Progress {#property-progress}

``` csharp
public float Progress { get; }
```

## 方法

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

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

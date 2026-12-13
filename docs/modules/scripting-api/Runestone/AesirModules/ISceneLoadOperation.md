---
title: ISceneLoadOperation
description: "Runestone.AesirModules.ISceneLoadOperation 的 API 文档"
---

# `ISceneLoadOperation`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface ISceneLoadOperation
```

一次场景加载/卸载产出的异步操作统一视图。
屏蔽 Unity AsyncOperation 与 Addressables AsyncOperationHandle 的差异： 核心程序集只依赖本接口驱动进度轮询与完成回调，不引用任何 Addressables API。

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

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

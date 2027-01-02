---
title: IContext
description: "Runestone.AesirArchitecture.IContext 的 API 文档"
---

# `IContext`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirArchitecture`
    - **程序集:** `Runestone.AesirArchitecture`

**实现接口:** `System.IDisposable`

## 声明

``` csharp
public interface IContext : System.IDisposable
```

模块上下文接口：模块获取与释放。默认实现为 AbstractContext{T}。

**备注**

注册由具体 Context 派生类在 `Configure()` 中完成（AbstractContext{T} 的 protected 注册方法），不通过本接口暴露——避免外部在初始化完成后替换已注册模块，导致缓存的 Model 与既有订阅指向旧实例。
`GetModel{T}` / `GetService{T}` 在未注册时抛 InvalidOperationException 而非返回 null——把"忘记注册"暴露在调用点，而不是让它变成下游的空引用。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Initialized`](#property-initialized) | — |

</div>

### Initialized {#property-initialized}

``` csharp
public bool Initialized { get; }
```

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetModel()`](#method-getmodel) | 获取已注册的 Model |
| [`GetService()`](#method-getservice) | 获取已注册的 Service |

</div>

### GetModel() {#method-getmodel}

获取已注册的 Model

``` csharp
public abstract T GetModel<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | 已注册的 Model 实例 |

</div>

### GetService() {#method-getservice}

获取已注册的 Service

``` csharp
public abstract T GetService<T>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | 已注册的 Service 实例 |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

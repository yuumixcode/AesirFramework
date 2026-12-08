---
title: CapabilityExtensions
description: "Runestone.AesirArchitecture.CapabilityExtensions 的 API 文档"
---

# `CapabilityExtensions`

!!! note ""

    - **种类:** `static class`
    - **命名空间:** `Runestone.AesirArchitecture`
    - **程序集:** `Runestone.AesirArchitecture`

**继承链:** `System.Object` → `CapabilityExtensions`

## 声明

``` csharp
[Extension]
public static class CapabilityExtensions
```

能力扩展方法集合。

**备注**

角色类型（Model、Service、Command、Query 等）通过组合细粒度能力接口 （ICanGetModel、ICanGetService、ICanExecuteCommand、 ICanExecuteQuery）声明自己可执行的操作，而非继承庞大的基类获得全部权限。
扩展方法以接口约束（where T : ICanXxx）把访问控制前置到编译期。 ExecuteCommand / ExecuteQuery 在执行前统一经 SetContext 注入当前上下文，使命令与查询在 Execute 内部具备 GetModel / GetService 能力。

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetModel(ICanGetModel)`](#method-getmodel-icangetmodel) | 获取已注册的 Model。 |
| [`GetService(ICanGetService)`](#method-getservice-icangetservice) | 获取已注册的 Service。 |
| [`ExecuteQuery(ICanExecuteQuery)`](#method-executequery-icanexecutequery) | — |
| [`ExecuteQuery(ICanExecuteQuery, IQuery<TResult>)`](#method-executequery-icanexecutequery-iquery-tresult) | — |
| [`ExecuteCommand(ICanExecuteCommand)`](#method-executecommand-icanexecutecommand) | — |
| [`ExecuteCommand(ICanExecuteCommand, T)`](#method-executecommand-icanexecutecommand-t) | — |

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

### GetModel(ICanGetModel) {#method-getmodel-icangetmodel}

获取已注册的 Model。

``` csharp
[Extension]
[Ext] public static T GetModel<T>(this ICanGetModel self)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanGetModel` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | 已注册的 Model 实例 |

</div>

### GetService(ICanGetService) {#method-getservice-icangetservice}

获取已注册的 Service。

``` csharp
[Extension]
[Ext] public static T GetService<T>(this ICanGetService self)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanGetService` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | 已注册的 Service 实例 |

</div>

### ExecuteQuery(ICanExecuteQuery) {#method-executequery-icanexecutequery}

``` csharp
[Extension]
[Ext] public static TResult ExecuteQuery<TQuery, TResult>(this ICanExecuteQuery self)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanExecuteQuery` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TResult` | — |

</div>

### ExecuteQuery(ICanExecuteQuery, IQuery<TResult>) {#method-executequery-icanexecutequery-iquery-tresult}

``` csharp
[Extension]
[Ext] public static TResult ExecuteQuery<TResult>(this ICanExecuteQuery self, IQuery<TResult> query)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanExecuteQuery` | — |
| `query` | `IQuery<TResult>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TResult` | — |

</div>

### ExecuteCommand(ICanExecuteCommand) {#method-executecommand-icanexecutecommand}

``` csharp
[Extension]
[Ext] public static void ExecuteCommand<T>(this ICanExecuteCommand self)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanExecuteCommand` | — |

</div>

### ExecuteCommand(ICanExecuteCommand, T) {#method-executecommand-icanexecutecommand-t}

``` csharp
[Extension]
[Ext] public static void ExecuteCommand<T>(this ICanExecuteCommand self, T command)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `self` | `ICanExecuteCommand` | — |
| `command` | `T` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

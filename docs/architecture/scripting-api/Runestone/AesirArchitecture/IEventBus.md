---
title: IEventBus
description: "Runestone.AesirArchitecture.IEventBus 的 API 文档"
---

# `IEventBus`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirArchitecture`
    - **程序集:** `Runestone.AesirArchitecture`

## 声明

``` csharp
public interface IEventBus
```

事件模块的门面级服务接口。Aesir 默认实现由 EventModule 承载， 可通过 SetService 在首次使用前替换为自定义事件总线。

**备注**

接口与 EventModule 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。 事件参数类型仍是 AesirEventArgs 的子类，自定义总线需保持同型路由语义。

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`AddListener(object, AesirEventArgs, Action<AesirEventArgs>)`](#method-addlistener-object-aesireventargs-action-aesireventargs) | 添加 Script 订阅（非泛型版，按参数实例推断类型）。 |
| [`AddListener(object, AesirEventArgs, SubscriberPriority, Action<AesirEventArgs>)`](#method-addlistener-object-aesireventargs-subscriberpriority-action-aesireventargs) | 添加 Script 订阅（非泛型版）并指定优先级。 |
| [`AddListener(object, Action<TEventArgs>)`](#method-addlistener-object-action-teventargs) | 添加 Script 订阅，返回自动移除句柄。默认优先级 Medium。 |
| [`AddListener(object, Action<TEventArgs>, SubscriberPriority)`](#method-addlistener-object-action-teventargs-subscriberpriority) | 添加 Script 订阅并指定优先级，返回自动移除句柄。 |
| [`InvokeEvent(object, TEventArgs)`](#method-invokeevent-object-teventargs) | 触发事件。默认实现要求事件模块存在，缺席时抛异常。 |
| [`RemoveListener(object)`](#method-removelistener-object) | 移除指定对象的全部 Script 订阅。 |
| [`RemoveListener(object)`](#method-removelistener-object) | 移除指定对象的全部 Script 订阅。 |

</div>

### AddListener(object, AesirEventArgs, Action<AesirEventArgs>) {#method-addlistener-object-aesireventargs-action-aesireventargs}

添加 Script 订阅（非泛型版，按参数实例推断类型）。

``` csharp
public abstract AutoRemoveListenerHandle AddListener(object subscriber, AesirEventArgs eventArgs, Action<AesirEventArgs> callback)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |
| `eventArgs` | `AesirEventArgs` | — |
| `callback` | `Action<AesirEventArgs>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `AutoRemoveListenerHandle` | — |

</div>

### AddListener(object, AesirEventArgs, SubscriberPriority, Action<AesirEventArgs>) {#method-addlistener-object-aesireventargs-subscriberpriority-action-aesireventargs}

添加 Script 订阅（非泛型版）并指定优先级。

``` csharp
public abstract AutoRemoveListenerHandle AddListener(object subscriber, AesirEventArgs eventArgs, SubscriberPriority priority, Action<AesirEventArgs> callback)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |
| `eventArgs` | `AesirEventArgs` | — |
| `priority` | `SubscriberPriority` | — |
| `callback` | `Action<AesirEventArgs>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `AutoRemoveListenerHandle` | — |

</div>

### AddListener(object, Action<TEventArgs>) {#method-addlistener-object-action-teventargs}

添加 Script 订阅，返回自动移除句柄。默认优先级 Medium。

``` csharp
public abstract AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber, Action<TEventArgs> callback)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |
| `callback` | `Action<TEventArgs>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `AutoRemoveListenerHandle` | — |

</div>

### AddListener(object, Action<TEventArgs>, SubscriberPriority) {#method-addlistener-object-action-teventargs-subscriberpriority}

添加 Script 订阅并指定优先级，返回自动移除句柄。

``` csharp
public abstract AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber, Action<TEventArgs> callback, SubscriberPriority priority)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |
| `callback` | `Action<TEventArgs>` | — |
| `priority` | `SubscriberPriority` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `AutoRemoveListenerHandle` | — |

</div>

### InvokeEvent(object, TEventArgs) {#method-invokeevent-object-teventargs}

触发事件。默认实现要求事件模块存在，缺席时抛异常。

``` csharp
public abstract void InvokeEvent<TEventArgs>(object sender, TEventArgs eventArgs)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sender` | `object` | — |
| `eventArgs` | `TEventArgs` | — |

</div>

### RemoveListener(object) {#method-removelistener-object}

移除指定对象的全部 Script 订阅。

``` csharp
public abstract void RemoveListener(object subscriber)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |

</div>

### RemoveListener(object) {#method-removelistener-object}

移除指定对象的全部 Script 订阅。

``` csharp
public abstract void RemoveListener<TEventArgs>(object subscriber)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `subscriber` | `object` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

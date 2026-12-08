---
title: UILayers
description: "Runestone.AesirModules.UILayers 的 API 文档"
---

# `UILayers`

!!! note ""

    - **种类:** `static class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

**继承链:** `System.Object` → `UILayers`

## 声明

``` csharp
public static class UILayers
```

预设 UI 层的 Canvas sortingOrder。业务可使用任意整数作为自定义层排序值。

## 字段

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Background`](#field-background) | 背景层。 |
| [`Normal`](#field-normal) | 常规层。 |
| [`Popup`](#field-popup) | 弹窗层。 |
| [`Top`](#field-top) | 顶层（Toast/系统提示）。 |

</div>

### Background {#field-background}

背景层。

``` csharp
public const int Background = 100;
```

### Normal {#field-normal}

常规层。

``` csharp
public const int Normal = 200;
```

### Popup {#field-popup}

弹窗层。

``` csharp
public const int Popup = 300;
```

### Top {#field-top}

顶层（Toast/系统提示）。

``` csharp
public const int Top = 400;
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

---
title: BinderAssistant.BinderEditorHooks
description: "Runestone.AesirModules.BinderAssistant.BinderEditorHooks 的 API 文档"
---

# `BinderAssistant.BinderEditorHooks`

!!! note ""

    - **种类:** `static class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules.OdinInspector`

**继承链:** `System.Object` → `BinderAssistant.BinderEditorHooks`

## 声明

``` csharp
internal static class BinderAssistant.BinderEditorHooks
```

编辑器程序集向运行时骨架注入流程钩子的委托桥。
两个程序集都受 ODIN_INSPECTOR 门控且编辑器程序集单向引用运行时程序集， 故运行时侧只声明委托、编辑器侧在 [InitializeOnLoad] 时赋值。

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

---
title: BinderEditorController
description: "Runestone.AesirModules.Editor.OdinInspector.BinderEditorController 的 API 文档"
---

# `BinderEditorController`

!!! note ""

    - **种类:** `static class`
    - **命名空间:** `Runestone.AesirModules.Editor.OdinInspector`
    - **程序集:** `Runestone.AesirModules.Editor.OdinInspector`

**继承链:** `System.Object` → `BinderEditorController`

## 声明

``` csharp
internal static class BinderEditorController
```

Binder 编辑器工具链：绑定单元构建 / 校验、脚本生成与落盘、委托桥实现。
全部操作作用于传入的 BinderAssistant 运行时骨架；骨架上的 internal 状态 经 InternalsVisibleTo 访问。本类只在编辑器程序集存在，不进玩家构建。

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

---
title: BinderAssistantDrawer
description: "Runestone.AesirModules.Editor.OdinInspector.BinderAssistantDrawer 的 API 文档"
---

# `BinderAssistantDrawer`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules.Editor.OdinInspector`
    - **程序集:** `Runestone.AesirModules.Editor.OdinInspector`

**继承链:** `System.Object` → `Sirenix.OdinInspector.Editor.OdinDrawer` → `Sirenix.OdinInspector.Editor.OdinValueDrawer<BinderAssistant>` → `BinderAssistantDrawer`

## 声明

``` csharp
[DrawerPriority]
internal sealed class BinderAssistantDrawer : Sirenix.OdinInspector.Editor.OdinValueDrawer<BinderAssistant>
```

在 BinderAssistant 的默认 Inspector 绘制之前插入三个操作按钮 （构建绑定单元 / 生成脚本 / 检查绑定），替代原先定义在组件内部的 [Button] 方法。

**备注**

照本仓 AesirTimerOdinDrawer 的写法：先绘制自定义内容，再 CallNextDrawer 让默认绘制继续。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BinderAssistantDrawer()`](#constructor-binderassistantdrawer) | — |

</div>

### BinderAssistantDrawer() {#constructor-binderassistantdrawer}

``` csharp
public BinderAssistantDrawer()
```

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `ValueEntry` | — | `OdinValueDrawer<BinderAssistant>` |
| `Property` | — | `OdinDrawer` |
| `Initialized` | — | `OdinDrawer` |
| `SkipWhenDrawing` | — | `OdinDrawer` |

</div>

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `GetType()` | — | `object` |
| `CanDrawProperty(InspectorProperty)` | — | `OdinValueDrawer<BinderAssistant>` |
| `CanDrawTypeFilter(Type)` | — | `OdinDrawer` |
| `Equals(object)` | — | `object` |
| `GetHashCode()` | — | `object` |
| `ToString()` | — | `object` |
| `DrawProperty(GUIContent)` | — | `OdinDrawer` |
| `Initialize(InspectorProperty)` | — | `OdinDrawer` |
| `CallNextDrawer(GUIContent)` | — | `OdinDrawer` |
| `MemberwiseClone()` | — | `object` |
| `DrawPropertyLayout(GUIContent)` | 绘制按钮行，再交给 Odin 绘制剩余属性。 | `BinderAssistantDrawer` |
| `CanDrawValueProperty(InspectorProperty)` | — | `OdinValueDrawer<BinderAssistant>` |
| `Finalize()` | — | `object` |
| `Initialize()` | — | `OdinDrawer` |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

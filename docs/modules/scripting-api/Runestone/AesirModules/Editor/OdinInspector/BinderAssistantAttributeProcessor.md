---
title: BinderAssistantAttributeProcessor
description: "Runestone.AesirModules.Editor.OdinInspector.BinderAssistantAttributeProcessor 的 API 文档"
---

# `BinderAssistantAttributeProcessor`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules.Editor.OdinInspector`
    - **程序集:** `Runestone.AesirModules.Editor.OdinInspector`

**继承链:** `System.Object` → `Sirenix.OdinInspector.Editor.OdinAttributeProcessor` → `Sirenix.OdinInspector.Editor.OdinAttributeProcessor<BinderAssistant>` → `BinderAssistantAttributeProcessor`

**实现接口:** `Sirenix.Utilities.Editor.IHideObjectMembers`

## 声明

``` csharp
internal sealed class BinderAssistantAttributeProcessor : Sirenix.OdinInspector.Editor.OdinAttributeProcessor<BinderAssistant>, 
Sirenix.Utilities.Editor.IHideObjectMembers
```

为运行时骨架 BinderAssistant 注入依赖编辑器程序集的字段装饰： 基类 / Context 下拉、条件显隐、错误提示、后缀变更持久化。
那些字段的分组与标签仍在骨架上声明；这里只补「数据源与谓词在编辑器程序集」的特性。 条件一律用 Odin 的 @ 表达式调用编辑器侧静态谓词——实测「命名空间.类型.成员」形式的 条件字符串在跨程序集时不会被解析（特性在场但条件恒真），表达式形式则能按强类型取到目标对象。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BinderAssistantAttributeProcessor()`](#constructor-binderassistantattributeprocessor) | — |

</div>

### BinderAssistantAttributeProcessor() {#constructor-binderassistantattributeprocessor}

``` csharp
public BinderAssistantAttributeProcessor()
```

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `GetType()` | — | `object` |
| `ProcessChildMemberAttributes(InspectorProperty, MemberInfo, List<Attribute>)` | 按成员名注入特性；成员名匹配用 nameof，骨架字段改名时编译期即报错。 | `BinderAssistantAttributeProcessor` |
| `CanProcessChildMemberAttributes(InspectorProperty, MemberInfo)` | — | `OdinAttributeProcessor` |
| `CanProcessSelfAttributes(InspectorProperty)` | — | `OdinAttributeProcessor` |
| `Equals(object)` | — | `object` |
| `GetHashCode()` | — | `object` |
| `ToString()` | — | `object` |
| `ProcessSelfAttributes(InspectorProperty, List<Attribute>)` | — | `OdinAttributeProcessor` |
| `MemberwiseClone()` | — | `object` |
| `Finalize()` | — | `object` |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

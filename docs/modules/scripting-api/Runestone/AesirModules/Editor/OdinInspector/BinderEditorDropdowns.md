---
title: BinderEditorDropdowns
description: "Runestone.AesirModules.Editor.OdinInspector.BinderEditorDropdowns 的 API 文档"
---

# `BinderEditorDropdowns`

!!! note ""

    - **种类:** `static class`
    - **命名空间:** `Runestone.AesirModules.Editor.OdinInspector`
    - **程序集:** `Runestone.AesirModules.Editor.OdinInspector`

**继承链:** `System.Object` → `BinderEditorDropdowns`

## 声明

``` csharp
public static class BinderEditorDropdowns
```

Binder 的 Odin 下拉数据源与条件显隐谓词。
全部为 public static：Odin 特性以「命名空间.类型.成员」字符串跨程序集解析静态成员， 因此承载类必须公开；运行时骨架通过 AttributeProcessor 追加特性指向这里。

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetBaseTypes()`](#method-getbasetypes) | 可选基类下拉：内置 MonoBehaviour、Aesir 面板 / 窗口家族、以及所有被 BinderBaseTypeAttribute 标注的 MonoBehaviour 派生类。 |
| [`GetContextTypeChoices()`](#method-getcontexttypechoices) | 「Context 类型」下拉：项目内所有具体的 AbstractContext{T} 派生类， 排除 InternalContextAttribute 标记的框架内部 Context。 |
| [`GetPartialSuffixOptions()`](#method-getpartialsuffixoptions) | 生成文件后缀的可选项（来自 ScriptableSingleton 持久化设置）。 |
| [`HasError(BinderAssistant)`](#method-haserror-binderassistant) | 校验是否报错（供绑定单元列表的错误信息框判定）。 |
| [`IsAesirGenericUiBase(BinderAssistant)`](#method-isaesirgenericuibase-binderassistant) | 基类候选是否为 Aesir 泛型 UI 基类，决定「Context 类型」下拉是否显示。 |
| [`IsPartialMode(BinderAssistant)`](#method-ispartialmode-binderassistant) | 当前是否为 partial 分部类模式。 |
| [`IsUserGenericBase(BinderAssistant)`](#method-isusergenericbase-binderassistant) | 基类候选是否为用户自定义泛型基类（非 Aesir 面板 / 窗口家族的泛型占位）。 |
| [`NoContextAvailable(BinderAssistant)`](#method-nocontextavailable-binderassistant) | 项目中是否不存在 AbstractContext{T} 派生类（用于空列表提示）。 |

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

### GetBaseTypes() {#method-getbasetypes}

可选基类下拉：内置 MonoBehaviour、Aesir 面板 / 窗口家族、以及所有被 BinderBaseTypeAttribute 标注的 MonoBehaviour 派生类。

``` csharp
public static ValueDropdownList<string> GetBaseTypes()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ValueDropdownList<string>` | — |

</div>

### GetContextTypeChoices() {#method-getcontexttypechoices}

「Context 类型」下拉：项目内所有具体的 AbstractContext{T} 派生类， 排除 InternalContextAttribute 标记的框架内部 Context。

``` csharp
public static ValueDropdownList<string> GetContextTypeChoices()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ValueDropdownList<string>` | — |

</div>

### GetPartialSuffixOptions() {#method-getpartialsuffixoptions}

生成文件后缀的可选项（来自 ScriptableSingleton 持久化设置）。

``` csharp
public static ValueDropdownList<string> GetPartialSuffixOptions()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ValueDropdownList<string>` | — |

</div>

### HasError(BinderAssistant) {#method-haserror-binderassistant}

校验是否报错（供绑定单元列表的错误信息框判定）。

``` csharp
public static bool HasError(BinderAssistant assistant)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `assistant` | `BinderAssistant` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### IsAesirGenericUiBase(BinderAssistant) {#method-isaesirgenericuibase-binderassistant}

基类候选是否为 Aesir 泛型 UI 基类，决定「Context 类型」下拉是否显示。

``` csharp
public static bool IsAesirGenericUiBase(BinderAssistant assistant)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `assistant` | `BinderAssistant` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### IsPartialMode(BinderAssistant) {#method-ispartialmode-binderassistant}

当前是否为 partial 分部类模式。

``` csharp
public static bool IsPartialMode(BinderAssistant assistant)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `assistant` | `BinderAssistant` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### IsUserGenericBase(BinderAssistant) {#method-isusergenericbase-binderassistant}

基类候选是否为用户自定义泛型基类（非 Aesir 面板 / 窗口家族的泛型占位）。

``` csharp
public static bool IsUserGenericBase(BinderAssistant assistant)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `assistant` | `BinderAssistant` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### NoContextAvailable(BinderAssistant) {#method-nocontextavailable-binderassistant}

项目中是否不存在 AbstractContext{T} 派生类（用于空列表提示）。

``` csharp
public static bool NoContextAvailable(BinderAssistant assistant)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `assistant` | `BinderAssistant` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

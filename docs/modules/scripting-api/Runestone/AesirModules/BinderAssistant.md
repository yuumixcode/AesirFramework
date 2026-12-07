---
title: BinderAssistant
description: "Runestone.AesirModules.BinderAssistant 的 API 文档"
---

# `BinderAssistant`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules.OdinInspector`

**继承链:** `System.Object` → `UnityEngine.Object` → `UnityEngine.Component` → `UnityEngine.Behaviour` → `UnityEngine.MonoBehaviour` → `Sirenix.OdinInspector.SerializedMonoBehaviour` → `Runestone.AesirArchitecture.AesirMonoBehaviour` → `BinderAssistant`

**实现接口:** `Sirenix.Serialization.ISupportsPrefabSerialization`，`UnityEngine.ISerializationCallbackReceiver`

## 声明

``` csharp
[DetailedInfoBox]
[DisallowMultipleComponent]
public class BinderAssistant : Runestone.AesirArchitecture.AesirMonoBehaviour, 
Sirenix.Serialization.ISupportsPrefabSerialization, 
UnityEngine.ISerializationCallbackReceiver
```

Object Binder 核心组件。挂载在根 UI 物体（面板或 Canvas 根窗口）上，统一配置所有要绑定的子组件并一键生成绑定脚本。
工作流程： 1. 在需要绑定引用的子物体上添加 BinderTag 组件标记（默认绑定 1 个组件），用数量声明要绑定的组件个数。 2. 在本组件上点击「构建绑定单元」——按标记增量更新 BinderInfo 列表； 3. 点击「生成脚本」，按 BinderScriptMode 产出代码； 4. 编译完成后自动把生成脚本挂载到当前 GameObject 并执行一次绑定。

本组件只保留运行时骨架（序列化配置 + 层级路径）。Odin Inspector 的按钮、下拉、校验与脚本生成 全部位于编辑器程序集 Runestone.AesirModules.Editor.OdinInspector，经 AttributeProcessor 注入字段特性、经 Drawer 绘制操作按钮；需要访问骨架状态的流程通过 BinderEditorHooks 委托桥接。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`BinderAssistant()`](#constructor-binderassistant) | — |

</div>

### BinderAssistant() {#constructor-binderassistant}

``` csharp
public BinderAssistant()
```

## 字段

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`ScriptMode`](#field-scriptmode) | — |
| [`Units`](#field-units) | — |
| [`CustomNamespaces`](#field-customnamespaces) | — |
| [`OpenAutoValidate`](#field-openautovalidate) | — |
| [`BaseType`](#field-basetype) | — |
| [`BaseTypeArguments`](#field-basetypearguments) | — |
| [`ContextTypeName`](#field-contexttypename) | — |
| [`FolderPath`](#field-folderpath) | — |
| [`PartialSuffix`](#field-partialsuffix) | — |
| [`ScriptName`](#field-scriptname) | — |
| [`TargetNamespace`](#field-targetnamespace) | — |

</div>

### ScriptMode {#field-scriptmode}

``` csharp
[FoldoutGroup]
[LabelText]
public BinderScriptMode ScriptMode;
```

### Units {#field-units}

``` csharp
[Title]
[TableList]
public List<BinderInfo> Units;
```

### CustomNamespaces {#field-customnamespaces}

``` csharp
[FoldoutGroup]
[LabelText]
public List<string> CustomNamespaces;
```

### OpenAutoValidate {#field-openautovalidate}

``` csharp
[PropertyOrder]
[HorizontalGroup]
[ToggleLeft]
[LabelText]
public bool OpenAutoValidate;
```

### BaseType {#field-basetype}

``` csharp
[FoldoutGroup]
[LabelText]
public string BaseType;
```

### BaseTypeArguments {#field-basetypearguments}

``` csharp
[FoldoutGroup]
[LabelText]
public string BaseTypeArguments;
```

### ContextTypeName {#field-contexttypename}

``` csharp
[FoldoutGroup]
[LabelText]
public string ContextTypeName;
```

### FolderPath {#field-folderpath}

``` csharp
[FoldoutGroup]
[LabelText]
[InlineButton]
[FolderPath]
public string FolderPath;
```

### PartialSuffix {#field-partialsuffix}

``` csharp
[FoldoutGroup]
[LabelText]
[UnityEngine.Tooltip("Rider 中 .designer.cs 是默认折叠的，Rider 用户推荐使用")]
public string PartialSuffix;
```

### ScriptName {#field-scriptname}

``` csharp
[FoldoutGroup]
[LabelText]
[InlineButton]
public string ScriptName;
```

### TargetNamespace {#field-targetnamespace}

``` csharp
[FoldoutGroup]
[LabelText]
[InlineButton]
public string TargetNamespace;
```

## 属性

**声明的属性**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`PartialSuffixList`](#property-partialsuffixlist) | — |
| [`HasError`](#property-haserror) | — |
| [`HierarchyPath`](#property-hierarchypath) | — |

</div>

**继承的属性**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `destroyCancellationToken` | — | `MonoBehaviour` |
| `gameObject` | — | `Component` |
| `hideFlags` | — | `Object` |
| `transform` | — | `Component` |
| `enabled` | — | `Behaviour` |
| `isActiveAndEnabled` | — | `Behaviour` |
| `runInEditMode` | — | `MonoBehaviour` |
| `useGUILayout` | — | `MonoBehaviour` |
| `name` | — | `Object` |
| `tag` | — | `Component` |
| `animation` | — | `Component` |
| `audio` | — | `Component` |
| `camera` | — | `Component` |
| `collider` | — | `Component` |
| `collider2D` | — | `Component` |
| `constantForce` | — | `Component` |
| `hingeJoint` | — | `Component` |
| `light` | — | `Component` |
| `networkView` | — | `Component` |
| `particleSystem` | — | `Component` |
| `renderer` | — | `Component` |
| `rigidbody` | — | `Component` |
| `rigidbody2D` | — | `Component` |

</div>

### PartialSuffixList {#property-partialsuffixlist}

``` csharp
[FoldoutGroup]
[LabelText]
[ShowInInspector]
[OnValueChanged]
public List<string> PartialSuffixList { get; }
```

### HasError {#property-haserror}

``` csharp
[PropertyOrder]
[HorizontalGroup]
[ShowInInspector]
[ReadOnly]
[LabelText]
public bool HasError { get; internal set; }
```

### HierarchyPath {#property-hierarchypath}

``` csharp
public string HierarchyPath { get; }
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetPartialSuffixOptions()`](#method-getpartialsuffixoptions) | 生成文件后缀下拉的数据源（编辑器程序集提供实际列表）。 |

</div>

**继承的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 | 声明类型 |
| :--- | :--- | :--- |
| `GetComponent(Type)` | — | `Component` |
| `GetComponent(string)` | — | `Component` |
| `GetComponentInChildren(Type)` | — | `Component` |
| `GetComponentInChildren(Type, bool)` | — | `Component` |
| `GetComponentInParent(Type)` | — | `Component` |
| `GetComponentInParent(Type, bool)` | — | `Component` |
| `GetComponents(Type)` | — | `Component` |
| `GetComponentsInChildren(Type)` | — | `Component` |
| `GetComponentsInChildren(Type, bool)` | — | `Component` |
| `GetComponentsInParent(Type)` | — | `Component` |
| `GetComponentsInParent(Type, bool)` | — | `Component` |
| `StartCoroutine(IEnumerator)` | — | `MonoBehaviour` |
| `StartCoroutine(string)` | — | `MonoBehaviour` |
| `StartCoroutine(string, object)` | — | `MonoBehaviour` |
| `GetComponent()` | — | `Component` |
| `GetComponentInChildren()` | — | `Component` |
| `GetComponentInChildren(bool)` | — | `Component` |
| `GetComponentInParent()` | — | `Component` |
| `GetComponentInParent(bool)` | — | `Component` |
| `GetComponents()` | — | `Component` |
| `GetComponentsInChildren()` | — | `Component` |
| `GetComponentsInChildren(bool)` | — | `Component` |
| `GetComponentsInParent()` | — | `Component` |
| `GetComponentsInParent(bool)` | — | `Component` |
| `GetType()` | — | `object` |
| `CompareTag(string)` | — | `Component` |
| `IsInvoking()` | — | `MonoBehaviour` |
| `IsInvoking(string)` | — | `MonoBehaviour` |
| `TryGetComponent(Type, ref Component)` | — | `Component` |
| `TryGetComponent(ref T)` | — | `Component` |
| `GetComponentIndex()` | — | `Component` |
| `GetInstanceID()` | — | `Object` |
| `Equals(object)` | — | `Object` |
| `GetHashCode()` | — | `Object` |
| `ToString()` | — | `Object` |
| `BroadcastMessage(string)` | — | `Component` |
| `BroadcastMessage(string, SendMessageOptions)` | — | `Component` |
| `BroadcastMessage(string, object)` | — | `Component` |
| `BroadcastMessage(string, object, SendMessageOptions)` | — | `Component` |
| `CancelInvoke()` | — | `MonoBehaviour` |
| `CancelInvoke(string)` | — | `MonoBehaviour` |
| `GetComponents(Type, List<Component>)` | — | `Component` |
| `GetComponents(List<T>)` | — | `Component` |
| `GetComponentsInChildren(List<T>)` | — | `Component` |
| `GetComponentsInChildren(bool, List<T>)` | — | `Component` |
| `GetComponentsInParent(bool, List<T>)` | — | `Component` |
| `Invoke(string, float)` | — | `MonoBehaviour` |
| `InvokeRepeating(string, float, float)` | — | `MonoBehaviour` |
| `SendMessage(string)` | — | `Component` |
| `SendMessage(string, SendMessageOptions)` | — | `Component` |
| `SendMessage(string, object)` | — | `Component` |
| `SendMessage(string, object, SendMessageOptions)` | — | `Component` |
| `SendMessageUpwards(string)` | — | `Component` |
| `SendMessageUpwards(string, SendMessageOptions)` | — | `Component` |
| `SendMessageUpwards(string, object)` | — | `Component` |
| `SendMessageUpwards(string, object, SendMessageOptions)` | — | `Component` |
| `StopAllCoroutines()` | — | `MonoBehaviour` |
| `StopCoroutine(Coroutine)` | — | `MonoBehaviour` |
| `StopCoroutine(IEnumerator)` | — | `MonoBehaviour` |
| `StopCoroutine(string)` | — | `MonoBehaviour` |
| `MemberwiseClone()` | — | `object` |
| `Finalize()` | — | `object` |
| `OnAfterDeserialize()` | — | `SerializedMonoBehaviour` |
| `OnBeforeSerialize()` | — | `SerializedMonoBehaviour` |
| `StartCoroutine_Auto(IEnumerator)` | — | `MonoBehaviour` |

</div>

### GetPartialSuffixOptions() {#method-getpartialsuffixoptions}

生成文件后缀下拉的数据源（编辑器程序集提供实际列表）。

``` csharp
public ValueDropdownList<string> GetPartialSuffixOptions()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `ValueDropdownList<string>` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

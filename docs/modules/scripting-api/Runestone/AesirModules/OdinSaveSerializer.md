---
title: OdinSaveSerializer
description: "Runestone.AesirModules.OdinSaveSerializer 的 API 文档"
---

# `OdinSaveSerializer`

!!! note ""

    - **种类:** `class`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules.OdinInspector`

**继承链:** `System.Object` → `OdinSaveSerializer`

**实现接口:** `Runestone.AesirModules.ISaveSerializer`

## 声明

``` csharp
public class OdinSaveSerializer : Runestone.AesirModules.ISaveSerializer
```

Odin 二进制序列化器（可选集成，ODIN_INSPECTOR 可用时经 asmref 汇入 Odin 程序集）。 相比默认 UnityJsonSerializer 额外支持 Dictionary<K,V>、多态（派生类型信息保留）与私有字段。

**备注**

注册方式：SaveModule.RegisterSerializer(new OdinSaveSerializer())， 再经配置 / ApplyConfig 将 defaultSerializerId 设为 "odin"。 兼容性提示：Sirenix 二进制格式随 Odin 大版本可能变化，使用本轨的项目建议钉住 Odin 版本升级节奏； 信封记录的序列化器 Id 保证版本不兼容时明确失败而非静默错读。

## 构造方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`OdinSaveSerializer()`](#constructor-odinsaveserializer) | — |

</div>

### OdinSaveSerializer() {#constructor-odinsaveserializer}

``` csharp
public OdinSaveSerializer()
```

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Id`](#property-id) | — |

</div>

### Id {#property-id}

``` csharp
public string Id { get; }
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Deserialize(byte[])`](#method-deserialize-byte) | — |
| [`Serialize(T)`](#method-serialize-t) | — |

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

### Deserialize(byte[]) {#method-deserialize-byte}

``` csharp
public T Deserialize<T>(byte[] data)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `data` | `byte[]` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Serialize(T) {#method-serialize-t}

``` csharp
public byte[] Serialize<T>(T value)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `value` | `T` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `byte[]` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

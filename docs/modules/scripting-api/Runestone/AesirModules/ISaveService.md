---
title: ISaveService
description: "Runestone.AesirModules.ISaveService 的 API 文档"
---

# `ISaveService`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface ISaveService
```

保存模块的门面级服务接口。Aesir 默认实现由 SaveModule 承载， 可通过 SetService 在首次使用前替换为自定义保存服务。

**备注**

既有细粒度扩展接口 ISaveSerializer / ISaveStorage / ISaveManager / ISaveTransform 语义不变； 本接口只描述门面级的存取、批次、扩展点与自动保存能力。

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetTimestamp(string)`](#method-gettimestamp-string) | 查询存档最后写入时间（UTC）。 |
| [`GetKeys()`](#method-getkeys) | 枚举全部已提交存档的键。 |
| [`LoadBatch(string, int, ISaveMigrator<SaveBatch>)`](#method-loadbatch-string-int-isavemigrator-savebatch) | — |
| [`Load(string, int, ISaveMigrator<T>)`](#method-load-string-int-isavemigrator-t) | 从存档槽加载数据，主存档缺失或损坏时回退备份。 |
| [`Save(string, T, int)`](#method-save-string-t-int) | 保存数据到存档槽（事务式写入）。 |
| [`SaveBatch(string, Action<SaveBatch>, int)`](#method-savebatch-string-action-savebatch-int) | — |
| [`LoadOrDefault(string, T, int, ISaveMigrator<T>)`](#method-loadordefault-string-t-int-isavemigrator-t) | 加载数据；失败时返回默认值。 |
| [`Exists(string)`](#method-exists-string) | 存档是否存在。 |
| [`ApplyConfig(SaveConfigSO)`](#method-applyconfig-saveconfigso) | 替换运行时配置并重建存储与默认管理器。 |
| [`ClearAutoSave()`](#method-clearautosave) | 清除自动保存。 |
| [`Delete(string)`](#method-delete-string) | 删除存档（主存档与备份）。 |
| [`RegisterSerializer(ISaveSerializer)`](#method-registerserializer-isaveserializer) | 注册序列化器（同 Id 覆盖）。 |
| [`SetAutoSave(Action, float)`](#method-setautosave-action-float) | 注册自动保存。 |
| [`SetManager(ISaveManager)`](#method-setmanager-isavemanager) | 替换保存管理器。 |
| [`SetStorage(ISaveStorage)`](#method-setstorage-isavestorage) | 替换存储实现。 |
| [`SetTransformChain(ISaveTransform[])`](#method-settransformchain-isavetransform) | 设置字节变换链。 |

</div>

### GetTimestamp(string) {#method-gettimestamp-string}

查询存档最后写入时间（UTC）。

``` csharp
public abstract DateTime? GetTimestamp(string key)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `DateTime?` | — |

</div>

### GetKeys() {#method-getkeys}

枚举全部已提交存档的键。

``` csharp
public abstract IReadOnlyList<string> GetKeys()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `IReadOnlyList<string>` | — |

</div>

### LoadBatch(string, int, ISaveMigrator<SaveBatch>) {#method-loadbatch-string-int-isavemigrator-savebatch}

``` csharp
public abstract LoadResult<SaveBatch> LoadBatch(string batchKey, int currentVersion = 0, ISaveMigrator<SaveBatch> migrator = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `batchKey` | `string` | — |
| `currentVersion` | `int` | — |
| `migrator` | `ISaveMigrator<SaveBatch>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `LoadResult<SaveBatch>` | — |

</div>

### Load(string, int, ISaveMigrator<T>) {#method-load-string-int-isavemigrator-t}

从存档槽加载数据，主存档缺失或损坏时回退备份。

``` csharp
public abstract LoadResult<T> Load<T>(string key, int currentVersion = 0, ISaveMigrator<T> migrator = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |
| `currentVersion` | `int` | — |
| `migrator` | `ISaveMigrator<T>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `LoadResult<T>` | — |

</div>

### Save(string, T, int) {#method-save-string-t-int}

保存数据到存档槽（事务式写入）。

``` csharp
public abstract SaveResult Save<T>(string key, T data, int dataVersion = 0)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |
| `data` | `T` | — |
| `dataVersion` | `int` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `SaveResult` | — |

</div>

### SaveBatch(string, Action<SaveBatch>, int) {#method-savebatch-string-action-savebatch-int}

``` csharp
public abstract SaveResult SaveBatch(string batchKey, Action<SaveBatch> configure, int dataVersion = 0)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `batchKey` | `string` | — |
| `configure` | `Action<SaveBatch>` | — |
| `dataVersion` | `int` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `SaveResult` | — |

</div>

### LoadOrDefault(string, T, int, ISaveMigrator<T>) {#method-loadordefault-string-t-int-isavemigrator-t}

加载数据；失败时返回默认值。

``` csharp
public abstract T LoadOrDefault<T>(string key, T defaultValue, int currentVersion = 0, ISaveMigrator<T> migrator = null)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |
| `defaultValue` | `T` | — |
| `currentVersion` | `int` | — |
| `migrator` | `ISaveMigrator<T>` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `T` | — |

</div>

### Exists(string) {#method-exists-string}

存档是否存在。

``` csharp
public abstract bool Exists(string key)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `bool` | — |

</div>

### ApplyConfig(SaveConfigSO) {#method-applyconfig-saveconfigso}

替换运行时配置并重建存储与默认管理器。

``` csharp
public abstract void ApplyConfig(SaveConfigSO config)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `config` | `SaveConfigSO` | — |

</div>

### ClearAutoSave() {#method-clearautosave}

清除自动保存。

``` csharp
public abstract void ClearAutoSave()
```

### Delete(string) {#method-delete-string}

删除存档（主存档与备份）。

``` csharp
public abstract void Delete(string key)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `key` | `string` | — |

</div>

### RegisterSerializer(ISaveSerializer) {#method-registerserializer-isaveserializer}

注册序列化器（同 Id 覆盖）。

``` csharp
public abstract void RegisterSerializer(ISaveSerializer serializer)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `serializer` | `ISaveSerializer` | — |

</div>

### SetAutoSave(Action, float) {#method-setautosave-action-float}

注册自动保存。

``` csharp
public abstract void SetAutoSave(Action saveAction, float intervalSeconds)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `saveAction` | `Action` | — |
| `intervalSeconds` | `float` | — |

</div>

### SetManager(ISaveManager) {#method-setmanager-isavemanager}

替换保存管理器。

``` csharp
public abstract void SetManager(ISaveManager manager)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `manager` | `ISaveManager` | — |

</div>

### SetStorage(ISaveStorage) {#method-setstorage-isavestorage}

替换存储实现。

``` csharp
public abstract void SetStorage(ISaveStorage storage)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `storage` | `ISaveStorage` | — |

</div>

### SetTransformChain(ISaveTransform[]) {#method-settransformchain-isavetransform}

设置字节变换链。

``` csharp
public abstract void SetTransformChain(params ISaveTransform[] transforms)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `transforms` | `ISaveTransform[]` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

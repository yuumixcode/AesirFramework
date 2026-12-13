---
title: ISceneLoadHandlerDiscardListener
description: "Runestone.AesirModules.ISceneLoadHandlerDiscardListener 的 API 文档"
---

# `ISceneLoadHandlerDiscardListener`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface ISceneLoadHandlerDiscardListener
```

可选的场景句柄清理能力（旁路接口）：加载实现可选实现本接口，接收「这些场景已被引擎卸掉」的通知，丢弃对应的句柄 / 缓存。
独立成接口而非并入 ISceneLoadHandler——句柄缓存是按需缓存的实现细节，无状态的默认实现无需承担该职责；不实现即不接收通知，既有实现编译与行为不变（开闭原则）。 触发点：Single 加载在引擎内部卸掉先前场景，不经过 ISceneLoadHandler.BeginUnload，由 SceneModule 在加载成功后调用本接口。

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`DiscardUnloadedScenes(IReadOnlyList<string>)`](#method-discardunloadedscenes-ireadonlylist-string) | 丢弃这些场景键对应的句柄 / 缓存。实现不应发起卸载——场景已经被引擎卸掉。 |

</div>

### DiscardUnloadedScenes(IReadOnlyList<string>) {#method-discardunloadedscenes-ireadonlylist-string}

丢弃这些场景键对应的句柄 / 缓存。实现不应发起卸载——场景已经被引擎卸掉。

``` csharp
public abstract void DiscardUnloadedScenes(IReadOnlyList<string> sceneKeys)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `sceneKeys` | `IReadOnlyList<string>` | 已被卸掉的场景键：Single 加载前由本模块记账的场景（旧 Single 场景与叠加追踪场景）， 不含本次正在加载的场景。 |

</div>

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `void` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

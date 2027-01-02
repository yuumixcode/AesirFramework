---
title: ICustomOnApplicationPause
description: "Runestone.AesirArchitecture.ICustomOnApplicationPause 的 API 文档"
---

# `ICustomOnApplicationPause`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirArchitecture`
    - **程序集:** `Runestone.AesirArchitecture`

## 声明

``` csharp
public interface ICustomOnApplicationPause
```

自定义 OnApplicationPause 生命周期。对应 OnApplicationPause。

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`OnCustomApplicationPause(bool)`](#method-oncustomapplicationpause-bool) | 在应用被系统暂停或恢复时执行的自定义逻辑，参数为 Unity 原值 paused |

</div>

### OnCustomApplicationPause(bool) {#method-oncustomapplicationpause-bool}

在应用被系统暂停或恢复时执行的自定义逻辑，传递 Unity 原值 `paused`（重复布尔值逐次送达，不靠次序推断）。

``` csharp
public abstract void OnCustomApplicationPause(bool paused)
```

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

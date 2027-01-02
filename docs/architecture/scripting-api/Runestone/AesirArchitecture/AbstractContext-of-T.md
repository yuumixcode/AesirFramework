---
title: AbstractContext<T>
description: "Runestone.AesirArchitecture.AbstractContext<T> 的 API 文档"
---

# `AbstractContext<T>`

!!! note ""

    - **种类:** `abstract class`
    - **命名空间:** `Runestone.AesirArchitecture`
    - **程序集:** `Runestone.AesirArchitecture`

**继承链:** `System.Object` → `AbstractContext<T>`

**实现接口:** `Runestone.AesirArchitecture.IContext`，`System.IDisposable`

## 声明

``` csharp
[Serializable]
public abstract class AbstractContext<T> : Runestone.AesirArchitecture.IContext, 
System.IDisposable where T : new(), Runestone.AesirArchitecture.AbstractContext<T>
```

上下文基类。纯 C# 实现，不依赖 MonoBehaviour。
子类在 Configure 中注册 Model 和 Service，通过 Instance 获取全局单例。

**备注**

CRTP 自引用：where T : AbstractContext<T>, new() 让子类把自身作为类型参数传入 （class MyContext : AbstractContext<MyContext>），Instance 因此能在编译期 确定具体类型，省掉反射或运行时类型查找。

域加载安全：静态构造函数通过 Register(Action) 注册"释放并置空单例"的重置回调。当 Unity 关闭 Domain Reload（Enter Play Mode Settings） 时，静态字段不会被运行时自动清零，该回调确保下次进入 Play 模式时单例被正确重建。 之所以经助手注册而非类内声明 [RuntimeInitializeOnLoadMethod]：泛型类中的该方法特性 会被 Unity 静默跳过（不执行也不报错），只能由非泛型的中心位置代为触发。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`Initialized`](#property-initialized) | — |
| [`Instance`](#property-instance) | 获取当前上下文类型的单例实例。 |

</div>

### Initialized {#property-initialized}

``` csharp
public bool Initialized { get; private set; }
```

### Instance {#property-instance}

获取当前上下文类型的单例实例。

**备注**

懒加载：首次访问时 new T() 并 Initialize，成功后写入 _instance。 初始化失败则不缓存——每次访问重新创建、根因异常每次照抛，已建到一半的模块不回滚（启动期编程错误，修根因）。
禁止在 Configure 与各模块初始化方法中访问 Instance：单例在 Initialize 完成后才发布，期间访问会无限递归直至栈溢出（不可捕获、直接崩进程）。故设重入守卫，把这种情况转为带修复提示的 InvalidOperationException 快速失败。

``` csharp
public static T Instance { get; }
```

## 方法

**声明的方法**

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`GetModel()`](#method-getmodel) | 获取已注册的 Model。 |
| [`GetService()`](#method-getservice) | 获取已注册的 Service。 |
| [`Dispose()`](#method-dispose) | 释放资源：逆序销毁 Service 与 Model，清空容器并解除单例缓存。 |
| [`Initialize()`](#method-initialize) | 统一初始化：先调用 Configure 注册模块，再按注册顺序先初始化全部 Model、后全部 Service。 |
| [`RegisterModel(TModel)`](#method-registermodel-tmodel) | 注册 Model 并绑定上下文。仅供派生类在 Configure 中调用，由 Initialize 按注册顺序统一初始化。 |
| [`RegisterService(TService)`](#method-registerservice-tservice) | 注册 Service 并绑定上下文。仅供派生类在 Configure 中调用，由 Initialize 按注册顺序统一初始化。 |
| [`Configure()`](#method-configure) | 配置上下文模块，子类在此注册 Model 和 Service。 |
| [`OnDispose()`](#method-ondispose) | 子类可选覆写，在释放前执行自定义清理。 这是本类唯一的释放定制点——Dispose 非 virtual，不可覆写。 |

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

### GetModel() {#method-getmodel}

获取已注册的 Model。

**备注**

未注册时抛 InvalidOperationException。

``` csharp
public TModel GetModel<TModel>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TModel` | — |

</div>

### GetService() {#method-getservice}

获取已注册的 Service。

**备注**

未注册时抛 InvalidOperationException。

``` csharp
public TService GetService<TService>()
```

**返回值**

<div class="api-returns-table" markdown="1">

| 类型 | 说明 |
| :--- | :--- |
| `TService` | — |

</div>

### Dispose() {#method-dispose}

释放资源：逆序销毁 Service 与 Model，清空容器并解除单例缓存。

**备注**

各容器内部按注册的逆序销毁（后注册的先销毁），与"按注册顺序初始化"严格镜像。
先 Service 后 Model 的原因：Service 通常依赖 Model 完成自身逻辑， 在 Service 释放时仍可能需要读取 Model 状态，因此 Model 必须晚于 Service 销毁。

若上下文尚未初始化，此方法直接返回不做任何操作。

释放后解除 Instance 的单例缓存——再次访问 Instance 将重建并重新初始化全新上下文，而非返回已释放的空壳实例。

Reverse() 在关停路径产生一次枚举分配，属可接受的一次性开销。

不可覆写：本方法刻意非 virtual（模板方法），以保证"解除单例缓存 + 清空容器"这段 框架级收尾永远被执行到底，不会被子类的部分实现跳过。自定义的释放逻辑请写入 OnDispose——它是本类唯一的释放定制点。

异常安全：释放链路（OnDispose 与各模块的 Dispose，例如访问已被 上一局销毁的 MonoBehaviour）抛出的异常照旧向上传播（fail-fast），但收尾不变量放在 finally 中执行——置 Initialized 为 false 并解除单例缓存。 否则异常会让 Instance 长期指向半释放的上下文，且 Initialize 因 Initialized 早退而永不重建（与静态重置回调"先摘单例再释放"的硬化同构）。

``` csharp
public void Dispose()
```

### Initialize() {#method-initialize}

统一初始化：先调用 Configure 注册模块，再按注册顺序先初始化全部 Model、后全部 Service。

**备注**

由 Instance 首次访问时自动调用，通常不需要手动调用；已初始化则直接返回（幂等）。
Configure 阶段只登记不初始化（Initialized 尚未置位）。开发者需保证注册顺序满足依赖关系—— 被依赖的模块先注册，否则运行时经 GetModel / GetService 获取未注册模块会抛出异常。

注册一律在 Configure 中完成：模块的 OnInitialize 中注册新模块不在支持范围内—— 此时 GetAll() 的快照已经取定、Initialized 仍为 false（注册不触发即时初始化）， 落在另一容器的新模块不会被本轮初始化覆盖。请把所有注册提前到 Configure。

初始化过程中抛出的异常直接向上传播，不做回滚——初始化失败属启动期编程错误，应修复根因（见 Instance 备注）。

``` csharp
public void Initialize()
```

### RegisterModel(TModel) {#method-registermodel-tmodel}

注册 Model 并绑定上下文。仅供派生类在 Configure 中调用，由 Initialize 按注册顺序统一初始化。

**备注**

注册权限收窄为 protected：初始化完成后不支持外部装配或动态替换，避免缓存的 Model 与既有订阅指向旧实例。 同一类型重复注册仍视为替换：旧实例先 Dispose 再被覆盖并输出一条 Warning（首次注册不输出），但不做即时初始化——所有注册均应前移到 Configure。

``` csharp
protected void RegisterModel<TModel>(TModel model)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `model` | `TModel` | — |

</div>

### RegisterService(TService) {#method-registerservice-tservice}

注册 Service 并绑定上下文。仅供派生类在 Configure 中调用，由 Initialize 按注册顺序统一初始化。

**备注**

语义与 RegisterModel{TModel} 对称：仅 Configure 阶段装配，不支持运行时替换与即时初始化。

``` csharp
protected void RegisterService<TService>(TService service)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `service` | `TService` | — |

</div>

### Configure() {#method-configure}

配置上下文模块，子类在此注册 Model 和 Service。

``` csharp
protected abstract void Configure()
```

### OnDispose() {#method-ondispose}

子类可选覆写，在释放前执行自定义清理。
这是本类唯一的释放定制点——Dispose 非 virtual，不可覆写。

``` csharp
protected virtual void OnDispose()
```

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。

# Aesir Architecture 概览

**Aesir Architecture (RAA)** 用纯 C# 组织游戏数据和规则,再由 Unity 组件处理输入和显示。可以独立安装,事件、计时器和可观察集合也在这个包里。

第一次使用? 先[运行 MVP Quick 计数器](getting-started.md#sample)。从 `+1` 按钮跟一次代码,就能看到下面几个角色如何协作。

## 默认写法: MVP Quick {#quick}

| 角色 | 计数器中的职责 | 类型 |
| --- | --- | --- |
| Context | 在 `Configure()` 里注册计数器 Model | `AbstractContext<T>` |
| Model | 保存计数,值发生变化时通知订阅者 | `AbstractModel`、`ObservableValue<int>` |
| View | 转发点击,显示 Presenter 传来的数值 | `AesirMonoBehaviour` |
| Presenter | 处理输入、更新计数、订阅变化并刷新 View,在 `Dispose()` 时退订 | `IPresenter<T>` |

View 是唯一需要挂到场景上的组件。它不持有 Model,也不必实现能访问 Model 的 `IView`。想让 View 自己订阅数据时,可改用 [MVC 备选模式](mode-decisions.md)。

## 按需要引入分层 {#tiers}

| 档位 | Model | MVP | MVC |
| --- | --- | --- | --- |
| Quick (默认) | 以具体类注册,直接暴露可写值 | Presenter 直接写值并推送 | `MonoViewController<T>` 兼任 View 和 Controller |
| Standard | 对外暴露只读值和写方法 | Presenter 调写方法,通过 View 接口推送 | Controller 调写方法,View 单独订阅 |
| Strict | 按接口注册,集中分派读写 | Command 写,Query 读,Presenter 显式推送 | 通过业务接口调用 Controller,Command 写,Query 加工读取 |

想集中校验金币余额,把扣款规则放进 Model 的写方法就够了。需要统一读写入口时再用 Strict。对比[六份计数器示例](../product/samples.md#counter),不必一次引入全部角色。

## 能力与生命周期 {#capabilities}

- `AbstractContext<T>` 为每个具体上下文类型提供一个共享实例。首次访问 `Instance` 时依次初始化 Model、Service。只在 `Configure()` 注册,注册与查找的类型必须一致。按接口装配并不支持运行中替换 Model。
- Model 可以读取其他 Model。`IService` 用于跨模块协调,能取 Model 和 Service,但不能分派 Command 或 Query。
- MVC 的 `IView` 可获取 Model 和 Service,`IController` 还可执行 Command 和 Query。`IPresenter` 具备同样的分派能力,并实现 `IDisposable`。
- `ICommand` 表示同步写操作,`IQuery<TResult>` 读取并返回结果。两者都不是 Quick 档的前置条件。
- 在 Unity 主线程调用框架。需要面板缓存、弹窗和蒙版时,可加装 [Aesir Modules](../modules/index.md)。

## 继续阅读 {#next}

- [架构概念](concepts.md) · [模式选择](mode-decisions.md) · [架构特性](features.md)
- [可观察值与轻量事件](observable.md) · [三种可观察集合](observable-collections.md) · [事件模块](events.md)
- [内置功能模块](modules.md) · [API 参考](scripting-api/index.md)
- [兼容性](../start/compatibility.md) · [包内更新器](updater.md) · [常见问题](../faq.md)

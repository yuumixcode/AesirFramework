# Aesir Architecture 快速开始

## 前置要求

- Unity 或团结引擎 **2022.3+**(开发环境:2022.3.62f3c1)
- Odin Inspector **可选**(3.3.x+):未安装时核心架构流程完整可用,仅排除 Inspector 增强功能

## 安装

先按[安装与升级](../start/installation.md)添加 Aesir Architecture。三种安装方式、`latest` 分支机制与升级卸载都在那里统一说明。

## 第一个 MVP 应用（默认档）

第一课(快捷档)4 个脚本跑通数据闭环:Context + Model + 被动 View + 纯 C# Presenter。

### 1. 定义 Context

```csharp
using Runestone.AesirArchitecture;

// [InternalContext]:标记为框架内部用途,使其不出现在用户工作流的 Context 选择器中
//(如 AesirModules Binder 的「Context 类型」下拉)。业务项目通常**不加**该标记。
public class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure()
    {
        // 第一课按具体类注册(无接口抽象)
        RegisterModel(new CounterModel());
    }
}
```

### 2. 定义 Model

```csharp
[Serializable]
public sealed class CounterModel : AbstractModel
{
    // 私有字段 + 只读属性暴露可写 ObservableValue(快捷档 Presenter 可直改,封装不倒退)
    [SerializeField] ObservableValue<int> count = new ObservableValue<int>(0);

    public ObservableValue<int> Count => count;
}
```

### 3. 定义被动 View(AesirMonoBehaviour)

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;
using Runestone.AesirArchitecture;

public class CounterPanel : AesirMonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;

    CounterPresenter _presenter;

    public event Action IncreaseClicked;

    void Awake() => _presenter = new CounterPresenter(this);
    void OnDestroy() => _presenter.Dispose();

    void OnEnable() => increaseButton.onClick.AddListener(RaiseIncreaseClicked);
    void OnDisable() => increaseButton.onClick.RemoveListener(RaiseIncreaseClicked);
    void RaiseIncreaseClicked() => IncreaseClicked?.Invoke();

    // 只负责机械赋值,不接触 Model
    public void SetCount(int count) => countText.text = count.ToString();
}
```

### 4. 定义 Presenter(纯 C#)

```csharp
using Runestone.AesirArchitecture;

public sealed class CounterPresenter : IPresenter<CounterContext>
{
    readonly CounterPanel _view;
    readonly CounterModel _model;
    AutoRemoveListenerHandle _countHandle;

    public CounterPresenter(CounterPanel view)
    {
        _view = view;
        // GetModel 缓存为字段,避免每次字典查找
        _model = this.GetModel<CounterModel>();
        // 订阅 Model 变化,句柄在 Dispose 中退订
        _countHandle = _model.Count.AddListener(OnCountChanged);
        _view.IncreaseClicked += OnIncreaseClicked;
        // 同步初始值,避免界面停留在旧文本
        OnCountChanged(_model.Count.Value);
    }

    void OnCountChanged(int count) => _view.SetCount(count);

    // 快捷档特有写法:Presenter 直改 ObservableValue
    void OnIncreaseClicked() => _model.Count.Value++;

    public void Dispose()
    {
        _countHandle.Dispose();
        _view.IncreaseClicked -= OnIncreaseClicked;
    }
}
```

四个脚本挂上场景物体、按 Play 即可运行。完整示例见 `Counter-Mvp-Quick`(默认档)。MVC 备选写法见 `Counter-Mvc-Quick`(`MonoViewController<T>` 一个类兼 View 与 Controller,少一个脚本)。

> **三档渐进路径**(Model 暴露面逐档收窄,写入路径逐档归口;默认停在 Quick,按触发条件升档):
> - **第一课(快捷档,默认)**:MVP ~4 个脚本 / MVC ~3 个脚本,Context + Model(可写 ObservableValue)+ 被动 View + Presenter(MVC 为 `MonoViewController<T>` 面板直改值);
> - **第二课(标准档)**:Model 收窄为只读暴露 + 写方法;MVP 的 View 实现 `IXxxView` 契约,Presenter 直调写方法;
> - **第三课(严格档,~10–11 个脚本)**:Model 接口注册,写入经 Command 分发、加工读取走 Query,View 按业务窄接口持有 Presenter / Controller。
>
> 六份计数器示例逐课同构对照,差异只在刷新路径:MVC 的 View 自订阅 Model,MVP 的 View 被动、由 Presenter 推送。

### 进阶:标准档与严格档

下面以 MVC 侧为例(MVP 侧结构同构,只是 View 被动、由 Presenter 订阅 Model 并推送;标准档起 View 以 `IXxxView` 契约暴露,见 `Counter-Mvp-Standard` / `Counter-Mvp-Strict`)。标准档起 Model 收窄为**只读暴露 + 写方法**(View 拆出 `MonoView<T>` 与 Controller 分离);严格档进一步**按接口注册**、写入经 Command 分发、加工读取走 Query:

```csharp
public interface ICounterModel : IModel
{
    IReadOnlyObservableValue<int> Count { get; }
    void Increase();
    void Decrease();
}

public sealed class CounterModel : AbstractModel, ICounterModel
{
    [SerializeField] ObservableValue<int> count = new ObservableValue<int>(0);

    public IReadOnlyObservableValue<int> Count => count;
    public void Increase() => count.Value++;
    public void Decrease() => count.Value--;

    protected override void OnInitialize() { }
}

// 严格档:在 Configure() 内按接口注册(Register 与 Get 类型参数必须一致)
protected override void Configure() => RegisterModel<ICounterModel>(new CounterModel());
```

```csharp
// 严格档的 View 改用 MonoView<T>(仅只读能力)并按业务窄接口持有纯 C# Controller
public class UICounterPanel : MonoView<CounterContext>
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;

    ICounterModel _model;
    CounterController _ctrl;

    void Start()
    {
        _model = this.GetModel<ICounterModel>();
        _model.Count.AddListenerAndInvoke(UpdateCountText)
            .RemoveListenerWhenGameObjectOnDestroyed(gameObject);
        _ctrl = new CounterController();
    }

    void OnEnable() => increaseButton.onClick.AddListener(_ctrl.Increase);
    void OnDisable() => increaseButton.onClick.RemoveListener(_ctrl.Increase);

    public void UpdateCountText(int count) => countText.text = count.ToString();
}
```

### Command / Query(严格档写入 / 加工读取)

```csharp
// 定义命令(写操作)
public class AddScoreCommand : AbstractCommand
{
    protected override void OnExecute()
    {
        var model = this.GetModel<IScoreModel>();
        model.AddScore(10);
    }
}

// Controller / Presenter 中执行
this.ExecuteCommand<AddScoreCommand>();
```

## 导入示例

Package Manager → Aesir Architecture → **Samples** 标签页,按需导入:

| 示例 | 档次 | 亮点 |
|------|------|------|
| `Counter-Mvp-Quick / Standard / Strict` | MVP 三课(默认模式) | 与 MVC 逐课同构,View 被动、Presenter 推送 |
| `Counter-Mvc-Quick / Standard / Strict` | MVC 三课(备选) | View 兼 Controller 直改 → 只读暴露 + 写方法 → Command 写 + Query 读 |
| `MiniEvent` / `ObservableValue` | 工具类 | MiniEvent 用法 / Odin Drawer 演示(后者需 Odin) |
| `ObservableCollections` | 工具类 | 单轨变更通知 `AddListener` 与集合运算(ContextMenu 驱动) |
| `RuntimeInitializeLoadType` | 进阶 | 五个初始化时机的执行顺序与静态重置最佳实践(Editor-only) |
| `AesirTimer` | 工具类 | 延时 / 冷却 / 重复 / 暂停 + 只读查询面板与自定义 Inspector |

本仓库用户也可直接浏览工程根 `Assets/Samples/AesirArchitecture/` 目录;示例场景可运行,构建时自动剔除(整文件 `#if UNITY_EDITOR`)。包用户请从 Release 案例包或 Package Manager 的 Samples 标签页获取示例。完整游戏案例 `Assets/PlaneWar/`(纵版射击)位于仓库根而非包内,克隆仓库后直接打开 `Assets/PlaneWar/Scenes/PlaneWar.unity` 即可运行。

> Getting Started 窗口(Tools → Aesir → Getting Started)可一键导入:未导入示例点击右侧「导入 Sample」按钮,确认框含示例介绍与导入位置(可取消),确认后直接导入到 `Assets/Samples/` 并自动刷新示例清单。

## 下一步

- [特性一览](features.md) — 核心机制速览与选型决策
- [概览](index.md) — 架构角色与三档渐进路径
- [FAQ](../faq.md) — 高频问题与陷阱修法
# MVP 快捷档（Quick）代码模板

> **默认档（AI 编码场景）**。被动视图 + Presenter **推荐**订阅可观察源（示例用 `ObservableValue<T>`，R3 / ObservableCollections 等同类上游流可替换，不绑定具体库）。不建 View 接口、不建 Model 接口。~4 个文件。
> 被动 = View 不持有 Model、不做业务判断；View 的 `SetXxx` 只做机械赋值，**不算破坏被动**。模式选择见 [aesir-decisions](../../aesir-decisions/SKILL.md)。

## 文件清单

| 文件 | 说明 |
|------|------|
| `XxxContext.cs` | Context，按具体类注册 Model |
| `XxxModel.cs` | Model，可写 ObservableValue 直接公开 |
| `XxxPanel.cs` | 被动 View，继承 `AesirMonoBehaviour`，无 Model 引用、无 `GetModel` |
| `XxxPresenter.cs` | 纯 C# `IPresenter<T>`，订阅状态 + 订阅 View 输入 + 直改 Model |

## 完整代码模板

### 1. Context

```csharp
using Runestone.AesirArchitecture;

public sealed class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure()
    {
        RegisterModel(new CounterModel());   // 按具体类注册，无接口
    }
}
```

### 2. Model

```csharp
using System;
using UnityEngine;
using Runestone.AesirArchitecture;

[Serializable]
public sealed class CounterModel : AbstractModel
{
    // 私有字段 + 只读属性暴露——公开可变字段属封装倒退
    [SerializeField]
    ObservableValue<int> count = new ObservableValue<int>(0);

    public ObservableValue<int> Count => count;
}
```

### 3. View（被动视图）

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;
using Runestone.AesirArchitecture;

// 继承 AesirMonoBehaviour：只按宏选序列化后端，不提供任何 Model 访问能力
// 被动不等于零行为：setter、按钮事件转发、建/退 Presenter 都是接线，不是业务逻辑
public sealed class CounterPanel : AesirMonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;
    [SerializeField] Button decreaseButton;
    [SerializeField] Button resetButton;

    CounterPresenter _presenter;

    void Awake() => _presenter = new CounterPresenter(this);

    void Start()
    {
        // 同步初始值，避免场景残留文本与 Model 不一致
        _presenter.SyncInitialValue();
    }

    void OnEnable()
    {
        increaseButton.onClick.AddListener(RaiseIncreaseClicked);
        decreaseButton.onClick.AddListener(RaiseDecreaseClicked);
        resetButton.onClick.AddListener(RaiseResetClicked);
    }

    void OnDisable()
    {
        increaseButton.onClick.RemoveListener(RaiseIncreaseClicked);
        decreaseButton.onClick.RemoveListener(RaiseDecreaseClicked);
        resetButton.onClick.RemoveListener(RaiseResetClicked);
    }

    void OnDestroy() => _presenter.Dispose();

    // 用户输入以 C# event 抛给 Presenter；这里不判断"点击意味着什么"
    public event Action IncreaseClicked;
    public event Action DecreaseClicked;
    public event Action ResetClicked;

    void RaiseIncreaseClicked() => IncreaseClicked?.Invoke();
    void RaiseDecreaseClicked() => DecreaseClicked?.Invoke();
    void RaiseResetClicked() => ResetClicked?.Invoke();

    // 机械赋值；带业务含义的计算（阈值/格式化/联动）在 Presenter 完成
    public void SetCount(int count) => countText.text = count.ToString();
}
```

### 4. Presenter

```csharp
using Runestone.AesirArchitecture;

public sealed class CounterPresenter : IPresenter<CounterContext>
{
    readonly CounterPanel _view;
    readonly CounterModel _model;

    // 订阅句柄存字段，Dispose 时逐条退订；一个句柄只对应一次 AddListener
    AutoRemoveListenerHandle _countHandle;

    public CounterPresenter(CounterPanel view)
    {
        _view = view;
        _model = this.GetModel<CounterModel>();

        // 刷新来源是订阅，不是"每个写入点手动调 SetXxx"——漏调不会让 UI 卡住
        _countHandle = _model.Count.AddListener(OnCountChanged);

        _view.IncreaseClicked += OnIncreaseClicked;
        _view.DecreaseClicked += OnDecreaseClicked;
        _view.ResetClicked += OnResetClicked;
    }

    public void SyncInitialValue() => OnCountChanged(_model.Count.Value);

    void OnCountChanged(int count) => _view.SetCount(count);

    void OnIncreaseClicked() => _model.Count.Value++;
    void OnDecreaseClicked() => _model.Count.Value--;
    void OnResetClicked() => _model.Count.Value = 0;

    public void Dispose()
    {
        _countHandle.Dispose();
        _view.IncreaseClicked -= OnIncreaseClicked;
        _view.DecreaseClicked -= OnDecreaseClicked;
        _view.ResetClicked -= OnResetClicked;
    }
}
```

## 数据流

```
按钮点击 → View event → Presenter 改 Model → ObservableValue 通知 → Presenter 调 View.SetXxx
```

刷新由订阅覆盖所有写入路径；调用方不需要记得推刷新。

## 带业务规则的写法（规则落 Presenter，View 只收结果）

```csharp
// Presenter 内
void OnHpChanged(int hp)
{
    int max = _model.MaxHp.Value;
    _view.SetHp(hp / (float)max, $"{hp}/{max}", hp < max * 0.3f);
}
// View 内：text = text; color = low ? red : white; fill = ratio;
```

## 升级路径

- → **Standard**：Model 收窄为只读暴露 + 写方法，View 建 `IXxxView` 契约（换皮或单测 Presenter 时）。
- → **Strict**：Model 按接口注册，写入走 Command、加工读取走 Query——只在运行期需要替换实现时。

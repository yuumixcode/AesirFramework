---
description: "用 Aesir Architecture 运行 MVP Quick 计数器,再用四个脚本做一个单按钮计数器。"
---

# Aesir Architecture 快速开始

这一页只需要 [Aesir Architecture](../start/installation.md) 和 Unity UI (uGUI),无需 Aesir Modules 或 Odin Inspector。想先看看效果就运行现成示例;想在自己的场景实现它,可直接跳到[手写单按钮计数器](#build)。

## 运行现成示例 {#sample}

1. 根据安装方式取得示例:

    - **UPM**:Window → Package Manager → Aesir Architecture → Samples → `Counter-MVP-Quick（快捷档）` → Import。
    - **安装包**:导入同版 `AesirArchitecture-Samples-v<版本>.unitypackage`。基础包不含示例,[下载案例包](../product/releases.md)。
    - **开发仓库**:直接打开 `Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scene/` 下的场景。

2. 在 Project 搜索 `SampleForCounterMvpQuick`,双击同名场景,按 **Play**。
3. 依次点击 `+1`、`+1`、`-1`、`Reset`。数字应从 **0 → 1 → 2 → 1 → 0**。

试着在 `SampleMvpQuickCounterPresenter.OnIncreaseClicked` 里找到加法。按钮只报告点击,Presenter 改变 Model 中的计数。值变化时,Presenter 再通知 View 更新文字。这就是默认的 **MVP Quick** 写法。

## 手写单按钮计数器 {#build}

新建一个场景。下面只实现 `+1`,不必导入上面的示例。将四个文件放在 `Assets/Scripts/` 等运行时目录下,不要放进 `Editor/`。使用自定义 `.asmdef` 时,先添加 `Runestone.AesirArchitecture` 引用。

### 1. 保存计数: CounterModel.cs {#model}

`Count` 初始为 0。Quick 档允许 Presenter 直接修改 `Count.Value`,不需要先定义命令或业务接口。

```csharp
using System;
using Runestone.AesirArchitecture;

[Serializable]
public sealed class CounterModel : AbstractModel
{
    public ObservableValue<int> Count { get; } = new ObservableValue<int>(0);
}
```

### 2. 注册 Model: CounterContext.cs {#context}

```csharp
using Runestone.AesirArchitecture;

public sealed class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure()
    {
        RegisterModel(new CounterModel());
    }
}
```

第一次通过 Presenter 获取 Model 时,框架会初始化 Context。只在 `Configure()` 中注册,不要在这里访问 `CounterContext.Instance`。

### 3. 转发点击和显示数字: CounterPanel.cs {#view}

这是四个脚本里**唯一需要挂到场景物体上的组件**。它不知道数字如何计算,只负责按钮和文字。

```csharp
using System;
using Runestone.AesirArchitecture;
using UnityEngine;
using UnityEngine.UI;

public sealed class CounterPanel : AesirMonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] Button increaseButton;

    CounterPresenter _presenter;

    public event Action IncreaseClicked;

    void Awake() => _presenter = new CounterPresenter(this);
    void OnEnable() => increaseButton.onClick.AddListener(RaiseClick);
    void OnDisable() => increaseButton.onClick.RemoveListener(RaiseClick);
    void OnDestroy() => _presenter.Dispose();

    void RaiseClick() => IncreaseClicked?.Invoke();
    public void SetCount(int count) => countText.text = count.ToString();
}
```

### 4. 连接输入和数据: CounterPresenter.cs {#presenter}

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
        _model = this.GetModel<CounterModel>();
        _countHandle = _model.Count.AddListenerAndInvoke(_view.SetCount);
        _view.IncreaseClicked += Increase;
    }

    void Increase() => _model.Count.Value++;

    public void Dispose()
    {
        _view.IncreaseClicked -= Increase;
        _countHandle.Dispose();
    }
}
```

`AddListenerAndInvoke` 在订阅时立即显示当前值,所以第一次点击前就能看到 0。现成示例将订阅和首次刷新分开,在 `Start()` 调用 `SyncInitialValue()`。两种写法都要在销毁面板时解除订阅。

### 5. 在 Inspector 连接控件 {#wire}

1. 等四个文件编译通过。在 Hierarchy 创建 **UI → Canvas**,确认场景中有一个启用的 EventSystem。
2. 在 Canvas 下创建 **UI → Legacy → Text** 和一个 **Button**。把文字移到按钮上方,按钮标签改为 `+1`。用于显示数字的组件必须是 `UnityEngine.UI.Text`,不能用 TextMeshPro 文本或按钮自己的标签代替。
3. 把 `CounterPanel` 挂到 Canvas,将独立的 Text 拖到 **Count Text**,Button 拖到 **Increase Button**。代码已绑定点击事件,无需在 **On Click()** 再绑定一次。
4. 按 **Play**,连续点击两次。应看到 **0 → 1 → 2**。

**没有变化?** 先检查 Console 和两个 Inspector 引用。若按钮无法点击,检查 [EventSystem 和输入模块](../start/compatibility.md#integrations)。取不到 Model 时,确认 `RegisterModel` 和 `GetModel` 使用相同类型。

## 什么时候需要更多分层? {#next}

- **Quick**:像上面这样直接修改计数,适合规则简单的原型。
- **Standard**:当多个入口都要保证计数不能为负时,把规则放到 Model 的写方法中,对外暴露只读的可观察值。
- **Strict**:当项目要求统一分派读写时,用 Command 写入,Presenter 通过 Query 读取结果再推送给 View,不直接订阅 Model。

不需要逐档升级。想比较同一界面的六种写法,看[示例总览](../product/samples.md);偏好让 View 自己订阅时,可对照 [MVC 备选模式](mode-decisions.md)。需要管理预制体和面板显示时,再学[第一个 UI 面板](../modules/getting-started.md)。

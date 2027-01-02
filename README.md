# Aesir Architecture

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE.md)
[![Version](https://img.shields.io/badge/version-0.40.0-blue.svg)](./CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black.svg)](https://unity.com/)
[![English](https://img.shields.io/badge/README-English-blue.svg)](./README_EN.md)

用纯 C# 管理游戏规则和状态，让 Unity 组件处理输入和显示。Aesir Architecture 可独立使用，包含事件、可观察数据、计时器和帧回调。默认从 **MVP Quick** 开始，也可以选 MVC。

计数器使用 Unity UI（uGUI），不需要 Aesir Modules 或 Odin Inspector。

## 运行计数器示例

**用 Git 安装**：准备好 Git，在 **Window → Package Manager → + → Add package from git URL...** 中粘贴下面的地址。

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

选中 **Aesir Architecture → Samples**，在 `Counter-MVP-Quick（快捷档）` 旁点 **Import**。GitHub 连接受限时，可将地址中的 `github.com/yuumixcode` 替换为 `cnb.cool/runestone-game`。

**其他来源**（与 Git 安装二选一）：

- [GitHub Release](https://github.com/yuumixcode/AesirFramework/releases) 或 [CNB 国内下载](https://cnb.cool/runestone-game/AesirFramework/-/releases)：先导入 `AesirArchitecture-v<版本>.unitypackage`，再导入同版 `AesirArchitecture-Samples-v<版本>.unitypackage`。示例需要单独下载。
- [克隆仓库](https://github.com/yuumixcode/AesirFramework)：首次打开开发工程前先按[环境还原说明](https://github.com/yuumixcode/AesirFramework/blob/main/.codely-cli/RESTORE.md)安装 TJGenerators，场景已在 `Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scene/` 下。

在 Project 搜索 `SampleForCounterMvpQuick`，打开场景并按 **Play**。依次点 `+1`、`+1`、`-1`、`Reset`，数字应为 **0 → 1 → 2 → 1 → 0**。

## 自己写一个单按钮计数器

新建场景，把以下四个脚本分别保存在 `Assets/Scripts/` 下。只有 `CounterPanel` 需要挂到场景物体上。若使用自定义 `.asmdef`，请引用 `Runestone.AesirArchitecture`。

```csharp
// 1. CounterModel.cs — 保存计数（快捷档允许 Presenter 直改可写值）
using System;
using Runestone.AesirArchitecture;

[Serializable]
public sealed class CounterModel : AbstractModel
{
    public ObservableValue<int> Count { get; } = new ObservableValue<int>(0);
}
```

```csharp
// 2. CounterContext.cs — 装配 Model（只在 Configure 内注册）
using Runestone.AesirArchitecture;

public sealed class CounterContext : AbstractContext<CounterContext>
{
    protected override void Configure() => RegisterModel(new CounterModel());
}
```

```csharp
// 3. CounterPanel.cs — 唯一挂场景的组件；只转发点击和显示数字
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

```csharp
// 4. CounterPresenter.cs — 纯 C#，连接输入与数据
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

1. 创建 **UI → Canvas**，确认有一个启用的 EventSystem。在 Canvas 下创建 **UI → Legacy → Text** 和一个 Button。把文本移到按钮上方，按钮标签改成 `+1`。
2. 将 `CounterPanel` 挂到 Canvas。把独立的 `UnityEngine.UI.Text`（不是 TMP 或按钮标签）拖到 **Count Text**，把按钮拖到 **Increase Button**。
3. 按 Play，点两次按钮，应看到 **0 → 1 → 2**。只启用新输入系统时，检查 EventSystem 使用的是否为 `InputSystemUIInputModule`，并配置 UI Actions。

Presenter 通过 `AddListenerAndInvoke` 同步初值并订阅后续变化，在 `Dispose()` 中退订。只在 `Configure()` 内注册 Model 和 Service，注册与获取要用同一个类型。不要在 `Configure()` 访问 `Instance`。

## 继续使用 Architecture

| 需求 | 从这里开始 |
| --- | --- |
| 集中管理写入规则 | Standard 用只读值和写方法；Strict 通过 Command 写入、Query 读取，再显式刷新 View |
| 观察数据变化 | `ObservableValue<T>`、`ObservableList<T>`、`ObservableDictionary<TKey, TValue>`、`ObservableHashSet<T>` |
| 本地回调与跨模块事件 | `MiniEvent` 用于直接订阅；`EventModule` 支持优先级、过滤、取消传播和诊断 |
| 计时与帧回调 | `AesirTimer` 提供倒计时、重复、秒表等；`AesirPlayerLoop` 提供帧回调 |
| 管理面板、音频、场景或存档 | 再装同版本 [Aesir Modules](https://yuumixcode.github.io/AesirFramework/modules/) |

在 Unity 主线程使用这些 API。需要理解 MVP 与 MVC 的差异，可参考 [Unity 教程](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns)和[模式选择](https://yuumixcode.github.io/AesirFramework/architecture/mode-decisions/)。

**更新**：UPM 会锁定提交，`latest` 不会自动更新。用 Update 或重新添加同一地址获取新提交。要固定版本，请使用已发布的 tag 和包路径，格式示例：`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.40.0`。

## 文档与许可

中文文档：[指南](https://yuumixcode.github.io/AesirFramework/architecture/) · [示例](https://yuumixcode.github.io/AesirFramework/product/samples/) · [安装与升级](https://yuumixcode.github.io/AesirFramework/start/installation/) · [常见问题](https://yuumixcode.github.io/AesirFramework/faq/) · [API](https://yuumixcode.github.io/AesirFramework/architecture/scripting-api/)

UPM 包中也有 `Documentation~/` 手册。通过 `.unitypackage` 导入时请查阅在线文档。 [可选 AI 技能](https://github.com/yuumixcode/AesirFramework/tree/main/.codely-cli/extensions/RunestoneGameStudio) · [问题反馈](https://github.com/yuumixcode/AesirFramework/issues)

许可：[MIT](./LICENSE.md)。计时器分层思路参考 [adammyhre/Unity-Improved-Timers](https://github.com/adammyhre/Unity-Improved-Timers)，集合命名参考 [Cysharp/ObservableCollections](https://github.com/Cysharp/ObservableCollections)（MIT），Getting Started 样式组织参考 [HinataYoki/YokiFrame](https://github.com/HinataYoki/YokiFrame)（MIT）；详见 [Third Party Notices](./Third%20Party%20Notices.md)。

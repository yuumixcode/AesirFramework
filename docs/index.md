---
description: "AesirFramework 是面向 Unity / 团结引擎独立游戏开发者的客户端架构与工具集。从 MVP 计数器开始,按需添加 UI、音频、场景和存档。"
hide:
  - navigation
  - toc
---

<div class="aesir-hero" markdown>

<div class="aesir-hero__badge">Unity / 团结引擎 2022.3+</div>

<h1 class="aesir-hero__title">
<span class="aesir-hero__word">AesirFramework</span>
<span class="aesir-hero__claim">为独立游戏准备的客户端架构与工具集</span>
</h1>

<p class="aesir-hero__lead">从一个按钮开始,把游戏规则和界面显示分开。用纯 C# 管理状态,让 Unity 组件负责交互。需要管理窗口、播放音效、切换场景或保存进度时,再加装功能模块。</p>

<div class="aesir-hero__actions" markdown>

[安装框架](start/installation.md){ .md-button .md-button--primary }
[运行第一个示例](architecture/getting-started.md#sample){ .md-button }
[GitHub](https://github.com/yuumixcode/AesirFramework){ .md-button }

</div>

<div class="aesir-hero__meta" markdown>

<span>MIT License</span>
<span>MVP 默认 · MVC 可选</span>
<span>核心无需第三方插件</span>

</div>

</div>

## 从哪个包开始? {#packages}

<div class="aesir-package-grid" markdown>

<div class="aesir-package-card" markdown>

<span class="aesir-card__eyebrow">可单独使用</span>

### Aesir Architecture

先运行 `Counter-MVP-Quick（快捷档）`。点 `+1` 时,按钮只发出点击事件,Presenter 修改 Model 中的计数,再把变化后的值交给界面显示。

- 分层:从 MVP Quick 起步,按需封装写入或分离读写
- 数据:可观察值、列表、字典和集合
- 通信与时间:MiniEvent、事件模块、计时器和帧回调

[手写计数器](architecture/getting-started.md#build){ .md-button .md-button--primary }
[架构概览](architecture/index.md){ .md-button }

</div>

<div class="aesir-package-card" markdown>

<span class="aesir-card__eyebrow">需要同版本 Architecture</span>

### Aesir Modules

已有游戏逻辑,想加一个设置窗口? 试试 `UI Module - Basic Usage`,看看面板如何打开窗口、响应蒙版点击并记录操作。

- 界面:面板、弹窗和世界空间 UI
- 游戏流程:音频、场景管理和存档
- 可选工具:Binder 组件绑定和脚本文档生成,需 Odin Inspector

[制作第一个面板](modules/getting-started.md){ .md-button .md-button--primary }
[模块概览](modules/index.md){ .md-button }

</div>

</div>

## 按需求查找 {#guides}

<div class="aesir-paths" markdown>

<a href="product/features.md"><b>评估框架</b><span>各包提供什么,哪些工作仍交给 Unity</span><em>特性</em></a>
<a href="product/samples.md"><b>找示例或比较写法</b><span>同一个计数器的 MVP 与 MVC 写法,以及各模块示例</span><em>示例</em></a>
<a href="product/releases.md"><b>下载基础包和案例包</b><span>按版本配对,区分合并包和独立示例</span><em>版本</em></a>
<a href="start/compatibility.md"><b>确认项目环境</b><span>引擎、uGUI、输入系统与可选依赖</span><em>兼容性</em></a>
<a href="faq.md"><b>排查安装或使用问题</b><span>从编译错误、示例导入到监听与退订</span><em>FAQ</em></a>

</div>

## 直接查阅 {#reference}

- **架构**: [概念](architecture/concepts.md) · [可观察值](architecture/observable.md) · [可观察集合](architecture/observable-collections.md) · [事件模块](architecture/events.md) · [Architecture API](architecture/scripting-api/index.md)
- **模块**: [UI](modules/ui.md) · [音频](modules/audio.md) · [场景](modules/scene.md) · [存档](modules/save.md) · [Modules API](modules/scripting-api/index.md)
- **社区**: [更新日志](changelog.md) · [帮助与贡献](support.md) · [参考与致谢](product/acknowledgments.md)

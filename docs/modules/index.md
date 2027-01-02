# Aesir Modules 概览

**Aesir Modules (RAM)** 在 Aesir Architecture 之上提供 UI、音频、场景和存档功能,以及可选的脚本文档生成工具。[先安装 Architecture,再装同版本 Modules](../start/installation.md)。如果只用[事件模块](../architecture/events.md),不需要安装 Modules。

## 选择入口 {#modules}

| 想做什么 | 从这里开始 |
| --- | --- |
| 显示常驻面板、弹窗、血条 | [制作第一个面板](getting-started.md) · [UI 框架](ui.md) |
| 播放音效、切换背景音乐、保存音量 | [音频模块](audio.md) |
| 单场景切换、叠加加载、管理场景引用 | [场景模块](scene.md) |
| 存取进度、管理备份和自动保存 | [存档模块](save.md) |
| 绑定 UI 组件、为 C# 类型生成文档 | [Binder 与脚本文档生成](features.md) (需 Odin Inspector) |

## 第一次使用 {#start}

- 先试[现成的 UI、音频或存档示例](../product/samples.md#modules)。如果自己做面板,`UIModule` 在首次需要时自动创建 `UIRoot`,也可以[在编辑器中预建](ui.md)。
- 没有配置资产时使用内存默认值。需要持久化配置时,选 **Tools → Aesir → Modules → Create Module Config Assets**。
- 基础流程不需要 Odin Inspector。要接入新输入系统、UniTask 或 Addressables,请查看[兼容性](../start/compatibility.md#integrations)。

[特性一览](features.md) · [API 参考](scripting-api/index.md) · [常见问题](../faq.md)

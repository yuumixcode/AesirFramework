---
description: "按游戏开发任务选择 Aesir Architecture 或 Aesir Modules,了解架构分层、可选依赖及适用边界。"
---

# 特性总览

**只需要架构、事件和计时器?** 安装 Aesir Architecture 即可。需要管理面板、音频、场景或存档时,再加 Aesir Modules。两个包的[安装顺序和更新方式](../start/installation.md)取决于你的项目使用 Package Manager 还是源码导入。

## Aesir Architecture: 组织游戏逻辑 {#architecture}

| 游戏中的问题 | 可以使用 | 继续阅读 |
| --- | --- | --- |
| 分数和血量由谁保存? | Model 持有运行时数据,Context 负责装配和查找,跨模块协调交给 Service | [架构概念](../architecture/concepts.md) |
| 按钮点击后在哪里改数据? | 默认用 MVP Quick。View 转发点击,纯 C# Presenter 处理输入并刷新显示 | [计数器教程](../architecture/getting-started.md) |
| 多处界面都要显示背包内容 | `ObservableValue<T>` 通知单值变化,可观察列表、字典和集合通知增删改 | [可观察值](../architecture/observable.md) · [集合](../architecture/observable-collections.md) |
| 本地回调或跨模块广播 | 直接持有事件时用 `MiniEvent`;跨模块分发、优先级、取消传播和订阅者过滤用 `EventModule` | [事件模块](../architecture/events.md) |
| 延时、冷却、重复触发与每帧更新 | `AesirTimer` 负责计时,`AesirPlayerLoop` 为纯 C# 对象提供帧回调 | [架构特性](../architecture/features.md) |

### 什么时候需要更严格的分层? {#tiers}

以扣除金币为例。原型阶段直接修改数值就够了。如果商店和升级面板都需要检查余额,可以把扣款规则集中到 Model。若还要统一所有写操作和读取入口,再引入 Command / Query。

| 档位 | 写入 | MVP 如何刷新 |
| --- | --- | --- |
| **Quick** (默认) | Presenter 直接修改可写值 | 订阅变化并推送给被动 View |
| **Standard** | Model 暴露只读值,Presenter 调用写方法 | 订阅变化,通过 View 接口推送 |
| **Strict** | 按接口注册,通过 Command 写入 | 通过 Query 读取后显式推送 |

不要求每个项目都走到 Strict。需要 View 自己订阅时可选 MVC,见[模式选择](../architecture/mode-decisions.md)和[六份计数器示例](samples.md)。

## Aesir Modules: 接入常用功能 {#modules}

| 游戏中的问题 | 可以使用 | 继续阅读 |
| --- | --- | --- |
| 显示常驻 HUD、带蒙版的弹窗或角色血条 | `UIModule` 管理面板和窗口,`WorldSpaceUICanvas` 跟随场景物体 | [第一个面板](../modules/getting-started.md) · [UI 手册](../modules/ui.md) |
| 同时播放音效,切歌时淡入淡出 | `AudioModule` 管理 2D 音效、背景音乐和分通道音量 | [音频](../modules/audio.md) |
| 切换关卡或叠加加载场景 | `SceneModule` 管理加载、卸载和激活,可选 UniTask 和 Addressables 集成 | [场景](../modules/scene.md) |
| 存取进度并在主存档损坏时尝试恢复 | `SaveModule` 提供存档槽、备份回退、迁移和自动保存 | [存档](../modules/save.md) |
| 减少 UI 引用接线工作或生成 API 文档 | Binder、Script Doc Generator (均需 Odin Inspector) | [模块特性](../modules/features.md) |

## 使用边界 {#limits}

- **生命周期**:每种 Context 使用一个共享实例,只在 `Configure()` 中注册。切换存档时更新业务数据,不要在运行中替换已被订阅的 Model。
- **执行方式**:框架面向 Unity 主线程。Command / Query 同步执行,不自带异步队列或撤销栈。
- **资源与音频**:UI 默认用 Resources,自定义加载器需同步返回预制体。场景的 Addressables 集成不改变这一点。3D 空间音频和混音请使用 Unity 的原生能力。

查看[兼容性](../start/compatibility.md)、[版本与下载](releases.md)或[路线图](roadmap.md)。

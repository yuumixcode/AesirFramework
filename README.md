# AesirFramework

[English](./README_EN.md) · [文档站](https://yuumixcode.github.io/AesirFramework/) · [下载](https://github.com/yuumixcode/AesirFramework/releases/latest) · [国内下载](https://cnb.cool/runestone-game/AesirFramework/-/releases) · [MIT](./LICENSE)

**AesirFramework 是面向 Unity / 团结引擎独立游戏开发者的客户端架构与工具集。**

从一个计数器开始：按钮只报告点击，计数规则留在纯 C# 代码里，数值变化时再刷新界面。你可以沿用现有的场景和预制体，不必先为每个功能写接口、命令和查询。

## 装哪个包？

| 需要什么 | 选择 | 包 ID | 版本 |
| --- | --- | --- | --- |
| 组织游戏逻辑、观察数据变化、分发事件、计时 | [Aesir Architecture](./Assets/Runestone/AesirArchitecture/README.md) | `cn.runestone.aesir.architecture` | `0.40.0` |
| 管理 UI、音频、场景、存档，生成脚本文档 | [Aesir Modules](./Assets/Runestone/AesirModules/README.md) | `cn.runestone.aesir.modules` | `0.40.0` |

**只试计数器，装 Architecture 即可。** Modules 依赖 Architecture，请先装 Architecture，再装同版本 Modules。基础功能不需要 Odin Inspector；Binder 组件绑定和脚本文档生成需要它。

## 快速开始：运行计数器

准备 Unity / 团结引擎 2022.3+、Unity UI（uGUI）和 Git。在 **Window → Package Manager → + → Add package from git URL...** 中粘贴下面的地址，点 **Add**：

```text
https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest
```

1. 编译完成后，选中 **Aesir Architecture → Samples**，找到 `Counter-MVP-Quick（快捷档）`，点 **Import**。
2. 在 Project 中搜索 `SampleForCounterMvpQuick`，打开同名场景，按 **Play**。
3. 依次点 `+1`、`+1`、`-1`、`Reset`，应看到 **0 → 1 → 2 → 1 → 0**。

按钮没反应？如果项目只启用新 Input System，请检查场景里的 [EventSystem 输入模块](https://yuumixcode.github.io/AesirFramework/start/compatibility/#integrations)。

### 一次点击发生了什么？

打开[计数器的四个脚本](./Assets/Samples/AesirArchitecture/Counter-Mvp-Quick/Scripts/)，从 Presenter 的 `OnIncreaseClicked` 开始读。默认的 **MVP Quick** 把工作分给三个角色：

- **View** 把点击转给 Presenter，只负责显示收到的数字。它是唯一需要挂到场景物体上的脚本。
- **Presenter** 执行 `Count.Value++`，并订阅计数变化，把新值传给 View。
- **Model** 保存计数。无论是加减还是重置，值发生变化时，`ObservableValue<int>` 都会通知订阅者。

[自己写一个计数器](https://yuumixcode.github.io/AesirFramework/architecture/getting-started/) · [比较 MVP 和 MVC 的六种写法](https://yuumixcode.github.io/AesirFramework/product/samples/)

### 需要功能模块时

在 Package Manager 里再单独添加：

```text
https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest
```

从 **Aesir Modules → Samples** 导入 `UI Module - Basic Usage`，打开 `SampleForUIBasic` 场景并按 Play。用控制面板打开设置窗口，点击蒙版关闭它，在 HUD 查看日志。

### 其他安装方式

- **离线或需要改源码**：从 [GitHub Releases](https://github.com/yuumixcode/AesirFramework/releases) 或 [CNB](https://cnb.cool/runestone-game/AesirFramework/-/releases) 下载。试计数器时，先导入 `AesirArchitecture-v<版本>.unitypackage`，再导入同版 `AesirArchitecture-Samples-v<版本>.unitypackage`。合并包 `AesirFramework-v<版本>.unitypackage` 也不含示例，UI 示例需另取同版 Modules 案例包。
- **固定版本**：`latest` 分支会更新，已安装的项目不会自动跟进。要固定版本，请从 Releases 选一个已发布的 tag。地址格式示例：`https://github.com/yuumixcode/AesirFramework.git?path=Assets/Runestone/AesirArchitecture#v0.40.0`。
- **克隆本仓库**：首次打开宿主工程前，按[环境还原说明](./.codely-cli/RESTORE.md)安装 TJGenerators。示例已经在 [Assets/Samples](./Assets/Samples/) 下，无需再次导入。仅在自己项目中使用框架不需要这个扩展。

[完整安装与升级指南](https://yuumixcode.github.io/AesirFramework/start/installation/) · [兼容性与输入设置](https://yuumixcode.github.io/AesirFramework/start/compatibility/) · [更新日志](./CHANGELOG.md)

## 接下来做什么？

| 我想…… | 从这里开始 |
| --- | --- |
| 让分数、背包和血量变化时自动刷新 UI | [可观察值](https://yuumixcode.github.io/AesirFramework/architecture/observable/) · [可观察集合](https://yuumixcode.github.io/AesirFramework/architecture/observable-collections/) |
| 广播游戏事件或实现技能冷却 | [事件](https://yuumixcode.github.io/AesirFramework/architecture/events/) · [计时器示例](./Assets/Samples/AesirArchitecture/AesirTimer/) |
| 显示面板、弹窗或世界空间血条 | [第一个面板](https://yuumixcode.github.io/AesirFramework/modules/getting-started/) · [UI 手册](https://yuumixcode.github.io/AesirFramework/modules/ui/) |
| 串起一局游戏的流程 | [音频](https://yuumixcode.github.io/AesirFramework/modules/audio/) · [场景](https://yuumixcode.github.io/AesirFramework/modules/scene/) · [存档](https://yuumixcode.github.io/AesirFramework/modules/save/) |
| 用 AI 辅助开发 | [符文石游戏工作室](./.codely-cli/extensions/RunestoneGameStudio/)（可选，13 个 Aesir 技能和 1 个通用 Odin 技能）· [安装说明](./Assets/Runestone/AesirArchitecture/TuanjieCowork~/README.md) |

## 帮助与贡献

请先查看[常见问题](https://yuumixcode.github.io/AesirFramework/faq/)。仍有问题时，欢迎在 [GitHub Issues](https://github.com/yuumixcode/AesirFramework/issues) 附上引擎版本、框架版本和复现步骤。贡献代码或文档请阅读[贡献指南](./CONTRIBUTING.md)和[行为准则](./CODE_OF_CONDUCT.md)。

由 [Runestone Yuumix](https://github.com/yuumixcode) 维护，框架采用 [MIT 许可证](./LICENSE)。感谢 [QFramework](https://github.com/liangxiegame/QFramework) 等项目的设计启发。[PlaneWar](./Assets/PlaneWar/README.md) 是仓库内的原生 MonoBehaviour 案例，使用 Goldmetal 的素材，详见[参考与致谢](https://yuumixcode.github.io/AesirFramework/product/acknowledgments/)。

---
description: "AesirFramework 的引擎版本、UI 和输入要求、可选集成与运行时约定。"
---

# 兼容性

## 先确认项目环境 {#environment}

| 项目 | 要求或建议 |
| --- | --- |
| 引擎 | 两包清单的最低 Unity 版本是 `2022.3`。本仓开发环境为 Unity 中国版 `2022.3.62f3c1`,使用 C# 9。团结引擎项目请核对对应的 Unity API 和包版本 |
| 架构与事件 | Aesir Architecture 可以单独使用,不需要其他 Aesir 包或 Odin Inspector |
| 功能模块 | Aesir Modules 依赖 Architecture,请[先装 Architecture](installation.md#upm),再装同版本 Modules |
| UI 与渲染 | 计数器示例和 Modules 的 UI 需要 Unity UI (`com.unity.ugui`)。使用架构本身不要求把项目切换到本仓的 URP 配置 |
| 自定义程序集 | 自己的脚本放在 `.asmdef` 下时,在 Assembly Definition References 中显式添加用到的 `Runestone.AesirArchitecture`、`Runestone.AesirModules`。引用 Modules 不等于自动引用 Architecture |

## 输入与可选集成 {#integrations}

**计数器有显示但按钮没反应?** 先检查场景里是否只有一个启用的 EventSystem。自带计数器使用 `StandaloneInputModule`,适用于旧输入系统或 Both。若项目只启用了新 Input System,可在示例场景的 EventSystem 上改用 `InputSystemUIInputModule`,并确认已配置 UI Actions。Modules 的 UIRoot 适配不会替换任意已有场景的输入组件。

| 可选依赖 | 什么时候需要 | 不安装时 |
| --- | --- | --- |
| Odin Inspector | Binder 组件绑定、脚本文档生成、部分 Inspector 增强和[指定示例](../product/samples.md) | MVP 计数器与基础面板仍可用 |
| Input System | 使用新输入系统控制 uGUI,需在 Player Settings 中启用相应输入后端 | 旧输入系统可用 `StandaloneInputModule` |
| Addressables | [场景模块](../modules/scene.md)按地址加载场景 | 普通场景走 SceneManager。UI 默认用 Resources,不会因安装 Addressables 自动切换加载器 |
| UniTask | 需要可 `await` 的场景 API | 默认可用协程驱动 |

Modules 不会在导入时自动写入配置资产。需要在 Inspector 持久化配置时,选 **Tools → Aesir → Modules → Create Module Config Assets**。没有配置资产时使用内存默认值。

## 运行与构建 {#runtime}

- 在 Unity 主线程访问框架。事件监听回调抛出的异常会中止当次分发,不会由框架吞掉。
- 在编辑器里运行[示例](../product/samples.md)。示例脚本仅在编辑器内编译,不要让玩家构建依赖示例类型。通过 Build Settings 窗口构建时,框架从本次构建选项中排除示例场景,不改场景列表。直接调用 `BuildPipeline.BuildPlayer` 的脚本需自行过滤。
- `Samples~/` 供 UPM 按需导入;`Documentation~/` 与 `TuanjieCowork~/` 分别提供使用文档和 AI 扩展获取说明。它们不随 `.unitypackage` 导入,可直接查看本站。
- 测试代码在开发仓库的 `Assets/Tests/`,使用发布包不需要安装 Unity Test Framework。遇到问题见[常见问题](../faq.md)。

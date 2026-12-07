using System.Runtime.CompilerServices;

// 运行时骨架的 internal 状态与 BinderEditorHooks 委托桥供编辑器程序集的 Binder 工具链访问；
// 程序集引用不传递，编辑器侧需按名显式声明。后一条供 Odin 门控的测试程序集直接访问 internal 工具。
[assembly: InternalsVisibleTo("Runestone.AesirModules.Editor.OdinInspector")]
[assembly: InternalsVisibleTo("Runestone.AesirModules.Tests.Editor.OdinInspector")]

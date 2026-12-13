using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Runestone.AesirModules.Tests.Editor
{
    /// <summary>
    /// 静态守护：RAM 运行时代码中 <c>Destroy(gameObject)</c> 只允许出现在面板/窗口销毁契约白名单。
    /// 模块单例的重复实例分支必须只销毁自身组件（<c>Destroy(this)</c>）——模块组件可能被用户
    /// 预放置在业务物体上，销毁整树会连带用户脚本与子物体。
    /// </summary>
    /// <remarks>
    /// 该缺陷族已复发两次（上轮点改 Scene 后 UI/Audio/Event/宿主未跟，本轮又漏 Save 与宿主），
    /// 故用源码级守卫覆盖全部七个单例与未来新增模块，而非逐模块点改。
    /// 白名单：<c>AesirBasePanel</c> / <c>AesirBaseWindow</c> 销毁面板/窗口对象本身是 UI 契约的一部分。
    /// 匹配前剔除 <c>//</c> 注释（含 XML 文档注释），避免把注释中的提及误判为调用。
    /// </remarks>
    public class ModuleDestroyGranularityGuardTests
    {
        static readonly HashSet<string> Whitelist = new HashSet<string>(StringComparer.Ordinal)
        {
            "AesirBasePanel.cs",
            "AesirBaseWindow.cs"
        };

        /// <summary>Unity 项目根目录（Assets 的上一级）。</summary>
        static string ProjectRootPath =>
            Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath;

        [Test]
        public void RuntimeSources_DestroyGameObject_OnlyInPanelWindowWhitelist()
        {
            var runtimeRoot = FindPackageRuntimeRoot();
            Assert.IsNotNull(runtimeRoot, "未能从测试脚本位置定位包内 Runtime/ 目录——扫描逻辑可能已损坏");

            var violations = new List<string>();
            var scannedFiles = 0;
            foreach (var file in Directory.GetFiles(runtimeRoot, "*.cs", SearchOption.AllDirectories))
            {
                if (Whitelist.Contains(Path.GetFileName(file)))
                {
                    continue;
                }

                scannedFiles++;
                var lines = File.ReadAllLines(file);
                for (var i = 0; i < lines.Length; i++)
                {
                    if (StripLineComment(lines[i]).Contains("Destroy(gameObject)"))
                    {
                        violations.Add($"{Path.GetFileName(file)}:{i + 1}");
                    }
                }
            }

            // sanity：防止扫描路径逻辑损坏后"0 个文件 = 通过"的假绿
            Assert.Greater(scannedFiles, 0, "扫描到 0 个运行时脚本——扫描逻辑可能已损坏");
            Assert.IsEmpty(violations,
                "模块单例重复实例分支不得销毁整树（应 Destroy(this)，对齐 RAA 先例）:\n" + string.Join("\n", violations));
        }

        /// <summary>
        /// RAM 包运行时目录。0.39.0 起测试整目录迁到工程根 Assets/Tests/AesirModules/，
        /// 不能再从测试自身位置向上推导包根；生产代码固定在 Assets/Runestone/AesirModules/Runtime
        /// （本测试只在开发仓库运行，不随包分发）。
        /// </summary>
        static string FindPackageRuntimeRoot()
        {
            var absolute = Path.GetFullPath(Path.Combine(
                ProjectRootPath, "Assets/Runestone/AesirModules/Runtime"));
            return Directory.Exists(absolute) ? absolute : null;
        }

        /// <summary>剔除行内 // 注释（含 /// XML 文档注释），保留代码部分。</summary>
        static string StripLineComment(string line)
        {
            var index = line.IndexOf("//", StringComparison.Ordinal);
            return index >= 0 ? line.Substring(0, index) : line;
        }
    }
}

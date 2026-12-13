using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace Runestone.AesirModules.Tests.Editor
{
    /// <summary>
    /// 运行时 Odin 程序集的源码边界守卫：编辑器 API 不得回流到随玩家包编译的源文件，
    /// 运行时骨架锚点也不得被误迁出（两个方向同时守护）。
    /// </summary>
    public class OdinRuntimeAssemblyBoundaryGuardTests
    {
        /// <summary>运行时 Odin 程序集由三个 asmref 目录汇入，逐个扫描。</summary>
        static readonly string[] ScannedDirectories =
        {
            "Runtime/UI/OdinInspector",
            "Runtime/Save/OdinInspector",
            "Runtime/ScriptDocGenerator/OdinInspector"
        };

        /// <summary>必须留在运行时程序集的锚点文件（防止「整目录 editor-only 化」复发）。</summary>
        static readonly string[] RuntimeAnchors =
        {
            "Runtime/UI/OdinInspector/Binder/BinderAssistant.cs",
            "Runtime/UI/OdinInspector/Binder/BinderTag.cs",
            "Runtime/Save/OdinInspector/OdinSaveSerializer.cs"
        };

        /// <summary>编辑器专用 API 与程序集的引用模式（剔除行注释后匹配）。</summary>
        static readonly string[] EditorApiPatterns =
        {
            @"\busing\s+UnityEditor\b",
            @"\bUnityEditor\.",
            @"Sirenix\.OdinInspector\.Editor",
            @"Sirenix\.Utilities\.Editor",
            @"Sirenix\.Reflection\.Editor"
        };

        [Test]
        public void RuntimeOdinSources_EditorApiReferences_AreAbsentWithAnchorSanity()
        {
            var packageRoot = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? "", "Assets",
                "Runestone", "AesirModules");

            // Arrange: 先确认扫描确实覆盖了锚点，避免「0 文件 = 通过」的假绿
            var files = ScannedDirectories.SelectMany(relative =>
                Directory.GetFiles(
                    Path.Combine(packageRoot, relative.Replace('/', Path.DirectorySeparatorChar)), "*.cs",
                    SearchOption.AllDirectories)).ToList();

            foreach (var anchor in RuntimeAnchors)
            {
                Assert.That(
                    files.Any(file => file.EndsWith(anchor.Replace('/', Path.DirectorySeparatorChar))),
                    Is.True, $"运行时 Odin 程序集缺少锚点文件 {anchor}，扫描范围不完整");
            }

            // Act: 逐行剔除 // 注释后匹配编辑器 API 引用
            var violations = new List<string>();
            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file);
                for (var i = 0; i < lines.Length; i++)
                {
                    var code = lines[i];
                    var commentIndex = code.IndexOf("//", StringComparison.Ordinal);
                    if (commentIndex >= 0)
                    {
                        code = code.Substring(0, commentIndex);
                    }

                    foreach (var pattern in EditorApiPatterns)
                    {
                        if (Regex.IsMatch(code, pattern))
                        {
                            violations.Add($"{file}:{i + 1} 命中 {pattern}");
                        }
                    }
                }
            }

            // Assert
            Assert.IsEmpty(violations, "运行时 Odin 程序集混入了编辑器专用 API：\n" + string.Join("\n", violations));
        }
    }
}

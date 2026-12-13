using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 分发面静态守卫：生产程序集（包目录内、Tests/ 之外）不得引用任何 *.Tests* 程序集。
    /// 0.39.0 起测试整目录迁到工程根 Assets/Tests/，生产侧若误加测试引用会把内部契约用例
    /// 重新拖进分发产物，故把边界锁进测试。
    /// </summary>
    public class ProductionAssemblyNoTestsReferenceGuardTests
    {
        static readonly string[] PackageDirs =
        {
            "Assets/Runestone/AesirArchitecture",
            "Assets/Runestone/AesirModules"
        };

        [Test]
        public void ProductionAsmdefs_NoTestsReference()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath;
            var violations = new List<string>();
            var scanned = 0;

            foreach (var packageDir in PackageDirs)
            {
                var absolute = Path.Combine(projectRoot, packageDir.Replace('/', Path.DirectorySeparatorChar));
                if (!Directory.Exists(absolute))
                {
                    continue;
                }

                foreach (var asmdefPath in Directory.GetFiles(absolute, "*.asmdef", SearchOption.AllDirectories))
                {
                    // 工程根 Tests/ 已迁出包目录；此处仍排除任何位于 Tests 段内的 asmdef（历史/嵌套形态）
                    var relative = asmdefPath.Replace('\\', '/');
                    if (relative.Contains("/Tests/"))
                    {
                        continue;
                    }

                    scanned++;
                    var json = File.ReadAllText(asmdefPath);
                    var matches = System.Text.RegularExpressions.Regex.Matches(
                        json, "\"references\"\\s*:\\s*\\[([^\\]]*)\\]");
                    foreach (System.Text.RegularExpressions.Match match in matches)
                    {
                        foreach (System.Text.RegularExpressions.Match refMatch in
                                 System.Text.RegularExpressions.Regex.Matches(
                                     match.Groups[1].Value, "\"([^\"]+)\""))
                        {
                            var reference = refMatch.Groups[1].Value;
                            if (reference.Contains(".Tests"))
                            {
                                violations.Add($"{relative} -> {reference}");
                            }
                        }
                    }
                }
            }

            Assert.Greater(scanned, 0, "未扫描到任何生产 asmdef，守护会假绿");
            Assert.IsEmpty(violations,
                "生产程序集不得引用测试程序集：\n" + string.Join("\n", violations));
        }
    }
}

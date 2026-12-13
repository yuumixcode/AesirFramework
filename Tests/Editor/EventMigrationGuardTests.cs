using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Runestone.AesirArchitecture;

namespace Runestone.AesirModules.Tests.Editor
{
    /// <summary>
    /// 事件模块迁移与面板移除的静态守卫：
    /// <list type="number">
    ///     <item>事件运行时类型必须位于 RAA 程序集，RAM 主程序集不得再声明事件类型；</item>
    ///     <item>事件面板族（日志 / 订阅监视 / 手动触发及其 Odin 变体）不得残留于任何已加载程序集。</item>
    /// </list>
    /// </summary>
    public class EventMigrationGuardTests
    {
        static readonly Type[] EventRuntimeTypes =
        {
            typeof(EventModule),
            typeof(AesirEventArgs),
            typeof(AesirEventArgsSO),
            typeof(AesirEventDiagnostics),
            typeof(UnityEventOnAesirEvent),
            typeof(SubscriberPriority),
            typeof(ISubscriberFilter),
            typeof(SubclassSelectorAttribute)
        };

        static readonly string[] RemovedPanelTypeNames =
        {
            "AesirEventLogWindow",
            "AesirEventMonitorWindow",
            "AesirEventTesterWindow",
            "EventDiagnosticsWindowHelper",
            "AesirEventLogWindowOdin",
            "AesirEventMonitorWindowOdin",
            "AesirEventTesterWindowOdin"
        };

        [Test]
        public void EventRuntimeTypes_LiveInArchitectureAssembly_NotInModulesAssembly()
        {
            var architectureAssembly = typeof(EventModule).Assembly;
            var modulesAssembly = typeof(AesirModules).Assembly;

            Assert.AreEqual("Runestone.AesirArchitecture", architectureAssembly.GetName().Name,
                "事件运行时类型必须位于 RAA 程序集");

            foreach (var type in EventRuntimeTypes)
            {
                Assert.AreSame(architectureAssembly, type.Assembly,
                    $"{type.Name} 必须位于 RAA 程序集");
                Assert.IsNull(modulesAssembly.GetType(type.FullName),
                    $"RAM 主程序集不得再声明事件类型 {type.FullName}");
            }
        }

        [Test]
        public void EventPanels_AreAbsentFromAllLoadedAssemblies()
        {
            var loadedTypeNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t != null).ToArray();
                }

                foreach (var type in types)
                {
                    loadedTypeNames.Add(type.Name);
                }
            }

            var residue = RemovedPanelTypeNames.Where(loadedTypeNames.Contains).ToArray();
            Assert.IsEmpty(residue, "事件面板类型应整体移除，仍残留：" + string.Join(", ", residue));
        }
    }
}

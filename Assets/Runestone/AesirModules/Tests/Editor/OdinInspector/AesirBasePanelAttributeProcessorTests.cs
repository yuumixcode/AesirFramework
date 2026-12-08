using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Runestone.AesirModules.Editor.OdinInspector;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Tests.Editor.OdinInspector
{
    /// <summary>
    /// 面板 Inspector 的「UI 层 Sorting Order」必须同时支持预设下拉与任意整数键入（Issue #6）。
    /// 原实现只注入 ValueDropdownAttribute，Odin 会用宽下拉替换整数抽屉：
    /// 运行时虽已支持任意整数层（UIRoot.EnsureLayer），Inspector 却填不进 450 这类自定义值。
    /// </summary>
    public class AesirBasePanelAttributeProcessorTests
    {
        sealed class ProbePanel : AesirBasePanel { }

        GameObject _host;

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
            {
                Object.DestroyImmediate(_host);
            }
        }

        [Test]
        public void ProcessChildMemberAttributes_Layer_KeepsPresetDropdownAndAppendsIntegerDrawer()
        {
            var attributes = CollectLayerAttributes();

            var dropdown = attributes.OfType<ValueDropdownAttribute>().SingleOrDefault();
            Assert.IsNotNull(dropdown, "面板层字段必须注入预设下拉");
            Assert.AreEqual(nameof(AesirBasePanel.GetPresetLayers), dropdown.ValuesGetter,
                "预设下拉必须仍指向 UILayers 预设常量，不得因追加输入抽屉而失效");
            Assert.IsTrue(dropdown.AppendNextDrawer,
                "预设下拉必须追加整数输入抽屉，否则 Inspector 无法键入 450 这类自定义层");
        }

        [Test]
        public void LayerProperty_InOdinTree_AllowsFreeInputAlongsidePresetDropdown()
        {
            _host = new GameObject("AesirBasePanelAttributeProcessorTests");
            var panel = _host.AddComponent<ProbePanel>();

            var tree = PropertyTree.Create(panel);
            try
            {
                var property = tree.EnumerateTree(true, false)
                    .FirstOrDefault(p => p.Name == AesirBasePanel.LayerFieldName);
                Assert.IsNotNull(property, "面板层字段必须出现在 Odin 属性树中");

                var dropdown = property.GetAttribute<ValueDropdownAttribute>();
                Assert.IsNotNull(dropdown, "Odin 属性树中的面板层字段必须带预设下拉");
                Assert.IsTrue(dropdown.AppendNextDrawer,
                    "Odin 属性树中的面板层字段必须可自由键入（AppendNextDrawer）");

                var tooltip = property.GetAttribute<TooltipAttribute>();
                Assert.IsNotNull(tooltip, "面板层字段必须带 Inspector 提示");
                Assert.IsTrue(tooltip.tooltip.Contains("401"),
                    "面板层提示必须说明自定义层推荐区间（401–999）");
            }
            finally
            {
                tree.Dispose();
            }
        }

        /// <summary>跑一遍属性处理器，取回面板层字段被注入的全部特性。</summary>
        static List<Attribute> CollectLayerAttributes()
        {
            var member = typeof(AesirBasePanel).GetField(AesirBasePanel.LayerFieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(member, "未找到面板层字段——字段改名会让本用例静默失效");

            var attributes = new List<Attribute>();
            new AesirBasePanelAttributeProcessor().ProcessChildMemberAttributes(null, member, attributes);
            return attributes;
        }
    }
}

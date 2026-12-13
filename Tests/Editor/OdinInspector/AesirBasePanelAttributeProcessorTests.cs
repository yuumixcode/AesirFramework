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
    /// 面板 Inspector 的「UI 层 Sorting Order」拆成预设下拉与自定义层开关两个字段：
    /// 预设下拉只列四个具名预设（PresetLayerDrawer 绘制），自定义整数由开关 + ShowIf 条件整数框承载，
    /// 勾选开关时预设下拉经 DisableIf 置灰——两者不再挤在同一字段上互相覆盖（取代旧 AppendNextDrawer 方案）。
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
        public void ProcessChildMemberAttributes_Layer_UsesPresetDrawerAndDisablesOnCustom()
        {
            var attributes = CollectAttributes(AesirBasePanel.LayerFieldName);

            Assert.IsTrue(attributes.OfType<PresetLayerAttribute>().Any(),
                "预设层字段必须带 PresetLayerAttribute，由具名下拉绘制");
            Assert.IsTrue(attributes.OfType<DisableIfAttribute>().Any(),
                "预设下拉必须带 DisableIf——勾选自定义层开关时置灰");
            Assert.IsFalse(attributes.OfType<ValueDropdownAttribute>().Any(),
                "不得再注入 ValueDropdownAttribute（旧 AppendNextDrawer 方案已退役）");
        }

        [Test]
        public void ProcessChildMemberAttributes_CustomLayer_ShowsOnlyWhenToggleOn()
        {
            var attributes = CollectAttributes(AesirBasePanel.CustomLayerFieldName);

            Assert.IsTrue(attributes.OfType<ShowIfAttribute>().Any(),
                "自定义层整数框必须带 ShowIf，仅在勾选开关时出现");
        }

        [Test]
        public void LayerProperty_FollowsCustomToggle()
        {
            _host = new GameObject("AesirBasePanelAttributeProcessorTests");
            var panel = _host.AddComponent<ProbePanel>();

            var layerField = Field(AesirBasePanel.LayerFieldName);
            var customField = Field(AesirBasePanel.CustomLayerFieldName);
            var toggleField = Field(AesirBasePanel.UseCustomLayerFieldName);

            layerField.SetValue(panel, UILayers.Popup);
            toggleField.SetValue(panel, false);
            Assert.AreEqual(UILayers.Popup, panel.Layer, "未勾选开关时 Layer 取预设层");

            toggleField.SetValue(panel, true);
            customField.SetValue(panel, AesirBasePanel.DefaultCustomLayer);
            Assert.AreEqual(AesirBasePanel.DefaultCustomLayer, panel.Layer,
                "勾选开关后 Layer 取自定义层，覆盖预设");
        }

        static FieldInfo Field(string name)
        {
            var field = typeof(AesirBasePanel).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "未找到面板层字段 " + name + "——字段改名会让本用例静默失效");
            return field;
        }

        /// <summary>跑一遍属性处理器，取回指定序列化字段被注入的全部特性。</summary>
        static List<Attribute> CollectAttributes(string fieldName)
        {
            var member = Field(fieldName);
            var attributes = new List<Attribute>();
            new AesirBasePanelAttributeProcessor().ProcessChildMemberAttributes(null, member, attributes);
            return attributes;
        }
    }
}

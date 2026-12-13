using System;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// <see cref="PresetLayerAttribute" /> 的绘制器：下拉只列四个预设层，文案为「名字-数值」。
    /// </summary>
    /// <remarks>
    /// 自定义整数不塞进这个下拉——面板用「使用自定义层级」开关 + 整数框承载，
    /// 因此不再用 AppendNextDrawer 那类「下拉旁边再放一个整数框」的合并画法。
    /// 字段值不在预设里时（迁移前的旧数据）下拉显示为空，选中任一预设即写回该预设。
    /// </remarks>
    public class PresetLayerDrawer : OdinAttributeDrawer<PresetLayerAttribute, int>
    {
        static readonly int[] Values = UILayers.Preset;
        static readonly string[] Options = BuildOptions();

        static string[] BuildOptions()
        {
            var options = new string[Values.Length];
            for (var i = 0; i < Values.Length; i++)
            {
                options[i] = UILayers.GetDisplayName(Values[i]);
            }

            return options;
        }

        protected override void DrawPropertyLayout(GUIContent label)
        {
            var current = ValueEntry.SmartValue;
            var index = Array.IndexOf(Values, current);

            EditorGUI.BeginChangeCheck();
            var selected = EditorGUILayout.Popup(label, index, Options);
            if (EditorGUI.EndChangeCheck() && selected >= 0 && selected != index)
            {
                ValueEntry.SmartValue = Values[selected];
            }
        }
    }
}

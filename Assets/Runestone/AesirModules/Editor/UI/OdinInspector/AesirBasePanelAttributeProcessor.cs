using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using TooltipAttribute = UnityEngine.TooltipAttribute;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// 为 <see cref="AesirBasePanel" /> 提供 Odin Inspector 属性处理器，
    /// 动态注入 Inspector 显示特性，使 Runtime 程序集零 Odin 依赖。
    /// </summary>
    public class AesirBasePanelAttributeProcessor : OdinAttributeProcessor<AesirBasePanel>
    {
        public override void ProcessChildMemberAttributes(InspectorProperty parentProperty,
            MemberInfo member,
            List<Attribute> attributes)
        {
            switch (member.Name)
            {
                case AesirBasePanel.LayerFieldName:
                    attributes.Add(new PropertyOrderAttribute(-999));
                    attributes.Add(new BoxGroupAttribute("Aesir Base Panel 基础配置"));
                    attributes.Add(new LabelTextAttribute("UI 层 Sorting Order"));
                    // 下拉只放四个预设，文案带层级名（Background-100 … Top-400）；
                    // 自定义整数改由下方开关 + 整数框承担，不再用 AppendNextDrawer 挤在同一个字段里。
                    attributes.Add(new PresetLayerAttribute());
                    // 勾选自定义层级后预设层不参与生效，下拉置灰：此时改动预设会在关掉开关时悄悄换掉生效层
                    attributes.Add(new DisableIfAttribute(AesirBasePanel.UseCustomLayerFieldName));
                    attributes.Add(new TooltipAttribute(
                        "预设层：Background-100 / Normal-200 / Popup-300 / Top-400；勾选自定义层级后此项置灰不生效"));
                    break;

                case AesirBasePanel.UseCustomLayerFieldName:
                    attributes.Add(new PropertyOrderAttribute(-999));
                    attributes.Add(new BoxGroupAttribute("Aesir Base Panel 基础配置"));
                    attributes.Add(new LabelTextAttribute("使用自定义层级"));
                    break;

                case AesirBasePanel.CustomLayerFieldName:
                    attributes.Add(new PropertyOrderAttribute(-999));
                    attributes.Add(new BoxGroupAttribute("Aesir Base Panel 基础配置"));
                    attributes.Add(new LabelTextAttribute("自定义 Sorting Order"));
                    // 仅在勾选开关时出现；取消勾选保留已填数值但不生效
                    attributes.Add(new ShowIfAttribute(AesirBasePanel.UseCustomLayerFieldName));
                    attributes.Add(new TooltipAttribute("勾选开关后生效并覆盖预设层（面板推荐 401–999）"));
                    break;

                case AesirBasePanel.DestroyOnHideFieldName:
                    attributes.Add(new PropertyOrderAttribute(-999));
                    attributes.Add(new BoxGroupAttribute("Aesir Base Panel 基础配置"));
                    attributes.Add(new LabelTextAttribute("隐藏时销毁物体对象"));
                    break;
            }
        }
    }
}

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
                    attributes.Add(new ValueDropdownAttribute(nameof(AesirBasePanel.GetPresetLayers))
                    {
                        // 预设只有 100 / 200 / 300 / 400，自定义层（如 450）必须能在 Inspector 直接键入。
                        // AppendNextDrawer 把宽下拉改成一个下拉按钮并保留右侧整数抽屉，两者同步同一字段。
                        AppendNextDrawer = true
                    });
                    attributes.Add(new TooltipAttribute("可从预设选择，也可在右侧输入任意 sortingOrder（面板推荐 401–999）"));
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

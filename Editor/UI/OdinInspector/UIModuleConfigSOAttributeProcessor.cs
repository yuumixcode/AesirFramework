using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// 为 <see cref="UIModuleConfigSO" /> 提供 Odin Inspector 属性处理器，
    /// 动态注入 Odin 专属显示特性（分组、条件显示等），使 Runtime 程序集零 Odin 依赖。
    /// </summary>
    public class UIModuleConfigSOAttributeProcessor : OdinAttributeProcessor<UIModuleConfigSO>
    {
        /// <summary>
        /// 为各序列化字段注入 Odin 显示特性（分组、条件显示等）。
        /// </summary>
        public override void ProcessChildMemberAttributes(InspectorProperty parentProperty,
            MemberInfo member,
            List<Attribute> attributes)
        {
            switch (member.Name)
            {
                case nameof(UIModuleConfigSO.renderMode):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    break;

                case nameof(UIModuleConfigSO.pixelPerfect):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    break;

                case nameof(UIModuleConfigSO.planeDistance):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    break;

                case nameof(UIModuleConfigSO.sortingLayerName):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    attributes.Add(new ValueDropdownAttribute(nameof(UIModuleConfigSO.GetSortingLayerNames)));
                    break;

                case nameof(UIModuleConfigSO.additionalShaderChannels):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    break;

                case nameof(UIModuleConfigSO.vertexColorAlwaysGammaSpace):
                    attributes.Add(new BoxGroupAttribute("Canvas Component"));
                    break;

                case nameof(UIModuleConfigSO.scaleMode):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    break;

                case nameof(UIModuleConfigSO.referenceResolution):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsScaleWithScreenSize)));
                    break;

                case nameof(UIModuleConfigSO.screenMatchMode):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsScaleWithScreenSize)));
                    break;

                case nameof(UIModuleConfigSO.scaleFactor):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsConstantPixelSize)));
                    break;

                case nameof(UIModuleConfigSO.matchWidthOrHeight):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(nameof(UIModuleConfigSO
                        .ScaleModeIsScaleWithScreenSizeAndScreenMatchModeIsMatchWidthOrHeight)));
                    break;

                case nameof(UIModuleConfigSO.referencePixelsPerUnit):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    break;

                case nameof(UIModuleConfigSO.physicalUnit):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsConstantPhysicalSize)));
                    break;

                case nameof(UIModuleConfigSO.fallbackScreenDPI):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsConstantPhysicalSize)));
                    break;

                case nameof(UIModuleConfigSO.defaultSpriteDPI):
                    attributes.Add(new BoxGroupAttribute("Canvas Scaler Component"));
                    attributes.Add(new ShowIfAttribute(
                        nameof(UIModuleConfigSO.ScaleModeIsConstantPhysicalSize)));
                    break;

                case nameof(UIModuleConfigSO.ignoreReversedGraphics):
                    attributes.Add(new BoxGroupAttribute("Graphic Raycaster Component"));
                    break;

                case nameof(UIModuleConfigSO.blockingObjects):
                    attributes.Add(new BoxGroupAttribute("Graphic Raycaster Component"));
                    break;

                case nameof(UIModuleConfigSO.blockingMask):
                    attributes.Add(new BoxGroupAttribute("Graphic Raycaster Component"));
                    break;

                case nameof(UIModuleConfigSO.worldSpaceDynamicPixelsPerUnit):
                    attributes.Add(new BoxGroupAttribute("World Space Preset"));
                    break;

                case nameof(UIModuleConfigSO.worldSpaceReferencePixelsPerUnit):
                    attributes.Add(new BoxGroupAttribute("World Space Preset"));
                    break;
            }
        }
    }
}

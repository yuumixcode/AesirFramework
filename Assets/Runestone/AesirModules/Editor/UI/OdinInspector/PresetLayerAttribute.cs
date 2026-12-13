using System;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// 把整数字段绘制为「预设层」下拉：选项文案带层级名，即 Background-100 / Normal-200 / Popup-300 / Top-400。
    /// </summary>
    /// <remarks>
    /// 纯编辑器表现，由 <c>PresetLayerDrawer</c> 绘制；字段本身仍是普通整数，运行时零 Odin 依赖不变。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class PresetLayerAttribute : Attribute
    {
    }
}

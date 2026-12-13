namespace Runestone.AesirModules
{
    /// <summary>
    /// 预设 UI 层的 Canvas sortingOrder。业务可使用任意整数作为自定义层排序值。
    /// </summary>
    public static class UILayers
    {
        /// <summary>背景层。</summary>
        public const int Background = 100;

        /// <summary>常规层。</summary>
        public const int Normal = 200;

        /// <summary>弹窗层。</summary>
        public const int Popup = 300;

        /// <summary>顶层（Toast/系统提示）。</summary>
        public const int Top = 400;

        internal static readonly int[] Preset = { Background, Normal, Popup, Top };

        /// <summary>预设层名称，下标与 <see cref="Preset" /> 一一对应；改动其一必须同步另一。</summary>
        internal static readonly string[] PresetNames = { "Background", "Normal", "Popup", "Top" };

        /// <summary>
        /// 「名字-数值」显示文案：预设层返回 <c>Popup-300</c> 这类文案，自定义层返回 <c>Custom-450</c>。
        /// </summary>
        internal static string GetDisplayName(int sortingOrder)
        {
            for (var i = 0; i < Preset.Length; i++)
            {
                if (Preset[i] == sortingOrder)
                {
                    return $"{PresetNames[i]}-{sortingOrder}";
                }
            }

            return $"Custom-{sortingOrder}";
        }
    }
}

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
    }
}

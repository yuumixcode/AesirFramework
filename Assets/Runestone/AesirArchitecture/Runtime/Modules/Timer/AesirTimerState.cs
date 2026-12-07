namespace Runestone.AesirArchitecture
{
    // 计时器的可观察状态，供编辑器调试窗口与检视面板分类展示。
    // 顺序即"关注优先级"：调试面板按此排序，异常态 Uninitialized 排在最后。运行时结算不依赖本枚举。
    internal enum AesirTimerState
    {
        Running,
        Paused,
        Finished,
        Cancelled,

        /// <summary>
        /// 允许执行次数为 0 的实例，或 <c>[SerializeReference]</c> 反序列化重建、从未真正创建过的残影（回调与时长均为默认值）。
        /// </summary>
        Uninitialized
    }
}

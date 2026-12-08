namespace Runestone.AesirArchitecture
{
    // 计时器的可观察状态，供编辑器调试窗口与检视面板分类展示。
    // 顺序即"关注优先级"：调试面板按此排序。运行时结算不依赖本枚举。
    internal enum AesirTimerState
    {
        Running,
        Paused,
        Finished,
        Cancelled
    }
}

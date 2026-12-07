using System;
using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 计时器门面：静态工厂负责"选哪一种形态"，调度引擎的测试 / 调试入口委托给 <see cref="AbstractTimer" />。
    /// </summary>
    /// <remarks>
    /// 创建即开始；返回的实例可持有引用查询进度 / 取消，也可丢弃（到期自动出队，不泄漏）。
    /// 各形态语义见对应具体类，时间源 / 暂停 / 重开等共有行为见 <see cref="AbstractTimer" />。
    /// </remarks>
    /// <example>
    ///     <code>
    /// // 一次性延时
    /// AesirTimer.Countdown(3f, () => model.Refresh());
    ///
    /// // 技能冷却 + UI 进度
    /// AesirTimer _cooldown = AesirTimer.Countdown(5f);
    /// float progress = _cooldown.Progress;
    ///
    /// // 每 0.5 秒结算一次伤害，共 6 次
    /// AesirTimer.Every(0.5f, () => model.TickDamage(), repeatCount: 6);
    ///
    /// // 10 秒内每 1 秒触发一次
    /// AesirTimer.Interval(10f, 1f, () => model.Spawn());
    ///
    /// // 每秒 5 次
    /// AesirTimer.Frequency(5, () => model.Sample());
    ///
    /// // 测量耗时
    /// var stopwatch = AesirTimer.Stopwatch();
    /// float elapsed = stopwatch.Elapsed;
    /// </code>
    /// </example>
    public abstract class AesirTimer : AbstractTimer
    {
        protected AesirTimer(float duration, int totalTicks, Action onFinished, bool unscaled) : base(
            duration, totalTicks, onFinished, unscaled) { }

        #region 工厂方法

        /// <summary>倒计时，零或负时长在下一次结算即到期。</summary>
        /// <param name="onFinished">到期回调，可为 null。</param>
        public static CountdownTimer
            Countdown(float seconds, Action onFinished = null, bool unscaled = false) =>
            new CountdownTimer(seconds, onFinished, unscaled);

        /// <summary>按固定间隔重复。</summary>
        /// <param name="repeatCount">最多执行次数，省略或负数表示无限，0 表示一次也不执行。</param>
        public static RepeatingTimer Every(float interval,
            Action onTick,
            int repeatCount = -1,
            bool unscaled = false) =>
            new RepeatingTimer(interval, onTick, repeatCount, unscaled);

        /// <summary>下一帧结算时执行一次。</summary>
        public static NextFrameTimer NextFrame(Action onFinished) => new NextFrameTimer(onFinished);

        /// <summary>正计时秒表：不会自动结束，需持有引用读 <see cref="StopwatchTimer.Elapsed" />。</summary>
        public static StopwatchTimer Stopwatch(bool unscaled = false) => new StopwatchTimer(unscaled);

        /// <summary>区间计时：总时长内每隔固定间隔触发一次，走完总时长即结束。</summary>
        /// <param name="intervalSeconds">触发间隔，必须大于 0。</param>
        public static IntervalTimer Interval(float totalSeconds,
            float intervalSeconds,
            Action onInterval,
            bool unscaled = false) =>
            new IntervalTimer(totalSeconds, intervalSeconds, onInterval, unscaled);

        /// <summary>频率计时：每秒触发固定次数。</summary>
        /// <param name="ticksPerSecond">每秒触发次数，必须大于 0。</param>
        public static FrequencyTimer Frequency(int ticksPerSecond, Action onTick, bool unscaled = false) =>
            new FrequencyTimer(ticksPerSecond, onTick, unscaled);

        #endregion

        #region 调度引擎委托（测试与调试窗口入口）

        internal static void Reset() => AbstractTimer.Reset();

        internal static void TickOnce(float deltaTime, float unscaledDeltaTime) =>
            AbstractTimer.TickOnce(deltaTime, unscaledDeltaTime);

        internal static int RunningCount => AbstractTimer.RunningCount;

        internal static void CopyRunning(List<AbstractTimer> buffer) => AbstractTimer.CopyRunning(buffer);

        internal static int CreatedCount => AbstractTimer.CreatedCount;

        internal static int FinishedCount => AbstractTimer.FinishedCount;

        internal static int CancelledCount => AbstractTimer.CancelledCount;

        internal static int PassCount => AbstractTimer.PassCount;

        #endregion
    }
}

using System;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 频率计时器：每秒触发固定次数（如每秒 5 次），用于以"频率"而非"间隔秒数"表达的节奏。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     与 <see cref="RepeatingTimer" /> 的 1/frequency 不同：本类以双精度相位累计 <c>有效秒数 × Hz</c>，
    ///     跨过整数只回调一次并减去全部完整周期、保留小数余量，因此帧长不是周期整数因子时仍维持目标平均频率；
    ///     <see cref="AesirTimer.Every" /> 每次触发后等待完整间隔，不承诺与频率计时等价。同样遵循"每结算最多一次回调、卡顿不补发"。
    ///     </para>
    ///     <para>
    ///     不保证高于实际帧率的回调数；部分相邻回调间隔可能短于标称周期（维持平均值所致），
    ///     需要严格最小等待时用 <see cref="AesirTimer.Every" />。
    ///     </para>
    ///     <para>
    ///     无限触发（<see cref="AbstractTimer.RemainingExecutions" /> 为 -1），持有方须在合适时机取消。
    ///     </para>
    /// </remarks>
    public sealed class FrequencyTimer : AesirTimer
    {
        double _phase;

        internal FrequencyTimer(int ticksPerSecond, Action onTick, bool unscaled) : base(
            1f / Mathf.Max(1, ticksPerSecond), -1, onTick, unscaled) =>
            TicksPerSecond = Mathf.Max(1, ticksPerSecond);

        public int TicksPerSecond { get; }

        /// <inheritdoc />
        protected override bool Advance(float deltaTime, float unscaledDeltaTime)
        {
            _phase += SelectDelta(deltaTime, unscaledDeltaTime) * TicksPerSecond;

            // 跨过整数只回调一次，减去全部完整周期、保留小数余量维持平均频率
            var due = _phase >= 1d;
            if (due)
            {
                _phase -= Math.Floor(_phase);
            }

            // Remaining 与 Progress 由同一相位换算
            RemainingValue = (float)((1d - _phase) * DurationValue);
            return due;
        }

        /// <inheritdoc />
        /// <remarks>无限重复：相位已在 Advance 中推进，驻留即可，不重新装填整周期。</remarks>
        protected override bool Rearm() => true;

        /// <inheritdoc />
        /// <remarks>重开丢弃上一轮相位余量，从完整首周期开始。</remarks>
        public override void Restart()
        {
            base.Restart();
            _phase = 0d;
        }
    }
}

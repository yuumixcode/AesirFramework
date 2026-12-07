using System;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 频率计时器：每秒触发固定次数（如每秒 5 次），用于以"频率"而非"间隔秒数"表达的节奏。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     与 <see cref="RepeatingTimer" /> 的 1/frequency 等价，但调用方给出的是 int 频率、无需自行做除法；
    ///     <see cref="TicksPerSecond" /> 可直接读回。同样遵循"每结算最多一次回调、卡顿不补发"。
    ///     </para>
    ///     <para>
    ///     无限触发（<see cref="AbstractTimer.RemainingExecutions" /> 为 -1），持有方须在合适时机取消。
    ///     </para>
    /// </remarks>
    public sealed class FrequencyTimer : AesirTimer
    {
        internal FrequencyTimer(int ticksPerSecond, Action onTick, bool unscaled) : base(
            1f / Mathf.Max(1, ticksPerSecond), -1, onTick, unscaled) =>
            TicksPerSecond = Mathf.Max(1, ticksPerSecond);

        public int TicksPerSecond { get; }

        /// <inheritdoc />
        protected override bool Advance(float deltaTime, float unscaledDeltaTime)
        {
            RemainingValue -= SelectDelta(deltaTime, unscaledDeltaTime);

            if (RemainingValue > 0f)
            {
                return false;
            }

            RemainingValue = 0f;
            return true;
        }

        /// <inheritdoc />
        /// <remarks>无限重复：装填间隔后继续驻留。</remarks>
        protected override bool Rearm()
        {
            RemainingValue = DurationValue;
            return true;
        }
    }
}

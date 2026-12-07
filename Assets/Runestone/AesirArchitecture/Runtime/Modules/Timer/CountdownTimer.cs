using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 倒计时：从给定时长倒数到零，到期回调一次后结束。对应工厂 <see cref="AesirTimer.Countdown" />。
    /// </summary>
    /// <remarks>
    /// 零或负时长在下一次结算即到期（<see cref="AbstractTimer.Progress" /> 到期前为 0、到期后为 1，不产生 NaN）。
    /// 到期后可 <see cref="AbstractTimer.Restart" /> 重新使用同一个引用。
    /// </remarks>
    public sealed class CountdownTimer : AesirTimer
    {
        internal CountdownTimer(float seconds, Action onFinished, bool unscaled) : base(seconds, 1,
            onFinished, unscaled) { }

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
        protected override bool Rearm() => RescheduleOrFinish();
    }
}

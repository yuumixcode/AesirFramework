using System;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 区间计时器：在一段总时长内每隔固定间隔触发一次事件，总时长走完即结束。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     与 <see cref="RepeatingTimer" /> 的区别：<see cref="RepeatingTimer" /> 以"次数"为终点（重复 N 次或无限），
    ///     本类以"总时长"为终点（如 10 秒内每 1 秒触发一次）。两者都遵循"每结算最多一次回调、卡顿不补发"。
    ///     </para>
    ///     <para>
    ///     首个事件在第 <c>interval</c> 秒触发，而非创建当帧；恰好落在终点的完整间隔同样有效，
    ///     不足一个间隔的尾段不再触发事件，到点直接结束。
    ///     </para>
    ///     <para>
    ///     触发与剩余次数共用同一条时间轴：以双精度累计有效时间，按间隔序号定位最近已过的计划点；
    ///     一帧跨过多个计划点时只通知一次并直接跳到最新点，不补发过期点。
    ///     </para>
    /// </remarks>
    public sealed class IntervalTimer : AesirTimer
    {
        /// <summary>判定总时长耗尽的容差，抵消逐帧累加的单精度误差。</summary>
        const double EndEpsilon = 1e-4d;

        /// <summary>商接近整数时视作整数的相对容差（float 输入精度范围内）。</summary>
        const double PlanPointEpsilon = 1e-5d;

        readonly float _interval;
        readonly int _totalPoints;
        double _elapsed;
        int _passedPoints;

        internal IntervalTimer(float totalSeconds, float intervalSeconds, Action onInterval, bool unscaled) :
            base(totalSeconds, -1, onInterval, unscaled)
        {
            _interval = Mathf.Max(0f, intervalSeconds);
            _totalPoints = PlanPoints(DurationValue, _interval);
        }

        /// <summary>还会触发几次间隔事件：尚未过去的计划触发点数（已结束或间隔非法时为 0）。</summary>
        public override int RemainingExecutions
        {
            get
            {
                if (IsFinished || IsCancelled || _interval <= 0f)
                {
                    return 0;
                }

                return Mathf.Max(0, _totalPoints - _passedPoints);
            }
        }

        /// <inheritdoc />
        protected override bool Advance(float deltaTime, float unscaledDeltaTime)
        {
            _elapsed += SelectDelta(deltaTime, unscaledDeltaTime);
            RemainingValue = Mathf.Max(0f, DurationValue - (float)_elapsed);

            var passed = Math.Min(PlanPoints(_elapsed, _interval), _totalPoints);
            var due = passed > _passedPoints;

            if (due)
            {
                // 序号跨越多点时只通知一次，直接移至最新已过计划点
                _passedPoints = passed;
            }
            else if (_elapsed + EndEpsilon >= DurationValue)
            {
                // 总时长耗尽且本次无新计划点：直接结束，无回调（引擎见 IsFinished 即出队）
                Finish();
            }

            return due;
        }

        /// <inheritdoc />
        /// <remarks>最后一次间隔回调恰与到点同帧时在此收尾，否则继续驻留。</remarks>
        protected override bool Rearm()
        {
            if (_elapsed + EndEpsilon >= DurationValue)
            {
                Finish();
                return false;
            }

            return true;
        }

        /// <inheritdoc />
        /// <remarks>重开复位累计时间轴与已过计划点。</remarks>
        public override void Restart()
        {
            base.Restart();
            _elapsed = 0d;
            _passedPoints = 0;
        }

        /// <summary>
        /// 计算 <paramref name="seconds" /> 内落入的完整计划点数：商接近整数时取整，其余向下取整。
        /// 仅换 double 不足以消除误差（<c>0.1f</c> 本身已带偏差），故对 float 输入精度范围内的近整数商取整；
        /// 触发判定与剩余次数共用此单点规则，避免多处各自追加容差产生分歧。
        /// </summary>
        static int PlanPoints(double seconds, double interval)
        {
            if (interval <= 0d || seconds <= 0d)
            {
                return 0;
            }

            var quotient = seconds / interval;
            var nearest = Math.Round(quotient, MidpointRounding.AwayFromZero);
            return Math.Abs(quotient - nearest) <= PlanPointEpsilon * Math.Max(1d, nearest)
                ? (int)nearest
                : (int)Math.Floor(quotient);
        }
    }
}

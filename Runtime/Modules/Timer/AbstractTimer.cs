using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 计时器抽象基类：承载调度引擎（注册表、PlayerLoop 注入、两阶段结算与累计统计）与共有状态、查询、生命周期控制；
    /// 具体形态由子类经 <see cref="Advance" /> 与 <see cref="Rearm" /> 两个模板钩子定义。
    /// </summary>
    /// <remarks>
    /// 引擎固定"何时推进、何时到期"，子类只定义"怎么推进"，新增形态无需改动引擎。
    /// 分层思路参考 <see href="https://github.com/adammyhre/Unity-Improved-Timers">adammyhre/Unity-Improved-Timers</see>
    /// ，结算引擎与语义为本框架自有实现。
    /// <para>
    /// 必须是引用类型：框架替你推进、你随时能查，可变结构体会让注册表推进副本、调用方读到旧值。
    /// </para>
    /// <para>
    /// 暂停有两层：全局靠 <c>Time.timeScale = 0</c>（<c>unscaled</c> 实例不受影响），实例级靠 <see cref="Pause" /> / <see cref="Resume" />
    /// ，两者可叠加。
    /// </para>
    /// <para>
    /// 经 <see cref="AesirPlayerLoop" /> 的 <see cref="AesirLifecyclePhase.BeforeUpdate" /> 钩子推进，<c>order</c> 取
    /// <see cref="int.MinValue" />——结算先于任何用户钩子，并复用其 <see cref="AesirPlayerLoop.EnsureInjected" /> 自愈能力。
    /// </para>
    /// <para>
    /// 帧粒度结算，误差 ±1 帧；每个计时器一次 Gen0 堆分配，不做对象池；卡顿帧单次到期形态只回调一次（不补发），避免"越慢越忙"。
    /// </para>
    /// <para>
    /// <b>调用约定（低频误用只作文档禁止，不加防御代码）</b>：`Countdown` / `Every` / `Interval` 的时长与
    /// `Frequency` 的 ticksPerSecond 须为正值；无限实例（`Every` 无限次、`Frequency`、`Stopwatch`）须由持有方在合适时机
    /// <see cref="Cancel" /> / <see cref="Dispose" />，否则等同泄漏源。本轮已进入到期缓冲的回调不会被撤回（Cancel 只影响
    /// 尚未结算的后续轮次）；"下一次结算"不等于"下一帧号"——结算发生在 <see cref="AesirPlayerLoop.BeforeUpdate" />，
    /// 在结算之后创建的实例要等下一帧、在结算之前创建的实例可能当帧即结算。禁止在推进阶段（<see cref="Advance" /> /
    /// <see cref="Rearm" /> 或到期回调）动态增删注册表，框架不做防御兜底。
    /// </para>
    /// </remarks>
    public abstract class AbstractTimer : IDisposable
    {
        const int SettleOrder = int.MinValue;

        /// <summary><see cref="TotalTicks" /> 取此值表示无限次执行。</summary>
        const int InfiniteTicks = -1;

        #region 静态调度引擎

        // 按创建顺序排列，保证同帧多个到期按创建顺序回调
        static readonly List<AbstractTimer> Running = new List<AbstractTimer>();

        // 本次结算中已判定到期、待执行回调的计时器；复用集合以维持稳态零分配
        static readonly List<AbstractTimer> DueBuffer = new List<AbstractTimer>();

        // 结算钩子是否已注册到 AesirPlayerLoop（幂等标志）
        static bool _scheduled;

        static AutoRemoveListenerHandle _hook;

        // 已开始的结算周期数，"下一帧"形态据此判定落在哪一次结算

        #endregion

        #region 实例共有状态

        // true = Time.unscaledDeltaTime

        // 重复形态为距下一次回调的剩余，区间形态为距总时长结束的剩余

        // 创建 / Restart / Resume 时所在的结算周期号，仅"下一帧"形态使用

        // 注册状态的单一真源，杜绝重复入队
        bool _registered;

        // 与 _finished 互斥

        #endregion

        #region 构造与模板钩子

        /// <summary>
        /// 由子类构造器调用，初始化共有状态并立即入队（<paramref name="totalTicks" /> 为 0 时创建即结束、不入队）。
        /// </summary>
        /// <param name="duration">秒；重复形态为间隔，区间形态为总时长，"下一帧"与秒表传 0。</param>
        /// <param name="totalTicks">执行次数，负数表示无限，0 表示一次也不执行。</param>
        /// <param name="unscaled">是否使用不受 <c>Time.timeScale</c> 影响的时间源。</param>
        protected AbstractTimer(float duration, int totalTicks, Action onFinished, bool unscaled)
        {
            DurationValue = duration > 0f ? duration : 0f;
            RemainingValue = DurationValue;
            TotalTicks = totalTicks < 0 ? InfiniteTicks : totalTicks;
            Callback = onFinished;
            UsesUnscaled = unscaled;
            CreatedPassId = CurrentPassId;
            CreatedFrame = Time.frameCount;
            CreatedTime = Time.realtimeSinceStartup;
            CreatedCount++;

            if (TotalTicks == 0)
            {
                IsFinished = true;
                return;
            }

            Register();
        }

        /// <summary>
        /// 推进一个结算周期，返回本次是否到期（需要触发一次回调）。
        /// </summary>
        /// <remarks>
        /// 返回值只决定是否触发回调；是否留在注册表由 <see cref="Rearm" /> 决定。需要"直接结束但不触发回调"时调用 <see cref="Finish" />。
        /// </remarks>
        protected abstract bool Advance(float deltaTime, float unscaledDeltaTime);

        /// <summary>
        /// 一次到期回调记账后调用：true = 重新装填并留在注册表，false = 完成并出队。
        /// </summary>
        /// <remarks>
        /// 返回 false 时由引擎为尚未完成的实例收口完成态（可重开），派生类无需显式 <see cref="Finish" />；
        /// 已显式 Finish 的实例不会被重复记账。
        /// </remarks>
        protected abstract bool Rearm();

        #endregion

        #region 子类辅助

        protected float RemainingValue { get; set; }

        protected float DurationValue { get; }

        protected bool UsesUnscaled { get; }

        protected static int CurrentPassId { get; private set; }

        protected int CreatedPassId { get; set; }

        protected float SelectDelta(float deltaTime, float unscaledDeltaTime) =>
            UsesUnscaled ? unscaledDeltaTime : deltaTime;

        /// <summary>
        /// 普通倒计时推进：累减剩余时间，归零即到期。Countdown 与 Every 共用（02/03 的触发算法不变）。
        /// </summary>
        protected bool AdvanceCountdown(float deltaTime, float unscaledDeltaTime)
        {
            RemainingValue -= SelectDelta(deltaTime, unscaledDeltaTime);

            if (RemainingValue > 0f)
            {
                return false;
            }

            RemainingValue = 0f;
            return true;
        }

        /// <summary>
        /// 有限次数用尽则标记完成并返回 false，否则返回 true（留在注册表）。
        /// </summary>
        protected bool RescheduleOrFinish()
        {
            if (TotalTicks >= 0 && ExecutedTicks >= TotalTicks)
            {
                Finish();
                return false;
            }

            return true;
        }

        /// <summary>
        /// 直接标记完成（不触发回调），用于"总时长结束但不等同一次 interval 触发"等场景。
        /// </summary>
        protected void Finish() => MarkFinished();

        #endregion

        #region 状态查询

        /// <summary>"下一帧"与秒表恒为 0；重复形态为间隔，区间形态为总时长。</summary>
        public float Duration => DurationValue;

        /// <summary>
        /// 剩余秒数：重复形态为距下一次回调，区间形态为距总时长结束；到期或取消后保持当时值。秒表覆写为已走过的秒数。
        /// </summary>
        public virtual float Remaining => RemainingValue;

        /// <summary>
        /// 已走完的比例 0 → 1：重复形态为当前间隔的进度，区间形态为总时长进度。秒表覆写为 0（无总时长概念）。
        /// </summary>
        /// <remarks>
        /// 正常到期返回 1；<see cref="Duration" /> 为 0 时到期前返回 0（避免 0/0 得 NaN）；暂停 / 取消时冻结在当时的值。
        /// </remarks>
        public virtual float Progress
        {
            get
            {
                if (DurationValue <= 0f)
                {
                    return IsFinished ? 1f : 0f;
                }

                return Mathf.Clamp01(1f - RemainingValue / DurationValue);
            }
        }

        public bool IsFinished { get; private set; }

        /// <summary>
        /// 是否被 <see cref="Cancel" /> 或 <see cref="Dispose" /> 取消且尚未到期（已到期者再 Cancel 不改变状态）。
        /// </summary>
        public bool IsCancelled { get; private set; }

        public bool IsPaused { get; private set; }

        /// <summary>
        /// 从此刻起还会回调几次：无限返回 -1，已到期或已取消返回 0（不含已执行次数）。
        /// </summary>
        public virtual int RemainingExecutions
        {
            get
            {
                if (IsFinished || IsCancelled)
                {
                    return 0;
                }

                return TotalTicks < 0 ? InfiniteTicks : Mathf.Max(0, TotalTicks - ExecutedTicks);
            }
        }

        #endregion

        #region 生命周期控制

        /// <summary>
        /// 重新开始：剩余时间复位为 <see cref="Duration" />，执行计数与暂停状态一并复位。已入队时不重复注册。
        /// </summary>
        /// <remarks>
        /// 子类覆写时应先调 <c>base.Restart()</c> 再复位各自的额外状态（区间的下一触发点、秒表的累计值等）。
        /// </remarks>
        public virtual void Restart()
        {
            RemainingValue = DurationValue;
            IsFinished = false;
            IsCancelled = false;
            IsPaused = false;
            ExecutedTicks = 0;
            CreatedPassId = CurrentPassId;
            CreatedFrame = Time.frameCount;
            CreatedTime = Time.realtimeSinceStartup;

            if (TotalTicks == 0)
            {
                IsFinished = true;
                return;
            }

            Register();
        }

        /// <summary>
        /// 挂起：仍留在注册表中、剩余时间与执行计数保留，但不再推进、不再回调。
        /// </summary>
        public void Pause()
        {
            if (IsPaused || IsFinished || IsCancelled)
            {
                return;
            }

            IsPaused = true;
        }

        /// <summary>
        /// 从 <see cref="Pause" /> 恢复，剩余时间从暂停时刻继续。
        /// </summary>
        /// <remarks>
        /// 同时把周期号基准对齐到当前值——"下一帧"形态恢复后要等恢复后的第一次结算才执行，不会"恢复即到期"；
        /// 其余形态不读该字段，对齐无副作用。
        /// </remarks>
        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            IsPaused = false;
            CreatedPassId = CurrentPassId;
        }

        /// <summary>
        /// 取消：移出结算列表、不再回调。
        /// </summary>
        public void Cancel()
        {
            if (IsFinished || IsCancelled)
            {
                return;
            }

            IsCancelled = true;
            _registered = false;
            CancelledCount++;
            Running.Remove(this);
        }

        /// <summary>
        /// 等同于 <see cref="Cancel" />，供 <c>using</c> 与句柄风格调用。
        /// </summary>
        public void Dispose() => Cancel();

        #endregion

        #region 驱动与注册表

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize() => Reset();

        // 清空注册表并复位注入标志（域加载与测试用）。同时把存活实例标记为"未入队"并对齐周期号 / 清除暂停态：
        // 关闭域重载时托管对象会跨 Play 保留，不复位会让这些实例的 Restart 因"已注册"而静默失效、
        // "下一帧"实例永远等不到自己的周期。
        internal static void Reset()
        {
            for (var i = 0; i < Running.Count; i++)
            {
                Running[i]._registered = false;
                Running[i].CreatedPassId = 0;
                Running[i].IsPaused = false;
            }

            Running.Clear();
            DueBuffer.Clear();

            _hook.Dispose();
            _scheduled = false;
            CurrentPassId = 0;
            CreatedCount = 0;
            FinishedCount = 0;
            CancelledCount = 0;
        }

        static void EnsureScheduled()
        {
            if (_scheduled)
            {
                return;
            }

            _scheduled = true;
            _hook = AesirPlayerLoop.Register(AesirLifecyclePhase.BeforeUpdate, OnSettle, SettleOrder);
        }

        static void OnSettle() => TickOnce(Time.deltaTime, Time.unscaledDeltaTime);

        // 先逐实例推进并就地压实注册表（结算阶段不执行回调），再统一执行到期回调。
        // 两阶段分离：回调内新建或取消计时器无需挂起队列——新实例落到 Running 尾部，本次遍历不到，自然下一帧生效。
        // 单趟扫描 + 就地压实：未到期 / 已暂停的实例原地前移，O(n)、零分配、保序。
        // 回调异常按框架约定直接向上传播（fail-fast）；finally 保证缓冲被清空。
        internal static void TickOnce(float deltaTime, float unscaledDeltaTime)
        {
            CurrentPassId++;

            if (Running.Count > 0)
            {
                var write = 0;

                for (var i = 0; i < Running.Count; i++)
                {
                    var timer = Running[i];

                    if (timer.IsPaused)
                    {
                        Running[write++] = timer;
                        continue;
                    }

                    var due = timer.Advance(deltaTime, unscaledDeltaTime);

                    // 子类直接结束（如区间形态总时长耗尽）：出队且不触发回调
                    if (timer.IsFinished)
                    {
                        continue;
                    }

                    if (!due)
                    {
                        Running[write++] = timer;
                        continue;
                    }

                    timer.ExecutedTicks++;
                    DueBuffer.Add(timer);

                    if (timer.Rearm())
                    {
                        Running[write++] = timer;
                    }
                    else if (!timer.IsFinished)
                    {
                        // 派生形态只返回 false 而未显式 Finish 时由引擎收口完成态；已显式 Finish 的不重复记账
                        timer.MarkFinished();
                    }
                }

                if (write < Running.Count)
                {
                    Running.RemoveRange(write, Running.Count - write);
                }
            }

            if (DueBuffer.Count == 0)
            {
                return;
            }

            try
            {
                for (var i = 0; i < DueBuffer.Count; i++)
                {
                    DueBuffer[i].Callback?.Invoke();
                }
            }
            finally
            {
                DueBuffer.Clear();
            }
        }

        void MarkFinished()
        {
            IsFinished = true;
            _registered = false;
            FinishedCount++;
        }

        void Register()
        {
            if (_registered)
            {
                return;
            }

            // 首次入队才挂钩驱动（构造或 Restart 均走此入口）；未创建任何计时器时不注册 PlayerLoop 回调
            EnsureScheduled();
            _registered = true;
            Running.Add(this);
        }

        internal static int RunningCount => Running.Count;

        #endregion

        #region 调试读取面

        internal AesirTimerState State
        {
            get
            {
                if (IsFinished)
                {
                    return AesirTimerState.Finished;
                }

                if (IsCancelled)
                {
                    return AesirTimerState.Cancelled;
                }

                return IsPaused ? AesirTimerState.Paused : AesirTimerState.Running;
            }
        }

        internal virtual bool IsNextFrameMode => false;

        internal bool UsesUnscaledTime => UsesUnscaled;

        internal int TotalTicks { get; }

        internal int ExecutedTicks { get; private set; }

        internal int CreatedFrame { get; private set; }

        internal float CreatedTime { get; private set; }

        internal Action Callback { get; }

        internal static int CreatedCount { get; private set; }

        internal static int FinishedCount { get; private set; }

        internal static int CancelledCount { get; private set; }

        internal static int PassCount => CurrentPassId;

        internal static void CopyRunning(List<AbstractTimer> buffer)
        {
            buffer.Clear();
            buffer.AddRange(Running);
        }

        #endregion
    }
}

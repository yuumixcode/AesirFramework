using System.Collections.Generic;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 验证新增三种计时形态（秒表 / 区间 / 频率）各自的核心契约。
    /// </summary>
    /// <remarks>
    /// 与前三个既有形态共用静态注册表，每个测试进出各复位一次，避免用例间共享残留实例。
    /// 直调 <c>AesirTimer.TickOnce</c> 确定性推进，不依赖 PlayerLoop。
    /// </remarks>
    public class TimerVariantsTests
    {
        [SetUp]
        public void SetUp() => AesirTimer.Reset();

        [TearDown]
        public void TearDown() => AesirTimer.Reset();

        #region 秒表 StopwatchTimer

        /// <summary>秒表累计每次结算的时间增量。</summary>
        [Test]
        public void Stopwatch_AccumulatedDelta_ElapsedGrows()
        {
            var stopwatch = AesirTimer.Stopwatch();

            AesirTimer.TickOnce(0.25f, 0.25f);
            AesirTimer.TickOnce(0.5f, 0.5f);

            Assert.AreEqual(0.75f, stopwatch.Elapsed, 0.0001f);
            Assert.AreEqual(0f, stopwatch.Progress, 0.0001f, "秒表没有进度概念");
            Assert.AreEqual(0, stopwatch.RemainingExecutions);
        }

        /// <summary>unscaled 秒表只累计不受缩放的增量。</summary>
        [Test]
        public void Stopwatch_Unscaled_ReadsOnlyUnscaledDelta()
        {
            var stopwatch = AesirTimer.Stopwatch(true);

            AesirTimer.TickOnce(0f, 0.4f);

            Assert.AreEqual(0.4f, stopwatch.Elapsed, 0.0001f);
        }

        /// <summary>秒表不会自动结束，取消后才出队。</summary>
        [Test]
        public void Stopwatch_NeverAutoFinishes_StaysUntilCancelled()
        {
            var stopwatch = AesirTimer.Stopwatch();

            AesirTimer.TickOnce(10f, 10f);

            Assert.IsFalse(stopwatch.IsFinished, "秒表没有终点");
            Assert.AreEqual(1, AesirTimer.RunningCount);

            stopwatch.Cancel();
            Assert.IsTrue(stopwatch.IsCancelled);
            Assert.AreEqual(0, AesirTimer.RunningCount);
        }

        #endregion

        #region 区间 IntervalTimer

        /// <summary>区间计时器在总时长内每隔固定间隔回调一次，到点结束。</summary>
        [Test]
        public void Interval_EachInterval_FiresThenFinishesAtTotal()
        {
            var fired = 0;
            var timer = AesirTimer.Interval(1f, 0.5f, () => fired++);

            Assert.AreEqual(2, timer.RemainingExecutions, "1 秒内每 0.5 秒应触发 2 次");

            AesirTimer.TickOnce(0.5f, 0.5f);
            Assert.AreEqual(1, fired);
            Assert.IsFalse(timer.IsFinished);

            AesirTimer.TickOnce(0.5f, 0.5f);
            Assert.AreEqual(2, fired);
            Assert.IsTrue(timer.IsFinished);
            Assert.AreEqual(0, AesirTimer.RunningCount);
        }

        /// <summary>末尾不足一个间隔的余量不再触发额外回调。</summary>
        [Test]
        public void Interval_TrailingPartialGap_NoExtraCallback()
        {
            var fired = 0;
            AesirTimer.Interval(1f, 0.4f, () => fired++);

            AesirTimer.TickOnce(0.4f, 0.4f);
            AesirTimer.TickOnce(0.4f, 0.4f);
            Assert.AreEqual(2, fired, "1 秒内每 0.4 秒只应触发 2 次");

            AesirTimer.TickOnce(0.2f, 0.2f);
            Assert.AreEqual(2, fired, "末尾 0.2 秒不足一个间隔，不应再触发");
            Assert.AreEqual(0, AesirTimer.RunningCount, "到点应结束");
        }

        /// <summary>重开区间计时器复位间隔触发点，可再次触发满同一批事件。</summary>
        [Test]
        public void Interval_Restart_ResetsIntervals()
        {
            var fired = 0;
            var timer = AesirTimer.Interval(1f, 0.5f, () => fired++);

            AesirTimer.TickOnce(0.5f, 0.5f);
            AesirTimer.TickOnce(0.5f, 0.5f);
            Assert.AreEqual(2, fired);

            timer.Restart();
            Assert.AreEqual(2, timer.RemainingExecutions, "重开后应恢复剩余次数");

            AesirTimer.TickOnce(0.5f, 0.5f);
            AesirTimer.TickOnce(0.5f, 0.5f);
            Assert.AreEqual(4, fired);
        }

        /// <summary>1 秒十等分：恰好落在终点的完整间隔同样触发，首次回调后剩余 9 次，到终点归零。</summary>
        [Test]
        public void Interval_TenEqualPartsAt60Fps_FiresTenTimesIncludingEndpoint()
        {
            var fired = 0;
            var timer = AesirTimer.Interval(1f, 0.1f, () => fired++);

            Assert.AreEqual(10, timer.RemainingExecutions, "初始应有 10 个计划点");

            var step = 1f / 60f;
            var remainingAfterFirst = -1;
            for (var i = 0; i < 60; i++)
            {
                AesirTimer.TickOnce(step, step);
                if (fired == 1 && remainingAfterFirst < 0)
                {
                    remainingAfterFirst = timer.RemainingExecutions;
                }
            }

            Assert.AreEqual(9, remainingAfterFirst, "首次回调后剩余 9 次");
            Assert.AreEqual(10, fired, "终点那次完整间隔也应触发");
            Assert.IsTrue(timer.IsFinished);
            Assert.AreEqual(0, timer.RemainingExecutions);
            Assert.AreEqual(0, AesirTimer.RunningCount);
        }

        /// <summary>总长不能被间隔整除时尾段不多发，重开恢复相同的计划点数。</summary>
        [Test]
        public void Interval_IndivisibleTailThenRestart_FiresThreeThenRestores()
        {
            var fired = 0;
            var timer = AesirTimer.Interval(1f, 0.3f, () => fired++);
            Assert.AreEqual(3, timer.RemainingExecutions, "1 秒内每 0.3 秒应有 3 个计划点");

            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.1f, 0.1f);

            Assert.AreEqual(3, fired, "末尾 0.1 秒不足一个间隔，不应再触发");
            Assert.IsTrue(timer.IsFinished);
            Assert.AreEqual(0, AesirTimer.RunningCount);

            timer.Restart();
            Assert.AreEqual(3, timer.RemainingExecutions, "重开后恢复为 3 个计划点");
            Assert.IsFalse(timer.IsFinished);

            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.3f, 0.3f);
            AesirTimer.TickOnce(0.1f, 0.1f);
            Assert.AreEqual(6, fired, "重开后应再触发满同一批 3 次");
        }

        /// <summary>跨多个计划点只回调一次并跳过过期点，时间不推进时不补发。</summary>
        [Test]
        public void Interval_HitchThenZeroDelta_SkipsExpiredPointsWithoutCatchUp()
        {
            var fired = 0;
            var increments = new List<int>();
            var timer = AesirTimer.Interval(2f, 0.125f, () => fired++);

            foreach (var delta in new[] { 0.3125f, 0f, 0.0625f })
            {
                var before = fired;
                AesirTimer.TickOnce(delta, delta);
                increments.Add(fired - before);

                if (increments.Count == 1)
                {
                    Assert.AreEqual(14, timer.RemainingExecutions, "第一次结算跳过过期点后剩余 14 个计划点");
                }
            }

            CollectionAssert.AreEqual(new[] { 1, 0, 1 }, increments, "卡顿跨点只发一次，零增量不补发");
        }

        #endregion

        #region 频率 FrequencyTimer

        /// <summary>频率计时器按每秒 N 次触发，剩余次数为无限。</summary>
        [Test]
        public void Frequency_TicksPerSecond_FiresAtRate()
        {
            var fired = 0;
            var timer = AesirTimer.Frequency(4, () => fired++);

            Assert.AreEqual(4, timer.TicksPerSecond);
            Assert.AreEqual(-1, timer.RemainingExecutions, "无限重复剩余次数为 -1");

            AesirTimer.TickOnce(0.25f, 0.25f);
            Assert.AreEqual(1, fired);
            Assert.AreEqual(1, AesirTimer.RunningCount);
        }

        /// <summary>一次结算跨越多个周期时只触发一次，不补发。</summary>
        [Test]
        public void Frequency_HitchSpanningTicks_FiresOnceWithoutCatchUp()
        {
            var fired = 0;
            AesirTimer.Frequency(4, () => fired++);

            AesirTimer.TickOnce(0.75f, 0.75f);

            Assert.AreEqual(1, fired, "一帧卡顿跨 3 个周期也只触发一次");
        }

        /// <summary>频率计时器保持无限驻留，取消后出队。</summary>
        [Test]
        public void Frequency_Infinite_StaysUntilCancelled()
        {
            var timer = AesirTimer.Frequency(2, () => { });

            AesirTimer.TickOnce(0.5f, 0.5f);
            Assert.IsFalse(timer.IsFinished);

            timer.Cancel();
            Assert.IsTrue(timer.IsCancelled);
            Assert.AreEqual(0, AesirTimer.RunningCount);
        }

        /// <summary>25 Hz 在 60 FPS 下保留不足一周期的余量，10 秒累计 250 次且单步至多一次。</summary>
        [Test]
        public void Frequency_25HzAt60Fps_KeepsPhaseAndFires250Times()
        {
            var fired = 0;
            var maxPerStep = 0;
            var firstFireStep = -1;
            AesirTimer.Frequency(25, () => fired++);

            var step = 1f / 60f;
            for (var i = 0; i < 600; i++)
            {
                var before = fired;
                AesirTimer.TickOnce(step, step);
                var delta = fired - before;
                if (delta > maxPerStep)
                {
                    maxPerStep = delta;
                }

                if (fired > 0 && firstFireStep < 0)
                {
                    firstFireStep = i;
                }
            }

            Assert.AreEqual(250, fired, "保留余量后 10 秒应达到 250 次");
            Assert.AreEqual(1, maxPerStep, "每次结算至多触发一次");
            Assert.GreaterOrEqual(firstFireStep, 2, "首个周期之前不应有回调");
        }

        /// <summary>重开丢弃上一轮相位余量，从完整首周期开始。</summary>
        [Test]
        public void Frequency_Restart_DiscardsPhaseAndStartsFreshCycle()
        {
            var fired = 0;
            var timer = AesirTimer.Frequency(4, () => fired++);

            AesirTimer.TickOnce(0.125f, 0.125f);
            Assert.AreEqual(0, fired, "首轮半周期不触发");

            timer.Restart();

            var increments = new List<int>();
            for (var i = 0; i < 2; i++)
            {
                var before = fired;
                AesirTimer.TickOnce(0.125f, 0.125f);
                increments.Add(fired - before);
            }

            CollectionAssert.AreEqual(new[] { 0, 1 }, increments, "重开后第一次不触发，第二次触发一次");
        }

        /// <summary>跨多个周期跳过过期周期只保留不足一周期的余量；Every 仍等待完整间隔。</summary>
        [Test]
        public void Frequency_HitchAcrossCycles_KeepsFractionWhileEveryWaitsFullInterval()
        {
            var frequencyFired = 0;
            var everyFired = 0;
            AesirTimer.Frequency(4, () => frequencyFired++);
            AesirTimer.Every(0.25f, () => everyFired++);

            var frequencyIncrements = new List<int>();
            var everyIncrements = new List<int>();
            foreach (var delta in new[] { 0.625f, 0f, 0.125f })
            {
                var f = frequencyFired;
                var e = everyFired;
                AesirTimer.TickOnce(delta, delta);
                frequencyIncrements.Add(frequencyFired - f);
                everyIncrements.Add(everyFired - e);
            }

            CollectionAssert.AreEqual(new[] { 1, 0, 1 }, frequencyIncrements, "频率计时保留半个周期余量，第三步再触发");
            CollectionAssert.AreEqual(new[] { 1, 0, 0 }, everyIncrements, "Every 触发后等待完整间隔，不保留余量");
        }

        /// <summary>Remaining 与 Progress 由同一相位换算，暂停冻结。</summary>
        [Test]
        public void Frequency_RemainingAndProgress_TrackPhaseAndFreezeOnPause()
        {
            var timer = AesirTimer.Frequency(4, () => { });
            Assert.AreEqual(0.25f, timer.Remaining, 0.0001f);
            Assert.AreEqual(0f, timer.Progress, 0.0001f);

            AesirTimer.TickOnce(0.125f, 0.125f);
            Assert.AreEqual(0.125f, timer.Remaining, 0.0001f, "半个周期后剩余 0.125 秒");
            Assert.AreEqual(0.5f, timer.Progress, 0.0001f, "进度与相位一致");

            timer.Pause();
            AesirTimer.TickOnce(0.25f, 0.25f);
            Assert.AreEqual(0.125f, timer.Remaining, 0.0001f, "暂停冻结相位与读数");
            Assert.AreEqual(0.5f, timer.Progress, 0.0001f);
        }

        #endregion
    }
}

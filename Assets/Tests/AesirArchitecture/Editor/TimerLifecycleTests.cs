using System;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 验证调度引擎对自定义派生形态的完成收口与首次入队挂钩（raa-timer-lifecycle）。
    /// </summary>
    public class TimerLifecycleTests
    {
        [SetUp]
        public void SetUp() => AesirTimer.Reset();

        [TearDown]
        public void TearDown() => AesirTimer.Reset();

        // 仅从 Rearm 返回 false、不主动调用 Finish 的自定义单次形态
        sealed class FalseRearmTimer : AesirTimer
        {
            public FalseRearmTimer(Action onFinished) : base(0.25f, 1, onFinished, false) { }

            protected override bool Advance(float deltaTime, float unscaledDeltaTime) =>
                AdvanceCountdown(deltaTime, unscaledDeltaTime);

            protected override bool Rearm() => false;
        }

        [Test]
        public void RearmReturnsFalse_EngineMarksFinishedAndRestartFiresAgain()
        {
            var fired = 0;
            var timer = new FalseRearmTimer(() => fired++);
            var finishedBefore = AesirTimer.FinishedCount;

            AesirTimer.TickOnce(0.25f, 0.25f);

            Assert.AreEqual(1, fired);
            Assert.IsTrue(timer.IsFinished, "Rearm 返回 false 应由引擎收口为完成态");
            Assert.IsFalse(timer.IsCancelled);
            Assert.AreEqual(0, timer.RemainingExecutions);
            Assert.AreEqual(0, AesirTimer.RunningCount);
            Assert.AreEqual(finishedBefore + 1, AesirTimer.FinishedCount, "完成只记账一次");

            timer.Restart();
            Assert.IsFalse(timer.IsFinished);
            AesirTimer.TickOnce(0.25f, 0.25f);

            Assert.AreEqual(2, fired, "完成后重开可再次触发");
            Assert.AreEqual(finishedBefore + 2, AesirTimer.FinishedCount, "重开后再次完成不重复记账");
        }

        [Test]
        public void ResetThenDoubleRestart_EnqueuesOnceAndAdvancesOnce()
        {
            var stopwatch = AesirTimer.Stopwatch();

            // 模拟关闭域重载后进入下一轮：Reset 解挂并清空注册表，保留的旧实例被标记未入队
            AesirTimer.Reset();
            stopwatch.Restart();
            stopwatch.Restart();

            Assert.AreEqual(1, AesirTimer.RunningCount, "连续重开不应重复入队");
            AesirTimer.TickOnce(0.25f, 0.25f);
            Assert.AreEqual(0.25f, stopwatch.Elapsed, 0.0001f, "由重开入队的实例只推进一次");
        }
    }
}

using System;
using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 事件模块可观测性增强的 EditMode 测试：取消传播语义与公开诊断 API（订阅快照 / 链路环形缓冲）。
    /// <para>
    /// 互不相同的受害者契约：①取消对四档优先级的不同影响；②NonCancellable 免疫；
    /// ③复用实例跨趟复位；④诊断快照准确反映订阅与分发；⑤环形缓冲容量与清空、调容顺序与引用释放；
    /// ⑥采集开关的构建默认值与运行期切换；⑦仅真实解绑记账。
    /// </para>
    /// </summary>
    public class EventModuleDiagnosticsTests
    {
        static readonly FieldInfo ModuleInstanceField =
            typeof(EventModule).GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static);

        static readonly FieldInfo DiagnosticsTracesField = typeof(AesirEventDiagnostics)
            .GetField("_traces", BindingFlags.NonPublic | BindingFlags.Static);

        static readonly MethodInfo ResetDiagnosticsStatics = typeof(AesirEventDiagnostics)
            .GetMethod("ResetStatics", BindingFlags.NonPublic | BindingFlags.Static);

        EventModule _module;
        int _priorCapacity;
        bool _priorEnabled;

        [SetUp]
        public void SetUp()
        {
            _module = new GameObject("TestEventModuleDiag").AddComponent<EventModule>();
            ModuleInstanceField.SetValue(null, _module);
            _priorEnabled = AesirEventDiagnostics.Enabled;
            _priorCapacity = AesirEventDiagnostics.TraceCapacity;
            AesirEventDiagnostics.Enabled = true;
            AesirEventDiagnostics.ClearTraces();
        }

        [TearDown]
        public void TearDown()
        {
            AesirEventDiagnostics.Enabled = _priorEnabled;
            AesirEventDiagnostics.TraceCapacity = _priorCapacity;
            AesirEventDiagnostics.ClearTraces();
            ModuleInstanceField.SetValue(null, null);
            if (_module != null)
            {
                Object.DestroyImmediate(_module.gameObject);
            }
        }

        [Serializable]
        class ProbeArgs : AesirEventArgs { }

        #region 取消传播

        [Test]
        public void Cancel_SkipsMedium_ButFirstAndLastStillReceive()
        {
            var hits = new List<string>();
            var subscriber = new object();
            var handles = new List<AutoRemoveListenerHandle>
            {
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("First"),
                    SubscriberPriority.First),
                EventModule.AddListener<ProbeArgs>(subscriber, e =>
                {
                    hits.Add("High");
                    e.Cancel(subscriber);
                }, SubscriberPriority.High),
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("Medium"),
                    SubscriberPriority.Medium),
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("Last"), SubscriberPriority.Last)
            };

            new ProbeArgs().Invoke(subscriber);

            Assert.AreEqual(new[] { "First", "High", "Last" }, hits,
                "取消后 High 档剩余与 Medium 档被跳过，First/Last 不受影响");
            foreach (var handle in handles)
            {
                handle.Dispose();
            }
        }

        [Test]
        public void Cancel_RecordsCanceller()
        {
            var subscriber = new object();
            var args = new ProbeArgs();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => e.Cancel(subscriber));
            args.Invoke(subscriber);

            Assert.IsTrue(args.IsCancelled);
            Assert.AreSame(subscriber, args.CancelledBy);
            handle.Dispose();
        }

        [Test]
        public void NonCancellable_DeclaredFirst_IgnoresCancel()
        {
            var hits = new List<string>();
            var subscriber = new object();
            var args = new ProbeArgs().NonCancellable();
            var handles = new List<AutoRemoveListenerHandle>
            {
                EventModule.AddListener<ProbeArgs>(subscriber, e =>
                {
                    hits.Add("First");
                    e.Cancel(subscriber);
                }, SubscriberPriority.First),
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("Medium"),
                    SubscriberPriority.Medium)
            };

            args.Invoke(subscriber);

            Assert.AreEqual(new[] { "First", "Medium" }, hits, "预先声明不可取消时，Cancel 应被忽略");
            Assert.IsFalse(args.IsCancelled);
            foreach (var handle in handles)
            {
                handle.Dispose();
            }
        }

        [Test]
        public void ReusedEventArgs_ResetCancellationEachTopLevelDispatch()
        {
            var subscriber = new object();
            var args = new ProbeArgs();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => e.Cancel(subscriber));

            args.Invoke(subscriber);
            Assert.IsTrue(args.IsCancelled, "第一趟被取消");

            // 移除会取消的订阅者，改用只读订阅者复用同一实例
            handle.Dispose();
            var observed = false;
            var handle2 = EventModule.AddListener<ProbeArgs>(subscriber, e =>
            {
                observed = e.IsCancelled;
            });
            args.Invoke(subscriber);

            Assert.IsFalse(args.IsCancelled, "第二趟分发前应复位取消状态");
            Assert.IsFalse(observed, "订阅者读到的应是复位后的状态");
            handle2.Dispose();
        }

        #endregion

        #region 公开诊断 API

        [Test]
        public void GetSubscriptions_ReflectsRegisteredEvent()
        {
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });

            var subs = AesirEventDiagnostics.GetSubscriptions();

            Assert.AreEqual(1, subs.Length);
            Assert.AreEqual(typeof(ProbeArgs), subs[0].EventType);
            Assert.AreEqual(1, subs[0].SubscriberCount);
            handle.Dispose();
        }

        [Test]
        public void GetSubscribers_ReportsPriorityAndAliveState()
        {
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { }, SubscriberPriority.Last);

            var list = AesirEventDiagnostics.GetSubscribers(typeof(ProbeArgs));

            Assert.AreEqual(1, list.Length);
            Assert.AreEqual(SubscriberPriority.Last, list[0].Priority);
            Assert.IsTrue(list[0].IsAlive);
            handle.Dispose();
        }

        [Test]
        public void GetSubscriberCount_And_HasSubscribers_MatchRegistry()
        {
            Assert.IsFalse(AesirEventDiagnostics.HasSubscribers(typeof(ProbeArgs)));
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });

            Assert.AreEqual(1, AesirEventDiagnostics.GetSubscriberCount(typeof(ProbeArgs)));
            Assert.IsTrue(AesirEventDiagnostics.HasSubscribers(typeof(ProbeArgs)));
            handle.Dispose();
            Assert.AreEqual(0, AesirEventDiagnostics.GetSubscriberCount(typeof(ProbeArgs)));
        }

        [Test]
        public void RecordRaised_TraceReflectsActualEventArgsType()
        {
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });

            // AddListener 自身会产生 SubscriberBound 快照；清空后只留本次分发的 Raised 快照
            AesirEventDiagnostics.ClearTraces();
            new ProbeArgs().Invoke(subscriber);

            var traces = AesirEventDiagnostics.GetRecentTraces();

            Assert.AreEqual(1, traces.Length);
            Assert.AreEqual(AesirEventTraceKind.Raised, traces[0].Kind);
            Assert.AreEqual(typeof(ProbeArgs), traces[0].EventType,
                "非泛型 Invoke() 也应报告运行期实际事件类型，而非基类 AesirEventArgs");
            Assert.AreEqual(1, traces[0].InvokedCount);
            Assert.AreEqual(1, traces[0].TotalSubscriberCount);
            handle.Dispose();
        }

        [Test]
        public void TraceProduced_PushesRaisedSnapshot()
        {
            AesirEventTraceSnapshot received = default;
            var got = false;
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });

            Action<AesirEventTraceSnapshot> handler = t =>
            {
                received = t;
                got = true;
            };
            AesirEventDiagnostics.TraceProduced += handler;
            new ProbeArgs().Invoke(subscriber);
            AesirEventDiagnostics.TraceProduced -= handler;

            Assert.IsTrue(got);
            Assert.AreEqual(AesirEventTraceKind.Raised, received.Kind);
            handle.Dispose();
        }

        [Test]
        public void Enabled_ResetStatics_RestoresBuildDefault_AndRuntimeToggleGovernsCollection()
        {
            var expectedDefault =
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                true;
#else
                false;
#endif
            ResetDiagnosticsStatics.Invoke(null, null);
            Assert.AreEqual(expectedDefault, AesirEventDiagnostics.Enabled,
                "静态重置应恢复构建对应的编译期默认值");
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });
            AesirEventDiagnostics.ClearTraces();

            AesirEventDiagnostics.Enabled = false;
            new ProbeArgs().Invoke(subscriber);
            Assert.AreEqual(0, AesirEventDiagnostics.TraceCount, "关闭时不采集诊断记录");

            AesirEventDiagnostics.Enabled = true;
            new ProbeArgs().Invoke(subscriber);
            Assert.AreEqual(1, AesirEventDiagnostics.TraceCount, "运行期显式开启后恢复采集，业务投递不受影响");
            handle.Dispose();
        }

        [Test]
        public void TraceCapacity_ShrinkKeepsNewestFirst_AndExpandPreservesOrder()
        {
            AesirEventDiagnostics.TraceCapacity = 4;
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });
            AesirEventDiagnostics.ClearTraces();
            var a = new object();
            var b = new object();
            var c = new object();
            var d = new object();
            new ProbeArgs().Invoke(a);
            new ProbeArgs().Invoke(b);
            new ProbeArgs().Invoke(c);

            AesirEventDiagnostics.TraceCapacity = 2;
            Assert.AreEqual(new[] { c, b },
                Array.ConvertAll(AesirEventDiagnostics.GetRecentTraces(), t => t.Actor),
                "缩容后保留最新两条，最新在前（C、B）");
            new ProbeArgs().Invoke(d);
            Assert.AreEqual(new[] { d, c },
                Array.ConvertAll(AesirEventDiagnostics.GetRecentTraces(), t => t.Actor),
                "再写 D 后应为 D、C");
            AesirEventDiagnostics.TraceCapacity = 4;
            Assert.AreEqual(new[] { d, c },
                Array.ConvertAll(AesirEventDiagnostics.GetRecentTraces(), t => t.Actor),
                "扩容不改变顺序");
            handle.Dispose();
        }

        [Test]
        public void ClearTraces_ReleasesActorReferences_AndKeepsCapacity()
        {
            const int capacity = 4;
            AesirEventDiagnostics.TraceCapacity = capacity;
            var subscriber = new object();
            var sender = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });
            new ProbeArgs().Invoke(sender);
            Assert.Greater(AesirEventDiagnostics.TraceCount, 0, "清空前应有采集记录");

            AesirEventDiagnostics.Enabled = false;
            AesirEventDiagnostics.ClearTraces();
            Assert.AreEqual(0, AesirEventDiagnostics.TraceCount);
            Assert.AreEqual(0, AesirEventDiagnostics.GetRecentTraces().Length);
            Assert.AreEqual(capacity, AesirEventDiagnostics.TraceCapacity, "容量不变");
            var traces = (AesirEventTraceSnapshot[])DiagnosticsTracesField.GetValue(null);
            for (var i = 0; i < traces.Length; i++)
            {
                Assert.IsNull(traces[i].Actor, "清空后历史槽位不应再持有参与者强引用");
            }

            handle.Dispose();
        }

        [Test]
        public void RemoveListener_ThenDisposeHandle_RecordsUnboundOnlyOnce()
        {
            var subscriber = new object();
            var handle = EventModule.AddListener<ProbeArgs>(subscriber, e => { });
            AesirEventDiagnostics.ClearTraces();
            var unboundPushes = 0;
            Action<AesirEventTraceSnapshot> handler = t =>
                unboundPushes += t.Kind == AesirEventTraceKind.SubscriberUnbound ? 1 : 0;
            AesirEventDiagnostics.TraceProduced += handler;

            EventModule.RemoveListener<ProbeArgs>(subscriber);
            handle.Dispose();
            AesirEventDiagnostics.TraceProduced -= handler;

            var unbound = Array.FindAll(AesirEventDiagnostics.GetRecentTraces(),
                t => t.Kind == AesirEventTraceKind.SubscriberUnbound);
            Assert.AreEqual(1, unbound.Length, "按订阅者移除与随后释放旧句柄合计只记一次解绑");
            Assert.AreEqual(1, unboundPushes, "解绑推送只应发生一次");
            Assert.AreSame(subscriber, unbound[0].Actor);
        }

        #endregion

        #region 业务异常快速失败与诊断隔离

        [Test]
        public void ThrowingSubscriber_DoesNotRecordSuccessTrace()
        {
            var subscriber = new object();
            EventModule.AddListener<ProbeArgs>(subscriber, e => throw new InvalidOperationException("boom"));
            AesirEventDiagnostics.ClearTraces();

            Assert.Throws<InvalidOperationException>(() => new ProbeArgs().Invoke(new object()));

            Assert.AreEqual(0, AesirEventDiagnostics.TraceCount, "失败投递不作为成功完成快照");
        }

        [Test]
        public void Cancel_WithFaultyDiagnosticListener_LastStillRunsAndPublishSucceeds()
        {
            var hits = new List<string>();
            var subscriber = new object();
            var handles = new List<AutoRemoveListenerHandle>
            {
                EventModule.AddListener<ProbeArgs>(subscriber, e =>
                {
                    hits.Add("First");
                    e.Cancel(subscriber);
                }, SubscriberPriority.First),
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("High"), SubscriberPriority.High),
                EventModule.AddListener<ProbeArgs>(subscriber, e => hits.Add("Last"), SubscriberPriority.Last)
            };

            Action<AesirEventTraceSnapshot> faulty = t => throw new InvalidOperationException("diag boom");
            AesirEventDiagnostics.TraceProduced += faulty;
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("诊断快照监听回调抛出异常"));

            try
            {
                Assert.DoesNotThrow(() => new ProbeArgs().Invoke(new object()),
                    "诊断监听异常不应传播到业务发布者");
            }
            finally
            {
                AesirEventDiagnostics.TraceProduced -= faulty;
                foreach (var h in handles)
                {
                    h.Dispose();
                }
            }

            CollectionAssert.AreEqual(new[] { "First", "Last" }, hits,
                "正常取消仍使 First 与 Last 收到事件，High 被跳过");
        }

        #endregion
    }
}

using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// <see cref="IEventBus" /> 服务替换契约：替换入口只在首次使用前有效，替换后静态门面全部转发；
    /// 默认实现缺席时 <see cref="EventModule.InvokeEvent{TEventArgs}" /> 抛异常而非静默丢弃。
    /// </summary>
    public class EventBusServiceTests
    {
        static readonly MethodInfo ResetStatics = typeof(EventModule).GetMethod("ResetStatics",
            BindingFlags.NonPublic | BindingFlags.Static);

        [SetUp]
        public void SetUp()
        {
            foreach (var module in Object.FindObjectsOfType<EventModule>(true))
            {
                Object.DestroyImmediate(module.gameObject);
            }

            ResetStatics.Invoke(null, null);
        }

        [TearDown]
        public void TearDown() => ResetStatics.Invoke(null, null);

        [Test]
        public void SetService_BeforeFirstUse_RoutesStaticFacade()
        {
            var bus = new FakeEventBus();
            EventModule.SetService(bus);

            var subscriber = new object();
            var handle = EventModule.AddListener(subscriber, new TestArgs(), _ => { });
            handle.Dispose();
            EventModule.InvokeEvent(subscriber, new TestArgs());

            Assert.AreEqual(1, bus.AddCalls, "替换后 AddListener 应转发到自定义事件总线");
            Assert.AreEqual(1, bus.InvokeCalls, "替换后 InvokeEvent 应转发到自定义事件总线");
        }

        [Test]
        public void SetService_AfterFirstUse_Throws()
        {
            _ = EventModule.Service;

            Assert.Throws<InvalidOperationException>(() => EventModule.SetService(new FakeEventBus()),
                "首次使用后替换入口必须抛异常");
        }

        [Test]
        public void SetService_Null_Throws() =>
            Assert.Throws<ArgumentNullException>(() => EventModule.SetService(null));

        [Test]
        public void InvokeEvent_WithoutModule_Throws()
        {
            var ex = Assert.Throws<InvalidOperationException>(
                () => EventModule.InvokeEvent(new object(), new TestArgs()));
            StringAssert.Contains("事件模块不存在", ex.Message);
        }

        [Serializable]
        sealed class TestArgs : AesirEventArgs
        {
        }

        sealed class FakeEventBus : IEventBus
        {
            public int AddCalls;
            public int InvokeCalls;

            public AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber, Action<TEventArgs> callback)
                where TEventArgs : AesirEventArgs
            {
                AddCalls++;
                return new AutoRemoveListenerHandle(() => { });
            }

            public AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber,
                Action<TEventArgs> callback,
                SubscriberPriority priority) where TEventArgs : AesirEventArgs
            {
                AddCalls++;
                return new AutoRemoveListenerHandle(() => { });
            }

            public AutoRemoveListenerHandle AddListener(object subscriber,
                AesirEventArgs eventArgs,
                Action<AesirEventArgs> callback)
            {
                AddCalls++;
                return new AutoRemoveListenerHandle(() => { });
            }

            public AutoRemoveListenerHandle AddListener(object subscriber,
                AesirEventArgs eventArgs,
                SubscriberPriority priority,
                Action<AesirEventArgs> callback)
            {
                AddCalls++;
                return new AutoRemoveListenerHandle(() => { });
            }

            public void InvokeEvent<TEventArgs>(object sender, TEventArgs eventArgs)
                where TEventArgs : AesirEventArgs => InvokeCalls++;

            public void RemoveListener<TEventArgs>(object subscriber) where TEventArgs : AesirEventArgs
            {
            }

            public void RemoveListener(object subscriber)
            {
            }
        }
    }
}

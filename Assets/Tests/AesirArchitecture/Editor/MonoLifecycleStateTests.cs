using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 验证焦点 / 暂停接口接收 Unity 原值、重复布尔值不丢，以及与无参手动监听共用统一有序回调链。
    /// </summary>
    /// <remarks>
    /// Unity 原生 OnApplicationFocus / OnApplicationPause 在 PlayMode 测试中无法可靠触发，
    /// 故经反射直接调用代理的私有 <c>InvokeEvent(evt, state)</c> 做确定性验证；
    /// 订阅、排序与退订仍走公开 API，不依赖 Awake 与 PlayerLoop 注入。
    /// </remarks>
    public class MonoLifecycleStateTests
    {
        static readonly MethodInfo InvokeEventMethod = typeof(MonoLifecycleProxy).GetMethod(
            "InvokeEvent", BindingFlags.Instance | BindingFlags.NonPublic);

        GameObject _go;
        MonoLifecycleProxy _proxy;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _proxy = _go.AddComponent<MonoLifecycleProxy>();
        }

        [TearDown]
        public void TearDown()
        {
            _proxy.ClearAllListeners();
            Object.DestroyImmediate(_go);
        }

        void Raise(MonoLifecycleEvent evt, bool state) =>
            InvokeEventMethod.Invoke(_proxy, new object[] { evt, state });

        [Test]
        public void FocusAndPause_ReceiveRawBoolSequenceIncludingRepeats()
        {
            var receiver = new FocusPauseReceiver();
            _proxy.RegisterAuto(receiver);

            foreach (var focused in new[] { false, false, true })
            {
                Raise(MonoLifecycleEvent.OnApplicationFocus, focused);
            }

            foreach (var paused in new[] { false, true, false })
            {
                Raise(MonoLifecycleEvent.OnApplicationPause, paused);
            }

            CollectionAssert.AreEqual(new[] { false, false, true }, receiver.FocusValues,
                "重复布尔值不应漏报，逐次收到引擎原值");
            CollectionAssert.AreEqual(new[] { false, true, false }, receiver.PauseValues);
        }

        [Test]
        public void ManualAndAutoListeners_SharePriorityOrderAndUnsubscribe()
        {
            var log = new List<string>();
            var receiver = new PauseReceiver(log);

            _proxy.AddListener(MonoLifecycleEvent.OnApplicationPause, () => log.Add("manual-first"), -1);
            var autoHandle = _proxy.RegisterAuto(receiver);
            _proxy.AddListener(MonoLifecycleEvent.OnApplicationPause, () => log.Add("manual-last"), 1);

            Raise(MonoLifecycleEvent.OnApplicationPause, true);
            CollectionAssert.AreEqual(new[] { "manual-first", "pause:true", "manual-last" }, log,
                "无参、自动(true)、无参按优先级顺序执行");

            log.Clear();
            autoHandle.Dispose();
            Raise(MonoLifecycleEvent.OnApplicationPause, false);
            CollectionAssert.AreEqual(new[] { "manual-first", "manual-last" }, log,
                "释放自动订阅后只剩两个无参回调");
        }

        class FocusPauseReceiver : ICustomOnApplicationFocus, ICustomOnApplicationPause
        {
            public readonly List<bool> FocusValues = new List<bool>();
            public readonly List<bool> PauseValues = new List<bool>();

            public void OnCustomApplicationFocus(bool focused) => FocusValues.Add(focused);

            public void OnCustomApplicationPause(bool paused) => PauseValues.Add(paused);
        }

        class PauseReceiver : ICustomOnApplicationPause
        {
            readonly List<string> _log;

            public PauseReceiver(List<string> log) => _log = log;

            public void OnCustomApplicationPause(bool paused) => _log.Add($"pause:{paused.ToString().ToLowerInvariant()}");
        }
    }
}

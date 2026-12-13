using System;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 模块缺席时 <see cref="EventModule.InvokeEvent{TEventArgs}" /> 的日志契约：
    /// 原 <c>EventBusServiceTests.InvokeEvent_WithoutModule_Throws</c> 断言抛异常，现改为断言日志。
    /// 同一种事件类型在一个"模块缺失期"内只记录一次，退出 / 卸载阶段不记录也不抛异常。
    /// </summary>
    public class EventModuleMissingModuleLogTests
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
        public void InvokeEvent_WithoutModule_LogsOncePerEventType()
        {
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 MissingArgs"));
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 OtherMissingArgs"));

            Assert.DoesNotThrow(() =>
            {
                EventModule.InvokeEvent(new object(), new MissingArgs());
                EventModule.InvokeEvent(new object(), new MissingArgs());
                EventModule.InvokeEvent(new object(), new OtherMissingArgs());
                EventModule.InvokeEvent(new object(), new OtherMissingArgs());
            }, "模块缺席时只记录一次日志，不抛异常");

            LogAssert.NoUnexpectedReceived();

            // 关闭域重载：静态重置后进入新的缺失期，应重新记录一次
            ResetStatics.Invoke(null, null);
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 MissingArgs"));
            Assert.DoesNotThrow(() => EventModule.InvokeEvent(new object(), new MissingArgs()));
            LogAssert.NoUnexpectedReceived();
        }

        [Serializable]
        sealed class MissingArgs : AesirEventArgs
        {
        }

        [Serializable]
        sealed class OtherMissingArgs : AesirEventArgs
        {
        }
    }
}

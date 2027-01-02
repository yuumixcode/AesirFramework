using System;
using System.Reflection;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 锁定观察者与通知源所有者的 API 分工：只读侧无强制通知或全量清理入口，
    /// 可写接口与具体类型保留管理能力，多消费者共享同一通知源时互不干扰。
    /// </summary>
    public class ObservableApiBoundaryTests
    {
        const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

        static bool HasDeclaredMethod(Type type, string name) =>
            Array.Exists(type.GetMethods(DeclaredPublic), m => m.Name == name);

        [Test]
        public void ReadOnlyValue_ExposesNoManagementMethods()
        {
            Assert.IsFalse(HasDeclaredMethod(typeof(IReadOnlyObservableValue<int>), "InvokeEvent"));
            Assert.IsFalse(HasDeclaredMethod(typeof(IReadOnlyObservableValue<int>), "ClearListeners"));
            Assert.IsTrue(HasDeclaredMethod(typeof(IObservableValue<int>), "InvokeEvent"));
            Assert.IsTrue(HasDeclaredMethod(typeof(IObservableValue<int>), "ClearListeners"));
        }

        [Test]
        public void SharedCollectionContract_ExposesNoClearListeners()
        {
            Assert.IsFalse(HasDeclaredMethod(typeof(IObservableCollection<int>), "ClearListeners"));
            Assert.IsTrue(HasDeclaredMethod(typeof(IObservableList<int>), "ClearListeners"));
            Assert.IsTrue(HasDeclaredMethod(typeof(IObservableDictionary<int, int>), "ClearListeners"));
            Assert.IsTrue(HasDeclaredMethod(typeof(IObservableHashSet<int>), "ClearListeners"));
        }

        [Test]
        public void TwoReadOnlyConsumers_OneUnsubscribes_OtherStillNotified()
        {
            var source = new ObservableValue<int>(1);
            IReadOnlyObservableValue<int> readOnly = source;
            var firstCalls = 0;
            var secondCalls = 0;

            var firstHandle = readOnly.AddListener(_ => firstCalls++);
            readOnly.AddListener(_ => secondCalls++);

            firstHandle.Dispose();
            source.Value = 2;

            Assert.AreEqual(0, firstCalls, "退订的消费者不再收到通知");
            Assert.AreEqual(1, secondCalls, "另一消费者仍收到下一次变化");
        }

        [Test]
        public void OwnerViaWritableInterface_RefreshAndClearWork()
        {
            IObservableValue<int> value = new ObservableValue<int>(3);
            var calls = 0;
            value.AddListener(_ => calls++);
            value.InvokeEvent();
            Assert.AreEqual(1, calls, "所有者可强制刷新");

            IObservableList<int> list = new ObservableList<int>();
            list.AddListener(_ => calls++);
            list.ClearListeners();
            list.Add(1);
            Assert.AreEqual(1, calls, "所有者可全量清理监听");
        }
    }
}

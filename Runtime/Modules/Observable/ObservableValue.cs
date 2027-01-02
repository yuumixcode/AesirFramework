using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 可观察属性。Model 层持有可写实例，View 层经 <see cref="IReadOnlyObservableValue{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 值比较走 <see cref="EqualityComparer{T}" />.Default.Equals；通知经 <see cref="MiniEvent{T}" /> 直调多播，Invoke 路径零分配。
    /// <para>
    /// <see cref="PrivateValueFieldName" /> / <see cref="InvokeMethodName" /> 供 ObservableValueAttributeProcessor
    /// 反射引用，避免硬编码字符串在重构时断裂（attribute processor 靠成员名匹配，勿改这两个成员的形式）。
    /// </para>
    /// </remarks>
    [Serializable]
    public sealed class ObservableValue<T> : IObservableValue<T>
    {
        public const string PrivateValueFieldName = nameof(value);
        public const string InvokeMethodName = nameof(InvokeEvent);

        [SerializeField]
        T value;

        readonly MiniEvent<T> _valueChangedEvent = new MiniEvent<T>();

        public ObservableValue() { }

        public ObservableValue(T initialValue) => value = initialValue;

        /// <inheritdoc />
        /// <remarks>
        /// <c>EqualityComparer&lt;T&gt;.Default</c> 对未实现 <see cref="IEquatable{T}" /> 的值类型会回退到装箱比较（每次 set 装箱新旧值）。
        /// 热点路径上的自定义结构体应实现 <c>IEquatable&lt;T&gt;</c> 消除装箱；基元类型已内置实现，无此开销。
        /// </remarks>
        public T Value
        {
            get => value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(this.value, value))
                {
                    return;
                }

                this.value = value;
                _valueChangedEvent.Invoke(value);
            }
        }

        /// <inheritdoc />
        /// <remarks>不通知，但仍比较值——相同值跳过赋值，避免无意义的引用替换。</remarks>
        public void SetValueSilently(T v)
        {
            if (EqualityComparer<T>.Default.Equals(value, v))
            {
                return;
            }

            value = v;
        }

        /// <inheritdoc />
        public AutoRemoveListenerHandle AddListener(Action<T> callback) =>
            _valueChangedEvent.AddListener(callback);

        /// <inheritdoc />
        public void RemoveListener(Action<T> callback) => _valueChangedEvent.RemoveListener(callback);

        /// <inheritdoc />
        public AutoRemoveListenerHandle AddListenerAndInvoke(Action<T> callback)
        {
            // AddListener 已对 null 抛 ArgumentNullException（MiniEvent 前提），此处直接调用
            var handle = AddListener(callback);
            callback(value);
            return handle;
        }

        /// <inheritdoc />
        public void InvokeEvent()
        {
            _valueChangedEvent.Invoke(value);
        }

        /// <inheritdoc />
        public void ClearListeners()
        {
            _valueChangedEvent.Dispose();
        }
    }
}

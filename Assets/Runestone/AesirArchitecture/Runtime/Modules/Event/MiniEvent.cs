using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 零分配多播事件。
    /// </summary>
    /// <remarks>
    /// 直接以 <c>+=</c> / <c>-=</c> 操作 <see cref="Action" /> 委托而不维护监听者列表，因此
    /// <see cref="Invoke" /> 路径零分配；订阅与退订有与当前监听者数量成正比的委托分配，只适合低频订阅。
    /// <para>
    /// 相比原生 <c>event</c> 多出 <see cref="Dispose" />——一次性断开全部引用，随宿主对象一起释放。
    /// </para>
    /// <para>
    /// 异常语义与原生事件一致：某个监听者抛出即中断后续监听并向上传播（fail-fast），业务异常应在回调内处理。
    /// </para>
    /// </remarks>
    public sealed class MiniEvent : IDisposable
    {
        Action _eventListeners;

        /// <summary>
        /// 一次性断开全部委托引用，不触发逐个移除。
        /// </summary>
        public void Dispose()
        {
            _eventListeners = null;
        }

        public AutoRemoveListenerHandle AddListener(Action listener)
        {
            if (listener == null)
            {
                throw new ArgumentNullException(nameof(listener));
            }

            _eventListeners += listener;
            return new AutoRemoveListenerHandle(() => RemoveListener(listener));
        }

        public void RemoveListener(Action listener) => _eventListeners -= listener;

        public void Invoke()
        {
            _eventListeners?.Invoke();
        }

        internal Delegate[] GetListeners() =>
            _eventListeners?.GetInvocationList() ?? Array.Empty<Delegate>();
    }

    /// <summary>
    /// 单参事件，语义同 <see cref="MiniEvent" />。
    /// </summary>
    public sealed class MiniEvent<T> : IDisposable
    {
        Action<T> _eventListeners;

        public void Dispose()
        {
            _eventListeners = null;
        }

        public AutoRemoveListenerHandle AddListener(Action<T> listener)
        {
            if (listener == null)
            {
                throw new ArgumentNullException(nameof(listener));
            }

            _eventListeners += listener;
            return new AutoRemoveListenerHandle(() => RemoveListener(listener));
        }

        public void RemoveListener(Action<T> listener) => _eventListeners -= listener;

        public void Invoke(T t)
        {
            _eventListeners?.Invoke(t);
        }

        internal Delegate[] GetListeners() =>
            _eventListeners?.GetInvocationList() ?? Array.Empty<Delegate>();
    }
}

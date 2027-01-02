using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 完整可观察属性接口。Presenter 层经此读写，View 层经 <see cref="IReadOnlyObservableValue{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// setter 用 <see cref="EqualityComparer{T}" />.Default 比较新旧值，仅在变化时通知。
    /// <para>
    /// <see cref="SetValueSilently" /> 供反序列化 / 批量更新场景：先静默设值，再统一调 <see cref="InvokeEvent" />
    /// 触发一次通知，避免中间状态反复回调。
    /// </para>
    /// </remarks>
    public interface IObservableValue<T> : IReadOnlyObservableValue<T>
    {
        new T Value { get; set; }

        /// <summary>
        /// 静默设置值，不触发通知。
        /// </summary>
        void SetValueSilently(T value);

        /// <summary>
        /// 强制通知一次当前值（值未变但需要刷新时使用）。仅通知源所有者可调用。
        /// </summary>
        void InvokeEvent();

        /// <summary>
        /// 断开全部监听（清的是监听者，不是值）。仅通知源所有者可调用，对象回收前统一摘除监听。
        /// </summary>
        void ClearListeners();
    }
}

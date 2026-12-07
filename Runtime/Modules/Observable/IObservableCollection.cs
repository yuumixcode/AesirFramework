using System;
using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 可观察集合契约：单一变更事件的订阅与退订。
    /// </summary>
    /// <remarks>
    /// 由 <see cref="ObservableList{T}" /> / <see cref="ObservableDictionary{TKey, TValue}" /> /
    /// <see cref="ObservableHashSet{T}" /> 统一实现。
    /// <para>
    /// 通知语义：无变更不通知（索引器赋相同值、Remove 不存在的元素、Clear 空集合等）；批量操作逐项通知；
    /// Sort / Reverse / Clear 以 Reset 通知（无附加字段）。写完才通知，回调中读到的是变更后的状态。
    /// </para>
    /// <para>
    /// 监听者抛异常按原生 C# 事件语义 fail-fast 向上传播（中断后续监听），回调内应自行处理业务异常。
    /// </para>
    /// <para>
    /// 集合内部不加锁、不做线程同步，只约定主线程使用。
    /// </para>
    /// </remarks>
    public interface IObservableCollection<T> : IReadOnlyCollection<T>
    {
        /// <summary>
        /// 添加变更监听，返回可用 using 自动释放、或经 <see cref="RemoveListenerExtensions" /> 绑定 Unity 生命周期的句柄。
        /// </summary>
        AutoRemoveListenerHandle AddListener(Action<CollectionChangedEventArgs<T>> callback);

        void RemoveListener(Action<CollectionChangedEventArgs<T>> callback);

        /// <summary>
        /// 断开全部变更监听（清的是监听者，不是集合元素）。
        /// </summary>
        /// <remarks>
        /// 实现类型均为 <c>sealed</c>，只持有只读接口的 View / Presenter 无法经继承补出该能力，
        /// 故由接口暴露——对象池归还前统一摘除监听是唯一入口。
        /// </remarks>
        void ClearListeners();
    }
}

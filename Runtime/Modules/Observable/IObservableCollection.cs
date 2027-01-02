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
    /// 集合内部不加锁、不做线程同步，只约定主线程使用；禁止在变更回调里递归写同一源、虚报 <c>Count</c>
    /// 或非法移位（属调用方违约，框架不做防御兜底）；回调抛异常按 fail-fast 中断后续监听。
    /// 列表范围删除按删除前索引降序通知，字典查询键按其自身键比较语义（非原始键线性扫描）。
    /// </para>
    /// </remarks>
    public interface IObservableCollection<T> : IReadOnlyCollection<T>
    {
        /// <summary>
        /// 添加变更监听，返回可用 using 自动释放、或经 <see cref="RemoveListenerExtensions" /> 绑定 Unity 生命周期的句柄。
        /// </summary>
        AutoRemoveListenerHandle AddListener(Action<CollectionChangedEventArgs<T>> callback);

        void RemoveListener(Action<CollectionChangedEventArgs<T>> callback);
    }
}

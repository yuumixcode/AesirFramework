using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 完整可观察集合接口。Model 层经此读写，View 层经 <see cref="IReadOnlyObservableHashSet{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 所有写操作完成后才触发通知；无变更不通知（Add 重复元素、Remove 不存在的元素、Clear 空集合）。
    /// <para>
    /// 有意不继承 <see cref="ISet{T}" />——集合代数（并/交/差/子集判定）对独立游戏属低频能力，需要时直接用内部
    /// <see cref="HashSet{T}" /> 或上游 Cysharp.ObservableCollections；写侧只保留 <see cref="ICollection{T}" /> 契约。
    /// </para>
    /// </remarks>
    public interface IObservableHashSet<T> : IReadOnlyObservableHashSet<T>, ICollection<T>
    {
        // 用 new 重声明，统一 ICollection（写链）与只读链上的同名成员；缺重声明会因双链各有一份声明产生 CS0229 多义性。

        new int Count { get; }

        new bool Contains(T item);

        /// <summary>
        /// 断开全部变更监听（清的是监听者，不是集合元素）。仅通知源所有者可调用，对象池归还前统一摘除监听。
        /// </summary>
        void ClearListeners();
    }
}

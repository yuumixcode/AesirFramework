using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 完整可观察列表接口。Model 层经此读写，View 层经 <see cref="IReadOnlyObservableList{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 所有写操作完成后才触发事件，监听者回调中读到的是变更后的集合。
    /// </remarks>
    public interface IObservableList<T> : IReadOnlyObservableList<T>, IList<T>
    {
        // 用 new 重声明，统一 IList<T> 与 IReadOnlyList<T> 两条平行继承链上的同名成员；
        // 缺重声明时经本接口访问会因双链各有一份声明产生 CS0229 多义性。

        new int Count { get; }

        new T this[int index] { get; set; }

        /// <summary>
        /// 批量添加，逐项触发 Add 通知。
        /// </summary>
        void AddRange(IEnumerable<T> items);

        /// <summary>
        /// 断开全部变更监听（清的是监听者，不是集合元素）。仅通知源所有者可调用，对象池归还前统一摘除监听。
        /// </summary>
        void ClearListeners();
    }
}

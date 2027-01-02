using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 完整可观察字典接口。Model 层经此读写，View 层经 <see cref="IReadOnlyObservableDictionary{TKey, TValue}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 所有写操作完成后才触发事件；无变更不通知（Remove 不存在的键、Clear 空字典、索引器赋相同值）。
    /// </remarks>
    public interface IObservableDictionary<TKey, TValue> : IReadOnlyObservableDictionary<TKey, TValue>,
        IDictionary<TKey, TValue>
    {
        // 用 new 重声明，统一 IDictionary 与 IReadOnlyDictionary 两条平行继承链上的同名成员；
        // 缺重声明时经本接口访问会因双链各有一份声明产生 CS0229 多义性。

        new int Count { get; }

        new TValue this[TKey key] { get; set; }

        new IEnumerable<TKey> Keys { get; }

        new IEnumerable<TValue> Values { get; }

        new bool ContainsKey(TKey key);

        new bool TryGetValue(TKey key, out TValue value);

        /// <summary>
        /// 断开全部变更监听（清的是监听者，不是集合元素）。仅通知源所有者可调用，对象池归还前统一摘除监听。
        /// </summary>
        void ClearListeners();
    }
}

using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 只读可观察字典接口。View 层经此读键值并订阅变更。
    /// </summary>
    /// <remarks>
    /// 载荷 <c>T</c> 为 <see cref="KeyValuePair{TKey,TValue}" />：新增键 → Add，移除键 → Remove，
    /// 已有键赋新值 → Replace（旧值在 <c>OldItem</c>），Clear → Reset；无索引概念，载荷索引固定 -1。
    /// </remarks>
    public interface IReadOnlyObservableDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>,
        IObservableCollection<KeyValuePair<TKey, TValue>> { }
}

using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 只读可观察集合接口。View 层经此读元素并订阅变更。
    /// </summary>
    /// <remarks>
    /// .NET Standard 2.1 无 <c>IReadOnlySet&lt;T&gt;</c>（.NET 5 才引入），只读侧无法继承只读集合契约，
    /// 因此本接口自行声明 <see cref="Contains" />，其余读取能力继承自 <see cref="IReadOnlyCollection{T}" />。
    /// </remarks>
    public interface IReadOnlyObservableHashSet<T> : IReadOnlyCollection<T>, IObservableCollection<T>
    {
        bool Contains(T item);
    }
}

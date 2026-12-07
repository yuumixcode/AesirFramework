using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 只读可观察列表接口。View 层经此枚举并订阅变更。
    /// </summary>
    public interface IReadOnlyObservableList<T> : IReadOnlyList<T>, IObservableCollection<T> { }
}

using System.Collections.Generic;

namespace Runestone.AesirArchitecture.Internal
{
    // 可观察集合内部工具。上游 Cysharp.ObservableCollections 通过 Shims/Collections.cs 在
    // System.Collections.Generic 命名空间内提供同名扩展；本项目改为在本命名空间内提供等价实现，避免污染 BCL 命名空间。
    internal static class ObservableCollectionUtility
    {
        // 尝试以 O(1) 取得序列元素数量，用于批量操作前预分配容量；无法直接取得时 count 为 0 并返回 false。
        internal static bool TryGetNonEnumeratedCount<T>(this IEnumerable<T> source, out int count)
        {
            if (source is ICollection<T> collection)
            {
                count = collection.Count;
                return true;
            }

            if (source is IReadOnlyCollection<T> readOnlyCollection)
            {
                count = readOnlyCollection.Count;
                return true;
            }

            count = 0;
            return false;
        }
    }
}

using System.Collections.Specialized;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 集合变更事件参数：每次变更只携带一项，批量操作由集合逐项触发。
    /// </summary>
    /// <remarks>
    /// 普通（非 ref）只读结构体，可按值存入集合与闭包，回调接收时不产生堆分配。
    /// <para>
    /// 各 <see cref="NotifyCollectionChangedAction" /> 携带的字段：
    /// Add → <see cref="NewItem" /> / <see cref="NewStartingIndex" />；
    /// Remove → <see cref="OldItem" /> / <see cref="OldStartingIndex" />；
    /// Replace → 四项齐全且 <see cref="NewStartingIndex" /> 等于 <see cref="OldStartingIndex" />；
    /// Move → <see cref="NewItem" /> 与 <see cref="OldItem" /> 同为被移动元素，两个索引分别对应移动前后；
    /// Reset → 无附加字段（Clear / Sort / Reverse 共用，监听方按"重建视图"处理）。
    /// </para>
    /// <para>无索引概念的集合（字典 / HashSet）索引恒为 -1。</para>
    /// </remarks>
    public readonly struct CollectionChangedEventArgs<T>
    {
        public readonly NotifyCollectionChangedAction Action;
        public readonly T NewItem;
        public readonly T OldItem;
        public readonly int NewStartingIndex;
        public readonly int OldStartingIndex;

        CollectionChangedEventArgs(NotifyCollectionChangedAction action,
            T newItem,
            T oldItem,
            int newStartingIndex,
            int oldStartingIndex)
        {
            Action = action;
            NewItem = newItem;
            OldItem = oldItem;
            NewStartingIndex = newStartingIndex;
            OldStartingIndex = oldStartingIndex;
        }

        public static CollectionChangedEventArgs<T> Add(T newItem, int newStartingIndex) =>
            new CollectionChangedEventArgs<T>(NotifyCollectionChangedAction.Add, newItem, default,
                newStartingIndex, -1);

        public static CollectionChangedEventArgs<T> Remove(T oldItem, int oldStartingIndex) =>
            new CollectionChangedEventArgs<T>(NotifyCollectionChangedAction.Remove, default, oldItem, -1,
                oldStartingIndex);

        public static CollectionChangedEventArgs<T> Replace(T newItem, T oldItem, int index) =>
            new CollectionChangedEventArgs<T>(NotifyCollectionChangedAction.Replace, newItem, oldItem, index,
                index);

        /// <summary>
        /// 移动变更：<paramref name="movedItem" /> 同时写入 <see cref="NewItem" /> 与 <see cref="OldItem" />。
        /// </summary>
        public static CollectionChangedEventArgs<T> Move(T movedItem,
            int newStartingIndex,
            int oldStartingIndex) =>
            new CollectionChangedEventArgs<T>(NotifyCollectionChangedAction.Move, movedItem, movedItem,
                newStartingIndex, oldStartingIndex);

        public static CollectionChangedEventArgs<T> Reset() =>
            new CollectionChangedEventArgs<T>(NotifyCollectionChangedAction.Reset, default, default, -1, -1);
    }
}

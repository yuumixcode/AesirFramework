using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Runestone.AesirArchitecture.Internal;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 可观察哈希集合。Model 层持有可写实例，View 层经 <see cref="IReadOnlyObservableHashSet{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 组合 <see cref="HashSet{T}" /> 存储元素，变更经 <see cref="MiniEvent{T}" /> 直接多播分发——Invoke 路径零分配，
    /// 但订阅路径有与监听者数量成正比的委托分配，勿在每帧订阅场景使用。
    /// <para>
    /// <c>[SerializeField]</c> 对 Unity 原生序列化无效（Unity 不序列化 <see cref="HashSet{T}" />）；
    /// 仅在安装 Odin 且宿主走 Odin 序列化（如 <see cref="AesirMonoBehaviour" /> 派生组件）时才会接管该字段，
    /// 届时可在 Inspector 编辑初始元素。
    /// </para>
    /// <para>
    /// 变更语义：写操作完成后才通知；无变更不通知（Add 重复元素、Remove 不存在的元素、Clear 空集合）；
    /// 批量操作逐项通知实际变更的元素；<see cref="Clear" /> 以 Reset 通知。集合无索引概念，载荷索引固定 -1。
    /// 反序列化填充不触发任何事件。
    /// </para>
    /// <para>
    /// foreach 具体类型走结构体枚举器零分配；经接口 / <see cref="IEnumerable{T}" /> 遍历会装箱一次枚举器（与 BCL <see cref="HashSet{T}" /> 一致）。
    /// </para>
    /// </remarks>
    [Serializable]
    public sealed class ObservableHashSet<T> : IObservableHashSet<T>
    {
        readonly MiniEvent<CollectionChangedEventArgs<T>> _changedEvent =
            new MiniEvent<CollectionChangedEventArgs<T>>();

        HashSet<T> set = new HashSet<T>();

        public ObservableHashSet() { }

        public ObservableHashSet(int capacity) => set = new HashSet<T>(capacity);

        public ObservableHashSet(IEnumerable<T> initialItems)
        {
            if (initialItems != null)
            {
                set = new HashSet<T>(initialItems);
            }
        }

        public ObservableHashSet(IEqualityComparer<T> comparer) => set = new HashSet<T>(comparer);

        public IEqualityComparer<T> Comparer => set.Comparer;

        public int Count => set.Count;

        public bool IsReadOnly => false;

        void ICollection<T>.Add(T item) => Add(item);

        /// <summary>
        /// 按比较器取回集合中实际存储的元素后删除，Remove 通知携带该实际元素而非查询参数。
        /// </summary>
        public bool Remove(T item)
        {
            if (!set.TryGetValue(item, out var actual))
            {
                return false;
            }

            set.Remove(actual);
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Remove(actual, -1));
            return true;
        }

        public void Clear()
        {
            if (set.Count == 0)
            {
                return;
            }

            set.Clear();
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Reset());
        }

        public bool Contains(T item) => set.Contains(item);

        public void CopyTo(T[] array, int arrayIndex) => set.CopyTo(array, arrayIndex);

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => set.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)set).GetEnumerator();

        /// <inheritdoc cref="IObservableCollection{T}.AddListener" />
        public AutoRemoveListenerHandle AddListener(Action<CollectionChangedEventArgs<T>> callback) =>
            _changedEvent.AddListener(callback);

        /// <inheritdoc cref="IObservableCollection{T}.RemoveListener" />
        public void RemoveListener(Action<CollectionChangedEventArgs<T>> callback) =>
            _changedEvent.RemoveListener(callback);

        /// <summary>
        /// 断开全部变更监听（与 <see cref="Clear" /> 不同，后者清空的是元素）。
        /// </summary>
        public void ClearListeners()
        {
            _changedEvent.Dispose();
        }

        public bool Add(T item)
        {
            if (!set.Add(item))
            {
                return false;
            }

            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Add(item, -1));
            return true;
        }

        /// <summary>
        /// 批量添加元素序列（先物化源序列再写入）。
        /// </summary>
        public void AddRange(IEnumerable<T> itemsToAdd)
        {
            if (itemsToAdd == null)
            {
                throw new ArgumentNullException(nameof(itemsToAdd));
            }

            // 源为集合自身时直接枚举会在首次写入后触发 HashSet 版本检查异常并留下部分变更，与 ObservableList 统一"先克隆后写入"
            using (var clone = new CloneCollection<T>(itemsToAdd))
            {
                foreach (var item in clone.Span)
                {
                    Add(item);
                }
            }
        }

        public void AddRange(T[] itemsToAdd)
        {
            if (itemsToAdd == null)
            {
                throw new ArgumentNullException(nameof(itemsToAdd));
            }

            foreach (var item in itemsToAdd)
            {
                Add(item);
            }
        }

        /// <summary>
        /// 批量移除元素序列（先物化源序列再写入，原因同 <see cref="AddRange(IEnumerable{T})" />）。
        /// </summary>
        public void RemoveRange(IEnumerable<T> itemsToRemove)
        {
            if (itemsToRemove == null)
            {
                throw new ArgumentNullException(nameof(itemsToRemove));
            }

            using (var clone = new CloneCollection<T>(itemsToRemove))
            {
                foreach (var item in clone.Span)
                {
                    Remove(item);
                }
            }
        }

        public void RemoveRange(T[] itemsToRemove)
        {
            if (itemsToRemove == null)
            {
                throw new ArgumentNullException(nameof(itemsToRemove));
            }

            foreach (var item in itemsToRemove)
            {
                Remove(item);
            }
        }

        /// <summary>
        /// 按键取回集合中实际存储的等值元素（引用类型时用于拿到集合持有的那个实例）。
        /// </summary>
        public bool TryGetValue(T equalValue, [MaybeNullWhen(false)] out T actualValue) =>
            set.TryGetValue(equalValue, out actualValue);

        public Enumerator GetEnumerator() => new Enumerator(set.GetEnumerator());

        /// <summary>
        /// 结构体枚举器，foreach 具体类型时零分配。
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            HashSet<T>.Enumerator _inner;

            internal Enumerator(HashSet<T>.Enumerator inner) => _inner = inner;

            public T Current => _inner.Current;

            public bool MoveNext() => _inner.MoveNext();

            object IEnumerator.Current => _inner.Current;

            void IEnumerator.Reset() => throw new NotSupportedException();

            void IDisposable.Dispose() { }
        }
    }
}

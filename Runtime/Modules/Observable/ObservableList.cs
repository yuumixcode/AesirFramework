using System;
using System.Collections;
using System.Collections.Generic;
using Runestone.AesirArchitecture.Internal;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 可观察列表。Model 层持有可写实例，View 层经 <see cref="IReadOnlyObservableList{T}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 组合 <see cref="List{T}" /> 存储元素，变更经 <see cref="MiniEvent{T}" /> 直接多播分发——Invoke 路径零分配，
    /// 但订阅路径有与监听者数量成正比的委托分配，勿在每帧订阅场景使用。
    /// <para>
    /// 变更语义：写操作完成后才通知（回调中读到的是变更后的状态）；无变更不通知（Remove 不存在的元素、Clear 空列表、
    /// 索引器赋相同值）；批量操作逐项通知；<see cref="Sort()" /> / <see cref="Reverse()" /> / <see cref="Clear" />
    /// 以 Reset 通知（无附加字段，监听方按"重建视图"处理）。反序列化填充不触发任何事件。
    /// </para>
    /// <para>
    /// foreach 具体类型走结构体枚举器零分配；经接口 / <see cref="IEnumerable{T}" /> 遍历会装箱一次枚举器（与 BCL <see cref="List{T}" /> 一致）。
    /// </para>
    /// </remarks>
    [Serializable]
    public sealed class ObservableList<T> : IObservableList<T>
    {
        [SerializeField]
        List<T> items = new List<T>();

        readonly MiniEvent<CollectionChangedEventArgs<T>> _changedEvent =
            new MiniEvent<CollectionChangedEventArgs<T>>();

        public ObservableList() { }

        public ObservableList(int capacity) => items = new List<T>(capacity);

        public ObservableList(IEnumerable<T> initialItems)
        {
            if (initialItems != null)
            {
                items.AddRange(initialItems);
            }
        }

        public int Count => items.Count;

        public bool IsReadOnly => false;

        public T this[int index]
        {
            get => items[index];
            set
            {
                var oldItem = items[index];
                if (EqualityComparer<T>.Default.Equals(oldItem, value))
                {
                    return;
                }

                items[index] = value;
                _changedEvent.Invoke(CollectionChangedEventArgs<T>.Replace(value, oldItem, index));
            }
        }

        public void Add(T item)
        {
            var index = items.Count;
            items.Add(item);
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Add(item, index));
        }

        public void AddRange(IEnumerable<T> itemsToAdd)
        {
            if (itemsToAdd == null)
            {
                throw new ArgumentNullException(nameof(itemsToAdd));
            }

            var index = items.Count;
            using (var clone = new CloneCollection<T>(itemsToAdd))
            {
                // 先整体拷贝再插入，避免枚举过程中集合被修改
                items.AddRange(clone.AsEnumerable());
                NotifyAddedRange(clone.Span, index);
            }
        }

        public void Insert(int index, T item)
        {
            items.Insert(index, item);
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Add(item, index));
        }

        public bool Remove(T item)
        {
            var index = items.IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            var item = items[index];
            items.RemoveAt(index);
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Remove(item, index));
        }

        public void Clear()
        {
            if (items.Count == 0)
            {
                return;
            }

            items.Clear();
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Reset());
        }

        public bool Contains(T item) => items.Contains(item);

        public int IndexOf(T item) => items.IndexOf(item);

        public void CopyTo(T[] array, int arrayIndex) => items.CopyTo(array, arrayIndex);

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)items).GetEnumerator();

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

        public void AddRange(T[] itemsToAdd)
        {
            if (itemsToAdd == null)
            {
                throw new ArgumentNullException(nameof(itemsToAdd));
            }

            var index = items.Count;
            items.AddRange(itemsToAdd);
            NotifyAddedRange(itemsToAdd, index);
        }

        public void InsertRange(int index, T[] itemsToInsert)
        {
            if (itemsToInsert == null)
            {
                throw new ArgumentNullException(nameof(itemsToInsert));
            }

            items.InsertRange(index, itemsToInsert);
            NotifyAddedRange(itemsToInsert, index);
        }

        public void InsertRange(int index, IEnumerable<T> itemsToInsert)
        {
            if (itemsToInsert == null)
            {
                throw new ArgumentNullException(nameof(itemsToInsert));
            }

            using (var clone = new CloneCollection<T>(itemsToInsert))
            {
                items.InsertRange(index, clone.AsEnumerable());
                NotifyAddedRange(clone.Span, index);
            }
        }

        public void RemoveRange(int index, int count)
        {
            if (count == 0)
            {
                return;
            }

            // 先拷贝被移除区间再移除：通知按删除前索引降序携带被移除元素，
            // 镜像列表逐条按 OldStartingIndex 删除时不会因前移而错位。
            using (var clone = new CloneCollection<T>(items, index, count))
            {
                items.RemoveRange(index, count);
                for (var i = count - 1; i >= 0; i--)
                {
                    _changedEvent.Invoke(CollectionChangedEventArgs<T>.Remove(clone.Span[i], index + i));
                }
            }
        }

        public void Move(int oldIndex, int newIndex)
        {
            // 同索引为零变化操作，不通知（与「无变更的操作不通知」口径一致）
            if (oldIndex == newIndex)
            {
                return;
            }

            var movedItem = items[oldIndex];
            items.RemoveAt(oldIndex);
            items.Insert(newIndex, movedItem);
            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Move(movedItem, newIndex, oldIndex));
        }

        public void Sort()
        {
            items.Sort();
            NotifyReset();
        }

        public void Sort(IComparer<T> comparer)
        {
            items.Sort(comparer);
            NotifyReset();
        }

        public void Reverse()
        {
            items.Reverse();
            NotifyReset();
        }

        public void ForEach(Action<T> action)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            foreach (var item in items)
            {
                action(item);
            }
        }

        public Enumerator GetEnumerator() => new Enumerator(items.GetEnumerator());

        void NotifyAddedRange(ReadOnlySpan<T> addedItems, int startIndex)
        {
            for (var i = 0; i < addedItems.Length; i++)
            {
                _changedEvent.Invoke(CollectionChangedEventArgs<T>.Add(addedItems[i], startIndex + i));
            }
        }

        /// <summary>
        /// 触发 Reset 通知（少于 2 个元素时重排无变化，跳过）；Sort / Reverse 复用，Clear 自行判空不经此路径。
        /// </summary>
        /// <remarks>
        /// <b>「无变更不通知」的已知例外</b>：Sort / Reverse 只要元素数 ≥ 2 就发 Reset，不预检序列是否真的改变。
        /// 预检需额外一趟 O(n) 比较且依赖比较器语义，而 Reset 本就是"整体重建"信号，订阅者按全量刷新处理即可。
        /// </remarks>
        void NotifyReset()
        {
            if (items.Count < 2)
            {
                return;
            }

            _changedEvent.Invoke(CollectionChangedEventArgs<T>.Reset());
        }

        /// <summary>
        /// 结构体枚举器，foreach 具体类型时零分配。
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            List<T>.Enumerator _inner;

            internal Enumerator(List<T>.Enumerator inner) => _inner = inner;

            public T Current => _inner.Current;

            public bool MoveNext() => _inner.MoveNext();

            object IEnumerator.Current => _inner.Current;

            void IEnumerator.Reset() => throw new NotSupportedException();

            void IDisposable.Dispose() { }
        }
    }
}

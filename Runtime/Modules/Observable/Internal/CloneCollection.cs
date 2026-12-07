#nullable enable
using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Runestone.AesirArchitecture.Internal
{
    // 只读克隆集合：把源序列物化为租借数组的临时快照，供批量操作在写入自身前先完成拷贝
    // （如源序列传入集合自身时避免"枚举中修改"异常）。数组经 ArrayPool<T>.Shared 租借、Dispose 时归还；
    // 上游 Cysharp.ObservableCollections 经 CollectionsMarshal 零拷贝取 List<T> 内部数组，
    // Unity netstandard2.1 参考程序集无该 API，本项目以逐项物化作语义等价的降级实现。
    internal struct CloneCollection<T> : IDisposable
    {
        T[]? array;
        readonly int length;

        // 长度为实际元素数，非租借容量
        public ReadOnlySpan<T> Span => array.AsSpan(0, length);

        public IEnumerable<T> AsEnumerable() => new EnumerableCollection(array, length);

        /// <summary>
        /// 逐项物化源序列。
        /// </summary>
        /// <remarks>
        /// 源自报的 Count 只作初始租借容量提示，不作结算依据：集合实现可能自报数与枚举结果不一致。按自报数结算会
        /// 凭空产生 default(T) 幽灵元素（租借数组残留数据）或静默丢弃元素，并让逐项通知数量与实际变更元素数脱节。
        /// 故无论源是否实现 <see cref="ICollection{T}" /> 都逐项物化并按实际写入数结算——
        /// <see cref="ICollection{T}.CopyTo" /> 不返回实际写入数，只有逐项物化才能拿到真实元素数。
        /// </remarks>
        public CloneCollection(IEnumerable<T> source)
        {
            // 自报数只决定初始租借容量；自报 0 时同样从 16 起步（预租容量恒 ≥ 16）
            var capacity = source.TryGetNonEnumeratedCount(out var count) ? count : 16;
            var array = ArrayPool<T>.Shared.Rent(capacity > 0 ? capacity : 16);

            var i = 0;
            foreach (var item in source)
            {
                TryEnsureCapacity(ref array, i);
                array[i++] = item;
            }

            this.array = array;
            length = i;
        }

        // 从 List<T> 区间物化（Unity 无 CollectionsMarshal，逐项拷贝替代零拷贝）
        public CloneCollection(List<T> source, int index, int count)
        {
            var array = ArrayPool<T>.Shared.Rent(count);
            for (var i = 0; i < count; i++)
            {
                array[i] = source[index + i];
            }

            this.array = array;
            length = count;
        }

        // 数组已满时倍增换租（旧数组归还池）。预租已保证长度 ≥ 16，但倍增公式对 0 不成立
        // （0 × 2 = 0，租到的仍是空数组），故 index 为 0 时从 16 起步。
        static void TryEnsureCapacity(ref T[] array, int index)
        {
            if (array.Length == index)
            {
                var newArray = ArrayPool<T>.Shared.Rent(index == 0 ? 16 : index * 2);
                Array.Copy(array, newArray, index);
                ArrayPool<T>.Shared.Return(array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
                array = newArray;
            }
        }

        // 归还租借数组；重复调用幂等
        public void Dispose()
        {
            if (array != null)
            {
                ArrayPool<T>.Shared.Return(array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
                array = null;
            }
        }

        // 只读包装：以 ICollection<T> 契约暴露已物化元素，写方法一律不支持（克隆仅作批量操作的输入快照）。
        class EnumerableCollection : ICollection<T>
        {
            readonly T[] array;
            readonly int count;

            public EnumerableCollection(T[]? array, int count)
            {
                if (array == null)
                {
                    this.array = Array.Empty<T>();
                    this.count = 0;
                }
                else
                {
                    this.array = array;
                    this.count = count;
                }
            }

            public int Count => count;

            public bool IsReadOnly => true;

            public void Add(T item) => throw new NotSupportedException();

            public void Clear() => throw new NotSupportedException();

            // 按值扫描已物化区间：实现契约而非抛异常，调用方按 ICollection<T> 约定使用 Contains 不应触雷
            public bool Contains(T item) => Array.IndexOf(array, item, 0, count) >= 0;

            public void CopyTo(T[] dest, int destIndex) => Array.Copy(array, 0, dest, destIndex, count);

            public IEnumerator<T> GetEnumerator()
            {
                for (var i = 0; i < count; i++)
                {
                    yield return array[i];
                }
            }

            public bool Remove(T item) => throw new NotSupportedException();

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}

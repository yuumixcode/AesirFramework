using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 可观察字典。Model 层持有可写实例，View 层经 <see cref="IReadOnlyObservableDictionary{TKey, TValue}" /> 只读订阅。
    /// </summary>
    /// <remarks>
    /// 组合 <see cref="Dictionary{TKey,TValue}" /> 存储键值，变更经 <see cref="MiniEvent{T}" /> 直接多播分发——Invoke 路径零分配，
    /// 但订阅路径有与监听者数量成正比的委托分配，勿在每帧订阅场景使用。
    /// <para>
    /// <c>[SerializeField]</c> 对 Unity 原生序列化无效（Unity 不序列化 <see cref="Dictionary{TKey, TValue}" />）；
    /// 仅在安装 Odin 且宿主走 Odin 序列化（如 <see cref="AesirMonoBehaviour" /> 派生组件）时才会接管该字段。
    /// </para>
    /// <para>
    /// 变更载荷为 <see cref="KeyValuePair{TKey,TValue}" />：索引器给不存在的键赋值触发 Add，给已有键赋新值触发 Replace
    /// （旧值在 <c>OldItem</c>），赋相同值不通知；Remove 不存在的键、Clear 空字典不通知；写完才通知，
    /// 回调中读到的是变更后状态。字典无索引概念，载荷索引固定 -1。反序列化填充不触发任何事件。
    /// </para>
    /// <para>
    /// foreach 具体类型走结构体枚举器零分配；经接口 / <see cref="IEnumerable{T}" /> 遍历会装箱一次枚举器（与 BCL <see cref="Dictionary{TKey, TValue}" /> 一致）。
    /// </para>
    /// </remarks>
    [Serializable]
    public sealed class ObservableDictionary<TKey, TValue> : IObservableDictionary<TKey, TValue>
    {
        readonly MiniEvent<CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>> _changedEvent =
            new MiniEvent<CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>>();

        [SerializeField]
        Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

        public ObservableDictionary() { }

        public ObservableDictionary(IEnumerable<KeyValuePair<TKey, TValue>> initialItems)
        {
            if (initialItems == null)
            {
                return;
            }

            foreach (var pair in initialItems)
            {
                dictionary.Add(pair.Key, pair.Value);
            }
        }

        public ObservableDictionary(IEqualityComparer<TKey> comparer) =>
            dictionary = new Dictionary<TKey, TValue>(comparer);

        public IEqualityComparer<TKey> Comparer => dictionary.Comparer;

        /// <inheritdoc />
        public int Count => dictionary.Count;

        public bool IsReadOnly => false;

        /// <inheritdoc />
        public IEnumerable<TKey> Keys => dictionary.Keys;

        /// <inheritdoc />
        public IEnumerable<TValue> Values => dictionary.Values;

        public TValue this[TKey key]
        {
            get => dictionary[key];
            set
            {
                if (dictionary.TryGetValue(key, out var oldValue))
                {
                    if (EqualityComparer<TValue>.Default.Equals(oldValue, value))
                    {
                        return;
                    }

                    dictionary[key] = value;
                    _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Replace(
                        new KeyValuePair<TKey, TValue>(key, value),
                        new KeyValuePair<TKey, TValue>(key, oldValue), -1));
                }
                else
                {
                    dictionary[key] = value;
                    _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Add(
                        new KeyValuePair<TKey, TValue>(key, value), -1));
                }
            }
        }

        public void Add(TKey key, TValue value)
        {
            dictionary.Add(key, value);
            _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Add(
                new KeyValuePair<TKey, TValue>(key, value), -1));
        }

        public void Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);

        public bool ContainsKey(TKey key) => dictionary.ContainsKey(key);

        public bool Contains(KeyValuePair<TKey, TValue> item) =>
            ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Contains(item);

        /// <inheritdoc />
        public bool TryGetValue(TKey key, out TValue value) => dictionary.TryGetValue(key, out value);

        public bool Remove(TKey key)
        {
            if (!dictionary.Remove(key, out var value))
            {
                return false;
            }

            _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Remove(
                new KeyValuePair<TKey, TValue>(key, value), -1));
            return true;
        }

        /// <summary>
        /// 键值对完全匹配才移除（键存在且值相等）。
        /// </summary>
        /// <remarks>不复用 <see cref="Remove(TKey)" />——其按键删除不校验值，会误删同键不同值的项。</remarks>
        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            if (!dictionary.TryGetValue(item.Key, out var value) ||
                !EqualityComparer<TValue>.Default.Equals(value, item.Value))
            {
                return false;
            }

            dictionary.Remove(item.Key);
            _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Remove(
                new KeyValuePair<TKey, TValue>(item.Key, value), -1));
            return true;
        }

        public void Clear()
        {
            if (dictionary.Count == 0)
            {
                return;
            }

            dictionary.Clear();
            _changedEvent.Invoke(CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>.Reset());
        }

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) =>
            ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).CopyTo(array, arrayIndex);

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() =>
            dictionary.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() =>
            ((IEnumerable<KeyValuePair<TKey, TValue>>)dictionary).GetEnumerator();

        ICollection<TKey> IDictionary<TKey, TValue>.Keys => dictionary.Keys;

        ICollection<TValue> IDictionary<TKey, TValue>.Values => dictionary.Values;

        /// <inheritdoc cref="IObservableCollection{T}.AddListener" />
        public AutoRemoveListenerHandle AddListener(
            Action<CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>> callback) =>
            _changedEvent.AddListener(callback);

        /// <inheritdoc cref="IObservableCollection{T}.RemoveListener" />
        public void RemoveListener(Action<CollectionChangedEventArgs<KeyValuePair<TKey, TValue>>> callback) =>
            _changedEvent.RemoveListener(callback);

        /// <summary>
        /// 断开全部变更监听（与 <see cref="Clear" /> 不同，后者清空的是键值）。
        /// </summary>
        public void ClearListeners()
        {
            _changedEvent.Dispose();
        }

        public Enumerator GetEnumerator() => new Enumerator(dictionary.GetEnumerator());

        /// <summary>
        /// 结构体枚举器，foreach 具体类型时零分配。
        /// </summary>
        public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>
        {
            Dictionary<TKey, TValue>.Enumerator _inner;

            internal Enumerator(Dictionary<TKey, TValue>.Enumerator inner) => _inner = inner;

            public KeyValuePair<TKey, TValue> Current => _inner.Current;

            public bool MoveNext() => _inner.MoveNext();

            object IEnumerator.Current => _inner.Current;

            void IEnumerator.Reset() => throw new NotSupportedException();

            void IDisposable.Dispose() { }
        }
    }
}

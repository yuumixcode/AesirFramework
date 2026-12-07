using System;
using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 泛型对象定位器：以 <see cref="Type" /> 为键注册 / 获取 <typeparamref name="T" /> 的实例。
    /// </summary>
    /// <remarks>
    /// <see cref="AbstractContext{T}" /> 用两个实例分别管理 <c>IModel</c> 与 <c>IService</c>。
    /// </remarks>
    [Serializable]
    public sealed class GenericLocator<T> : IGenericLocator<T>, IDisposable where T : class
    {
        // 注册键的插入顺序：GetAll 按此枚举，让"按注册顺序"成为结构保证，
        // 而不是依赖 Dictionary 枚举顺序这一无 .NET 契约保证的实现细节。
        readonly List<Type> _insertionOrder = new List<Type>();

        readonly Dictionary<Type, T> _registry = new Dictionary<Type, T>();

        public void Dispose()
        {
            Clear();
        }

        /// <summary>
        /// 覆盖注册不改变原有插入顺序位置。
        /// </summary>
        public void Register<TItem>(TItem instance) where TItem : class, T
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance), "注册实例不可为 null（与 Register(Type, T) 的校验对称）");
            }

            var key = typeof(TItem);
            if (!_registry.ContainsKey(key))
            {
                _insertionOrder.Add(key);
            }

            _registry[key] = instance;
        }

        /// <inheritdoc cref="IGenericLocator{T}.Register(Type, T)" />
        public void Register(Type type, T instance)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (!type.IsInstanceOfType(instance))
            {
                throw new ArgumentException($"实例类型与 {type.Name} 不匹配", nameof(instance));
            }

            if (!_registry.ContainsKey(type))
            {
                _insertionOrder.Add(type);
            }

            _registry[type] = instance;
        }

        /// <inheritdoc />
        public TItem Get<TItem>() where TItem : class, T
        {
            if (_registry.TryGetValue(typeof(TItem), out var value))
            {
                return value as TItem;
            }

            return null;
        }

        /// <inheritdoc />
        public bool TryGet<TItem>(out TItem instance) where TItem : class, T
        {
            if (_registry.TryGetValue(typeof(TItem), out var value))
            {
                instance = value as TItem;
                return true;
            }

            instance = null;
            return false;
        }

        /// <inheritdoc />
        public void Unregister<TItem>() where TItem : class, T
        {
            var key = typeof(TItem);
            _registry.Remove(key);
            _insertionOrder.Remove(key);
        }

        /// <inheritdoc />
        /// <remarks>物化快照，分配只发生在调用时——调用方是初始化 / 关停等冷路径。</remarks>
        public IEnumerable<T> GetAll()
        {
            var items = new List<T>(_insertionOrder.Count);
            foreach (var key in _insertionOrder)
            {
                items.Add(_registry[key]);
            }

            return items;
        }

        /// <inheritdoc />
        public IEnumerable<KeyValuePair<Type, T>> GetAllEntries() =>
            new List<KeyValuePair<Type, T>>(_registry);

        internal bool IsRegistered<TItem>() where TItem : class, T =>
            _registry.ContainsKey(typeof(TItem));

        internal void Clear()
        {
            _registry.Clear();
            _insertionOrder.Clear();
        }

        internal T GetByType(Type type) =>
            _registry.GetValueOrDefault(type);
    }
}

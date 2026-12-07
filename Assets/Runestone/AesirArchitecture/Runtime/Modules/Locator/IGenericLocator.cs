using System;
using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 泛型定位器接口：按类型键注册与获取实例。默认实现为 <see cref="GenericLocator{T}" />。
    /// </summary>
    /// <remarks>
    /// 注册与查询必须使用相同的类型参数——以 <c>Register&lt;Sword&gt;</c> 注册、以 <c>Get&lt;IWeapon&gt;</c>
    /// 查询会返回 <c>null</c>（键精确匹配，不做可赋值性推导）。
    /// <para>
    /// 继承 <see cref="IDisposable" /> 是为了让"清空容器"成为契约的一部分：<see cref="AbstractContext{T}" /> 只持有
    /// <c>IGenericLocator&lt;T&gt;</c> 抽象，需经接口清空。清空仅解除注册关系、不销毁实例——实例释放由调用方负责。
    /// </para>
    /// </remarks>
    public interface IGenericLocator<T> : IDisposable where T : class
    {
        /// <summary>
        /// 注册实例，以 <c>typeof(TItem)</c> 为键（不是实例的运行时类型）；重复注册覆盖已有实例。
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="instance" /> 为 null 时抛出。</exception>
        void Register<TItem>(TItem instance) where TItem : class, T;

        /// <summary>
        /// 注册实例，以 <paramref name="type" /> 为键；重复注册覆盖已有实例。
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="type" /> 或 <paramref name="instance" /> 为 null 时抛出。</exception>
        /// <exception cref="ArgumentException"><paramref name="instance" /> 不能赋值给 <paramref name="type" /> 时抛出。</exception>
        void Register(Type type, T instance);

        TItem Get<TItem>() where TItem : class, T;

        bool TryGet<TItem>(out TItem instance) where TItem : class, T;

        void Unregister<TItem>() where TItem : class, T;

        /// <summary>
        /// 按注册顺序返回调用时刻的物化快照。
        /// </summary>
        /// <remarks>
        /// 之后的注册 / 注销不影响已返回的枚举，消费端可在枚举期间修改定位器
        /// （模块初始化过程中动态注册新模块不会抛"集合已修改"异常）。
        /// </remarks>
        IEnumerable<T> GetAll();

        /// <summary>
        /// 按注册键返回调用时刻的物化快照，供"近失识别"诊断使用：按实现类注册、按接口查询失败时，
        /// 需遍历键值对判断是否存在可赋值给查询类型的近失注册。正常查询请用 <see cref="Get{TItem}" /> / <see cref="TryGet{TItem}" />。
        /// </summary>
        IEnumerable<KeyValuePair<Type, T>> GetAllEntries();
    }
}

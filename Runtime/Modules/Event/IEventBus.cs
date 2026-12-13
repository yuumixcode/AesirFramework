using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 事件模块的门面级服务接口。Aesir 默认实现由 <see cref="EventModule" /> 承载，
    /// 可通过 <see cref="EventModule.SetService" /> 在首次使用前替换为自定义事件总线。
    /// </summary>
    /// <remarks>
    /// 接口与 <see cref="EventModule" /> 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。
    /// 事件参数类型仍是 <see cref="AesirEventArgs" /> 的子类，自定义总线需保持同型路由语义。
    /// </remarks>
    public interface IEventBus
    {
        /// <summary>添加 Script 订阅，返回自动移除句柄。默认优先级 <see cref="SubscriberPriority.Medium" />。</summary>
        AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber, Action<TEventArgs> callback)
            where TEventArgs : AesirEventArgs;

        /// <summary>添加 Script 订阅并指定优先级，返回自动移除句柄。</summary>
        AutoRemoveListenerHandle AddListener<TEventArgs>(object subscriber,
            Action<TEventArgs> callback,
            SubscriberPriority priority) where TEventArgs : AesirEventArgs;

        /// <summary>添加 Script 订阅（非泛型版，按参数实例推断类型）。</summary>
        AutoRemoveListenerHandle AddListener(object subscriber,
            AesirEventArgs eventArgs,
            Action<AesirEventArgs> callback);

        /// <summary>添加 Script 订阅（非泛型版）并指定优先级。</summary>
        AutoRemoveListenerHandle AddListener(object subscriber,
            AesirEventArgs eventArgs,
            SubscriberPriority priority,
            Action<AesirEventArgs> callback);

        /// <summary>触发事件。默认实现要求事件模块存在，缺席时抛异常。</summary>
        void InvokeEvent<TEventArgs>(object sender, TEventArgs eventArgs) where TEventArgs : AesirEventArgs;

        /// <summary>移除指定对象对指定事件类型的全部 Script 订阅。</summary>
        void RemoveListener<TEventArgs>(object subscriber) where TEventArgs : AesirEventArgs;

        /// <summary>移除指定对象的全部 Script 订阅。</summary>
        void RemoveListener(object subscriber);
    }
}

using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 只读可观察属性接口。View 层经此订阅，不能改值。
    /// </summary>
    public interface IReadOnlyObservableValue<out T>
    {
        T Value { get; }

        AutoRemoveListenerHandle AddListener(Action<T> callback);

        void RemoveListener(Action<T> callback);

        /// <summary>
        /// 添加监听并立即用当前值回调一次，供 View 初始化时同步显示。
        /// </summary>
        /// <remarks>
        /// 立即回调发生在订阅登记之后，若 <paramref name="callback" /> 抛出异常则异常原样向上传播（fail-fast），
        /// 但监听已登记——调用方需在外部负责清理，故回调内不应抛异常。
        /// </remarks>
        AutoRemoveListenerHandle AddListenerAndInvoke(Action<T> callback);
    }
}

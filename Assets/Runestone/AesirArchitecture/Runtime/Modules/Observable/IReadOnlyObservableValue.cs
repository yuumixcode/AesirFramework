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
        AutoRemoveListenerHandle AddListenerAndInvoke(Action<T> callback);

        /// <summary>
        /// 强制通知一次当前值（值未变但需要刷新时使用）。
        /// </summary>
        void InvokeEvent();

        /// <summary>
        /// 断开全部监听（清的是监听者，不是值）。
        /// </summary>
        /// <remarks>
        /// 实现类型均为 <c>sealed</c>，只持有只读接口的 View / Presenter 无法经继承补出该能力，故由接口暴露。
        /// </remarks>
        void ClearListeners();
    }
}

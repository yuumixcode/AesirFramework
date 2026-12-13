#if UNITY_EDITOR // 示例仅编辑器内参与编译（运行时程序集保证场景可挂载，#if 保证构建剔除）
namespace Runestone.AesirArchitecture.Samples.MvpQuick
{
    /// <summary>
    /// MVP-1 快捷档示例 —— 计数器 Presenter 实现（订阅可观察源驱动刷新）。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>快捷档写入</b>：Presenter 直接修改 Model 的可写 ObservableValue
    ///     （<c>Count.Value++</c>，不建 Command、不经写方法）；
    ///     <b>刷新</b>：订阅 <c>Count</c>，值变化时调 View 机械赋值——覆盖所有写入路径，
    ///     漏一条写入也不会让 UI 停在旧值。
    ///     </para>
    ///     <para>
    ///     订阅句柄存为字段、<see cref="Dispose" /> 中退订；<c>ObservableValue&lt;T&gt;</c> 是框架默认示例，
    ///     R3 / ObservableCollections 等同类可观察源等价，不绑定具体库。
    ///     </para>
    ///     <para>
    ///     标准档（Counter-Mvp-Standard）收窄为只读暴露 + 写方法，同样推荐订阅；
    ///     严格档（Counter-Mvp-Strict）保持 Query 拉取 + 显式推送，不订阅（订阅会让 Presenter 直持 Model，破坏 CQRS）。
    ///     </para>
    ///     <para>数据流：按钮点击 → View 事件 → Presenter 直改 Model → 可观察源通知 → Presenter 调 View 机械赋值。</para>
    /// </remarks>
    /// <seealso cref="Runestone.AesirArchitecture.IPresenter{T}" />
    /// <seealso cref="SampleMvpQuickCounterMainPanel" />
    public sealed class SampleMvpQuickCounterPresenter : IPresenter<SampleMvpQuickCounterContext>
    {
        /// <summary>
        /// 当前 Context 中注册的计数器 Model（构造时缓存，具体类存储）。
        /// </summary>
        /// <remarks>
        /// <c>GetModel</c> 每次调用执行字典查找 + 初始化检查，故按推荐做法在构造函数中
        /// 获取并缓存为字段，避免每帧路径重复查找。
        /// </remarks>
        readonly SampleMvpQuickCounterModel _model;

        readonly SampleMvpQuickCounterMainPanel _view;

        /// <summary>
        /// 计数值订阅句柄；<see cref="Dispose" /> 中退订，避免 Presenter 销毁后仍收到通知。
        /// </summary>
        AutoRemoveListenerHandle _countHandle;

        /// <summary>
        /// 创建 Presenter：缓存 Model、订阅计数值与 View 的用户输入事件。
        /// </summary>
        public SampleMvpQuickCounterPresenter(SampleMvpQuickCounterMainPanel view)
        {
            _view = view;
            _model = this.GetModel<SampleMvpQuickCounterModel>();

            _countHandle = _model.Count.AddListener(OnCountChanged);
            _view.IncreaseClicked += OnIncreaseClicked;
            _view.DecreaseClicked += OnDecreaseClicked;
            _view.ResetClicked += OnResetClicked;
        }

        /// <summary>
        /// 注销所有事件订阅，释放 Presenter 持有的 View 引用。
        /// </summary>
        public void Dispose()
        {
            _countHandle.Dispose();
            _view.IncreaseClicked -= OnIncreaseClicked;
            _view.DecreaseClicked -= OnDecreaseClicked;
            _view.ResetClicked -= OnResetClicked;
        }

        /// <summary>
        /// 同步初始值到 View，避免场景残留文本与 Model 初始值不一致。
        /// </summary>
        public void SyncInitialValue() => OnCountChanged(_model.Count.Value);

        void OnCountChanged(int count) => _view.UpdateCount(count);

        void OnIncreaseClicked() => _model.Count.Value++;

        void OnDecreaseClicked() => _model.Count.Value--;

        void OnResetClicked() => _model.Count.Value = 0;
    }
}
#endif

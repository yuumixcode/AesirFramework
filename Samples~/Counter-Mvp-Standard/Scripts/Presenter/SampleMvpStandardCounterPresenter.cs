#if UNITY_EDITOR // 示例仅编辑器内参与编译（运行时程序集保证场景可挂载，#if 保证构建剔除）
namespace Runestone.AesirArchitecture.Samples.MvpStandard
{
    /// <summary>
    /// MVP-2 标准档示例 —— 计数器 Presenter 实现（写方法直调 + 订阅只读可观察源刷新）。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>标准档读写</b>：写入调 Model 写方法（不经 Command）——Model 封装修改入口；
    ///     刷新订阅只读接口 <see cref="IReadOnlyObservableValue{T}" />，订阅只读暴露不破坏封装。
    ///     </para>
    ///     <para>
    ///     对照：快捷档（Counter-Mvp-Quick）Presenter 直改可写 ObservableValue；
    ///     严格档（Counter-Mvp-Strict）写入改走 Command、读取改走 Query——
    ///     与 MVC-2（Counter-Mvc-Standard）Controller 直调写方法分级一致，差异在 View 边界（被动视图 vs 自订阅）。
    ///     </para>
    ///     <para>数据流：View（用户输入）→ Presenter → Model 写方法 → 只读可观察源通知 → Presenter 调 View 机械赋值。</para>
    /// </remarks>
    /// <seealso cref="Runestone.AesirArchitecture.IPresenter{T}" />
    /// <seealso cref="SampleMvpStandardCounterMainPanel" />
    public sealed class SampleMvpStandardCounterPresenter : IPresenter<SampleMvpStandardCounterContext>
    {
        /// <summary>
        /// 当前 Context 中注册的计数器 Model（构造时缓存，具体类存储）。
        /// </summary>
        /// <remarks>
        /// <c>GetModel</c> 每次调用执行字典查找 + 初始化检查，故按推荐做法在构造函数中
        /// 获取并缓存为字段，避免每帧路径重复查找。
        /// </remarks>
        readonly SampleMvpStandardCounterModel _model;

        readonly ISampleMvpStandardCounterView _view;

        /// <summary>
        /// 计数值订阅句柄；<see cref="Dispose" /> 中退订，避免 Presenter 销毁后仍收到通知。
        /// </summary>
        AutoRemoveListenerHandle _countHandle;

        /// <summary>
        /// 创建 Presenter：缓存 Model、订阅只读计数值与 View 的用户输入事件。
        /// </summary>
        public SampleMvpStandardCounterPresenter(ISampleMvpStandardCounterView view)
        {
            _view = view;
            _model = this.GetModel<SampleMvpStandardCounterModel>();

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

        void OnIncreaseClicked() => _model.Increase();

        void OnDecreaseClicked() => _model.Decrease();

        void OnResetClicked() => _model.Reset();
    }
}
#endif

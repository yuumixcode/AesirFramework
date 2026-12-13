#if UNITY_EDITOR // 示例仅编辑器内参与编译（运行时程序集保证场景可挂载，#if 保证构建剔除）
namespace Runestone.AesirArchitecture.Samples.MvpStrict
{
    /// <summary>
    /// MVP-3 严格档示例 —— 计数器 Presenter 实现（Command 写 + Query 读）。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>严格档</b>：写入走 <c>ExecuteCommand</c>（Command 经 Model 写方法修改），
    ///     读取走 <c>ExecuteQuery</c>（替代 Model.Count.Value 直读）——Presenter 对 Model 的写/读均不直接接触。
    ///     </para>
    ///     <para>
    ///     双接口设计：业务接口 <see cref="ISampleMvpStrictCounterPresenter" /> 是 View 侧的持有类型
    ///     （只暴露生命周期入口）；框架角色接口 <see cref="Runestone.AesirArchitecture.IPresenter{T}" /> 提供 Command / Query 能力——
    ///     两者各司其职，与 MVC-3（Counter-Mvc-Strict）的双接口设计同构。
    ///     </para>
    ///     <para>
    ///     快捷/标准档推荐订阅可观察源完成刷新，本档刻意不跟随：订阅会让 Presenter 直接持有
    ///     Model 的可观察对象，破坏"读取经 Query"的 CQRS 严格契约。
    ///     </para>
    ///     <para>
    ///     对照：快捷档（Counter-Mvp-Quick）Presenter 直改可写 ObservableValue 并订阅刷新；
    ///     标准档（Counter-Mvp-Standard）写方法直调 + 订阅只读可观察源——与 MVC 三档分级一致，差异在 View 边界。
    ///     </para>
    ///     <para>数据流：View → Presenter → Command → Model → Query 拉取 → Presenter → View 刷新。</para>
    /// </remarks>
    /// <seealso cref="ISampleMvpStrictCounterPresenter" />
    /// <seealso cref="SampleMvpStrictCounterMainPanel" />
    public sealed class SampleMvpStrictCounterPresenter : ISampleMvpStrictCounterPresenter,
        IPresenter<SampleMvpStrictCounterContext>
    {
        /// <summary>
        /// 缓存的读值查询实例。Query 无内部状态（每次执行经 Context 重新取 Model），
        /// 实例可跨调用复用——<c>ExecuteQuery</c> 带实例重载不分配新实例，
        /// 每次按钮回调的"写后读"路径亦无查询分配。
        /// </summary>
        readonly GetCounterValueQuery _getCounterValueQuery = new GetCounterValueQuery();

        readonly ISampleMvpStrictCounterView _view;

        /// <summary>
        /// 创建 Presenter 并订阅 View 的用户输入事件。
        /// </summary>
        public SampleMvpStrictCounterPresenter(ISampleMvpStrictCounterView view)
        {
            _view = view;
            _view.IncreaseClicked += OnIncreaseClicked;
            _view.DecreaseClicked += OnDecreaseClicked;
            _view.ResetClicked += OnResetClicked;
        }

        /// <summary>
        /// 同步初始值到 View。
        /// </summary>
        public void SyncInitialValue()
        {
            _view.UpdateCount(this.ExecuteQuery(_getCounterValueQuery));
        }

        /// <summary>
        /// 注销所有事件订阅，释放 Presenter 持有的 View 引用。
        /// </summary>
        public void Dispose()
        {
            _view.IncreaseClicked -= OnIncreaseClicked;
            _view.DecreaseClicked -= OnDecreaseClicked;
            _view.ResetClicked -= OnResetClicked;
        }

        void OnIncreaseClicked()
        {
            this.ExecuteCommand<SampleMvpStrictIncreaseCommand>();
            _view.UpdateCount(this.ExecuteQuery(_getCounterValueQuery));
        }

        void OnDecreaseClicked()
        {
            this.ExecuteCommand<SampleMvpStrictDecreaseCommand>();
            _view.UpdateCount(this.ExecuteQuery(_getCounterValueQuery));
        }

        void OnResetClicked()
        {
            this.ExecuteCommand<SampleMvpStrictResetCommand>();
            _view.UpdateCount(this.ExecuteQuery(_getCounterValueQuery));
        }
    }
}
#endif

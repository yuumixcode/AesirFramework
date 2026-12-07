namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 表现层接口：可读 Model 与 Service，类型系统上拿不到命令执行入口与查询能力。
    /// </summary>
    /// <remarks>
    /// 接口层强制的只有「命令执行入口」——不继承 <see cref="ICanExecuteCommand" /> / <see cref="ICanExecuteQuery" />，
    /// View 只能观察 Model 变化（经 <c>IReadOnlyObservableValue&lt;T&gt;</c>）。
    /// <para>
    /// 「状态变更一律经 Controller / Presenter 发起」是<b>严格档</b>的编写约定，不是接口层强制：Model 若暴露公开写方法、
    /// Service 若暴露可变状态，View 在类型层面仍可直调。快捷档 / 标准档按各自档位约定放开（快捷档 View 兼 Controller 直写）。
    /// </para>
    /// </remarks>
    public interface IView : IContextHolder, ICanGetModel, ICanGetService { }

    /// <summary>
    /// 泛型表现层接口：经默认接口实现把 <see cref="IContextHolder.Context" /> 自动绑定到 <see cref="AbstractContext{T}.Instance" />，
    /// 无需手动注入。能力面仍由非泛型 <see cref="IView" /> 约束。
    /// </summary>
    public interface IView<T> : IView where T : AbstractContext<T>, new()
    {
        IContext IContextHolder.Context => AbstractContext<T>.Instance;
    }
}

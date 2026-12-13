namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 表现层控制器接口：读写 Model / Service，并持有命令与查询的执行入口。MVC 的入口角色。
    /// </summary>
    public interface IController : IContextHolder, ICanGetModel, ICanGetService, ICanExecuteCommand,
        ICanExecuteQuery { }

    /// <summary>
    /// 泛型控制器接口：经默认接口实现把 <see cref="IContextHolder.Context" /> 绑定到 <see cref="AbstractContext{T}.Instance" />，机制同
    /// <see cref="IView{T}" />。
    /// </summary>
    public interface IController<T> : IController where T : AbstractContext<T>, new()
    {
        IContext IContextHolder.Context => AbstractContext<T>.Instance;
    }
}

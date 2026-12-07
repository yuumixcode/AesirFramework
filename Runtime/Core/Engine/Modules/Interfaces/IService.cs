namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 服务层接口：跨模块协调，可读写 Model、调用其他 Service，但不含 Command / Query 执行入口
    /// （执行入口应由 Controller / Presenter 触发）。
    /// </summary>
    public interface IService : IContextHolder, ICanSetContext, ICanGetModel, ICanGetService,
        ICanInitialize { }
}

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 查询接口：只读、返回结果、无副作用（写操作见 <see cref="ICommand" />）。
    /// </summary>
    public interface IQuery<TResult> : IContextHolder, ICanSetContext, ICanGetModel, ICanGetService,
        ICanExecuteQuery
    {
        TResult Execute();
    }
}

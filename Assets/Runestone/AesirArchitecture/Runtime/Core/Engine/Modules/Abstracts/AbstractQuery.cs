using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 查询基类：只读操作，返回结果且不修改任何 Model 状态（写操作见 <see cref="AbstractCommand" />）。
    /// </summary>
    /// <remarks>
    /// 子类只实现 <see cref="OnExecute" />，不要直接实现 <see cref="IQuery{TResult}.Execute" />——后者已由基类委派过来。
    /// </remarks>
    [Serializable]
    public abstract class AbstractQuery<TResult> : IQuery<TResult>
    {
        IContext _context;
        IContext IContextHolder.Context => _context;
        void ICanSetContext.SetContext(IContext context) => _context = context;
        TResult IQuery<TResult>.Execute() => OnExecute();

        protected abstract TResult OnExecute();
    }
}

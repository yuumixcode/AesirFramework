using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 命令基类：只写操作，修改 Model 状态且无返回值（只读见 <see cref="AbstractQuery{TResult}" />）。
    /// </summary>
    /// <remarks>
    /// 子类只实现 <see cref="OnExecute" />，不要直接实现 <see cref="ICommand.Execute" />——后者已由基类委派过来。
    /// </remarks>
    [Serializable]
    public abstract class AbstractCommand : ICommand
    {
        IContext _context;
        IContext IContextHolder.Context => _context;
        void ICanSetContext.SetContext(IContext context) => _context = context;
        void ICommand.Execute() => OnExecute();

        protected abstract void OnExecute();
    }
}

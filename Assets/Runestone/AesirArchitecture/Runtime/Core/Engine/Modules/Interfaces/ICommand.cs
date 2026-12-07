namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 同步命令接口：只写、无返回值（只读见 <see cref="IQuery{TResult}" />）。
    /// </summary>
    public interface ICommand : IContextHolder, ICanSetContext, ICanGetModel, ICanGetService,
        ICanExecuteCommand
    {
        /// <remarks>
        /// 执行前由 <c>CapabilityExtensions.ExecuteCommand</c> 自动注入上下文。实现者不要手动调用，统一经能力扩展方法触发——
        /// 手调会绕过注入，命令内部的 <c>GetModel</c> / <c>GetService</c> 拿到空上下文。
        /// </remarks>
        void Execute();
    }
}

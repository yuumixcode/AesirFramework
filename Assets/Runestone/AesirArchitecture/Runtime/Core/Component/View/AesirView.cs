namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// View 基类：只读访问上下文，并自动获得 Odin 序列化能力。
    /// </summary>
    /// <remarks>
    /// 上下文经 <see cref="IView{T}" /> 的 DIM 自动绑定到 <see cref="AbstractContext{T}.Instance" />，无需手动引用。
    /// </remarks>
    public abstract class AesirView<T> : AesirMonoBehaviour, IView<T> where T : AbstractContext<T>, new() { }
}

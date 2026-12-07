namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// View + Controller 双角色基类：只读访问 + 命令 / 查询执行。MVC 快捷档的主力基类。
    /// </summary>
    /// <remarks>
    /// 上下文经 <see cref="IController{T}" /> 的 DIM 绑定到 <see cref="AbstractContext{T}.Instance" />。View 角色刻意保持非泛型
    /// （<see cref="IView" /> 没有泛型 DIM 接口），由 IController&lt;T&gt; 单独供给绑定，避免双 DIM 冲突。
    /// </remarks>
    public abstract class AesirViewController<T> : AesirMonoBehaviour, IView, IController<T>
        where T : AbstractContext<T>, new() { }
}

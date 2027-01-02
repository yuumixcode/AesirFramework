using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 模块上下文接口：模块获取与释放。默认实现为 <see cref="AbstractContext{T}" />。
    /// </summary>
    /// <remarks>
    /// 注册由具体 Context 派生类在 <c>Configure()</c> 中完成（<see cref="AbstractContext{T}" /> 的 protected 注册方法），
    /// 不通过本接口暴露——避免外部在初始化完成后替换已注册模块，导致缓存的 Model 与既有订阅指向旧实例。
    /// <para>
    /// <see cref="GetModel{T}" /> / <see cref="GetService{T}" /> 在未注册时抛 <see cref="InvalidOperationException" />
    /// 而非返回 null——把"忘记注册"暴露在调用点，而不是让它变成下游的空引用。
    /// </para>
    /// </remarks>
    public interface IContext : IDisposable
    {
        bool Initialized { get; }

        /// <exception cref="InvalidOperationException">目标 Model 未注册时抛出，异常消息中含应在 <c>Configure()</c> 调用的 <c>RegisterModel&lt;T&gt;()</c>。</exception>
        T GetModel<T>() where T : class, IModel;

        /// <exception cref="InvalidOperationException">目标 Service 未注册时抛出，异常消息中含应在 <c>Configure()</c> 调用的 <c>RegisterService&lt;T&gt;()</c>。</exception>
        T GetService<T>() where T : class, IService;
    }
}

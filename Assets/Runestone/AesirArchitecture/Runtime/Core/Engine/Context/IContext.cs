using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 模块上下文接口：模块注册与获取。默认实现为 <see cref="AbstractContext{T}" />。
    /// </summary>
    /// <remarks>
    /// <see cref="GetModel{T}" /> / <see cref="GetService{T}" /> 在未注册时抛 <see cref="InvalidOperationException" />
    /// 而非返回 null——把"忘记注册"暴露在调用点，而不是让它变成下游的空引用。
    /// </remarks>
    public interface IContext : IDisposable
    {
        bool Initialized { get; }

        void RegisterModel<T>(T model) where T : class, IModel;

        void RegisterService<T>(T service) where T : class, IService;

        /// <exception cref="InvalidOperationException">目标 Model 未注册时抛出，异常消息中含应调用的 <c>RegisterModel&lt;T&gt;()</c>。</exception>
        T GetModel<T>() where T : class, IModel;

        /// <exception cref="InvalidOperationException">目标 Service 未注册时抛出，异常消息中含应调用的 <c>RegisterService&lt;T&gt;()</c>。</exception>
        T GetService<T>() where T : class, IService;
    }
}

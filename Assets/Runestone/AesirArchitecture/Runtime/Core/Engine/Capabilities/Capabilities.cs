using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 上下文持有者接口。所有需要访问上下文的角色类型（<see cref="IModel" />、<see cref="IService" />、
    /// View、Controller、Presenter、Command 与 Query）均继承此接口。
    /// </summary>
    public interface IContextHolder
    {
        /// <summary>
        /// 持有的模块上下文，由 <see cref="ICanSetContext.SetContext" /> 在注册阶段注入，角色类型无需手动管理其生命周期。
        /// </summary>
        IContext Context { get; }
    }

    /// <summary>
    /// 可设置上下文引用接口。
    /// </summary>
    /// <remarks>
    /// 注册模块时由 <c>AbstractContext&lt;T&gt;</c> 自动调用 <see cref="SetContext(IContext)" /> 注入自身引用，
    /// 因此子类无需也不应手动调用。注入逻辑收口在注册流程内，保证模块进入业务逻辑前必已持有有效上下文。
    /// </remarks>
    public interface ICanSetContext
    {
        void SetContext(IContext context);
    }

    /// <summary>
    /// 可初始化接口，由 <see cref="IModel" /> 和 <see cref="IService" /> 继承。
    /// </summary>
    /// <remarks>
    /// 初始化分两阶段：先由 Context 调用 <c>Configure()</c> 完成全部注册（此时模块尚未初始化），
    /// 再按注册顺序先初始化全部 Model、后初始化全部 Service。两阶段设计确保模块初始化时其依赖已全部注册完毕，
    /// 因此可在 <see cref="Initialize()" /> 中安全获取对端模块——但模块之间不应在初始化阶段产生循环依赖。
    /// </remarks>
    public interface ICanInitialize : IDisposable
    {
        bool Initialized { get; }

        /// <summary>
        /// 初始化。调用时机与顺序由 Context 控制，模块不应自行调用。
        /// </summary>
        void Initialize();
    }

    /// <summary>
    /// 获取 Model 的能力接口
    /// </summary>
    /// <remarks>
    /// 标记接口——<c>GetModel</c> 能力由 <see cref="CapabilityExtensions.GetModel{T}(ICanGetModel)" /> 扩展方法提供，
    /// 仅声明此接口的类型可调用（编译期访问控制）。
    /// </remarks>
    public interface ICanGetModel : IContextHolder { }

    /// <summary>
    /// 获取 Service 的能力接口
    /// </summary>
    /// <remarks>
    /// 标记接口——<c>GetService</c> 能力由 <see cref="CapabilityExtensions.GetService{T}(ICanGetService)" /> 扩展方法提供，
    /// 仅声明此接口的类型可调用（编译期访问控制）。
    /// </remarks>
    public interface ICanGetService : IContextHolder { }

    /// <summary>
    /// 执行命令的能力接口
    /// </summary>
    /// <remarks>
    /// 标记接口——<c>ExecuteCommand</c> 能力由 <see cref="CapabilityExtensions.ExecuteCommand{T}(ICanExecuteCommand, T)" />
    /// 扩展方法提供，
    /// 仅声明此接口的类型可调用（编译期访问控制）。
    /// </remarks>
    public interface ICanExecuteCommand : IContextHolder { }

    /// <summary>
    /// 执行查询的能力接口
    /// </summary>
    /// <remarks>
    /// 标记接口——<c>ExecuteQuery</c> 能力由
    /// <see cref="CapabilityExtensions.ExecuteQuery{TResult}(ICanExecuteQuery, IQuery{TResult})" /> 扩展方法提供，
    /// 仅声明此接口的类型可调用（编译期访问控制）。
    /// </remarks>
    public interface ICanExecuteQuery : IContextHolder { }
}

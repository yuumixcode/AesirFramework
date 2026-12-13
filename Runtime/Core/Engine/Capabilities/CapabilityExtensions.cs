namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 能力扩展方法集合。
    /// </summary>
    /// <remarks>
    /// 角色类型（Model、Service、Command、Query 等）通过组合细粒度能力接口
    /// （<see cref="ICanGetModel" />、<see cref="ICanGetService" />、<see cref="ICanExecuteCommand" />、
    /// <see cref="ICanExecuteQuery" />）声明自己可执行的操作，而非继承庞大的基类获得全部权限。
    /// <para>
    /// 扩展方法以接口约束（<c>where T : ICanXxx</c>）把访问控制前置到编译期。
    /// <c>ExecuteCommand</c> / <c>ExecuteQuery</c> 在执行前统一经 <see cref="ICanSetContext.SetContext" />
    /// 注入当前上下文，使命令与查询在 <c>Execute</c> 内部具备 <c>GetModel</c> / <c>GetService</c> 能力。
    /// </para>
    /// </remarks>
    public static class CapabilityExtensions
    {
        /// <summary>
        /// 获取已注册的 Model。
        /// </summary>
        /// <typeparam name="T">要获取的 Model 类型，必须实现 <see cref="IModel" /></typeparam>
        /// <returns>已注册的 Model 实例</returns>
        /// <exception cref="System.InvalidOperationException">未注册时由 <see cref="IContext.GetModel{T}" /> 抛出。</exception>
        public static T GetModel<T>(this ICanGetModel self) where T : class, IModel =>
            self.Context.GetModel<T>();

        /// <summary>
        /// 获取已注册的 Service。
        /// </summary>
        /// <typeparam name="T">要获取的 Service 类型，必须实现 <see cref="IService" /></typeparam>
        /// <returns>已注册的 Service 实例</returns>
        /// <exception cref="System.InvalidOperationException">未注册时由 <see cref="IContext.GetService{T}" /> 抛出。</exception>
        public static T GetService<T>(this ICanGetService self) where T : class, IService =>
            self.Context.GetService<T>();

        /// <typeparam name="T">命令类型，必须实现 <see cref="ICommand" /></typeparam>
        public static void ExecuteCommand<T>(this ICanExecuteCommand self, T command) where T : ICommand
        {
            command.SetContext(self.Context);
            command.Execute();
        }

        /// <typeparam name="T">命令类型，必须实现 <see cref="ICommand" /> 并有无参构造函数</typeparam>
        public static void ExecuteCommand<T>(this ICanExecuteCommand self) where T : ICommand, new()
        {
            var command = new T();
            command.SetContext(self.Context);
            command.Execute();
        }

        public static TResult ExecuteQuery<TResult>(this ICanExecuteQuery self, IQuery<TResult> query)
        {
            query.SetContext(self.Context);
            return query.Execute();
        }

        /// <typeparam name="TQuery">查询类型，必须实现 <see cref="IQuery{TResult}" /> 并有无参构造函数</typeparam>
        public static TResult ExecuteQuery<TQuery, TResult>(this ICanExecuteQuery self)
            where TQuery : IQuery<TResult>, new()
        {
            var query = new TQuery();
            query.SetContext(self.Context);
            return query.Execute();
        }
    }
}

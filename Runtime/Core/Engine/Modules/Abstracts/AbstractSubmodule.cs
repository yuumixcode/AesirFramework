using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 子模块基类：持有上下文引用，生命周期由 <see cref="OnInitialize" /> / <see cref="OnDispose" /> 控制。
    /// Model 与 Service 的公共逻辑统一在此实现。
    /// </summary>
    /// <remarks>
    /// 上下文经显式接口实现 <see cref="ICanSetContext.SetContext" /> 注入，供子类经能力扩展方法访问其他模块。
    /// </remarks>
    [Serializable]
    public abstract class AbstractSubmodule : IContextHolder, ICanSetContext, ICanInitialize
    {
        IContext _context;

        bool _disposed;

        public bool Initialized { get; private set; }

        /// <summary>
        /// 是否已进入过释放流程。即使 <see cref="OnDispose" /> 抛异常也保持置位——释放失败不等于"可再次释放"，
        /// 故 <see cref="Initialized" /> 转为 <c>false</c> 而本属性为 <c>true</c>。
        /// </summary>
        public bool Disposed => _disposed;

        /// <summary>
        /// 释放失败时写入异常 <see cref="System.Exception.Data" /> 的键名（值为失败对象的类型名），
        /// 让持有重抛异常的一方不必翻日志就能定位是哪个模块释放失败。
        /// </summary>
        public const string DisposeFailureModuleKey = "AesirArchitecture.DisposeFailureModule";

        void ICanInitialize.Initialize()
        {
            OnInitialize();
            Initialized = true;
        }

        /// <summary>
        /// 释放资源。幂等——重复调用直接早退，<see cref="OnDispose" /> 只执行一次。
        /// </summary>
        /// <remarks>
        /// 收尾放在 <c>finally</c>：<see cref="OnDispose" /> 抛出时上下文引用照旧断开、<see cref="Initialized" />
        /// 照旧重置，避免"已标记释放却仍持有 Context 图"的孤儿模块；<c>_disposed</c> 保持置位以维持幂等。
        /// </remarks>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            try
            {
                OnDispose();
            }
            catch (Exception e)
            {
                // 失败也要可诊断：异常对象上标记失败类型名，原样重抛（不改变异常类型与堆栈）
                e.Data[DisposeFailureModuleKey] = GetType().Name;
                throw;
            }
            finally
            {
                // 收尾不变量：OnDispose 抛异常也断开上下文引用并重置初始化状态，
                // 避免"已标记释放却仍持有 Context 图"的孤儿模块；_disposed 保持 true 保幂等。
                _context = null;
                Initialized = false;
            }
        }

        void ICanSetContext.SetContext(IContext context) => _context = context;

        IContext IContextHolder.Context => _context;

        protected virtual void OnInitialize() { }

        protected virtual void OnDispose() { }
    }
}

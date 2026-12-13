using System;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 子模块释放路径的回归守护（2026-12-06 审查 A3）：
    /// 子模块释放收尾（断开上下文引用、重置初始化状态）在异常路径也执行，且 <c>_disposed</c> 前置保证幂等。
    /// </summary>
    /// <remarks>
    ///     <para>纯 C# 逻辑，EditMode 即可运行。</para>
    /// </remarks>
    /// <seealso cref="AbstractSubmodule.Dispose" />
    public class ContextLifecycleBoundaryTests
    {
        [SetUp]
        public void SetUp()
        {
            ResetStaticsAssistant.ResetForTests();
            SecondThrowingModel.DisposeAttempts = 0;
        }

        /// <summary>
        /// A3：子模块 OnDispose 抛异常，上下文引用仍断开、初始化状态仍重置。
        /// </summary>
        [Test]
        public void Submodule_Dispose_OnDisposeThrows_DetachesContextAndResetsState()
        {
            var context = new ThrowingDisposeContext();
            context.Initialize();
            var model = context.GetModel<SecondThrowingModel>();

            Assert.Throws<InvalidOperationException>(() => model.Dispose());

            Assert.IsNull(((IContextHolder)model).Context, "异常路径也必须断开上下文引用（旧实现下残留持有 Context 图）");
            Assert.IsFalse(model.Initialized, "异常路径也必须重置初始化状态");
            AesirArchitectureDebug.LogTestInfo("A3 子模块收尾: 异常路径断开引用并重置状态");
        }

        /// <summary>
        /// A3：OnDispose 抛过异常的子模块再次 Dispose 时幂等早退，不二次执行释放逻辑。
        /// </summary>
        [Test]
        public void Submodule_Dispose_RetryAfterThrowingDispose_DoesNotRerunOnDispose()
        {
            var context = new ThrowingDisposeContext();
            context.Initialize();
            var model = context.GetModel<SecondThrowingModel>();
            Assert.Throws<InvalidOperationException>(() => model.Dispose(), "前置：首次释放已执行并抛出");

            Assert.DoesNotThrow(() => model.Dispose());

            Assert.AreEqual(1, SecondThrowingModel.DisposeAttempts, "OnDispose 只执行一次（_disposed 前置保幂等）");
            AesirArchitectureDebug.LogTestInfo("A3 子模块幂等: 释放失败后重试不二次执行 OnDispose");
        }

        // ──────────────────────────── 测试用具 ────────────────────────────

        /// <summary>带执行计数，用于子模块幂等与异常收尾断言。</summary>
        class SecondThrowingModel : AbstractModel
        {
            public static int DisposeAttempts;

            protected override void OnDispose()
            {
                DisposeAttempts++;
                throw new InvalidOperationException("第二个释放异常");
            }
        }

        [InternalContext]
        class ThrowingDisposeContext : AbstractContext<ThrowingDisposeContext>
        {
            protected override void Configure() => RegisterModel(new SecondThrowingModel());
        }
    }
}

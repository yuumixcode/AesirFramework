using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// Context 与子模块生命周期边界路径的回归守护（2026-12-06 审查 A1 / A3）：
    /// 初始化期跨容器注册收敛、释放链异常隔离、子模块释放幂等与异常路径收尾。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     A1：Service 的 <c>OnInitialize</c> 中注册的 Model 落在已关闭的 Model 补齐循环之外——
    ///     外层跨容器收敛循环保证其在 <c>Initialize()</c> 返回前完成初始化，而非永不初始化。
    ///     </para>
    ///     <para>
    ///     A3：任一模块的 <c>OnDispose</c> 抛出不得中断其余模块的释放，首个异常在遍历全部模块后重抛（fail-fast）；
    ///     子模块释放收尾（断开上下文引用、重置初始化状态）在异常路径也执行，且 <c>_disposed</c> 前置保证幂等。
    ///     </para>
    ///     <para>纯 C# 逻辑，EditMode 即可运行。</para>
    /// </remarks>
    /// <seealso cref="AbstractContext{T}.Initialize" />
    /// <seealso cref="AbstractContext{T}.Dispose" />
    public class ContextLifecycleBoundaryTests
    {
        static readonly List<string> Log = new List<string>();

        [SetUp]
        public void SetUp()
        {
            ResetStaticsAssistant.ResetForTests();
            Log.Clear();
            SecondThrowingModel.DisposeAttempts = 0;
        }

        /// <summary>
        /// A1：Service 的 OnInitialize 中注册 Model，该 Model 在 Initialize 返回前完成初始化。
        /// </summary>
        [Test]
        public void Context_Initialize_ServiceRegistersModel_InitializedBeforeReturn()
        {
            var context = new ServiceRegisteringContext();
            context.Initialize();

            Assert.AreEqual("S0.Init,M1.Init", string.Join(",", Log),
                "Service 先初始化，其注册的 Model 由外层收敛循环下一轮补齐");
            Assert.IsTrue(context.GetModel<LateModel>().Initialized,
                "Service 阶段注册的 Model 必须在 Initialize 返回前已初始化（旧实现下永不初始化）");
            AesirArchitectureDebug.LogTestInfo("A1 跨容器收敛: Service 阶段注册的 Model 同次调用内初始化");
        }

        /// <summary>
        /// A1：多层跨容器注册（Service→Model→Service）全部收敛，无遗漏、无重复初始化。
        /// </summary>
        [Test]
        public void Context_Initialize_CrossContainerChain_AllConverge()
        {
            var context = new ChainContext();
            context.Initialize();

            Assert.AreEqual("S0.Init,M1.Init,S2.Init", string.Join(",", Log),
                "多层跨容器注册按依赖顺序补齐，各模块只初始化一次");
            Assert.IsTrue(context.GetModel<ChainModel>().Initialized, "链中 Model 已初始化");
            Assert.IsTrue(context.GetService<ChainService2>().Initialized, "链中末端 Service 已初始化");
            AesirArchitectureDebug.LogTestInfo("A1 跨容器收敛: 多层链全部初始化");
        }

        /// <summary>
        /// A3：释放链中模块抛异常，兄弟模块仍被释放，重抛首个异常，收尾不变量执行。
        /// </summary>
        /// <remarks>
        /// 注册序 GoodModel → SecondThrowing → FirstThrowing → GoodService；释放逆序为
        /// GoodService → FirstThrowing（抛"首个"）→ SecondThrowing（抛"第二个"）→ GoodModel。
        /// 隔离后首个异常（FirstThrowing 的）被重抛，GoodModel 与 GoodService 仍完成释放。
        /// </remarks>
        [Test]
        public void Context_Dispose_ModuleThrows_SiblingsDisposedAndFirstExceptionRethrown()
        {
            var context = new ThrowingDisposeContext();
            context.Initialize();
            Log.Clear();

            // 释放失败按模块逐个记录为错误日志（含失败模块类型名），日志期望须先于日志产生登记。
            // 释放序为注册的逆序：FirstThrowingModel 先于 SecondThrowingModel 释放，故期望顺序一致。
            LogAssert.Expect(LogType.Error, new Regex("释放 Model \\[FirstThrowingModel\\] 失败"));
            LogAssert.Expect(LogType.Error, new Regex("释放 Model \\[SecondThrowingModel\\] 失败"));

            var ex = Assert.Throws<InvalidOperationException>(() => context.Dispose(),
                "释放链异常必须向上传播（fail-fast，不吞异常）");
            StringAssert.Contains("首个", ex.Message, "应重抛遍历中遇到的第一个异常（逆序释放先碰到 FirstThrowing）");

            Assert.AreEqual("S1.Dispose,M1.Dispose", string.Join(",", Log),
                "抛异常模块的兄弟（Service 与其余 Model）必须仍被释放");
            Assert.IsFalse(context.Initialized, "收尾不变量：Initialized 复位");
            AesirArchitectureDebug.LogTestInfo("A3 释放隔离: 兄弟模块仍释放，首个异常重抛");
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

        class LateModel : AbstractModel
        {
            protected override void OnInitialize() => Log.Add("M1.Init");
        }

        class ServiceRegisteringService : AbstractService
        {
            readonly ServiceRegisteringContext _context;
            public ServiceRegisteringService(ServiceRegisteringContext context) => _context = context;

            protected override void OnInitialize()
            {
                Log.Add("S0.Init");
                _context.RegisterModel(new LateModel());
            }
        }

        [InternalContext]
        class ServiceRegisteringContext : AbstractContext<ServiceRegisteringContext>
        {
            protected override void Configure() => RegisterService(new ServiceRegisteringService(this));
        }

        class ChainModel : AbstractModel
        {
            readonly ChainContext _context;
            public ChainModel(ChainContext context) => _context = context;

            protected override void OnInitialize()
            {
                Log.Add("M1.Init");
                _context.RegisterService(new ChainService2());
            }
        }

        class ChainService : AbstractService
        {
            readonly ChainContext _context;
            public ChainService(ChainContext context) => _context = context;

            protected override void OnInitialize()
            {
                Log.Add("S0.Init");
                _context.RegisterModel(new ChainModel(_context));
            }
        }

        class ChainService2 : AbstractService
        {
            protected override void OnInitialize() => Log.Add("S2.Init");
        }

        [InternalContext]
        class ChainContext : AbstractContext<ChainContext>
        {
            protected override void Configure() => RegisterService(new ChainService(this));
        }

        class GoodModel : AbstractModel
        {
            protected override void OnDispose() => Log.Add("M1.Dispose");
        }

        class GoodService : AbstractService
        {
            protected override void OnDispose() => Log.Add("S1.Dispose");
        }

        /// <summary>注册序靠后、逆序释放时先碰到，其异常应被作为"首个"重抛。</summary>
        class FirstThrowingModel : AbstractModel
        {
            protected override void OnDispose() => throw new InvalidOperationException("首个释放异常");
        }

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
            protected override void Configure()
            {
                RegisterModel(new GoodModel());
                RegisterModel(new SecondThrowingModel());
                RegisterModel(new FirstThrowingModel());
                RegisterService(new GoodService());
            }
        }
    }
}
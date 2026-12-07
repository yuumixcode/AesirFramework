using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 验证释放链的异常隔离（审查 A3）：
    /// 单个模块的 <c>OnDispose</c> 抛出异常，不得中断其余模块的释放；
    /// 失败模块自身仍须进入"已释放"状态（上下文引用断开、初始化状态复位）；
    /// 失败必须被记录为可诊断错误（错误日志含模块类型名，异常对象携带模块类型名标记）。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>为什么必须断言"异常之后仍被遍历的兄弟"</b>：释放按注册的逆序进行，
    ///     <c>FirstModel → ThrowingMiddleModel → LastModel</c> 注册序对应
    ///     <c>LastModel → ThrowingMiddleModel → FirstModel</c> 释放序。
    ///     抛异常的模块排在中间时，<b>排在它之后的兄弟</b>（此处为 <c>FirstModel</c>）
    ///     才是"释放链未被截断"的真正证据——旧实现（所有模块共用一个 <c>try</c>）下
    ///     该兄弟永远不会被释放。只断言"异常之前的兄弟已释放"无法证伪实现。
    ///     </para>
    ///     <para>
    ///     <b>为什么同时断言日志与异常对象</b>：日志供人排查（错误级别，正式构建同样可见），
    ///     异常对象上的 <see cref="AbstractSubmodule.DisposeFailureModuleKey" /> 供程序化识别
    ///     是哪个模块失败（异常被原样重抛，类型与堆栈不变）。
    ///     </para>
    ///     <para>纯 C# 逻辑，EditMode 即可运行，无需 PlayMode。</para>
    /// </remarks>
    /// <seealso cref="AbstractContext{T}.Dispose" />
    /// <seealso cref="AbstractSubmodule.Dispose" />
    public class AbstractContextDisposeResilienceTests
    {
        /// <summary>各模块释放顺序记录，用于断言释放链未被异常截断。</summary>
        static readonly List<string> DisposeOrder = new List<string>();

        [SetUp]
        public void SetUp()
        {
            // EditMode 测试同一域内重复运行不触发域重载，需手动重置静态单例
            ResetStaticsAssistant.ResetForTests();
            DisposeOrder.Clear();
            FirstModel.DisposeCount = 0;
            ThrowingMiddleModel.DisposeCount = 0;
            LastModel.DisposeCount = 0;
            ThrowingService.DisposeCount = 0;
            PlainService.DisposeCount = 0;
            PlainModel.DisposeCount = 0;
        }

        /// <summary>
        /// 核心用例：3 个模块，中间的那个 <c>OnDispose</c> 抛异常 →
        /// 两个兄弟模块（含排在异常之后的）仍被释放、异常模块自身状态自洽、失败被记录为可诊断错误。
        /// </summary>
        [Test]
        public void Context_Dispose_MiddleModuleThrows_SiblingsStillDisposedAndFailureDiagnosable()
        {
            var context = new DisposeResilienceContext();
            context.Initialize();

            var first = context.GetModel<FirstModel>();
            var middle = context.GetModel<ThrowingMiddleModel>();
            var last = context.GetModel<LastModel>();

            // 失败必须被记录为可诊断错误：错误日志含失败模块的类型名
            // （LogAssert 期望须在日志产生前登记，否则 Unity Test Framework 判为意外日志导致用例失败）
            LogAssert.Expect(LogType.Error, new Regex("释放 Model \\[ThrowingMiddleModel\\] 失败"));

            var ex = Assert.Throws<InvalidOperationException>(() => context.Dispose(),
                "释放链异常必须向上传播（fail-fast，不静默吞）");

            // ── 兄弟模块仍被释放 ──
            Assert.IsTrue(first.Disposed, "排在异常模块之后的兄弟必须仍被释放（旧实现下永远不会被释放）");
            Assert.IsTrue(last.Disposed, "排在异常模块之前的兄弟必须仍被释放");
            Assert.AreEqual(1, FirstModel.DisposeCount, "异常之后的兄弟的 OnDispose 必须恰好执行 1 次");
            Assert.AreEqual(1, LastModel.DisposeCount, "异常之前的兄弟的 OnDispose 必须恰好执行 1 次");

            // ── 异常模块自身状态自洽 ──
            Assert.IsTrue(middle.Disposed, "抛异常的模块自身也必须进入已释放状态");
            Assert.IsNull(((IContextHolder)middle).Context, "异常路径也必须断开上下文引用");
            Assert.IsFalse(middle.Initialized, "异常路径也必须重置初始化状态");
            Assert.AreEqual(1, ThrowingMiddleModel.DisposeCount, "失败模块的 OnDispose 只执行一次（幂等）");

            // ── 释放顺序：逆序遍历，异常之后仍有模块被释放 ──
            Assert.AreEqual("LastModel.Dispose,ThrowingMiddleModel.Dispose,FirstModel.Dispose",
                string.Join(",", DisposeOrder),
                "释放顺序应为注册的逆序，且异常不得截断后续遍历");

            // ── 失败可诊断：异常对象携带失败模块的类型名 ──
            Assert.IsTrue(ex.Data.Contains(AbstractSubmodule.DisposeFailureModuleKey),
                "重抛的异常应携带失败模块标记，供调用方程序化识别失败来源");
            Assert.AreEqual("ThrowingMiddleModel", ex.Data[AbstractSubmodule.DisposeFailureModuleKey],
                "异常上的失败模块标记应为失败模块的类型名");

            // ── 收尾不变量 ──
            Assert.IsFalse(context.Initialized, "收尾不变量：Context 的 Initialized 必须复位");
            Assert.Throws<InvalidOperationException>(() => context.GetModel<FirstModel>(),
                "收尾不变量：异常路径下容器也必须被清空（Get 应报未注册）");
        }

        /// <summary>
        /// Service 释放失败同样不得阻断 Model 的释放：Service 循环在旧实现下抛异常会连带跳过整个 Model 循环。
        /// </summary>
        [Test]
        public void Context_Dispose_ThrowingService_DoesNotBlockModelRelease()
        {
            var context = new ThrowingServiceContext();
            context.Initialize();

            var model = context.GetModel<PlainModel>();
            var service = context.GetService<PlainService>();

            LogAssert.Expect(LogType.Error, new Regex("释放 Service \\[ThrowingService\\] 失败"));

            Assert.Throws<InvalidOperationException>(() => context.Dispose(),
                "Service 释放失败必须向上传播");

            Assert.IsTrue(model.Disposed, "Service 释放失败不得阻断 Model 的释放");
            Assert.AreEqual(1, PlainModel.DisposeCount, "Model 的 OnDispose 必须执行 1 次");
            Assert.IsTrue(service.Disposed, "正常 Service 仍须完成释放");
            Assert.AreEqual(1, ThrowingService.DisposeCount, "失败 Service 的 OnDispose 只执行一次");
        }

        /// <summary>
        /// 直接释放单个模块（不经 Context）时，失败同样必须可诊断：异常对象携带模块类型名标记。
        /// </summary>
        [Test]
        public void Submodule_Dispose_Throws_ExceptionCarriesModuleTypeName()
        {
            var context = new DisposeResilienceContext();
            context.Initialize();
            var middle = context.GetModel<ThrowingMiddleModel>();

            var ex = Assert.Throws<InvalidOperationException>(() => middle.Dispose());

            Assert.AreEqual("ThrowingMiddleModel", ex.Data[AbstractSubmodule.DisposeFailureModuleKey],
                "直接释放失败时异常对象也应携带模块类型名标记");
            Assert.IsTrue(middle.Disposed, "失败模块自身仍须进入已释放状态");
        }

        // ──────────────────────────── 测试用具 ────────────────────────────

        /// <summary>注册序第一个——释放序最后一个（排在抛异常模块之后，关键兄弟）。</summary>
        class FirstModel : AbstractModel
        {
            public static int DisposeCount;

            protected override void OnDispose()
            {
                DisposeCount++;
                DisposeOrder.Add("FirstModel.Dispose");
            }
        }

        /// <summary>释放时抛异常的中间模块。</summary>
        class ThrowingMiddleModel : AbstractModel
        {
            public static int DisposeCount;

            protected override void OnDispose()
            {
                DisposeCount++;
                DisposeOrder.Add("ThrowingMiddleModel.Dispose");
                throw new InvalidOperationException("模拟中间模块释放失败");
            }
        }

        /// <summary>注册序最后一个——释放序第一个（排在抛异常模块之前）。</summary>
        class LastModel : AbstractModel
        {
            public static int DisposeCount;

            protected override void OnDispose()
            {
                DisposeCount++;
                DisposeOrder.Add("LastModel.Dispose");
            }
        }

        class PlainModel : AbstractModel
        {
            public static int DisposeCount;

            protected override void OnDispose() => DisposeCount++;
        }

        class PlainService : AbstractService
        {
            public static int DisposeCount;

            protected override void OnDispose() => DisposeCount++;
        }

        class ThrowingService : AbstractService
        {
            public static int DisposeCount;

            protected override void OnDispose()
            {
                DisposeCount++;
                throw new InvalidOperationException("模拟 Service 释放失败");
            }
        }

        [InternalContext]
        class DisposeResilienceContext : AbstractContext<DisposeResilienceContext>
        {
            protected override void Configure()
            {
                RegisterModel(new FirstModel());
                RegisterModel(new ThrowingMiddleModel());
                RegisterModel(new LastModel());
            }
        }

        [InternalContext]
        class ThrowingServiceContext : AbstractContext<ThrowingServiceContext>
        {
            protected override void Configure()
            {
                RegisterService(new ThrowingService());
                RegisterService(new PlainService());
                RegisterModel(new PlainModel());
            }
        }
    }
}

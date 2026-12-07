using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 泛型类的静态字段重置入口（非泛型类不要用，直接在类内声明 RIOLM 即可）。
    /// </summary>
    /// <remarks>
    /// 泛型类中的 <c>[RuntimeInitializeOnLoadMethod]</c> 会被 Unity 静默跳过（不执行也不报错，2022.3 实测），
    /// 无法在自身内部声明域重载重置入口，只能由本类这个非泛型的中心位置代为注册回调。
    /// </remarks>
    public static class ResetStaticsAssistant
    {
        static readonly List<Action> ResetStaticsCallbacks = new List<Action>();

        /// <summary>
        /// 注册域加载时执行的重置回调，应在静态构造函数中调用一次。
        /// </summary>
        /// <remarks>
        /// 回调内部禁止再调 <see cref="Register" />——遍历中增删列表会抛
        /// <c>InvalidOperationException: Collection was modified</c>。当前全部注册都在静态构造函数里一次性完成。
        /// </remarks>
        public static void Register(Action callback)
        {
            ResetStaticsCallbacks.Add(callback);
        }

        // 由 RIOLM 在 SubsystemRegistration 阶段自动触发。
        // 逐回调 try/catch 隔离异常：回调多半是泛型单例的释放，Disable Domain Reload 下 OnDispose 访问到已被上一局
        // 销毁的 MonoBehaviour 只会影响它自己，不中断遍历——否则一处失败会让后续静态单例全部残留上一局状态。
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStaticsAll()
        {
            foreach (var callback in ResetStaticsCallbacks)
            {
                if (callback == null)
                {
                    continue;
                }

                try
                {
                    callback.Invoke();
                }
                catch (Exception exception)
                {
                    AesirArchitectureDebug.LogWarning(
                        $"[ResetStatics] 静态重置回调 {callback.Method.DeclaringType?.FullName}.{callback.Method.Name} 执行失败，" +
                        $"已跳过该回调并继续重置其余静态状态：{exception}");
                }
            }
        }

        /// <summary>
        /// 手动重置全部静态单例，仅供单元测试在 <c>SetUp</c> 中调用。
        /// </summary>
        /// <remarks>
        /// EditMode 测试在同一域内重复运行不触发域重载，静态单例（如 <c>AbstractContext&lt;T&gt;._instance</c>）
        /// 会跨用例残留，导致依赖"首次访问创建"的用例失败。
        /// </remarks>
        [Conditional("UNITY_INCLUDE_TESTS")]
        public static void ResetForTests()
        {
            ResetStaticsAll();
        }
    }
}

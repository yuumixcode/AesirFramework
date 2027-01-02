using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 游戏级生命周期阶段，对应 PlayerLoop 子系统插入点（注入实现见 <see cref="AesirPlayerLoop.EnsureInjected" />）
    /// </summary>
    public enum AesirLifecyclePhase
    {
        /// <summary>
        /// 逻辑帧开始：在 PlayerLoop.Update 之前执行，架构优先运算
        /// </summary>
        BeforeUpdate = 0,

        /// <summary>
        /// 逻辑帧结束：在 PlayerLoop.PostLateUpdate 之后执行，读取当前帧所有状态
        /// </summary>
        AfterUpdate = 1
    }

    /// <summary>
    /// 基于 PlayerLoop 的生命周期钩子系统，无需 MonoBehaviour 即可接入游戏级帧回调。
    /// <para>
    /// 通过 <see cref="Register" /> 注册回调，order 越小越先执行；系统自动在域加载时注入 PlayerLoop。
    /// </para>
    /// <para>
    /// <b>注入自愈</b>：PlayerLoop 注入可能被第三方 SDK 用其缓存的副本调用 <c>PlayerLoop.SetPlayerLoop</c> 覆盖，
    /// 导致钩子静默失效。框架通过 <see cref="EnsureInjected" /> 自愈：域加载时与每次 <see cref="Register" /> 时
    /// 检测并补插缺失的注入点（注册即自愈，检测每帧至多一次）；用户也可手动调用。
    /// </para>
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>待处理命令机制</b>：在遍历回调执行期间，如果有 <see cref="Register" />、<see cref="Unregister" />
    ///     或注册句柄注销调用，不会直接修改回调集合（否则会抛出 <see cref="InvalidOperationException" />），
    ///     而是将操作缓存到 <c>PendingCommands</c> 列表中，待当前遍历结束后按提交顺序统一执行。
    ///     </para>
    ///     <para>
    ///     <b>稳定排序机制</b>：回调列表使用 <c>Order</c> 字段进行优先级排序，<c>Order</c> 越小越先执行。
    ///     当多个回调的 <c>Order</c> 相同时，使用 <c>InsertionIndex</c>（插入顺序自增序号）作为次级排序键，
    ///     确保相同优先级的回调按注册顺序执行，排序结果稳定可预期。
    ///     </para>
    ///     <para>
    ///     <b>域加载安全</b>：通过 <c>[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]</c>
    ///     在 Unity 的子系统注册阶段自动注入 PlayerLoop，该阶段早于场景加载和脚本初始化，
    ///     确保在 Disable Domain Reload 模式下也能正确重建钩子系统。
    ///     </para>
    /// </remarks>
    public static class AesirPlayerLoop
    {
        static readonly Dictionary<AesirLifecyclePhase, List<HookEntry>> Hooks =
            new Dictionary<AesirLifecyclePhase, List<HookEntry>>();

        static readonly List<Action> PendingCommands = new List<Action>();
        static bool _invoking;
        static bool _sortDirty;
        static long _nextInsertionIndex;

        // Register 路径上一次执行自愈检测的帧号，-1 表示本帧尚未检测过（域加载与 Reset 后重置）。
        static int _lastEnsureFrame = -1;

        // 待重排的阶段列表（配合 _sortDirty 标志：只重排发生注册的阶段，不碰其余列表）。
        static readonly List<AesirLifecyclePhase> DirtyPhases = new List<AesirLifecyclePhase>();

        /// <summary>
        /// 自动初始化：在域加载时将自定义子系统注入 PlayerLoop
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize()
        {
            Reset();
            EnsureInjected();
        }

        /// <summary>
        /// 确保两个注入点存在于当前 PlayerLoop。已存在时为空操作，缺失时重新注入。
        /// </summary>
        /// <remarks>
        /// 自愈入口，幂等可重复调用，且仅补插缺失的子系统、保留当前 PlayerLoop 中第三方已有的其他修改。
        /// 手动调用不受 <see cref="Register" /> 的每帧限流约束，可立即触发一次完整检测。
        /// <para>
        /// <b>为什么要限流</b>：本方法经 <c>PlayerLoopUtility.EnsureSystems</c> 一次
        /// <c>PlayerLoop.GetCurrentPlayerLoop()</c> 读取整棵 PlayerLoop 树（把原生侧完整 marshall 到托管对象，
        /// 每层一次 <c>PlayerLoopSystem[]</c> 分配），仅在确有缺失并插入时才写回一次。注册是启动期冷路径，
        /// 若逐次自愈，N 个注册方就是 N 次全树拷贝；且稳态（每帧新增注册的运行期场景）会因每次注册都做整树封送而
        /// 无法守住"零分配"承诺（限流消除的正是这项自愈检测成本，<see cref="Register" /> 返回句柄时的闭包分配不在其列）。
        /// 故 <see cref="Register" /> 经 <c>EnsureInjectedIfStaleThisFrame</c> 以 <c>Time.frameCount</c> 限流：
        /// 同一帧内只有第一次注册付检测成本，跨帧的第一次注册必定重新检测——第三方 SDK 覆盖 PlayerLoop 后，
        /// 最迟下一帧的注册即完成自愈，不会留下永久失效的窗口。
        /// </para>
        /// </remarks>
        public static void EnsureInjected()
        {
            // 单次读取当前树，两个注入点各自独立先查后补，仅实际插入才写回一次
            PlayerLoopUtility.EnsureSystems(
                typeof(AesirScriptRunBeforeUpdate), typeof(Update), new PlayerLoopSystem
                {
                    type = typeof(AesirScriptRunBeforeUpdate),
                    updateDelegate = OnBeforeUpdate
                },
                typeof(AesirScriptRunAfterUpdate), typeof(PostLateUpdate), new PlayerLoopSystem
                {
                    type = typeof(AesirScriptRunAfterUpdate),
                    updateDelegate = OnAfterUpdate
                });
        }

        /// <summary>
        /// 注册回调，order 越小越先执行，默认 0。
        /// <para>
        /// 忽略返回句柄的调用方须在持有者销毁前手动 <see cref="Unregister" />——匿名委托无法经 <see cref="Unregister" />
        /// 定位注销，只能依赖句柄；若均未注销，回调将永久残留并阻止目标对象被回收。
        /// </para>
        /// </summary>
        /// <param name="phase">目标生命周期阶段，决定回调在哪一帧阶段执行</param>
        /// <param name="callback">每帧执行的回调委托，必须为非空委托实例</param>
        /// <param name="order">执行优先级，值越小越先执行；同 order 时按注册顺序执行</param>
        /// <returns>自动注销句柄，Dispose 时按本次注册编号精确移除该条目（与手动 <see cref="Unregister" /> 的按委托移除语义不同，重复调用安全）</returns>
        public static AutoRemoveListenerHandle Register(AesirLifecyclePhase phase,
            Action callback,
            int order = 0)
        {
            if (callback == null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            // 一行调用，限流原理与代价见 EnsureInjected 的 remarks
            EnsureInjectedIfStaleThisFrame();

            // 入队前分配编号，让待添加记录与句柄共享同一次注册的身份；
            // 句柄按编号精确移除，避免同委托跨 order 注册时误删其它档位的条目
            var insertionIndex = _nextInsertionIndex++;
            if (_invoking)
            {
                PendingCommands.Add(() => AddHook(phase, callback, order, insertionIndex));
            }
            else
            {
                AddHook(phase, callback, order, insertionIndex);
            }

            return new AutoRemoveListenerHandle(() => RemoveHookByInsertionIndex(phase, insertionIndex));
        }

        /// <summary>
        /// 同一帧内至多自愈一次（<see cref="Register" /> 的自愈入口，取舍理由见 <see cref="EnsureInjected" />）。
        /// </summary>
        static void EnsureInjectedIfStaleThisFrame()
        {
            var frame = Time.frameCount;
            if (frame == _lastEnsureFrame)
            {
                return;
            }

            _lastEnsureFrame = frame;
            EnsureInjected();
        }

        /// <summary>
        /// 注销回调。
        /// <para>
        /// 必须传入注册时的同一委托实例，匿名函数无法通过此方法注销。
        /// </para>
        /// </summary>
        /// <param name="phase">目标生命周期阶段</param>
        /// <param name="callback">要注销的回调委托，必须与注册时传入的实例相同</param>
        public static void Unregister(AesirLifecyclePhase phase, Action callback)
        {
            // 与 Register 的 null 校验对称：匿名/空委托本就无法经此注销，误传 null 多为 bug，静默吞掉会掩盖问题
            if (callback == null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            if (_invoking)
            {
                PendingCommands.Add(() => RemoveHook(phase, callback));
            }
            else
            {
                RemoveHook(phase, callback);
            }
        }

        // 清空所有回调（域加载初始化与测试用）。在 Initialize 中调用，确保域重载后清空旧的回调数据和待处理命令，
        // 防止 Disable Domain Reload 模式下残留的静态状态导致回调重复执行或引用已销毁的对象。
        internal static void Reset()
        {
            Hooks.Clear();
            PendingCommands.Clear();
            DirtyPhases.Clear();
            _sortDirty = false;
            _nextInsertionIndex = 0;

            // 自愈限流一并复位：域加载与测试隔离后，本帧的首次 Register 必定重新走完整检测
            _lastEnsureFrame = -1;
        }

        internal static int GetHookCount(AesirLifecyclePhase phase) =>
            Hooks.TryGetValue(phase, out var list) ? list.Count : 0;

        internal static void OnBeforeUpdate() => InvokeHooks(AesirLifecyclePhase.BeforeUpdate);

        internal static void OnAfterUpdate() => InvokeHooks(AesirLifecyclePhase.AfterUpdate);

        static void AddHook(AesirLifecyclePhase phase, Action callback, int order, long insertionIndex)
        {
            if (!Hooks.TryGetValue(phase, out var list))
            {
                list = new List<HookEntry>();
                Hooks[phase] = list;
            }

            list.Add(new HookEntry
                { Callback = callback, Order = order, InsertionIndex = insertionIndex });
            MarkDirty(phase);
        }

        // 按注册编号精确移除句柄对应的条目；_invoking 时入队延迟执行，与 Unregister 一致。
        static void RemoveHookByInsertionIndex(AesirLifecyclePhase phase, long insertionIndex)
        {
            if (_invoking)
            {
                PendingCommands.Add(() => RemoveHookByInsertionIndexCore(phase, insertionIndex));
            }
            else
            {
                RemoveHookByInsertionIndexCore(phase, insertionIndex);
            }
        }

        static void RemoveHookByInsertionIndexCore(AesirLifecyclePhase phase, long insertionIndex)
        {
            if (!Hooks.TryGetValue(phase, out var list))
            {
                return;
            }

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].InsertionIndex == insertionIndex)
                {
                    list.RemoveAt(i);
                    return;
                }
            }
        }

        // 手动按委托倒查移除最后一个同委托条目；句柄注销不走此路径，以免误删同委托的其它注册。
        static void RemoveHook(AesirLifecyclePhase phase, Action callback)
        {
            if (!Hooks.TryGetValue(phase, out var list))
            {
                return;
            }

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].Callback == callback)
                {
                    list.RemoveAt(i);
                    return;
                }
            }
        }

        static void ExecutePendingCommands()
        {
            for (var i = 0; i < PendingCommands.Count; i++)
            {
                PendingCommands[i]();
            }

            PendingCommands.Clear();
        }

        // 标记指定阶段的回调列表待重排（去重登记，避免同一阶段重复占位）。
        static void MarkDirty(AesirLifecyclePhase phase)
        {
            _sortDirty = true;
            if (!DirtyPhases.Contains(phase))
            {
                DirtyPhases.Add(phase);
            }
        }

        static void EnsureSorted()
        {
            if (!_sortDirty)
            {
                return;
            }

            // 只重排脏列表：注册只影响对应阶段的列表，其余阶段保持已排序状态不动
            for (var i = 0; i < DirtyPhases.Count; i++)
            {
                if (Hooks.TryGetValue(DirtyPhases[i], out var list) && list.Count > 1)
                {
                    list.Sort((a, b) =>
                    {
                        var res = a.Order.CompareTo(b.Order);
                        return res != 0 ? res : a.InsertionIndex.CompareTo(b.InsertionIndex);
                    });
                }
            }

            DirtyPhases.Clear();
            _sortDirty = false;
        }

        static void InvokeHooks(AesirLifecyclePhase phase)
        {
            if (!Hooks.TryGetValue(phase, out var list) || list.Count == 0)
            {
                return;
            }

            EnsureSorted();
            _invoking = true;
            try
            {
                for (var i = 0; i < list.Count; i++)
                {
                    // 回调异常直接向上传播（fail-fast，Unity 会捕获 PlayerLoop 内异常并记日志）；
                    // finally 保证 _invoking 复位与延迟命令执行，不因异常卡死注册状态机
                    list[i].Callback.Invoke();
                }
            }
            finally
            {
                _invoking = false;
                if (PendingCommands.Count > 0)
                {
                    ExecutePendingCommands();
                }
            }
        }

        // PlayerLoop 系统 type 标识（BeforeUpdate 插入点）：空结构体只作 PlayerLoopSystem.type 的类型标识，
        // 供 PlayerLoopUtility.ContainsSystem<T>() 检测是否已注入，不含任何运行时逻辑。
        struct AesirScriptRunBeforeUpdate { }

        // AfterUpdate 插入点的同构空标识，不含任何运行时逻辑。
        struct AesirScriptRunAfterUpdate { }

        /// <summary>
        /// 回调条目，记录单个生命周期回调及其排序信息
        /// </summary>
        struct HookEntry
        {
            public Action Callback;
            public int Order;
            public long InsertionIndex;
        }
    }
}

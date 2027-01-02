using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// Mono 生命周期事件代理。作为全局单例挂载在 [Aesir Architecture] GameObject 上，
    /// 将 Unity 原生生命周期回调和自定义 PlayerLoop 阶段统一为可订阅的有序事件。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <b>可排序监听列表</b>：每个事件一个 <see cref="List{T}" /> 存 <see cref="ListenerEntry" />，
    ///     按 Order + InsertionIndex 稳定排序后依次回调（与 <see cref="AesirPlayerLoop" /> 同机制）。
    ///     </para>
    ///     <para>
    ///     <b>快照语义</b>：与原生 C# 多播委托一致，每趟遍历基于调用开始时的监听列表。
    ///     回调中的增删进入挂起队列、本趟结束后按发生顺序应用——新增的下一趟才生效，被移除的若尚未执行仍在本趟执行一次。
    ///     </para>
    ///     <para>
    ///     <b>自动取消订阅</b>：经 <see cref="Register(MonoBehaviour)" /> 注册的句柄绑定到目标 GameObject 的 OnDestroy；
    ///     经 <see cref="Register(object)" /> 注册的返回组合句柄，由调用方管理生命周期。
    ///     </para>
    ///     <para>
    ///     <b>PlayerLoop 集成</b>：<see cref="MonoLifecycleEvent.BeforeUpdate" /> /
    ///     <see cref="MonoLifecycleEvent.AfterUpdate" />
    ///     由 <see cref="AesirPlayerLoop" /> 驱动，Awake 时注册、OnDestroy 时注销。
    ///     </para>
    /// </remarks>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-998)]
    public sealed class MonoLifecycleProxy : AesirMonoBehaviour
    {
        static MonoLifecycleProxy _instance;

        // 待重排的事件列表（配合 _sortDirty 标志：只重排发生增删的事件，不碰其余列表）。
        readonly List<MonoLifecycleEvent> _dirtyEvents = new List<MonoLifecycleEvent>();

        readonly List<PendingChange> _pendingChanges = new List<PendingChange>();

        readonly Dictionary<MonoLifecycleEvent, List<ListenerEntry>> _sortedListeners =
            new Dictionary<MonoLifecycleEvent, List<ListenerEntry>>();

        bool _invoking;

        long _nextInsertionIndex;

        // Awake 注册 playerLoop 时保存两份句柄，销毁时精确释放，去掉重复注册状态与方法组注销
        AutoRemoveListenerHandle _beforeUpdateHandle;
        AutoRemoveListenerHandle _afterUpdateHandle;

        bool _sortDirty;

        // Unity 帧回调统一转发为对应的 MonoLifecycleEvent。四个方法私有不 virtual，对外只暴露事件与
        // ICustomXXX 注册接口，语义见类 remarks，故不写 XML 文档。
        void Update()
        {
            InvokeEvent(MonoLifecycleEvent.Update);
        }

        void FixedUpdate()
        {
            InvokeEvent(MonoLifecycleEvent.FixedUpdate);
        }

        void LateUpdate()
        {
            InvokeEvent(MonoLifecycleEvent.LateUpdate);
        }

        void OnDestroy()
        {
            ClearState();
        }

        void OnApplicationFocus(bool focused)
        {
            InvokeEvent(MonoLifecycleEvent.OnApplicationFocus, focused);
        }

        void OnApplicationPause(bool pauseStatus)
        {
            InvokeEvent(MonoLifecycleEvent.OnApplicationPause, pauseStatus);
        }

        void OnApplicationQuit()
        {
            InvokeEvent(MonoLifecycleEvent.OnApplicationQuit);
        }

        // 由 OnDestroy 调用——组件销毁时走完整重置路径，不遗漏 PlayerLoop 注销等清理步骤。
        void ClearState()
        {
            ClearAllListeners();
            UnregisterFromPlayerLoop();
        }

        // 域加载时重置静态单例引用，兼容关闭 Domain Reload 的 Play 模式设置。仅清静态引用即可：
        // SubsystemRegistration 时机上上一 Play 会话的实例已随场景销毁（Unity fake-null 使 _instance != null
        // 恒不成立，开 Domain Reload 时字段本已清零），运行期清理实际由 OnDestroy → ClearState 承担。
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
        }

        /// <summary>
        /// 快捷注册（MonoBehaviour 专用）：自动注册并绑定到目标 GameObject 的 OnDestroy 取消订阅。
        /// </summary>
        /// <param name="mono">实现了任意 ICustomXXX 接口的 MonoBehaviour</param>
        public static void Register(MonoBehaviour mono)
        {
            Instance.RegisterAuto(mono).RemoveListenerWhenGameObjectOnDestroyed(mono);
        }

        /// <summary>
        /// 快捷注册（任意对象）：自动注册，返回组合句柄由调用方管理生命周期。
        /// </summary>
        /// <param name="obj">实现了任意 ICustomXXX 接口的对象</param>
        /// <returns>组合句柄，Dispose 时一次性移除本次注册的所有监听</returns>
        /// <remarks>
        /// 适用于非 MonoBehaviour 的纯 C# 类：需自行在适当时机 Dispose，或配合 <see cref="RemoveListenerExtensions" />
        /// 绑定到其他 Unity 生命周期事件。
        /// </remarks>
        public static AutoRemoveListenerHandle Register(object obj) => Instance.RegisterAuto(obj);

        /// <summary>
        /// 添加生命周期事件监听，返回可自动移除的监听句柄。
        /// </summary>
        /// <param name="evt">要订阅的生命周期事件类型</param>
        /// <param name="callback">事件触发时执行的回调委托</param>
        /// <param name="order">执行优先级，值越小越先执行；同 order 时按注册顺序执行</param>
        /// <returns>用于后续自动移除该监听的句柄，Dispose 时按本次注册编号精确移除该条目</returns>
        public AutoRemoveListenerHandle AddListener(MonoLifecycleEvent evt, Action callback, int order = 0)
        {
            if (callback == null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            var entry = new ListenerEntry
            {
                Callback = callback,
                Order = order,
                InsertionIndex = _nextInsertionIndex++
            };

            if (_invoking)
            {
                _pendingChanges.Add(new PendingChange { Event = evt, Kind = PendingChangeKind.Add, Entry = entry });
            }
            else
            {
                GetOrCreateList(evt).Add(entry);
                MarkDirty(evt);
            }

            // 句柄按本次注册编号精确移除，避免同委托跨 order 注册时误删其它档位的监听
            return new AutoRemoveListenerHandle(() => RemoveListenerByInsertionIndex(evt, entry.InsertionIndex));
        }

        // 自动接口订阅：传递 Unity 原值的有参回调，与无参手动监听共用同一有序列表、排序与退订规则。
        AutoRemoveListenerHandle AddStateListener(MonoLifecycleEvent evt, Action<bool> callback, int order = 0)
        {
            if (callback == null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            var entry = new ListenerEntry
            {
                BoolCallback = callback,
                Order = order,
                InsertionIndex = _nextInsertionIndex++
            };

            if (_invoking)
            {
                _pendingChanges.Add(new PendingChange { Event = evt, Kind = PendingChangeKind.Add, Entry = entry });
            }
            else
            {
                GetOrCreateList(evt).Add(entry);
                MarkDirty(evt);
            }

            return new AutoRemoveListenerHandle(() => RemoveListenerByInsertionIndex(evt, entry.InsertionIndex));
        }

        /// <summary>
        /// 移除指定事件的监听者（按委托倒查最后一个同委托实例；句柄注销走按编号精确移除，两者语义不同）
        /// </summary>
        /// <param name="evt">目标生命周期事件类型</param>
        /// <param name="callback">要移除的回调委托，必须与注册时传入的实例相同</param>
        public void RemoveListener(MonoLifecycleEvent evt, Action callback)
        {
            if (_invoking)
            {
                _pendingChanges.Add(new PendingChange
                    { Event = evt, Kind = PendingChangeKind.RemoveByCallback, Callback = callback });
                return;
            }

            if (_sortedListeners.TryGetValue(evt, out var list))
            {
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    // 有参自动接口条目 Callback 为 null，只经句柄按编号移除，不参与手动按委托倒查
                    if (list[i].Callback != null && list[i].Callback == callback)
                    {
                        list.RemoveAt(i);
                        return;
                    }
                }
            }
        }

        // 按注册编号精确移除句柄对应的监听项；_invoking 时进入挂起队列，与 RemoveListener 一致。
        void RemoveListenerByInsertionIndex(MonoLifecycleEvent evt, long insertionIndex)
        {
            if (_invoking)
            {
                _pendingChanges.Add(new PendingChange
                    { Event = evt, Kind = PendingChangeKind.RemoveByInsertionIndex, InsertionIndex = insertionIndex });
                return;
            }

            RemoveListenerByInsertionIndexCore(evt, insertionIndex);
        }

        void RemoveListenerByInsertionIndexCore(MonoLifecycleEvent evt, long insertionIndex)
        {
            if (_sortedListeners.TryGetValue(evt, out var list))
            {
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i].InsertionIndex == insertionIndex)
                    {
                        list.RemoveAt(i);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// 扫描对象实现的所有 ICustomXXX 接口，把对应方法注册到匹配的生命周期事件，返回组合句柄。
        /// </summary>
        /// <param name="obj">实现了任意 ICustomXXX 接口的对象（MonoBehaviour 或纯 C# 类均可）</param>
        /// <returns>组合句柄，Dispose 时一次性移除本次注册的所有监听；若对象未实现任何接口则返回默认句柄</returns>
        /// <remarks>
        /// 静态 <see cref="Register(MonoBehaviour)" /> 复用此实现并额外绑定 OnDestroy 自动取消订阅；
        /// 非 MonoBehaviour 对象需自行管理返回句柄的生命周期。
        /// </remarks>
        public AutoRemoveListenerHandle RegisterAuto(object obj)
        {
            if (obj == null)
            {
                return default;
            }

            var handles = new List<AutoRemoveListenerHandle>();

            if (obj is ICustomFixedUpdate fu)
            {
                handles.Add(AddListener(MonoLifecycleEvent.FixedUpdate, fu.OnCustomFixedUpdate));
            }

            if (obj is ICustomBeforeUpdate bu)
            {
                handles.Add(AddListener(MonoLifecycleEvent.BeforeUpdate, bu.OnCustomBeforeUpdate));
            }

            if (obj is ICustomUpdate u)
            {
                handles.Add(AddListener(MonoLifecycleEvent.Update, u.OnCustomUpdate));
            }

            if (obj is ICustomLateUpdate lu)
            {
                handles.Add(AddListener(MonoLifecycleEvent.LateUpdate, lu.OnCustomLateUpdate));
            }

            if (obj is ICustomAfterUpdate au)
            {
                handles.Add(AddListener(MonoLifecycleEvent.AfterUpdate, au.OnCustomAfterUpdate));
            }

            if (obj is ICustomOnApplicationFocus af)
            {
                handles.Add(AddStateListener(MonoLifecycleEvent.OnApplicationFocus, af.OnCustomApplicationFocus));
            }

            if (obj is ICustomOnApplicationPause ap)
            {
                handles.Add(AddStateListener(MonoLifecycleEvent.OnApplicationPause, ap.OnCustomApplicationPause));
            }

            if (obj is ICustomOnApplicationQuit aq)
            {
                handles.Add(AddListener(MonoLifecycleEvent.OnApplicationQuit, aq.OnCustomApplicationQuit));
            }

            return new AutoRemoveListenerHandle(() =>
            {
                foreach (var h in handles)
                {
                    h.Dispose();
                }
            });
        }

        // 调试用途的观察口径，与 AesirPlayerLoop.GetHookCount 同为 internal。
        internal int GetListenerCount(MonoLifecycleEvent evt) =>
            _sortedListeners.TryGetValue(evt, out var list) ? list.Count : 0;

        /// <summary>
        /// 清空所有事件的监听者。在回调执行中调用时本趟继续基于旧列表跑完，此前累积的挂起变更一并丢弃。
        /// </summary>
        public void ClearAllListeners()
        {
            _sortedListeners.Clear();
            _pendingChanges.Clear();
            _dirtyEvents.Clear();
            _sortDirty = false;
        }

        void OnBeforeUpdate()
        {
            InvokeEvent(MonoLifecycleEvent.BeforeUpdate);
        }

        void OnAfterUpdate()
        {
            InvokeEvent(MonoLifecycleEvent.AfterUpdate);
        }

        void InvokeEvent(MonoLifecycleEvent evt, bool state = false)
        {
            if (!_sortedListeners.TryGetValue(evt, out var list) || list.Count == 0)
            {
                return;
            }

            EnsureSorted();
            _invoking = true;
            try
            {
                // 快照语义：遍历期间列表被冻结（增删进入挂起队列），循环不受增删影响
                for (var i = 0; i < list.Count; i++)
                {
                    var entry = list[i];
                    if (entry.BoolCallback != null)
                    {
                        entry.BoolCallback(state);
                    }
                    else
                    {
                        entry.Callback();
                    }
                }
            }
            finally
            {
                _invoking = false;
                ApplyPendingChanges();
            }
        }

        // 应用调用期间累积的挂起变更，按发生顺序写回监听列表。
        void ApplyPendingChanges()
        {
            if (_pendingChanges.Count == 0)
            {
                return;
            }

            for (var i = 0; i < _pendingChanges.Count; i++)
            {
                var change = _pendingChanges[i];
                switch (change.Kind)
                {
                    case PendingChangeKind.Add:
                        GetOrCreateList(change.Event).Add(change.Entry);
                        MarkDirty(change.Event);
                        break;
                    case PendingChangeKind.RemoveByCallback:
                        RemoveListener(change.Event, change.Callback);
                        break;
                    case PendingChangeKind.RemoveByInsertionIndex:
                        RemoveListenerByInsertionIndexCore(change.Event, change.InsertionIndex);
                        break;
                }
            }

            _pendingChanges.Clear();
        }

        // 标记指定事件的监听列表待重排（去重登记，避免同一事件重复占位）。
        void MarkDirty(MonoLifecycleEvent evt)
        {
            _sortDirty = true;
            if (!_dirtyEvents.Contains(evt))
            {
                _dirtyEvents.Add(evt);
            }
        }

        void EnsureSorted()
        {
            if (!_sortDirty)
            {
                return;
            }

            // 只重排脏列表：注册/退订只影响对应事件的列表，其余事件列表保持已排序状态不动
            for (var i = 0; i < _dirtyEvents.Count; i++)
            {
                if (_sortedListeners.TryGetValue(_dirtyEvents[i], out var list) && list.Count > 1)
                {
                    list.Sort((a, b) =>
                    {
                        var res = a.Order.CompareTo(b.Order);
                        return res != 0 ? res : a.InsertionIndex.CompareTo(b.InsertionIndex);
                    });
                }
            }

            _dirtyEvents.Clear();
            _sortDirty = false;
        }

        void RegisterToPlayerLoop()
        {
            if (_beforeUpdateHandle.IsCreated)
            {
                return;
            }

            _beforeUpdateHandle = AesirPlayerLoop.Register(AesirLifecyclePhase.BeforeUpdate, OnBeforeUpdate);
            _afterUpdateHandle = AesirPlayerLoop.Register(AesirLifecyclePhase.AfterUpdate, OnAfterUpdate);
        }

        void UnregisterFromPlayerLoop()
        {
            _beforeUpdateHandle.Dispose();
            _afterUpdateHandle.Dispose();
        }

        List<ListenerEntry> GetOrCreateList(MonoLifecycleEvent evt)
        {
            if (!_sortedListeners.TryGetValue(evt, out var list))
            {
                list = new List<ListenerEntry>();
                _sortedListeners[evt] = list;
            }

            return list;
        }

        /// <summary>
        /// 监听条目，记录单个回调及其排序信息（Order + InsertionIndex 稳定排序，见类 remarks）
        /// </summary>
        struct ListenerEntry
        {
            public Action Callback;
            public Action<bool> BoolCallback;
            public int Order;
            public long InsertionIndex;
        }

        /// <summary>
        /// 挂起变更条目，记录调用期间累积的一次监听增删操作（先加后删同一回调可在按序应用中正确抵消）
        /// </summary>
        struct PendingChange
        {
            public MonoLifecycleEvent Event;
            public PendingChangeKind Kind;
            public Action Callback;
            public long InsertionIndex;
            public ListenerEntry Entry;
        }

        /// <summary>
        /// 挂起变更类型：新增、按委托移除（手动）、按注册编号移除（句柄）。
        /// </summary>
        enum PendingChangeKind
        {
            Add,
            RemoveByCallback,
            RemoveByInsertionIndex
        }

        #region 单例

        /// <summary>
        /// 获取全局唯一的 MonoLifecycleProxy 实例。
        /// </summary>
        /// <remarks>
        /// 优先在已加载场景中查找预放置的实例；未找到时通过 <see cref="AesirArchitecture.GetOrAddComponent{T}" />
        /// 挂载到 [Aesir Architecture] GameObject 上，复用架构宿主对象。
        /// </remarks>
        public static MonoLifecycleProxy Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // 尝试在已加载的场景中查找预放置的实例
                // 含未激活对象：未激活的预放置实例不被 Awake 赋值，Exclude 会让它被判为不存在而重复创建（Inspector 配置随之失效）
                _instance = FindAnyObjectByType<MonoLifecycleProxy>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                _instance = AesirArchitecture.GetOrAddComponent<MonoLifecycleProxy>();
                return _instance;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 仅移除重复组件自身而非整个 GameObject——本组件可能被预放置在用户业务物体上
                Destroy(this);
                return;
            }

            _instance = this;
            RegisterToPlayerLoop();
        }

        #endregion
    }
}

using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 自动移除监听句柄，包装一次 AddListener 的注销回调。
    /// </summary>
    /// <remarks>
    /// 实现 <see cref="IDisposable" /> 的 struct，配合 using 可在作用域结束时自动退订；<see cref="Dispose" />
    /// 后回调置空，故重复 Dispose 安全。
    /// <para>
    /// <b>一个句柄只对应一次 AddListener</b>：注销时执行一次等价的 RemoveListener，与原生 C# 事件（<c>+=</c> 允许多次入列、
    /// <c>-=</c> 只摘一个匹配项）语义一致——同一回调注册 N 次会得到 N 个句柄，须全部 Dispose 才彻底退订。
    /// </para>
    /// <para>
    /// <b>单一所有者</b>：一次订阅的释放只能选一种方式——要么手动 Dispose，要么经 <see cref="RemoveListenerExtensions" />
    /// 交给 Unity 生命周期触发器，二者择一；禁止把同一句柄复制多份分别管理或既手动 Dispose 又绑定触发器。
    /// 结构体按值传递，复制出的句柄各自持同一注销回调，重复释放会彼此干扰（虽幂等，但易掩盖所有权混乱）。
    /// 绑定触发器时宿主 GameObject 必须处于激活状态（未激活对象不触发 OnDisable / OnDestroy），
    /// additive 多场景请显式指定场景归属而非依赖"当前活动场景"。
    /// </para>
    /// </remarks>
    public struct AutoRemoveListenerHandle : IDisposable
    {
        Action _callback;

        public AutoRemoveListenerHandle(Action removeListenerCallback) => _callback = removeListenerCallback;

        /// <summary>是否持有有效的注销回调（已构造且未 Dispose）。</summary>
        internal bool IsCreated => _callback != null;

        public void Dispose()
        {
            _callback?.Invoke();
            _callback = null;
        }
    }
}

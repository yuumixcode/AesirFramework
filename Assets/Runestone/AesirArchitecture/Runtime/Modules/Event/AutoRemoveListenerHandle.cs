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
    /// </remarks>
    public struct AutoRemoveListenerHandle : IDisposable
    {
        Action _callback;

        public AutoRemoveListenerHandle(Action removeListenerCallback) => _callback = removeListenerCallback;

        public void Dispose()
        {
            _callback?.Invoke();
            _callback = null;
        }
    }
}

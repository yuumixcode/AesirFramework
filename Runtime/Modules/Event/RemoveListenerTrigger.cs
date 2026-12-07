using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 自动移除监听的触发器基类：维护句柄列表，子类在选定的 Unity 生命周期回调中调用 <see cref="RemoveAllListeners" />。
    /// </summary>
    /// <remarks>
    /// 基类自身不绑定任何生命周期回调，"何时清理"由子类决定。
    /// <para>
    /// 子类（<see cref="RemoveListenerOnDestroyTrigger" /> 等）可在编辑阶段预先挂载——订阅时框架经 <c>GetComponent</c>
    /// 直接复用，省掉运行时 <c>AddComponent</c>；未预挂载时 <see cref="RemoveListenerExtensions" /> 会在订阅时自动补挂。
    /// 两者经 <c>[DisallowMultipleComponent]</c> 保证不重复，Inspector 里看到该组件属正常现象。
    /// </para>
    /// </remarks>
    public abstract class RemoveListenerTrigger : MonoBehaviour
    {
        readonly RemoveListenerHandleCollection _handles = new RemoveListenerHandleCollection();

        public void AddRemoveListenerHandle(AutoRemoveListenerHandle handle)
        {
            _handles.Add(handle);
        }

        protected void RemoveAllListeners() => _handles.RemoveAllListeners();
    }
}

using System.Collections.Generic;

namespace Runestone.AesirArchitecture
{
    // 监听句柄集合：RemoveListenerTrigger 与 RemoveListenerOnSceneUnloadedTrigger 的共享底层实现——
    // 生命周期事件触发时一次性 RemoveAllListeners 即可清理全部监听。
    // internal：只服务这两个触发器，公开签名只暴露 AutoRemoveListenerHandle，避免多出一个无人使用的公开类型。
    internal sealed class RemoveListenerHandleCollection
    {
        readonly List<AutoRemoveListenerHandle> _handles = new List<AutoRemoveListenerHandle>();

        public void Add(AutoRemoveListenerHandle handle)
        {
            _handles.Add(handle);
        }

        public void RemoveAllListeners()
        {
            foreach (var handle in _handles)
            {
                handle.Dispose();
            }

            _handles.Clear();
        }
    }
}

using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 所属 GameObject 销毁时移除全部监听。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RemoveListenerOnDestroyTrigger : RemoveListenerTrigger
    {
        void OnDestroy() => RemoveAllListeners();
    }
}

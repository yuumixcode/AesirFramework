using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// GameObject 禁用时移除全部监听。适用于 UI 面板等频繁启停的对象——每次禁用即退订，
    /// 避免对象池回收后仍保留无效监听。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RemoveListenerOnDisableTrigger : RemoveListenerTrigger
    {
        void OnDisable() => RemoveAllListeners();
    }
}

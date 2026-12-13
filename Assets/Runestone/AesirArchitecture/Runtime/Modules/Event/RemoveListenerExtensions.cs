using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 把 <see cref="AutoRemoveListenerHandle" /> 绑定到 Unity 生命周期（OnDestroy / OnDisable / 场景卸载）的扩展方法。
    /// </summary>
    public static class RemoveListenerExtensions
    {
        public static void RemoveListenerWhenGameObjectOnDestroyed(
            this AutoRemoveListenerHandle removeListener,
            MonoBehaviour mono)
        {
            removeListener.RemoveListenerWhenGameObjectOnDestroyed(mono.gameObject);
        }

        public static void RemoveListenerWhenGameObjectOnDisable(this AutoRemoveListenerHandle removeListener,
            MonoBehaviour mono)
        {
            removeListener.RemoveListenerWhenGameObjectOnDisable(mono.gameObject);
        }

        public static void RemoveListenerWhenGameObjectOnDestroyed(
            this AutoRemoveListenerHandle removeListener,
            GameObject gameObject)
        {
            var invoker = GetOrAddComponent<RemoveListenerOnDestroyTrigger>(gameObject);
            invoker.AddRemoveListenerHandle(removeListener);
        }

        public static void RemoveListenerWhenGameObjectOnDisable(this AutoRemoveListenerHandle removeListener,
            GameObject gameObject)
        {
            var invoker = GetOrAddComponent<RemoveListenerOnDisableTrigger>(gameObject);
            invoker.AddRemoveListenerHandle(removeListener);
        }

        /// <summary>
        /// 在<b>当前活动场景</b>卸载时移除监听。
        /// </summary>
        /// <remarks>
        /// additive 多场景流程中活动场景未必是监听者所在场景，会被按错误场景归桶——此时改用
        /// <see cref="RemoveListenerWhenOnSceneUnloaded(AutoRemoveListenerHandle, Scene)" />
        /// 或 <see cref="RemoveListenerWhenOnSceneUnloaded(AutoRemoveListenerHandle, MonoBehaviour)" /> 显式指定归属。
        /// </remarks>
        public static void RemoveListenerWhenOnSceneUnloaded(this AutoRemoveListenerHandle removeListener)
        {
            RemoveListenerOnSceneUnloadedTrigger.Instance.AddRemoveListenerHandle(removeListener);
        }

        /// <summary>
        /// 在指定场景卸载时移除监听。
        /// </summary>
        public static void RemoveListenerWhenOnSceneUnloaded(this AutoRemoveListenerHandle removeListener,
            Scene scene)
        {
            RemoveListenerOnSceneUnloadedTrigger.Instance.AddRemoveListenerHandle(scene, removeListener);
        }

        /// <summary>
        /// 在 <paramref name="mono" /> 所在 GameObject 所属场景卸载时移除监听。
        /// </summary>
        public static void RemoveListenerWhenOnSceneUnloaded(this AutoRemoveListenerHandle removeListener,
            MonoBehaviour mono)
        {
            RemoveListenerOnSceneUnloadedTrigger.Instance.AddRemoveListenerHandle(mono.gameObject.scene,
                removeListener);
        }

        static T GetOrAddComponent<T>(GameObject gameObject) where T : Component
        {
            var invoker = gameObject.GetComponent<T>();
            if (invoker == null)
            {
                invoker = gameObject.AddComponent<T>();
            }

            return invoker;
        }
    }
}

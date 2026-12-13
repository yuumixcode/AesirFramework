using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 场景卸载时移除该场景注册的监听。按 <see cref="Scene.handle" /> 分桶——场景 A 卸载不会误清场景 B 的监听。
    /// <para>挂在 [Aesir Architecture] GameObject 上，经 <see cref="Instance" /> 访问。</para>
    /// </summary>
    /// <remarks>
    /// 用句柄而不是场景名分桶：不同路径下的同名场景各持唯一句柄、互不共享桶，且重载后拿到新句柄，不存在旧桶残留。
    /// <para>
    /// <c>Awake</c> 订阅 <c>SceneManager.sceneUnloaded</c>、<c>OnDestroy</c> 取消订阅，避免销毁后仍接收事件。
    /// </para>
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class RemoveListenerOnSceneUnloadedTrigger : AesirMonoBehaviour
    {
        static RemoveListenerOnSceneUnloadedTrigger _instance;

        readonly Dictionary<int, RemoveListenerHandleCollection> _sceneHandles =
            new Dictionary<int, RemoveListenerHandleCollection>();

        /// <summary>
        /// 全局唯一实例：优先复用场景中预放置的实例，否则挂到 [Aesir Architecture] 宿主对象上。
        /// </summary>
        public static RemoveListenerOnSceneUnloadedTrigger Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // 含未激活对象：未激活的预放置实例不被 Awake 赋值，Exclude 会让它被判为不存在而重复创建（Inspector 配置随之失效）
                _instance =
                    FindAnyObjectByType<RemoveListenerOnSceneUnloadedTrigger>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                _instance = AesirArchitecture.GetOrAddComponent<RemoveListenerOnSceneUnloadedTrigger>();
                return _instance;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 重复实例只销毁自身，避免重复订阅场景卸载事件造成分桶分裂
                Destroy(this);
                return;
            }

            // 单例范式同 AesirArchitecture / MonoLifecycleProxy：Awake 即写入静态缓存完成判重；
            // Instance getter 的 FindAnyObjectByType 仅作销毁后重发现的兜底路径
            _instance = this;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        void OnDestroy()
        {
            ClearState();
        }

        // 宿主关闭 DDOL 随所在场景销毁时，其余已加载场景的桶中句柄必须逐一执行移除（与 OnDestroy / OnDisable
        // 触发器的终止语义对称），否则对应监听会永久残留在目标事件上。
        void ClearState()
        {
            foreach (var collection in _sceneHandles.Values)
            {
                collection.RemoveAllListeners();
            }

            _sceneHandles.Clear();
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        // 域加载时重置静态单例引用，兼容关闭 Domain Reload：此时上一 Play 会话的实例已随场景销毁
        // （Unity fake-null 使 _instance != null 恒不成立），运行期清理由 OnDestroy → ClearState 承担。
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
        }

        /// <summary>
        /// 归入<b>当前活动场景</b>的桶。additive 流程中活动场景未必是监听者所在场景，此时改用
        /// <see cref="AddRemoveListenerHandle(Scene, AutoRemoveListenerHandle)" />。
        /// </summary>
        public void AddRemoveListenerHandle(AutoRemoveListenerHandle handle)
        {
            AddRemoveListenerHandle(SceneManager.GetActiveScene(), handle);
        }

        public void AddRemoveListenerHandle(Scene scene, AutoRemoveListenerHandle handle)
        {
            var sceneHandle = scene.handle;
            if (!_sceneHandles.TryGetValue(sceneHandle, out var collection))
            {
                collection = new RemoveListenerHandleCollection();
                _sceneHandles[sceneHandle] = collection;
            }

            collection.Add(handle);
        }

        void OnSceneUnloaded(Scene scene)
        {
            if (_sceneHandles.TryGetValue(scene.handle, out var collection))
            {
                collection.RemoveAllListeners();
                _sceneHandles.Remove(scene.handle);
            }
        }
    }
}

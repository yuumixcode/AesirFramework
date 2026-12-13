using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
// 命名空间 Runestone.AesirModules.Addressables 与类名 Addressables 同名，显式别名避免解析到命名空间
using AddressablesApi = UnityEngine.AddressableAssets.Addressables;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Runestone.AesirModules.Addressables
{
    /// <summary>
    /// 基于 Addressables 的场景加载实现。位于可选程序集
    /// <c>Runestone.AesirModules.Addressables</c>，仅当工程安装 Addressables 包时参与编译。
    /// <para>
    /// Addressable 场景经 <c>Addressables.LoadSceneAsync</c> / <c>UnloadSceneAsync</c> 加载卸载；
    /// 常规 BuildSettings 场景委托核心的默认 <see cref="SceneManagerSceneLoadHandler" />，
    /// 因此安装本程序集不改变既有路径加载行为。场景记账仍由 <see cref="SceneModule" /> 负责。
    /// </para>
    /// </summary>
    public sealed class AddressablesSceneLoadHandler : ISceneLoadHandler, ISceneLoadHandlerDiscardListener
    {
        /// <summary>共享实例：编辑器注册与运行时注册复用同一个句柄表。</summary>
        public static readonly AddressablesSceneLoadHandler Instance = new AddressablesSceneLoadHandler();

        readonly SceneManagerSceneLoadHandler _fallback = SceneManagerSceneLoadHandler.Instance;

        /// <summary>加载键 → Addressables 场景句柄，供按路径/引用卸载时取回。</summary>
        readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> _handles =
            new Dictionary<string, AsyncOperationHandle<SceneInstance>>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 关闭域重载时清空句柄表：<see cref="Instance" /> 是静态单例，上一轮 Play 的句柄不会随域卸载消失；
        /// 重置后由 <see cref="AddressablesSceneModuleHook" /> 在更晚的 <c>BeforeSceneLoad</c> 阶段重新注册。
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Instance._handles.Clear();
        }

        /// <inheritdoc />
        public void DiscardUnloadedScenes(IReadOnlyList<string> sceneKeys)
        {
            if (sceneKeys == null)
            {
                return;
            }

            for (var i = 0; i < sceneKeys.Count; i++)
            {
                var key = sceneKeys[i];
                if (!string.IsNullOrEmpty(key))
                {
                    _handles.Remove(key);
                }
            }
        }

        /// <inheritdoc />
        public ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode,
            out string resolvedKey)
        {
            resolvedKey = ResolveKey(scenePath, sceneRef);
            if (string.IsNullOrEmpty(resolvedKey))
            {
                return null;
            }

            if (!IsAddressableAddress(scenePath, sceneRef))
            {
                return _fallback.BeginLoad(scenePath, sceneRef, mode, out resolvedKey);
            }

            if (!TryGetAddress(sceneRef, scenePath, out var address))
            {
                return null;
            }

            // Single 的激活场景由 SceneModule.CompleteLoad 统一设置；Additive 保持不改变激活场景。
            var handle = AddressablesApi.LoadSceneAsync(address, mode, mode == LoadSceneMode.Single);
            if (!handle.IsValid())
            {
                return null;
            }

            _handles[resolvedKey] = handle;
            return new AddressablesLoadOperation(handle, true);
        }

        /// <inheritdoc />
        public ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef,
            out string resolvedKey)
        {
            resolvedKey = ResolveKey(scenePath, sceneRef);
            if (string.IsNullOrEmpty(resolvedKey))
            {
                return null;
            }

            if (_handles.TryGetValue(resolvedKey, out var handle))
            {
                _handles.Remove(resolvedKey);
                var unloadHandle = AddressablesApi.UnloadSceneAsync(handle);
                return unloadHandle.IsValid()
                    ? new AddressablesLoadOperation(unloadHandle, false)
                    : null;
            }

            // Addressable 场景必须先经本实现加载（句柄表缺失即视为未加载/已卸载）。
            if (IsAddressableAddress(scenePath, sceneRef))
            {
                return null;
            }

            return _fallback.BeginUnload(scenePath, sceneRef, out resolvedKey);
        }

        /// <summary>
        /// 判定本次加载是否走 Addressables。常规 BuildSettings 场景与裸场景名走默认实现。
        /// </summary>
        static bool IsAddressableAddress(string scenePath, SceneAssetWrapper sceneRef)
        {
            if (sceneRef != null && sceneRef.State == SceneAssetWrapperState.Addressable)
            {
                return true;
            }

            if (string.IsNullOrEmpty(scenePath))
            {
                return false;
            }

            // 完整路径已在 BuildSettings：常规场景，行为与安装 Addressables 之前一致
            if (SceneUtility.GetBuildIndexByScenePath(scenePath) != -1)
            {
                return false;
            }

            // 裸场景名（无目录分隔、无 .unity 后缀）按既有 SceneManager 语义加载
            if (scenePath.IndexOf('/') < 0 && scenePath.IndexOf('\\') < 0 &&
                !scenePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // 其余非 BuildSettings 路径视为 Addressables 地址
            return true;
        }

        /// <summary>解析地址：Addressable 引用取缓存地址，路径入参直接用路径作为地址。</summary>
        static bool TryGetAddress(SceneAssetWrapper sceneRef, string scenePath, out string address)
        {
            address = null;
            if (sceneRef != null && sceneRef.State == SceneAssetWrapperState.Addressable &&
                sceneRef.TryGetAddress(out var cached) && !string.IsNullOrEmpty(cached))
            {
                address = cached;
                return true;
            }

            if (!string.IsNullOrEmpty(scenePath))
            {
                address = scenePath;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 解析事件、追踪与卸载使用的场景标识键：优先场景资产路径（便于按名回退设激活场景），
        /// 其次 Addressables 地址。
        /// </summary>
        static string ResolveKey(string scenePath, SceneAssetWrapper sceneRef)
        {
            if (!string.IsNullOrEmpty(scenePath))
            {
                return scenePath;
            }

            if (sceneRef != null && sceneRef.TryGetScenePath(out var path) && !string.IsNullOrEmpty(path))
            {
                return path;
            }

            if (sceneRef != null && sceneRef.State == SceneAssetWrapperState.Addressable &&
                sceneRef.TryGetAddress(out var address))
            {
                return address;
            }

            return scenePath;
        }
    }

    /// <summary>Addressables 场景句柄的统一操作视图：进度取 PercentComplete，失败由 Status 判定。</summary>
    internal sealed class AddressablesLoadOperation : ISceneLoadOperation
    {
        readonly AsyncOperationHandle<SceneInstance> _handle;
        readonly bool _exposeScene;

        internal AddressablesLoadOperation(AsyncOperationHandle<SceneInstance> handle, bool exposeScene)
        {
            _handle = handle;
            _exposeScene = exposeScene;
        }

        public bool IsDone => _handle.IsDone;

        public float Progress => _handle.PercentComplete;

        public bool Succeeded => _handle.Status == AsyncOperationStatus.Succeeded;

        public Scene LoadedScene =>
            _exposeScene && _handle.Status == AsyncOperationStatus.Succeeded
                ? _handle.Result.Scene
                : default;
    }
}

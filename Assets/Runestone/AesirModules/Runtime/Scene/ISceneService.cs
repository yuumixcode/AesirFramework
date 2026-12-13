using System;
using System.Collections.Generic;
using Runestone.AesirArchitecture;
using UnityEngine.SceneManagement;

namespace Runestone.AesirModules
{
    /// <summary>
    /// 场景模块的门面级服务接口。Aesir 默认实现由 <see cref="SceneModule" /> 承载，
    /// 可通过 <see cref="SceneModule.SetService" /> 在首次使用前替换为自定义场景加载后端。
    /// </summary>
    /// <remarks>
    /// 接口与 <see cref="SceneModule" /> 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。
    /// 默认实现保留"只读状态查询不创建模块"的语义。
    /// </remarks>
    public interface ISceneService
    {
        /// <summary>Single 模式加载场景。</summary>
        void LoadSceneSingle(string scenePath,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null);

        /// <summary>Single 模式加载场景（场景引用）。</summary>
        void LoadSceneSingle(SceneAssetWrapper sceneRef,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null);

        /// <summary>Additive 模式加载场景。</summary>
        void LoadSceneAdditive(string scenePath,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null);

        /// <summary>Additive 模式加载场景（场景引用）。</summary>
        void LoadSceneAdditive(SceneAssetWrapper sceneRef,
            Action onCompleted = null,
            Action onFailed = null,
            Action<float> onProgress = null);

        /// <summary>卸载场景。</summary>
        void UnloadScene(string scenePath, Action onUnloaded = null, Action onFailed = null);

        /// <summary>卸载场景（场景引用）。</summary>
        void UnloadScene(SceneAssetWrapper sceneRef, Action onUnloaded = null, Action onFailed = null);

        /// <summary>把已加载场景设为激活场景。</summary>
        bool SetActiveScene(string scenePath);

        /// <summary>把已加载场景设为激活场景（场景引用）。</summary>
        bool SetActiveScene(SceneAssetWrapper sceneRef);

        /// <summary>重新加载当前激活场景。</summary>
        void ReloadScene(Action onCompleted = null, Action onFailed = null);

        /// <summary>卸载所有经本模块叠加加载的场景。</summary>
        void UnloadAllAddedScenes(Action onAllUnloaded = null);

        /// <summary>最后一个已经加载的场景。</summary>
        Scene LastLoadedScene { get; }

        /// <summary>叠加场景路径只读快照。</summary>
        IReadOnlyList<string> AddedScenePaths { get; }

        /// <summary>场景加载完成事件。</summary>
        MiniEvent<string> SceneLoadedEvent { get; }

        /// <summary>场景卸载完成事件。</summary>
        MiniEvent<string> SceneUnloadedEvent { get; }

        /// <summary>启动场景引用。</summary>
        SceneAssetWrapper BootstrapSceneAssetWrapper { get; }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runestone.AesirModules
{
    /// <summary>
    /// 一次场景加载/卸载产出的异步操作统一视图。
    /// <para>
    /// 屏蔽 Unity <see cref="AsyncOperation" /> 与 Addressables <c>AsyncOperationHandle</c> 的差异：
    /// 核心程序集只依赖本接口驱动进度轮询与完成回调，不引用任何 Addressables API。
    /// </para>
    /// </summary>
    public interface ISceneLoadOperation
    {
        /// <summary>操作是否完成。</summary>
        bool IsDone { get; }

        /// <summary>原始进度（0-1，未经 <c>SceneModuleConfigSO.progressCap</c> 归一化）。</summary>
        float Progress { get; }

        /// <summary>
        /// 操作是否成功。默认 SceneManager 实现恒为 true（对齐既有"操作完成即成功"语义）；
        /// Addressables 实现按句柄状态判定，失败时由 <see cref="SceneModule" /> 走失败回调。
        /// </summary>
        bool Succeeded { get; }

        /// <summary>
        /// 加载完成后的场景。Addressables 实现可直接从句柄取回真实 <see cref="Scene" />；
        /// 默认 SceneManager 实现按路径回查。无效时由 <see cref="SceneModule" /> 回退其既有查找逻辑。
        /// </summary>
        Scene LoadedScene { get; }
    }

    /// <summary>
    /// 场景加载/卸载实现入口。职责严格限定为「加载和卸载一个场景」这一个入口，
    /// 场景记账（追踪列表、最后加载场景、事件、Single/Additive 语义、进度收尾与失败回调）全部留在
    /// <see cref="SceneModule" />。
    /// <para>
    /// 核心程序集提供默认实现 <see cref="SceneManagerSceneLoadHandler" />；可选程序集
    /// <c>Runestone.AesirModules.Addressables</c> 在加载时注册自己的实现接管 Addressable 场景。
    /// 未注册任何实现时走默认实现，行为与注册前完全一致——不存在「必须在首次使用前注册」的顺序约束。
    /// </para>
    /// </summary>
    public interface ISceneLoadHandler
    {
        /// <summary>
        /// 发起一次场景加载。返回 <c>null</c> 表示无法发起（由 <see cref="SceneModule" /> 记录错误并走失败回调）。
        /// </summary>
        /// <param name="scenePath">场景路径；Addressable 场景可为地址。</param>
        /// <param name="sceneRef">场景引用；路径加载时为 <c>null</c>。</param>
        /// <param name="mode">Unity 原生加载模式。</param>
        /// <param name="resolvedKey">实现解析出的场景标识键，供事件、追踪列表与进度回调使用。</param>
        ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode,
            out string resolvedKey);

        /// <summary>
        /// 发起一次场景卸载。返回 <c>null</c> 表示无法发起（由 <see cref="SceneModule" /> 记录错误并走失败回调）。
        /// </summary>
        /// <param name="scenePath">场景路径；Addressable 场景可为地址。</param>
        /// <param name="sceneRef">场景引用；路径卸载时为 <c>null</c>。</param>
        /// <param name="resolvedKey">实现解析出的场景标识键，用于卸载记账与事件。</param>
        ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef, out string resolvedKey);
    }

    /// <summary>
    /// 默认场景加载实现：纯 <see cref="SceneManager" /> 逻辑，与引入本接口之前的行为逐字一致。
    /// 核心程序集未安装任何可选包时使用本实现。
    /// </summary>
    public sealed class SceneManagerSceneLoadHandler : ISceneLoadHandler
    {
        /// <summary>共享的无状态默认实例。</summary>
        public static readonly SceneManagerSceneLoadHandler Instance = new SceneManagerSceneLoadHandler();

        /// <inheritdoc />
        public ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef, LoadSceneMode mode,
            out string resolvedKey)
        {
            resolvedKey = scenePath;
            var operation = SceneManager.LoadSceneAsync(scenePath, mode);
            return operation != null ? new SceneManagerLoadOperation(operation, scenePath) : null;
        }

        /// <inheritdoc />
        public ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef,
            out string resolvedKey)
        {
            resolvedKey = scenePath;
            var operation = SceneManager.UnloadSceneAsync(scenePath);
            return operation != null ? new SceneManagerLoadOperation(operation, scenePath) : null;
        }
    }

    /// <summary><see cref="SceneManager" /> 异步操作的适配：仅转发进度与完成状态，场景按路径回查。</summary>
    internal sealed class SceneManagerLoadOperation : ISceneLoadOperation
    {
        readonly AsyncOperation _operation;
        readonly string _scenePath;

        internal SceneManagerLoadOperation(AsyncOperation operation, string scenePath)
        {
            _operation = operation;
            _scenePath = scenePath;
        }

        public bool IsDone => _operation.isDone;

        public float Progress => _operation.progress;

        public bool Succeeded => true;

        public Scene LoadedScene => IsDone ? SceneModule.ResolveLoadedScene(_scenePath) : default;
    }
}

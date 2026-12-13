using System;
using UnityEngine;

namespace Runestone.AesirModules
{
    /// <summary>
    /// UI 模块的门面级服务接口。Aesir 默认实现由 <see cref="UIModule" /> 承载，
    /// 可通过 <see cref="UIModule.SetService" /> 在首次使用前替换为自定义 UI 服务。
    /// </summary>
    /// <remarks>
    /// 接口与 <see cref="UIModule" /> 的公开静态快捷 API 一一对应；替换后静态门面全部转发到替换实例。
    /// 面板 / 窗口基类、<see cref="IUIAssetLoader" /> 与 <see cref="UIRoot" /> 契约保持不变。
    /// </remarks>
    public interface IUIService
    {
        /// <summary>是否已存在可用的 UI 服务（默认实现下等价于 UIModule 实例已存在）。</summary>
        bool HasInstance { get; }

        /// <summary>批量关闭面板，返回关闭数量。</summary>
        int HideAll(params Type[] exceptTypes);

        /// <summary>注册面板预制体。</summary>
        void RegisterPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIPanel;

        /// <summary>注册面板预制体（按实例类型）。</summary>
        void RegisterPrefab<T>(T prefab) where T : MonoBehaviour, IUIPanel;

        /// <summary>打开面板。</summary>
        T Show<T>(object payload = null, string path = null) where T : MonoBehaviour, IUIPanel;

        /// <summary>按资源路径打开面板。</summary>
        T Show<T>(string path) where T : MonoBehaviour, IUIPanel;

        /// <summary>打开面板（强类型 payload）。</summary>
        TPanel Show<TPanel, TPayload>(TPayload payload, string path = null)
            where TPanel : MonoBehaviour, IUIPanel;

        /// <summary>关闭面板。</summary>
        void Hide<T>() where T : MonoBehaviour, IUIPanel;

        /// <summary>获取已注册面板；无实例时返回 null。</summary>
        T Get<T>() where T : MonoBehaviour, IUIPanel;

        /// <summary>面板预制体是否已注册。</summary>
        bool ContainPrefab<T>() where T : MonoBehaviour, IUIPanel;

        /// <summary>预热面板。</summary>
        bool Prewarm<T>(string path = null) where T : MonoBehaviour, IUIPanel;

        /// <summary>批量关闭窗口，返回关闭数量。</summary>
        int CloseAll(params Type[] exceptTypes);

        /// <summary>打开窗口。</summary>
        T Open<T>(object payload = null, string path = null) where T : MonoBehaviour, IUIWindow;

        /// <summary>按资源路径打开窗口。</summary>
        T Open<T>(string path) where T : MonoBehaviour, IUIWindow;

        /// <summary>关闭窗口。</summary>
        void Close<T>() where T : MonoBehaviour, IUIWindow;

        /// <summary>获取已注册窗口；无实例时返回 null。</summary>
        T GetWindow<T>() where T : MonoBehaviour, IUIWindow;

        /// <summary>预热窗口。</summary>
        bool PrewarmWindow<T>(string path = null) where T : MonoBehaviour, IUIWindow;

        /// <summary>注册窗口类型对应的预制体。</summary>
        void RegisterWindowPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIWindow;

        /// <summary>窗口预制体是否已注册。</summary>
        bool ContainWindowPrefab<T>() where T : MonoBehaviour, IUIWindow;
    }
}

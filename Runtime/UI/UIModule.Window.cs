using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirModules
{
    public partial class UIModule
    {
        readonly List<Type> _destroyedWindowKeys = new List<Type>();

        /// <summary>窗口实例注册表，键 = 窗口实例的实际类型；与面板注册表相互独立。</summary>
        readonly Dictionary<Type, IUIWindow> _windowDict = new Dictionary<Type, IUIWindow>();

        UIMaskMode _maskMode;
        bool _maskModeResolved;

        /// <summary>当前有效窗口实例的注册快照，键 = 实例实际类型；已销毁条目不会出现在快照中。</summary>
        /// <remarks>
        /// 返回独立副本的只读包装，不直接暴露内部 Dictionary。这样调用方不能强转集合并绕过 UIModule
        /// 增删注册记录，枚举快照时也不会被后续 Open/Close/OnDestroy 修改内部字典所打断。
        /// 每次读取有 O(n) 分配，适用于诊断与场景清理冷路径；高频单实例读取请使用 Get/TryGet。
        /// 集合只读不代表 IUIWindow 活对象被冻结，生命周期仍须由 UIModule 驱动。
        /// </remarks>
        public IReadOnlyDictionary<Type, IUIWindow> RegisteredWindows => SnapshotInstanceRegistry(_windowDict);

        /// <summary>
        /// 窗口蒙版调度模式。初值来自 UIModuleConfigSO；运行时切换只覆盖内存值并立即重算蒙版。
        /// </summary>
        public UIMaskMode MaskMode
        {
            get
            {
                if (!_maskModeResolved)
                {
                    _maskMode = UIModuleConfigSO.Instance.maskMode;
                    _maskModeResolved = true;
                }

                return _maskMode;
            }
            set
            {
                _maskMode = value;
                _maskModeResolved = true;
                RefreshWindowMasks();
            }
        }

        /// <summary>打开窗口（泛型）。不存在则实例化并驱动生命周期；已存在则置顶并重新 Show。</summary>
        public T OpenWindow<T>(object payload = null, string path = null)
            where T : MonoBehaviour, IUIWindow =>
            OpenWindow(typeof(T), payload, path) as T;

        /// <summary>
        /// 打开窗口。新窗口以停用状态实例化，按挂载 UIRoot → 接线根 Canvas → Initialize → Show 驱动。
        /// 注册表以实例实际类型为键；根节点缺 Canvas 时记录错误并中止。
        /// </summary>
        public IUIWindow OpenWindow(Type windowType, object payload = null, string path = null)
        {
            EnsureReady();
            if (windowType == null)
            {
                return null;
            }

            if (typeof(IUIPanel).IsAssignableFrom(windowType))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"{windowType.Name} 是面板（实现了 IUIPanel），请使用 ShowPanel / UIModule.Show<T>()");
                return null;
            }

            if (_windowDict.TryGetValue(windowType, out var window) && IsDestroyedRecord(window))
            {
                _windowDict.Remove(windowType);
                window = null;
            }

            if (window == null)
            {
                var relatedKey = FindRegisteredRelatedWindowKey(windowType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                        $"窗口注册表以实例的实际类型为键：已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 OpenWindow（{windowType.Name} 是其基类或接口）");
                    return null;
                }

                window = InstantiateWindowAndAttach(windowType, path);
                if (window == null)
                {
                    return null;
                }

                _windowDict[window.GetType()] = window;
                window.Initialize();
                window.Show(payload);
                RefreshWindowMasks();
                return window;
            }

            var mono = window as MonoBehaviour;
            if (mono == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"窗口 {window.GetType().Name} 不是 MonoBehaviour，无法执行挂载与置顶");
                return null;
            }

            if (mono.transform.parent != _uiRoot.transform)
            {
                mono.transform.SetParent(_uiRoot.transform, false);
            }

            mono.transform.SetAsLastSibling();
            window.Show(payload);
            RefreshWindowMasks();
            return window;
        }

        /// <summary>关闭窗口（泛型）。按 DestroyOnHide 决定销毁或隐藏。</summary>
        public void CloseWindow<T>() where T : MonoBehaviour, IUIWindow => CloseWindow(typeof(T));

        /// <summary>
        /// 关闭窗口。键语义与幂等约定与 HidePanel 一致；有效目标的关闭路径在 finally 中统一结算蒙版。
        /// </summary>
        public void CloseWindow(Type windowType)
        {
            if (windowType == null)
            {
                return;
            }

            if (typeof(IUIPanel).IsAssignableFrom(windowType))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"{windowType.Name} 是面板（实现了 IUIPanel），请使用 HidePanel / UIModule.Hide<T>()");
                return;
            }

            if (!_windowDict.TryGetValue(windowType, out _))
            {
                var relatedKey = FindRegisteredRelatedWindowKey(windowType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                        $"未关闭任何窗口：注册表以实例的实际类型为键，已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 CloseWindow（{windowType.Name} 是其基类或接口）");
                }

                return;
            }

            try
            {
                CloseWindowCore(windowType);
            }
            finally
            {
                RefreshWindowMasks();
            }
        }

        /// <summary>
        /// 关闭调用开始时已注册且处于开放状态的全部窗口，白名单中的实际类型、基类或接口匹配项保留。
        /// </summary>
        /// <remarks>
        /// 使用“类型 + 实例”快照，关闭回调中重建的同类型新实例不属于本批次。null 数组等价无白名单，
        /// null 元素忽略；已隐藏、仅预热、已销毁和白名单实例不计数。整批只进行一次最终蒙版结算，
        /// 生命周期异常 fail-fast 向外传播，finally 仍保证蒙版与当前注册表一致。
        /// </remarks>
        /// <param name="exceptTypes">本次调用保留的窗口类型、基类或接口。</param>
        /// <returns>本次实际发起关闭的开放窗口数量。</returns>
        public int CloseAllWindows(params Type[] exceptTypes)
        {
            var snapshot = new List<KeyValuePair<Type, IUIWindow>>(_windowDict);
            var closedCount = 0;
            try
            {
                for (var i = 0; i < snapshot.Count; i++)
                {
                    var pair = snapshot[i];
                    if (IsExcepted(pair.Key, exceptTypes) ||
                        !_windowDict.TryGetValue(pair.Key, out var current) ||
                        !ReferenceEquals(current, pair.Value))
                    {
                        continue;
                    }

                    if (CloseWindowCore(pair.Key))
                    {
                        closedCount++;
                    }
                }
            }
            finally
            {
                RefreshWindowMasks();
            }

            return closedCount;
        }

        /// <summary>静态快捷：批量关闭窗口；无模块时返回 0，不创建模块、宿主或 UIRoot。</summary>
        public static int CloseAll(params Type[] exceptTypes)
        {
            if (CustomService is { } service)
            {
                return service.CloseAll(exceptTypes);
            }

            return TryGetExisting(out var module) ? module.CloseAllWindows(exceptTypes) : 0;
        }

        /// <summary>获取已注册窗口实例；以基类误查派生实例时记录键语义警告。</summary>
        public IUIWindow GetWindow(Type windowType)
        {
            if (TryGetWindow(windowType, out var window))
            {
                return window;
            }

            if (windowType != null)
            {
                var relatedKey = FindRegisteredRelatedWindowKey(windowType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                        $"未获取到窗口实例：注册表以实例的实际类型为键，已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 GetWindow（{windowType.Name} 是其基类或接口）");
                }
            }

            return null;
        }

        /// <summary>尝试按实际类型获取有效窗口；不输出键语义诊断，已销毁记录会被移除。</summary>
        public bool TryGetWindow(Type windowType, out IUIWindow window)
        {
            window = null;
            if (windowType == null || !_windowDict.TryGetValue(windowType, out window))
            {
                return false;
            }

            if (!IsDestroyedRecord(window))
            {
                return true;
            }

            _windowDict.Remove(windowType);
            window = null;
            return false;
        }

        /// <summary>预热窗口；已存在（激活或停用）时返回 true，不重复触发生命周期。</summary>
        public bool PrewarmWindow(Type windowType, string path = null)
        {
            EnsureReady();
            if (windowType == null)
            {
                return false;
            }

            if (typeof(IUIPanel).IsAssignableFrom(windowType))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"{windowType.Name} 是面板（实现了 IUIPanel），请使用 PrewarmPanel / UIModule.Prewarm<T>()");
                return false;
            }

            if (_windowDict.TryGetValue(windowType, out var registeredWindow) &&
                IsDestroyedRecord(registeredWindow))
            {
                _windowDict.Remove(windowType);
            }
            else if (_windowDict.ContainsKey(windowType))
            {
                return true;
            }

            var relatedKey = FindRegisteredRelatedWindowKey(windowType);
            if (relatedKey != null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"窗口注册表以实例的实际类型为键：已存在 {relatedKey.Name} 的实例，" +
                    $"请以实际类型调用 PrewarmWindow（{windowType.Name} 是其基类或接口）");
                return false;
            }

            var window = InstantiateWindowAndAttach(windowType, path);
            if (window == null)
            {
                return false;
            }

            _windowDict[window.GetType()] = window;
            window.Initialize();
            return true;
        }

        /// <summary>注册窗口类型对应的预制体（与面板共用同一份预制体注册表）。</summary>
        public void RegisterWindowPrefab(Type windowType, GameObject prefab)
        {
            if (windowType == null || prefab == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    "注册窗口类型对应的预制体到 [UIModule] 中失败：windowType 或 prefab 为空");
                return;
            }

            _prefabDict[windowType] = prefab;
            _prefabSourcePaths.Remove(windowType);
        }

        /// <summary>窗口类型对应的预制体是否已注册。</summary>
        public bool ContainWindowPrefabAsset(Type windowType) =>
            windowType != null && _prefabDict.ContainsKey(windowType);

        /// <summary>静态快捷：打开窗口。</summary>
        public static T Open<T>(object payload = null, string path = null)
            where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                return service.Open<T>(payload, path);
            }

            return Instance.OpenWindow(typeof(T), payload, path) as T;
        }

        /// <summary>静态快捷：按资源路径打开窗口，避免单参字符串被 object payload 吞掉。</summary>
        public static T Open<T>(string path) where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                return service.Open<T>(path);
            }

            return Instance.OpenWindow(typeof(T), null, path) as T;
        }

        /// <summary>静态快捷：关闭窗口。</summary>
        public static void Close<T>() where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                service.Close<T>();
                return;
            }

            Instance.CloseWindow(typeof(T));
        }

        /// <summary>静态快捷：获取已注册窗口；无模块时返回 null，不创建宿主。</summary>
        public static T GetWindow<T>() where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                return service.GetWindow<T>();
            }

            return TryGetExisting(out var module) ? module.GetWindow(typeof(T)) as T : null;
        }

        /// <summary>静态快捷：预热窗口。</summary>
        public static bool PrewarmWindow<T>(string path = null) where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                return service.PrewarmWindow<T>(path);
            }

            return Instance.PrewarmWindow(typeof(T), path);
        }

        /// <summary>静态快捷：注册窗口类型对应的预制体。</summary>
        public static void RegisterWindowPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                service.RegisterWindowPrefab<T>(prefab);
                return;
            }

            Instance.RegisterWindowPrefab(typeof(T), prefab);
        }

        /// <summary>静态快捷：窗口预制体是否已注册；无模块时返回 false。</summary>
        public static bool ContainWindowPrefab<T>() where T : MonoBehaviour, IUIWindow
        {
            if (CustomService is { } service)
            {
                return service.ContainWindowPrefab<T>();
            }

            return TryGetExisting(out var module) && module.ContainWindowPrefabAsset(typeof(T));
        }

        internal static void RemoveWindowRecord(IUIWindow window)
        {
            if (_instance == null)
            {
                return;
            }

            var windowKey = window.GetType();
            if (_instance._windowDict.TryGetValue(windowKey, out var recorded) && recorded == window)
            {
                _instance._windowDict.Remove(windowKey);
                _instance.RefreshWindowMasks();
            }
        }

        bool CloseWindowCore(Type windowType)
        {
            if (!_windowDict.TryGetValue(windowType, out var window))
            {
                return false;
            }

            if (IsDestroyedRecord(window))
            {
                _windowDict.Remove(windowType);
                return false;
            }

            if (!window.IsOpen)
            {
                return false;
            }

            if (window.DestroyOnHide)
            {
                _windowDict.Remove(windowType);
                window.DestroyWindow();
            }
            else
            {
                window.Hide();
            }

            return true;
        }

        IUIWindow InstantiateWindowAndAttach(Type windowType, string path)
        {
            WarnIfOrphanExists(windowType);
            var prefab = ResolvePrefab(windowType, path, true);
            if (prefab == null)
            {
                return null;
            }

            var windowGo = InstantiateInactive(prefab);
            var window = windowGo.GetComponent<IUIWindow>();
            if (window == null)
            {
                AesirModulesDebug.LogError(windowGo, AesirModulesDebug.UIModuleTag,
                    "预制体[" + prefab.name + "]没有挂载实现了 IUIWindow 的组件");
                Destroy(windowGo);
                return null;
            }

            var canvas = windowGo.GetComponent<Canvas>();
            if (canvas == null)
            {
                AesirModulesDebug.LogError(windowGo, AesirModulesDebug.UIModuleTag,
                    "窗口预制体[" + prefab.name + "]根节点缺少 Canvas 组件（窗口为 Canvas 根 UI，" +
                    "预制体根节点须自带 Canvas + CanvasScaler + GraphicRaycaster）");
                Destroy(windowGo);
                return null;
            }

            windowGo.transform.SetParent(_uiRoot.transform, false);
            windowGo.transform.SetAsLastSibling();

            var uiCamera = _uiRoot.UICamera;
            if (uiCamera == null)
            {
                AesirModulesDebug.LogError(windowGo, AesirModulesDebug.UIModuleTag,
                    "UIRoot 缺少 UICamera，窗口无法接线渲染");
                Destroy(windowGo);
                return null;
            }

            _uiRoot.CanvasConfig.ApplyToCanvas(canvas);
            canvas.worldCamera = uiCamera;
            canvas.sortingOrder = window.SortingOrder;
            UIRoot.SetLayerRecursively(windowGo.transform, UIRoot.UILayerIndex);
            return window;
        }

        void RefreshWindowMasks()
        {
            _destroyedWindowKeys.Clear();
            var destroyedKeys = _destroyedWindowKeys;

            if (MaskMode == UIMaskMode.Stacked)
            {
                foreach (var pair in _windowDict)
                {
                    if (IsDestroyedRecord(pair.Value))
                    {
                        destroyedKeys.Add(pair.Key);
                        continue;
                    }

                    pair.Value.SetMaskVisible(pair.Value.IsOpen);
                }

                RemoveDestroyedWindowRecords(destroyedKeys);
                return;
            }

            IUIWindow topWindow = null;
            var topOrder = 0;
            var topSiblingIndex = 0;
            foreach (var pair in _windowDict)
            {
                var window = pair.Value;
                if (IsDestroyedRecord(window))
                {
                    destroyedKeys.Add(pair.Key);
                    continue;
                }

                window.SetMaskVisible(false);
                var mono = window as MonoBehaviour;
                if (mono == null || !window.IsOpen)
                {
                    continue;
                }

                var order = window.SortingOrder;
                var siblingIndex = mono.transform.GetSiblingIndex();
                if (topWindow == null || order > topOrder ||
                    (order == topOrder && siblingIndex > topSiblingIndex))
                {
                    topWindow = window;
                    topOrder = order;
                    topSiblingIndex = siblingIndex;
                }
            }

            topWindow?.SetMaskVisible(true);
            RemoveDestroyedWindowRecords(destroyedKeys);
        }

        void RemoveDestroyedWindowRecords(List<Type> destroyedKeys)
        {
            for (var i = 0; i < destroyedKeys.Count; i++)
            {
                _windowDict.Remove(destroyedKeys[i]);
            }
        }

        Type FindRegisteredRelatedWindowKey(Type windowType) =>
            FindRegisteredRelatedKey(_windowDict, windowType);
    }
}

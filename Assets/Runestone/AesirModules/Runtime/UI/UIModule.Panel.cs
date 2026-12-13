using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runestone.AesirModules
{
    public partial class UIModule
    {
        /// <summary>面板实例注册表，键 = 面板实例的实际类型；IsOpen 由面板实例自身记录。</summary>
        readonly Dictionary<Type, IUIPanel> _panelDict = new Dictionary<Type, IUIPanel>();

        /// <summary>当前有效面板实例的注册快照，键 = 实例实际类型；已销毁条目不会出现在快照中。</summary>
        /// <remarks>
        /// 返回独立副本的只读包装，不直接暴露内部 Dictionary。这样调用方不能强转集合并绕过 UIModule
        /// 增删注册记录，枚举快照时也不会被后续 Show/Hide/OnDestroy 修改内部字典所打断。
        /// 每次读取有 O(n) 分配，适用于诊断与场景清理冷路径；高频单实例读取请使用 Get/TryGet。
        /// 集合只读不代表 IUIPanel 活对象被冻结，生命周期仍须由 UIModule 驱动。
        /// </remarks>
        public IReadOnlyDictionary<Type, IUIPanel> RegisteredPanels => SnapshotInstanceRegistry(_panelDict);

        /// <summary>注册面板类型对应的预制体（泛型版本）。</summary>
        public void RegisterPanelPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIPanel =>
            RegisterPanelPrefab(typeof(T), prefab);

        /// <summary>注册面板类型对应的预制体。</summary>
        public void RegisterPanelPrefab(Type panelType, GameObject prefab)
        {
            if (panelType == null || prefab == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    "注册预制体资源到 [UIModule] 中失败：panelType 或 prefab 为空");
                return;
            }

            _prefabDict[panelType] = prefab;
            _prefabSourcePaths.Remove(panelType);
        }

        /// <summary>打开面板（泛型）。已存在则置顶并重新 Show；不存在则实例化并驱动生命周期。</summary>
        public T ShowPanel<T>(object payload = null, string path = null) where T : MonoBehaviour, IUIPanel =>
            ShowPanel(typeof(T), payload, path) as T;

        /// <summary>打开面板（泛型 + 强类型 payload）。</summary>
        public TPanel ShowPanel<TPanel, TPayload>(TPayload payload, string path = null)
            where TPanel : MonoBehaviour, IUIPanel =>
            ShowPanel(typeof(TPanel), payload, path) as TPanel;

        /// <summary>
        /// 打开面板。新面板以停用状态实例化，按挂层 → Initialize → Show 顺序驱动。
        /// 所属层 Canvas 不存在时自动创建；已注册面板再次显示时也按当前 Layer 确保目标层并重新挂载。
        /// 注册表以实例实际类型为键；以基类操作已注册派生实例时记录错误并拒绝重复实例化。
        /// </summary>
        public IUIPanel ShowPanel(Type panelType, object payload = null, string path = null)
        {
            EnsureReady();
            if (panelType == null)
            {
                return null;
            }

            if (typeof(IUIWindow).IsAssignableFrom(panelType))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"{panelType.Name} 是窗口（实现了 IUIWindow），请使用 OpenWindow / UIModule.Open<T>()");
                return null;
            }

            if (_panelDict.TryGetValue(panelType, out var panel) && IsDestroyedRecord(panel))
            {
                _panelDict.Remove(panelType);
                panel = null;
            }

            if (panel == null)
            {
                var relatedKey = FindRegisteredRelatedPanelKey(panelType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                        $"面板注册表以实例的实际类型为键：已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 ShowPanel（{panelType.Name} 是其基类或接口）");
                    return null;
                }

                panel = InstantiateAndAttach(panelType, path);
                if (panel == null)
                {
                    return null;
                }

                // 注册先于生命周期回调：OnInit/OnShow 内递归 Show/Get 同类型可命中自身
                _panelDict[panel.GetType()] = panel;
                panel.Initialize();
                panel.Show(payload);
                return panel;
            }

            var root = _uiRoot.EnsureLayer(panel.Layer);

            var mono = panel as MonoBehaviour;
            if (mono == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"面板 {panel.GetType().Name} 不是 MonoBehaviour，无法执行挂层与置顶");
                return null;
            }

            if (mono.transform.parent != root)
            {
                mono.transform.SetParent(root, false);
            }

            mono.transform.SetAsLastSibling();
            panel.Show(payload);
            return panel;
        }

        /// <summary>关闭面板（泛型）。按 DestroyOnHide 决定销毁或隐藏。</summary>
        public void HidePanel<T>() where T : MonoBehaviour, IUIPanel => HidePanel(typeof(T));

        /// <summary>
        /// 关闭面板。按 DestroyOnHide 决定销毁或隐藏；未注册、已隐藏或仅预热时幂等返回。
        /// 以基类操作已注册派生实例时记录键语义警告，不做多态关闭。
        /// </summary>
        public void HidePanel(Type panelType)
        {
            if (panelType == null)
            {
                return;
            }

            if (!_panelDict.TryGetValue(panelType, out _))
            {
                var relatedKey = FindRegisteredRelatedPanelKey(panelType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                        $"未关闭任何面板：注册表以实例的实际类型为键，已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 HidePanel（{panelType.Name} 是其基类或接口）");
                }

                return;
            }

            HidePanelCore(panelType);
        }

        /// <summary>
        /// 关闭调用开始时已注册且处于开放状态的全部面板，白名单中的实际类型、基类或接口匹配项保留。
        /// </summary>
        /// <remarks>
        /// 使用“类型 + 实例”快照：关闭回调可移除注册记录，但不会使字典枚举失效；回调中重建的同类型
        /// 新实例不属于本批次，不会被误关。null 数组等价无白名单，null 元素忽略。
        /// 已隐藏、仅预热、已销毁和白名单实例不计入返回值；注册表外实例不受本方法管理。
        /// 生命周期异常遵循 fail-fast 向外传播。
        /// </remarks>
        /// <param name="exceptTypes">本次调用保留的面板类型、基类或接口。</param>
        /// <returns>本次实际发起关闭的开放面板数量。</returns>
        public int HideAllPanels(params Type[] exceptTypes)
        {
            var snapshot = new List<KeyValuePair<Type, IUIPanel>>(_panelDict);
            var closedCount = 0;
            for (var i = 0; i < snapshot.Count; i++)
            {
                var pair = snapshot[i];
                if (IsExcepted(pair.Key, exceptTypes) ||
                    !_panelDict.TryGetValue(pair.Key, out var current) ||
                    !ReferenceEquals(current, pair.Value))
                {
                    continue;
                }

                if (HidePanelCore(pair.Key))
                {
                    closedCount++;
                }
            }

            return closedCount;
        }

        /// <summary>静态快捷：批量关闭面板；无模块时返回 0，不创建模块、宿主或 UIRoot。</summary>
        public static int HideAll(params Type[] exceptTypes)
        {
            if (CustomService is { } service)
            {
                return service.HideAll(exceptTypes);
            }

            return TryGetExisting(out var module) ? module.HideAllPanels(exceptTypes) : 0;
        }

        /// <summary>获取已注册的面板实例；以基类误查派生实例时记录键语义警告。</summary>
        public T GetPanel<T>() where T : MonoBehaviour, IUIPanel => GetPanel(typeof(T)) as T;

        /// <summary>获取已注册的面板实例（Type 版本）；未注册返回 null。</summary>
        public IUIPanel GetPanel(Type panelType)
        {
            if (TryGetPanel(panelType, out var panel))
            {
                return panel;
            }

            if (panelType != null)
            {
                var relatedKey = FindRegisteredRelatedPanelKey(panelType);
                if (relatedKey != null)
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.UIModuleTag,
                        $"未获取到面板实例：注册表以实例的实际类型为键，已存在 {relatedKey.Name} 的实例，" +
                        $"请以实际类型调用 GetPanel（{panelType.Name} 是其基类或接口）");
                }
            }

            return null;
        }

        /// <summary>尝试按实际类型获取有效面板；不输出键语义诊断，已销毁记录会被移除。</summary>
        public bool TryGetPanel(Type panelType, out IUIPanel panel)
        {
            panel = null;
            if (panelType == null || !_panelDict.TryGetValue(panelType, out panel))
            {
                return false;
            }

            if (!IsDestroyedRecord(panel))
            {
                return true;
            }

            _panelDict.Remove(panelType);
            panel = null;
            return false;
        }

        /// <summary>面板类型对应的预制体是否已注册。</summary>
        public bool ContainPrefabAsset<T>() where T : MonoBehaviour, IUIPanel =>
            _prefabDict.ContainsKey(typeof(T));

        /// <summary>预热面板（泛型）。预实例化并隐藏，后续 Show 直接复用。</summary>
        public bool PrewarmPanel<T>(string path = null) where T : MonoBehaviour, IUIPanel =>
            PrewarmPanel(typeof(T), path);

        /// <summary>预热面板；已存在（激活或停用）时返回 true，不重复触发生命周期。</summary>
        public bool PrewarmPanel(Type panelType, string path = null)
        {
            EnsureReady();
            if (panelType == null)
            {
                return false;
            }

            if (typeof(IUIWindow).IsAssignableFrom(panelType))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"{panelType.Name} 是窗口（实现了 IUIWindow），请使用 PrewarmWindow / UIModule.PrewarmWindow<T>()");
                return false;
            }

            if (_panelDict.TryGetValue(panelType, out var registered) && IsDestroyedRecord(registered))
            {
                _panelDict.Remove(panelType);
            }
            else if (_panelDict.ContainsKey(panelType))
            {
                return true;
            }

            var relatedKey = FindRegisteredRelatedPanelKey(panelType);
            if (relatedKey != null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                    $"面板注册表以实例的实际类型为键：已存在 {relatedKey.Name} 的实例，" +
                    $"请以实际类型调用 PrewarmPanel（{panelType.Name} 是其基类或接口）");
                return false;
            }

            var panel = InstantiateAndAttach(panelType, path);
            if (panel == null)
            {
                return false;
            }

            _panelDict[panel.GetType()] = panel;
            panel.Initialize();
            return true;
        }

        /// <summary>静态快捷：注册面板预制体。</summary>
        public static void RegisterPrefab<T>(GameObject prefab) where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                service.RegisterPrefab<T>(prefab);
                return;
            }

            Instance.RegisterPanelPrefab<T>(prefab);
        }

        public static void RegisterPrefab<T>(T prefab) where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                service.RegisterPrefab<T>(prefab);
                return;
            }

            Instance.RegisterPanelPrefab<T>(prefab.gameObject);
        }

        /// <summary>静态快捷：打开面板。</summary>
        public static T Show<T>(object payload = null, string path = null)
            where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.Show<T>(payload, path);
            }

            return Instance.ShowPanel<T>(payload, path);
        }

        /// <summary>静态快捷：按资源路径打开面板，避免单参字符串被 object payload 吞掉。</summary>
        public static T Show<T>(string path) where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.Show<T>(path);
            }

            return Instance.ShowPanel<T>(null, path);
        }

        /// <summary>静态快捷：打开面板（强类型 payload）。</summary>
        public static TPanel Show<TPanel, TPayload>(TPayload payload, string path = null)
            where TPanel : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.Show<TPanel, TPayload>(payload, path);
            }

            return Instance.ShowPanel<TPanel, TPayload>(payload, path);
        }

        /// <summary>静态快捷：关闭面板。</summary>
        public static void Hide<T>() where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                service.Hide<T>();
                return;
            }

            Instance.HidePanel<T>();
        }

        /// <summary>静态快捷：获取已注册面板；无模块时返回 null，不创建宿主。</summary>
        public static T Get<T>() where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.Get<T>();
            }

            return TryGetExisting(out var module) ? module.GetPanel<T>() : null;
        }

        /// <summary>静态快捷：面板预制体是否已注册；无模块时返回 false。</summary>
        public static bool ContainPrefab<T>() where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.ContainPrefab<T>();
            }

            return TryGetExisting(out var module) && module.ContainPrefabAsset<T>();
        }

        /// <summary>静态快捷：预热面板。</summary>
        public static bool Prewarm<T>(string path = null) where T : MonoBehaviour, IUIPanel
        {
            if (CustomService is { } service)
            {
                return service.Prewarm<T>(path);
            }

            return Instance.PrewarmPanel<T>(path);
        }

        internal static void RemovePanelRecord(IUIPanel panel)
        {
            if (_instance == null)
            {
                return;
            }

            var panelKey = panel.GetType();
            if (_instance._panelDict.TryGetValue(panelKey, out var recorded) && recorded == panel)
            {
                _instance._panelDict.Remove(panelKey);
            }
        }

        bool HidePanelCore(Type panelType)
        {
            if (!_panelDict.TryGetValue(panelType, out var panel))
            {
                return false;
            }

            if (IsDestroyedRecord(panel))
            {
                _panelDict.Remove(panelType);
                return false;
            }

            if (!panel.IsOpen)
            {
                return false;
            }

            if (panel.DestroyOnHide)
            {
                _panelDict.Remove(panelType);
                panel.DestroyPanel();
            }
            else
            {
                panel.Hide();
            }

            return true;
        }

        IUIPanel InstantiateAndAttach(Type panelType, string path)
        {
            WarnIfOrphanExists(panelType);
            var prefab = ResolvePrefab(panelType, path, false);
            if (prefab == null)
            {
                return null;
            }

            var panelGo = InstantiateInactive(prefab);
            var panel = panelGo.GetComponent<IUIPanel>();
            if (panel == null)
            {
                AesirModulesDebug.LogError(panelGo, AesirModulesDebug.UIModuleTag,
                    "预制体[" + prefab.name + "]没有挂载实现了 IUIPanel 的组件");
                Destroy(panelGo);
                return null;
            }

            var root = _uiRoot.EnsureLayer(panel.Layer);

            panelGo.transform.SetParent(root, false);
            panelGo.transform.SetAsLastSibling();
            UIRoot.SetLayerRecursively(panelGo.transform, UIRoot.UILayerIndex);
            return panel;
        }

        Type FindRegisteredRelatedPanelKey(Type panelType) => FindRegisteredRelatedKey(_panelDict, panelType);
    }
}

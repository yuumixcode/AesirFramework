using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Tests.Editor.UI
{
    /// <summary>批量关闭、重入快照与完整只读状态的集中契约测试。</summary>
    public class UIModuleBatchTests
    {
        readonly List<GameObject> _createdObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            ReopenTriggerPanel.Module = null;
            foreach (var created in _createdObjects)
            {
                if (created != null)
                {
                    Object.DestroyImmediate(created);
                }
            }

            _createdObjects.Clear();
            DestroyAll<UIRoot>();
            foreach (var module in Object.FindObjectsByType<UIModule>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                if (module.transform.parent == null)
                {
                    Object.DestroyImmediate(module.gameObject);
                }
            }

            DestroyAll<AesirModules>();
        }

        [Test]
        public void HideAllPanels_BaseTypeWhitelist_ClosesOnlyOpenNonExemptPanels()
        {
            var module = CreateModule();
            CreatePanelPrefab<BatchPanel>(false);
            CreatePanelPrefab<LoadingPanel>(false);
            CreatePanelPrefab<PrewarmedPanel>(false);
            var batch = module.ShowPanel<BatchPanel>();
            var loading = module.ShowPanel<LoadingPanel>();
            Assert.IsTrue(module.PrewarmPanel<PrewarmedPanel>());

            var closed = module.HideAllPanels(typeof(LoadingPanelBase), null);

            Assert.AreEqual(1, closed, "仅开放且未豁免的 BatchPanel 应计数");
            Assert.IsFalse(batch.IsOpen);
            Assert.IsTrue(loading.IsOpen, "派生 LoadingPanel 应由基类白名单保留");
            Assert.IsFalse(module.GetPanel<PrewarmedPanel>().IsOpen);
            Assert.IsNotNull(module.GetPanel<PrewarmedPanel>(), "仅预热面板应保持注册且不计数");
        }

        [Test]
        public void HideAllPanels_CallbackRecreatesSnapshotType_DoesNotCloseReplacement()
        {
            var module = CreateModule();
            CreatePanelPrefab<ReopenTriggerPanel>(false);
            CreatePanelPrefab<ReopenTargetPanel>(true);
            module.ShowPanel<ReopenTriggerPanel>();
            var original = module.ShowPanel<ReopenTargetPanel>();
            ReopenTriggerPanel.Module = module;

            var closed = 0;
            CaptureLogs(() => closed = module.HideAllPanels());

            var replacement = module.GetPanel<ReopenTargetPanel>();
            Assert.AreEqual(1, closed, "原 Target 由回调关闭，批量自身只关闭 Trigger");
            Assert.AreNotSame(original, replacement, "前置：回调应重建同类型面板");
            Assert.IsTrue(replacement.IsOpen, "替换实例不属于调用时快照，不应被外层批次误关");
        }

        [Test]
        public void CloseAllWindows_WhitelistAndMaskFallback_AreSettledTogether()
        {
            var module = CreateModule();
            module.MaskMode = UIMaskMode.Single;
            CreateWindowPrefab<BatchWindow>(600, false);
            CreateWindowPrefab<LoadingWindow>(500, false);
            var batch = module.OpenWindow<BatchWindow>();
            var loading = module.OpenWindow<LoadingWindow>();

            var closed = module.CloseAllWindows(typeof(LoadingWindowBase));

            Assert.AreEqual(1, closed);
            Assert.IsFalse(batch.IsOpen);
            Assert.IsTrue(loading.IsOpen);
            Assert.IsTrue(IsMaskActive(loading.gameObject), "最终蒙版应一次结算到保留的 Loading 窗口");
        }

        [Test]
        public void ReadOnlySnapshots_AreIndependentAndExposeRegistrationMetadata()
        {
            var module = CreateModule();
            var prefabGo = NewGameObject("PathPanelPrefab");
            prefabGo.AddComponent<BatchPanel>();
            var loader = new FakeLoader(prefabGo);
            module.RegisterAssetLoader(loader);
            var panelsBefore = module.RegisteredPanels;
            var prefabsBefore = module.RegisteredPrefabs;

            var panel = module.ShowPanel<BatchPanel>(null, "UI/BatchPanel");

            Assert.IsNotNull(panel);
            CollectionAssert.IsEmpty(panelsBefore, "旧实例快照不随后续 Show 改变");
            CollectionAssert.IsEmpty(prefabsBefore, "旧预制体快照不随后续 path 注册改变");
            Assert.AreSame(panel, module.RegisteredPanels[typeof(BatchPanel)]);
            Assert.AreSame(prefabGo, module.GetPrefab(typeof(BatchPanel)));
            Assert.IsTrue(module.TryGetPrefabSourcePath(typeof(BatchPanel), out var sourcePath));
            Assert.AreEqual("UI/BatchPanel", sourcePath);
            Assert.AreSame(loader, module.AssetLoader);
            Assert.AreSame(UIRoot.Instance, module.Root);
            Assert.IsTrue(module.DontDestroyOnLoadEnabled);
            Assert.Throws<NotSupportedException>(() =>
                ((IDictionary<Type, IUIPanel>)module.RegisteredPanels).Clear());
            Assert.IsTrue(
                module.TryGetPanel(typeof(BatchPanel), out var current) && ReferenceEquals(panel, current),
                "快照写尝试不得改变模块注册表");
        }

        [Test]
        public void StaticBatchClose_WithoutModule_ReturnsZeroWithoutCreatingHosts()
        {
            DestroyAll<UIRoot>();
            foreach (var module in Object.FindObjectsByType<UIModule>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(module.gameObject);
            }

            DestroyAll<AesirModules>();
            typeof(UIModule).GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static)
                .SetValue(null, null);

            var panels = UIModule.HideAll();
            var windows = UIModule.CloseAll();

            Assert.AreEqual(0, panels);
            Assert.AreEqual(0, windows);
            Assert.IsFalse(UIModule.HasInstance);
            Assert.AreEqual(0,
                Object.FindObjectsByType<AesirModules>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(0,
                Object.FindObjectsByType<UIRoot>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Length);
        }

        UIModule CreateModule()
        {
            var module = UIModule.Instance;
            var root = UIRoot.Instance;
            if (root.transform.childCount == 0)
            {
                typeof(UIRoot).GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(root, null);
            }

            return module;
        }

        GameObject NewGameObject(string name)
        {
            var gameObject = new GameObject(name);
            _createdObjects.Add(gameObject);
            return gameObject;
        }

        void CreatePanelPrefab<T>(bool destroyOnHide) where T : AesirBasePanel
        {
            var prefabGo = NewGameObject(typeof(T).Name + "Prefab");
            var panel = prefabGo.AddComponent<T>();
            SetSerializedBool(panel, "destroyOnHide", destroyOnHide);
            UIModule.RegisterPrefab<T>(prefabGo);
        }

        void CreateWindowPrefab<T>(int sortingOrder, bool destroyOnHide) where T : AesirBaseWindow
        {
            var prefabGo = NewGameObject(typeof(T).Name + "Prefab");
            prefabGo.AddComponent<Canvas>();
            var window = prefabGo.AddComponent<T>();
            var serialized = new SerializedObject(window);
            serialized.FindProperty("sortingOrder").intValue = sortingOrder;
            serialized.FindProperty("destroyOnHide").boolValue = destroyOnHide;
            serialized.ApplyModifiedProperties();
            var mask = new GameObject("Mask");
            mask.transform.SetParent(prefabGo.transform, false);
            UIModule.RegisterWindowPrefab<T>(prefabGo);
        }

        static void SetSerializedBool(AesirBasePanel panel, string path, bool value)
        {
            var serialized = new SerializedObject(panel);
            serialized.FindProperty(path).boolValue = value;
            serialized.ApplyModifiedProperties();
        }

        static bool IsMaskActive(GameObject windowGo) =>
            windowGo.transform.Find("Mask").gameObject.activeSelf;

        static void DestroyAll<T>() where T : Component
        {
            foreach (var component in Object.FindObjectsByType<T>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(component.gameObject);
            }
        }

        static void CaptureLogs(Action action)
        {
            Application.LogCallback handler = (_, __, ___) => { };
            Application.logMessageReceived += handler;
            LogAssert.ignoreFailingMessages = true;
            try
            {
                action();
            }
            finally
            {
                Application.logMessageReceived -= handler;
                LogAssert.ignoreFailingMessages = false;
            }
        }

        class FakeLoader : IUIAssetLoader
        {
            readonly GameObject _prefab;
            public FakeLoader(GameObject prefab) => _prefab = prefab;
            public GameObject Load(string path) => _prefab;
        }

        internal class BatchPanel : AesirBasePanel { }

        internal class LoadingPanelBase : AesirBasePanel { }

        internal class LoadingPanel : LoadingPanelBase { }

        internal class PrewarmedPanel : AesirBasePanel { }

        internal class ReopenTargetPanel : AesirBasePanel { }

        internal class ReopenTriggerPanel : AesirBasePanel
        {
            public static UIModule Module;

            protected override void OnHide()
            {
                base.OnHide();
                Module.HidePanel<ReopenTargetPanel>();
                Module.ShowPanel<ReopenTargetPanel>();
            }
        }

        internal class BatchWindow : AesirBaseWindow { }

        internal class LoadingWindowBase : AesirBaseWindow { }

        internal class LoadingWindow : LoadingWindowBase { }
    }
}

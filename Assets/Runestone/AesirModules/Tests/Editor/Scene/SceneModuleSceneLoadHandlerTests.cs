using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Tests.Editor
{
    /// <summary>
    /// 验证 <see cref="SceneModule" /> 的新加载入口：<see cref="ISceneLoadHandler" /> 注册后的路由与记账。
    /// 全部使用测试替身实现，不依赖 Addressables 包。
    /// </summary>
    public class SceneModuleSceneLoadHandlerTests
    {
        GameObject _host;
        SceneModule _module;
        FakeSceneLoadHandler _handler;

        [SetUp]
        public void SetUp()
        {
            SceneModule.UnregisterSceneLoadHandler();
            SceneAssetWrapperAddressablesBridge.Unregister();

            _host = new GameObject("SceneModule_Handler_Under_Test");
            _module = _host.AddComponent<SceneModule>();
            var instanceField = typeof(SceneModule).GetField("_instance",
                BindingFlags.NonPublic | BindingFlags.Static);
            instanceField.SetValue(null, _module);

            _handler = new FakeSceneLoadHandler();
        }

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
            {
                Object.DestroyImmediate(_host);
            }

            var instanceField = typeof(SceneModule).GetField("_instance",
                BindingFlags.NonPublic | BindingFlags.Static);
            instanceField.SetValue(null, null);
            SceneModule.UnregisterSceneLoadHandler();
            SceneAssetWrapperAddressablesBridge.Unregister();
        }

        #region 路由

        [Test]
        public void NoHandler_AddressableWrapper_StillRejected()
        {
            var failed = false;
            var wrapper = MakeAddressableWrapper("fake-address");

            LogAssert.Expect(LogType.Error, new Regex("为 Addressable 场景，SceneModule 无法加载"));
            SceneModule.LoadSceneSingle(wrapper, null, () => failed = true);

            Assert.IsTrue(failed);
        }

        [Test]
        public void RegisteredHandler_AddressableWrapper_RoutesWrapperToHandler()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var wrapper = MakeAddressableWrapper("fake-address");

            SceneModule.LoadSceneSingle(wrapper);

            Assert.AreEqual(1, _handler.LoadCount, "Addressable 引用应交由注册的加载实现");
            Assert.AreSame(wrapper, _handler.LastRef);
            Assert.AreEqual(LoadSceneMode.Single, _handler.LastMode);
        }

        [Test]
        public void RegisteredHandler_AddressableWrapper_AdditiveMode_RoutesWrapperToHandler()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var wrapper = MakeAddressableWrapper("fake-address");

            SceneModule.LoadSceneAdditive(wrapper);

            Assert.AreEqual(1, _handler.LoadCount);
            Assert.AreEqual(LoadSceneMode.Additive, _handler.LastMode);
        }

        [Test]
        public void RegisteredHandler_UnloadAddressableWrapper_RoutesToHandler()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var wrapper = MakeAddressableWrapper("fake-address");
            _handler.UnloadOp.Done = true;

            SceneModule.UnloadScene(wrapper);

            Assert.AreEqual(1, _handler.UnloadCount);
            Assert.AreSame(wrapper, _handler.LastUnloadRef);
        }

        [Test]
        public void Registration_CanChangeAnytime()
        {
            // 默认实现 → 注册 → 注销 → 再注册，每次都即时生效，不存在顺序约束
            SceneModule.RegisterSceneLoadHandler(_handler);
            var second = new FakeSceneLoadHandler();
            SceneModule.RegisterSceneLoadHandler(second);
            var wrapper = MakeAddressableWrapper("fake-address");

            SceneModule.LoadSceneSingle(wrapper);

            Assert.AreEqual(0, _handler.LoadCount, "被覆盖的实现不应再收到请求");
            Assert.AreEqual(1, second.LoadCount, "当前注册的实现应立即生效");
        }

        #endregion

        #region 域重载重置

        [Test]
        public void ResetStatics_ClearsRegisteredHandler_AndReRegistrationRestoresRouting()
        {
            var activeHandler = typeof(SceneModule).GetProperty("ActiveSceneLoadHandler",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(activeHandler, "SceneModule 应保留 ActiveSceneLoadHandler 静态入口");

            SceneModule.RegisterSceneLoadHandler(_handler);
            Assert.AreSame(_handler, activeHandler.GetValue(null), "前置：已注册的实现应生效");

            InvokeResetStatics();

            var registeredField = typeof(SceneModule).GetField("s_sceneLoadHandler",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(registeredField, "静态注册字段应存在");
            Assert.IsNull(registeredField.GetValue(null),
                "ResetStatics 必须清空静态注册字段（关闭域重载时不会回落到初始值）");
            Assert.AreSame(SceneManagerSceneLoadHandler.Instance, activeHandler.GetValue(null),
                "重置后应回到默认 SceneManager 实现");

            // 模拟注册程序集在 BeforeSceneLoad 阶段重新注册（该阶段晚于 SubsystemRegistration）
            SetInstanceTo(_module);
            SceneModule.RegisterSceneLoadHandler(_handler);
            SceneModule.LoadSceneSingle(MakeAddressableWrapper("fake-address"));

            Assert.AreEqual(1, _handler.LoadCount, "重置并重新注册后应能路由到注册的实现");
        }

        #endregion

        #region Single 加载的失效句柄清理

        [Test]
        public void SingleLoadCompletion_NotifiesHandlerToDiscardUnloadedScenes()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var addedPaths = GetAddedScenePaths();
            addedPaths.Add("Assets/Fake/OldAdditive.unity");
            SetCurrentSingleSceneKey("Assets/Fake/OldSingle.unity");

            _handler.LoadOp.Done = true;
            _handler.LoadOp.ResultScene = SceneManager.GetActiveScene();

            var completed = false;
            var routine = StartPrivateLoadRoutine(MakeAddressableWrapper("fake-address"),
                () => completed = true, null, null, LoadSceneMode.Single);
            Assert.IsFalse(routine.MoveNext());

            Assert.IsTrue(completed);
            Assert.AreEqual(1, _handler.DiscardCount, "Single 加载完成后应通知一次");
            CollectionAssert.AreEquivalent(
                new[] { "Assets/Fake/OldSingle.unity", "Assets/Fake/OldAdditive.unity" },
                _handler.DiscardedKeys,
                "旧 Single 场景与叠加场景的键都应交给实现丢弃");
            CollectionAssert.DoesNotContain(_handler.DiscardedKeys, _handler.LoadKey,
                "本次加载的场景句柄有效，不能通知丢弃");
            CollectionAssert.IsEmpty(SceneModule.AddedScenePaths, "旧叠加追踪仍应清空");
            Assert.AreEqual(_handler.LoadKey, GetCurrentSingleSceneKey(), "当前 Single 场景键应更新为本次加载");
        }

        [Test]
        public void AdditiveLoadCompletion_DoesNotDiscardHandles()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            _handler.LoadOp.Done = true;
            _handler.LoadOp.ResultScene = SceneManager.GetActiveScene();

            var routine = StartPrivateLoadRoutine(MakeAddressableWrapper("fake-address"),
                null, null, null, LoadSceneMode.Additive);
            Assert.IsFalse(routine.MoveNext());

            Assert.AreEqual(0, _handler.DiscardCount, "Additive 不卸载旧场景，不应发出丢弃通知");
        }

        [Test]
        public void FailedSingleLoad_DoesNotDiscardHandles()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var addedPaths = GetAddedScenePaths();
            addedPaths.Add("Assets/Fake/OldAdditive.unity");
            _handler.LoadOp.Done = true;
            _handler.LoadOp.Ok = false;

            LogAssert.Expect(LogType.Error, new Regex("场景加载失败"));
            var routine = StartPrivateLoadRoutine(MakeAddressableWrapper("fake-address"),
                null, () => { }, null, LoadSceneMode.Single);
            Assert.IsFalse(routine.MoveNext());

            Assert.AreEqual(0, _handler.DiscardCount, "加载失败时旧场景仍存活，不能丢弃其句柄");
            CollectionAssert.AreEqual(new[] { "Assets/Fake/OldAdditive.unity" }, SceneModule.AddedScenePaths,
                "失败时叠加追踪应保留");
        }

        #endregion

        #region 记账（协程替身手动驱动）

        [Test]
        public void RoutedAdditiveLoad_ProgressEventsAndTracking_AreKeptInSceneModule()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var wrapper = MakeAddressableWrapper("fake-address");
            var progressValues = new System.Collections.Generic.List<float>();
            var completed = false;
            var failed = false;
            var eventPaths = new System.Collections.Generic.List<string>();
            var eventHandle = SceneModule.SceneLoadedEvent.AddListener(eventPaths.Add);

            var routine = StartPrivateLoadRoutine(wrapper, () => completed = true,
                () => failed = true, progressValues.Add, LoadSceneMode.Additive);

            // 第一次 MoveNext 进入轮询并报告一次进度（0）；此处的归一化上限由 SceneModule 掌管
            Assert.IsTrue(routine.MoveNext());
            Assert.AreEqual(1, progressValues.Count);
            _handler.LoadOp.RawProgress = 0.45f;
            Assert.IsTrue(routine.MoveNext());
            Assert.AreEqual(2, progressValues.Count);
            Assert.AreEqual(0.5f, progressValues[1], 0.001f, "进度归一化上限仍由 SceneModule 负责");

            var activeScene = SceneManager.GetActiveScene();
            _handler.LoadOp.ResultScene = activeScene;
            _handler.LoadOp.Done = true;
            Assert.IsFalse(routine.MoveNext(), "完成后协程应结束");

            Assert.IsTrue(completed);
            Assert.IsFalse(failed);
            Assert.AreEqual(1f, progressValues[progressValues.Count - 1], "完成时应收尾到 1");
            CollectionAssert.AreEqual(new[] { _handler.LoadKey }, (System.Collections.Generic.IEnumerable<string>)SceneModule.AddedScenePaths);
            Assert.AreEqual(activeScene, SceneModule.LastLoadedScene, "Addressables 句柄给出的场景应写入记账");
            CollectionAssert.AreEqual(new[] { _handler.LoadKey }, eventPaths, "事件广播仍由 SceneModule 负责");

            eventHandle.Dispose();
        }

        [Test]
        public void RoutedLoad_FailedOperation_InvokesFailedWithoutCompleted()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            _handler.LoadOp.Done = true;
            _handler.LoadOp.Ok = false;
            var completed = false;
            var failed = false;

            LogAssert.Expect(LogType.Error, new Regex("场景加载失败"));
            var routine = StartPrivateLoadRoutine(MakeAddressableWrapper("fake-address"),
                () => completed = true, () => failed = true, null, LoadSceneMode.Single);
            Assert.IsFalse(routine.MoveNext());

            Assert.IsFalse(completed);
            Assert.IsTrue(failed, "实现报告失败时必须走失败回调，不能误报完成");
        }

        [Test]
        public void RoutedUnload_RemovesTrackedPathAndBroadcasts()
        {
            SceneModule.RegisterSceneLoadHandler(_handler);
            var addedPaths = (System.Collections.Generic.List<string>)typeof(SceneModule)
                .GetField("_addedScenePaths", BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(_module);
            addedPaths.Add(_handler.UnloadKey);

            var unloaded = false;
            var eventPaths = new System.Collections.Generic.List<string>();
            var eventHandle = SceneModule.SceneUnloadedEvent.AddListener(eventPaths.Add);
            _handler.UnloadOp.Done = true;

            var method = typeof(SceneModule).GetMethod("UnloadSceneInternal",
                BindingFlags.NonPublic | BindingFlags.Instance);
            var routine = (IEnumerator)method.Invoke(_module,
                new object[] { "fake-address", MakeAddressableWrapper("fake-address"),
                    (Action)(() => unloaded = true), (Action)(() => { }) });
            Assert.IsFalse(routine.MoveNext());

            Assert.IsTrue(unloaded);
            CollectionAssert.IsEmpty(SceneModule.AddedScenePaths, "卸载记账仍由 SceneModule 完成");
            CollectionAssert.AreEqual(new[] { _handler.UnloadKey }, eventPaths);
            eventHandle.Dispose();
        }

        #endregion

        #region 辅助

        IEnumerator StartPrivateLoadRoutine(SceneAssetWrapper wrapper, Action onCompleted, Action onFailed,
            Action<float> onProgress, LoadSceneMode mode)
        {
            var method = typeof(SceneModule).GetMethod("LoadSceneInternal",
                BindingFlags.NonPublic | BindingFlags.Instance);
            return (IEnumerator)method.Invoke(_module,
                new object[] { null, wrapper, onCompleted, onFailed, onProgress, mode });
        }

        static SceneAssetWrapper MakeAddressableWrapper(string address)
        {
            var wrapper = new SceneAssetWrapper();
            typeof(SceneAssetWrapper)
                .GetField("sceneAddress", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(wrapper, address);
            return wrapper;
        }

        static void InvokeResetStatics()
        {
            var method = typeof(SceneModule).GetMethod("ResetStatics",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(method, "SceneModule 应提供 ResetStatics 静态重置（对齐非泛型单例约定）");
            method.Invoke(null, null);
        }

        static void SetInstanceTo(SceneModule module)
        {
            typeof(SceneModule)
                .GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static)
                .SetValue(null, module);
        }

        List<string> GetAddedScenePaths() =>
            (List<string>)typeof(SceneModule)
                .GetField("_addedScenePaths", BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(_module);

        void SetCurrentSingleSceneKey(string key) =>
            typeof(SceneModule)
                .GetField("_currentSingleSceneKey", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_module, key);

        string GetCurrentSingleSceneKey() =>
            (string)typeof(SceneModule)
                .GetField("_currentSingleSceneKey", BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(_module);

        #endregion

        #region 替身实现

        sealed class FakeSceneLoadHandler : ISceneLoadHandler, ISceneLoadHandlerDiscardListener
        {
            public readonly FakeSceneLoadOperation LoadOp = new FakeSceneLoadOperation();
            public readonly FakeSceneLoadOperation UnloadOp = new FakeSceneLoadOperation();
            public readonly List<string> DiscardedKeys = new List<string>();
            public string LoadKey = "fake-addressable-scene";
            public string UnloadKey = "fake-addressable-scene";
            public int LoadCount;
            public int UnloadCount;
            public int DiscardCount;
            public string LastPath;
            public SceneAssetWrapper LastRef;
            public SceneAssetWrapper LastUnloadRef;
            public LoadSceneMode LastMode;

            public ISceneLoadOperation BeginLoad(string scenePath, SceneAssetWrapper sceneRef,
                LoadSceneMode mode, out string resolvedKey)
            {
                LoadCount++;
                LastPath = scenePath;
                LastRef = sceneRef;
                LastMode = mode;
                resolvedKey = LoadKey;
                return LoadOp;
            }

            public ISceneLoadOperation BeginUnload(string scenePath, SceneAssetWrapper sceneRef,
                out string resolvedKey)
            {
                UnloadCount++;
                LastPath = scenePath;
                LastUnloadRef = sceneRef;
                resolvedKey = UnloadKey;
                return UnloadOp;
            }

            public void DiscardUnloadedScenes(IReadOnlyList<string> sceneKeys)
            {
                DiscardCount++;
                DiscardedKeys.AddRange(sceneKeys);
            }
        }

        sealed class FakeSceneLoadOperation : ISceneLoadOperation
        {
            public bool Done;
            public bool Ok = true;
            public float RawProgress;
            public Scene ResultScene;

            public bool IsDone => Done;
            public float Progress => RawProgress;
            public bool Succeeded => Ok;
            public Scene LoadedScene => ResultScene;
        }

        #endregion
    }
}

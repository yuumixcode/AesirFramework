using System;
using System.Collections;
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

        #endregion

        #region 替身实现

        sealed class FakeSceneLoadHandler : ISceneLoadHandler
        {
            public readonly FakeSceneLoadOperation LoadOp = new FakeSceneLoadOperation();
            public readonly FakeSceneLoadOperation UnloadOp = new FakeSceneLoadOperation();
            public string LoadKey = "fake-addressable-scene";
            public string UnloadKey = "fake-addressable-scene";
            public int LoadCount;
            public int UnloadCount;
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

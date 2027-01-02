using System;
using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runestone.AesirArchitecture.Tests
{
    /// <summary>
    /// <see cref="EventModule.InvokeEvent{TEventArgs}" /> 缺席日志的 PlayMode 生命周期边界：
    /// <list type="number">
    ///     <item>模块从未存在过（无 OnDestroy 可依赖）：正常记录一次，静态重置后重新记录；</item>
    ///     <item>预放置模块随场景卸载：OnDestroy 阶段静默，卸载完成后重新记录；</item>
    ///     <item>应用退出：全程静默、不抛异常。</item>
    /// </list>
    /// </summary>
    public class EventModuleMissingLogPlayModeTests
    {
        const string SceneName = "AesirEventModuleMissingLogScene";

        static readonly MethodInfo ResetStatics = typeof(EventModule).GetMethod("ResetStatics",
            BindingFlags.NonPublic | BindingFlags.Static);

        static readonly MethodInfo OnApplicationQuitting =
            typeof(EventModule).GetMethod("OnApplicationQuitting",
                BindingFlags.NonPublic | BindingFlags.Static);

        Scene _originalActiveScene;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Assert.IsNotNull(ResetStatics, "EventModule 应在类内声明自重置入口");
            Assert.IsNotNull(OnApplicationQuitting, "EventModule 应有退出判定入口");
            _originalActiveScene = SceneManager.GetActiveScene();

            // 隔离前一个用例可能残留的 DDOL 事件模块，确保本类从"模块从未存在过"开始
            foreach (var module in Object.FindObjectsOfType<EventModule>(true))
            {
                Object.Destroy(module.gameObject);
            }

            yield return null;
            ResetStatics.Invoke(null, null);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            yield return UnloadIfLoaded();
            ResetStatics.Invoke(null, null);
            if (_originalActiveScene.IsValid() && _originalActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(_originalActiveScene);
            }
        }

        /// <summary>
        /// 没有任何事件模块的场景：没有模块的 OnDestroy 可依赖，缺席日志仍应记录；
        /// 关闭 Domain Reload 时静态状态重置后应重新记录。
        /// </summary>
        [UnityTest]
        public IEnumerator InvokeEvent_ModuleNeverExisted_LogsOncePerMissingPeriod()
        {
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 PlayModeEventArgs"));
            Assert.DoesNotThrow(() =>
            {
                EventModule.InvokeEvent(new object(), new PlayModeEventArgs());
                EventModule.InvokeEvent(new object(), new PlayModeEventArgs());
            }, "模块缺席不抛异常");
            LogAssert.NoUnexpectedReceived();

            ResetStatics.Invoke(null, null);
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 PlayModeEventArgs"));
            Assert.DoesNotThrow(() => EventModule.InvokeEvent(new object(), new PlayModeEventArgs()));
            LogAssert.NoUnexpectedReceived();

            yield break;
        }

        /// <summary>
        /// 预放置且不常驻的模块随场景卸载：EventModule 的 DefaultExecutionOrder(-999) 保证其 OnDestroy
        /// 先于同场景其他对象执行，后续对象在 OnDestroy 中发事件必须静默；卸载完成后的新场景仍无模块时
        /// 再发事件要重新记录一次。
        /// </summary>
        [UnityTest]
        public IEnumerator InvokeEvent_PreplacedModuleDuringSceneUnload_NoErrorLog()
        {
            var scene = SceneManager.CreateScene(SceneName);
            SceneManager.SetActiveScene(scene);

            // 模块挂在子物体上（非根）：DontDestroyOnLoad 不生效，随场景一同销毁
            var root = new GameObject("EventSceneRoot");
            SceneManager.MoveGameObjectToScene(root, scene);
            var moduleGo = new GameObject("EventModule");
            moduleGo.transform.SetParent(root.transform);
            moduleGo.AddComponent<EventModule>();
            Assert.IsTrue(EventModule.TryGetExisting(out _), "预放置模块应可见");

            var emitterGo = new GameObject("EventEmitter");
            emitterGo.transform.SetParent(root.transform);
            var emitter = emitterGo.AddComponent<FireEventOnDestroy>();

            yield return SceneManager.UnloadSceneAsync(scene);

            Assert.IsTrue(emitter.Fired, "卸载阶段应确实发出过事件（否则测试无效）");
            LogAssert.NoUnexpectedReceived();

            // 卸载完成后：新场景没有事件模块，进入新的缺失期，下一次分发重新记录一次
            LogAssert.Expect(LogType.Error, new Regex("事件模块不存在，无法分发 PlayModeEventArgs"));
            Assert.DoesNotThrow(() => EventModule.InvokeEvent(new object(), new PlayModeEventArgs()));
            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// 应用退出阶段：OnApplicationQuitting 置位后，再发事件既不抛异常也不记录错误日志。
        /// </summary>
        [UnityTest]
        public IEnumerator InvokeEvent_ApplicationQuitting_NoErrorLog()
        {
            OnApplicationQuitting.Invoke(null, null);

            Assert.DoesNotThrow(() =>
            {
                EventModule.InvokeEvent(new object(), new PlayModeEventArgs());
                EventModule.InvokeEvent(new object(), new PlayModeEventArgs());
            }, "退出阶段发事件不得抛异常");
            LogAssert.NoUnexpectedReceived();

            yield break;
        }

        /// <summary>
        /// 两个无句柄退订入口走非创建查询：模块与架构宿主皆不存在时调用，不产生新物体、组件或缺席日志。
        /// </summary>
        [UnityTest]
        public IEnumerator RemoveListener_WithoutModuleOrHost_CreatesNothing()
        {
            foreach (var host in Object.FindObjectsOfType<AesirArchitecture>(true))
            {
                Object.Destroy(host.gameObject);
            }

            yield return null;
            ResetStatics.Invoke(null, null);

            var subscriber = new object();
            Assert.IsFalse(EventModule.TryGetExisting(out _), "退订前不存在事件模块");
            Assert.IsNull(Object.FindAnyObjectByType<AesirArchitecture>(FindObjectsInactive.Include),
                "退订前不存在架构宿主");

            Assert.DoesNotThrow(() =>
            {
                EventModule.RemoveListener<PlayModeEventArgs>(subscriber);
                EventModule.RemoveListener(subscriber);
            });
            yield return null;

            Assert.IsFalse(EventModule.TryGetExisting(out _), "退订后仍不存在事件模块");
            Assert.IsNull(Object.FindAnyObjectByType<AesirArchitecture>(FindObjectsInactive.Include),
                "退订后不应新建架构宿主");
            LogAssert.NoUnexpectedReceived();
        }

        static IEnumerator UnloadIfLoaded()
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.name == SceneName && scene.isLoaded)
                {
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
            }
        }
    }

    /// <summary>场景卸载时在其他对象 OnDestroy 中发事件，复现评审中的收尾时序。</summary>
    internal sealed class FireEventOnDestroy : MonoBehaviour
    {
        public bool Fired;

        void OnDestroy()
        {
            EventModule.InvokeEvent(this, new PlayModeEventArgs());
            EventModule.InvokeEvent(this, new PlayModeEventArgs());
            Fired = true;
        }
    }

    [Serializable]
    internal sealed class PlayModeEventArgs : AesirEventArgs { }
}

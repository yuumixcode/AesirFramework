using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runestone.AesirModules.Tests
{
    /// <summary>
    /// Addressables 集成的 PlayMode 测试。只有工程安装 Addressables 包时（宏
    /// <c>AESIR_MODULES_ADDRESSABLES</c>）本程序集才编译并运行。
    /// </summary>
    public class AddressablesSceneModulePlayModeTests
    {
        [Test]
        public void AddressablesSupport_IsEnabled()
        {
            Assert.IsTrue(SceneAssetWrapper.AddressablesSupportEnabled,
                "本测试程序集编译时宏已开启，Addressables 支持应可用");
        }

        [UnityTest]
        public IEnumerator Hook_RegistersAddressablesLoadHandler()
        {
            var field = typeof(SceneModule).GetField("s_sceneLoadHandler",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(field, "SceneModule 应保留加载实现的注册位");

            yield return null;

            var handler = field.GetValue(null);
            Assert.IsNotNull(handler, "Addressables 程序集加载时应自行注册实现");
            Assert.AreEqual("Runestone.AesirModules.Addressables.AddressablesSceneLoadHandler",
                handler.GetType().FullName);
        }

        [UnityTest]
        public IEnumerator UnloadUnknownAddressableScene_InvokesFailedWithoutUnhandledException()
        {
            var wrapper = new SceneAssetWrapper();
            typeof(SceneAssetWrapper)
                .GetField("sceneAddress", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(wrapper, "never-registered-address");

            var failed = false;
            LogAssert.Expect(LogType.Warning, new Regex("场景卸载失败或场景不存在"));
            SceneModule.UnloadScene(wrapper, null, () => failed = true);

            yield return null;
            yield return null;

            Assert.IsTrue(failed, "未加载过的 Addressable 场景卸载应走失败回调，而不是抛出未处理异常");
        }
    }
}

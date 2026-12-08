using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Tests.Editor.UI
{
    /// <summary>
    /// <see cref="UIRoot" /> 静态重置与整数层构建的 EditMode 守护用例。
    /// </summary>
    /// <remarks>
    /// 重复实例的销毁粒度无法在 EditMode 下断言：该模式下 <c>Destroy</c> 被引擎拒绝
    /// （"Destroy may not be called from edit mode"，两种粒度都是 no-op），故那条守护放在 PlayMode
    /// （<c>UIRootPlayModeTests</c>）。
    /// </remarks>
    public class UIRootTests
    {
        GameObject _rootObject;

        [TearDown]
        public void TearDown()
        {
            if (_rootObject != null)
            {
                Object.DestroyImmediate(_rootObject);
            }

            _rootObject = null;
            InvokeResetStatics();
        }

        [Test]
        public void ResetStatics_ClearsCreateInputModuleRegistration()
        {
            Action<GameObject> hook = _ => { };
            UIRoot.CreateInputModule = hook;

            InvokeResetStatics();

            Assert.IsNull(UIRoot.CreateInputModule,
                "域加载期重置必须清空输入模块注册；注册方 InputSystemModuleHook 在 BeforeSceneLoad 会重新注册，故清空不丢注册");
        }

        [Test]
        public void EnsureLayer_CustomSortingOrder_CreatesWiredCanvasOnce()
        {
            var root = CreateRoot();

            var layer = root.EnsureLayer(450);
            var repeated = root.EnsureLayer(450);

            Assert.AreSame(layer, repeated, "同一 sortingOrder 必须复用已有层");
            Assert.AreEqual(1, CountCanvases(root, 450), "重复 EnsureLayer 不得创建重复 Canvas");
            var canvas = layer.GetComponent<Canvas>();
            Assert.AreEqual(450, canvas.sortingOrder);
            Assert.AreSame(root.UICamera, canvas.worldCamera);
            Assert.AreEqual(UIRoot.UILayerIndex, layer.gameObject.layer);
            Assert.IsNotNull(layer.GetComponent<CanvasScaler>());
            Assert.IsNotNull(layer.GetComponent<GraphicRaycaster>());
        }

        [Test]
        public void Build_WithCustomLayer_PreservesLayerAndReappliesDeclaredOrder()
        {
            var root = CreateRoot();
            var customLayer = root.EnsureLayer(450);
            var customCanvas = customLayer.GetComponent<Canvas>();
            customCanvas.sortingOrder = 1;

            root.Build();

            Assert.AreSame(customLayer, root.EnsureLayer(450), "Build 不得删除或替换动态层");
            Assert.AreEqual(450, customCanvas.sortingOrder, "配置重建应以层声明值为准，而非固定映射");
            foreach (var preset in UILayers.Preset)
            {
                Assert.AreEqual(1, CountCanvases(root, preset), $"预设层 {preset} 应且只应构建一次");
            }
        }

        UIRoot CreateRoot()
        {
            _rootObject = new GameObject("UIRootTests");
            var root = _rootObject.AddComponent<UIRoot>();
            root.Build();
            return root;
        }

        static int CountCanvases(UIRoot root, int sortingOrder)
        {
            var count = 0;
            foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
            {
                if (canvas.sortingOrder == sortingOrder)
                {
                    count++;
                }
            }

            return count;
        }

        static void InvokeResetStatics()
        {
            typeof(UIRoot).GetMethod("ResetStatics", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, null);
        }
    }
}

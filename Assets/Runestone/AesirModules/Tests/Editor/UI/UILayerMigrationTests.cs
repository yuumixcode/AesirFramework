using NUnit.Framework;
using Runestone.AesirModules.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Tests.Editor.UI
{
    /// <summary>旧枚举层序列化数据迁移的 EditMode 守护用例。</summary>
    public class UILayerMigrationTests
    {
        sealed class MigrationPanel : AesirBasePanel { }

        GameObject _rootObject;

        [TearDown]
        public void TearDown()
        {
            if (_rootObject != null)
            {
                Object.DestroyImmediate(_rootObject);
            }
        }

        [Test]
        public void MigrateHierarchy_LegacyPanelAndRootEntries_MapsToSortingOrders()
        {
            var (root, panel) = CreateHierarchy(2, 4);
            var serializedRoot = new SerializedObject(root);
            var entries = serializedRoot.FindProperty(UIRoot.LayerCanvasesFieldName);
            for (var i = 0; i < entries.arraySize; i++)
            {
                entries.GetArrayElementAtIndex(i).FindPropertyRelative("layer").intValue = i;
            }

            serializedRoot.ApplyModifiedPropertiesWithoutUndo();

            var changed = UILayerMigrationMenuItems.MigrateHierarchy(_rootObject,
                out var migratedPanels, out var migratedRoots);

            Assert.IsTrue(changed);
            Assert.AreEqual(1, migratedPanels);
            Assert.AreEqual(1, migratedRoots);
            Assert.AreEqual(UILayers.Popup, panel.Layer);
            CollectionAssert.AreEqual(UILayers.Preset, ReadRootLayers(root));
            Assert.IsFalse(UILayerMigrationMenuItems.MigrateHierarchy(_rootObject, out _, out _),
                "已迁移数据再次执行不得重复变更");
        }

        [Test]
        public void MigrateHierarchy_CustomSortingOrders_LeavesValuesUntouched()
        {
            var (root, panel) = CreateHierarchy(450, 1);
            var serializedRoot = new SerializedObject(root);
            serializedRoot.FindProperty(UIRoot.LayerCanvasesFieldName)
                .GetArrayElementAtIndex(0).FindPropertyRelative("layer").intValue = 450;
            serializedRoot.ApplyModifiedPropertiesWithoutUndo();

            var changed = UILayerMigrationMenuItems.MigrateHierarchy(_rootObject, out _, out _);

            Assert.IsFalse(changed);
            Assert.AreEqual(450, panel.Layer);
            Assert.AreEqual(450, ReadRootLayers(root)[0]);
        }

        (UIRoot root, MigrationPanel panel) CreateHierarchy(int panelLayer, int entryCount)
        {
            _rootObject = new GameObject("UILayerMigrationTests");
            var root = _rootObject.AddComponent<UIRoot>();
            var panelObject = new GameObject("Panel");
            panelObject.transform.SetParent(_rootObject.transform, false);
            var panel = panelObject.AddComponent<MigrationPanel>();
            var serializedPanel = new SerializedObject(panel);
            serializedPanel.FindProperty(AesirBasePanel.LayerFieldName).intValue = panelLayer;
            serializedPanel.ApplyModifiedPropertiesWithoutUndo();
            var serializedRoot = new SerializedObject(root);
            serializedRoot.FindProperty(UIRoot.LayerCanvasesFieldName).arraySize = entryCount;
            serializedRoot.ApplyModifiedPropertiesWithoutUndo();
            return (root, panel);
        }

        static int[] ReadRootLayers(UIRoot root)
        {
            var serializedRoot = new SerializedObject(root);
            var entries = serializedRoot.FindProperty(UIRoot.LayerCanvasesFieldName);
            var layers = new int[entries.arraySize];
            for (var i = 0; i < layers.Length; i++)
            {
                layers[i] = entries.GetArrayElementAtIndex(i).FindPropertyRelative("layer").intValue;
            }

            return layers;
        }
    }
}

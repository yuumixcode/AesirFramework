using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runestone.AesirModules.Editor
{
    /// <summary>
    /// 将旧版 UI 枚举层的序列化值批量迁移为对应的 Canvas sortingOrder。
    /// </summary>
    public static class UILayerMigrationMenuItems
    {
        [MenuItem("Tools/Aesir/Modules/Migrate UI Layers to Sorting Orders", false, 1000)]
        static void MigrateProject()
        {
            if (!EditorUtility.DisplayDialog("迁移 UI 层 Sorting Order",
                    "将扫描 Assets 下全部 Prefab 与场景，把旧 UI 枚举层 0/1/2/3 转换为 100/200/300/400。\n\n" +
                    "请先提交或备份工程。此操作只应在升级后、开始使用自定义整数层之前执行。是否继续？",
                    "迁移", "取消"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var panelCount = 0;
            var rootCount = 0;
            var scenePaths = new HashSet<string>();
            var initialSceneCount = SceneManager.sceneCount;
            for (var i = 0; i < initialSceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(scene.path))
                {
                    scenePaths.Add(scene.path);
                }

                var changed = MigrateScene(scene, ref panelCount, ref rootCount);
                if (!changed)
                {
                    continue;
                }

                EditorSceneManager.MarkSceneDirty(scene);
                if (!string.IsNullOrEmpty(scene.path))
                {
                    EditorSceneManager.SaveScene(scene);
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefabRoot = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if (MigrateHierarchy(prefabRoot, out var panels, out var roots))
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                        panelCount += panels;
                        rootCount += roots;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (scenePaths.Contains(path))
                {
                    continue;
                }

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                if (!MigrateScene(scene, ref panelCount, ref rootCount))
                {
                    EditorSceneManager.CloseScene(scene, true);
                    continue;
                }

                EditorSceneManager.MarkSceneDirty(scene);
                if (EditorSceneManager.SaveScene(scene))
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
                else
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                        $"UI 层迁移后保存场景失败，场景保持打开以便手动处理：{path}");
                }
            }

            AssetDatabase.SaveAssets();
            AesirModulesDebug.Log(AesirModulesDebug.UIModuleTag,
                $"UI 层迁移完成：{panelCount} 个面板，{rootCount} 个 UIRoot。旧枚举 0/1/2/3 已映射为 100/200/300/400");
        }

        static bool MigrateScene(Scene scene, ref int panelCount, ref int rootCount)
        {
            var changed = false;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (!MigrateHierarchy(root, out var panels, out var roots))
                {
                    continue;
                }

                changed = true;
                panelCount += panels;
                rootCount += roots;
            }

            return changed;
        }

        internal static bool MigrateHierarchy(GameObject root, out int migratedPanels, out int migratedRoots)
        {
            migratedPanels = 0;
            migratedRoots = 0;

            foreach (var panel in root.GetComponentsInChildren<AesirBasePanel>(true))
            {
                var serializedPanel = new SerializedObject(panel);
                var layer = serializedPanel.FindProperty(AesirBasePanel.LayerFieldName);
                if (layer != null && MigrateLegacyValue(layer))
                {
                    serializedPanel.ApplyModifiedPropertiesWithoutUndo();
                    migratedPanels++;
                }
            }

            foreach (var uiRoot in root.GetComponentsInChildren<UIRoot>(true))
            {
                var serializedRoot = new SerializedObject(uiRoot);
                var entries = serializedRoot.FindProperty(UIRoot.LayerCanvasesFieldName);
                var changed = false;
                if (entries != null)
                {
                    for (var i = 0; i < entries.arraySize; i++)
                    {
                        var layer = entries.GetArrayElementAtIndex(i).FindPropertyRelative("layer");
                        if (layer != null)
                        {
                            changed |= MigrateLegacyValue(layer);
                        }
                    }
                }

                if (changed)
                {
                    serializedRoot.ApplyModifiedPropertiesWithoutUndo();
                    migratedRoots++;
                }
            }

            return migratedPanels > 0 || migratedRoots > 0;
        }

        static bool MigrateLegacyValue(SerializedProperty property)
        {
            switch (property.intValue)
            {
                case 0:
                    property.intValue = UILayers.Background;
                    return true;
                case 1:
                    property.intValue = UILayers.Normal;
                    return true;
                case 2:
                    property.intValue = UILayers.Popup;
                    return true;
                case 3:
                    property.intValue = UILayers.Top;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 把面板「预设层」字段里遗留的自定义 sortingOrder（如 450）迁到「自定义层」字段并勾选开关。
        /// </summary>
        /// <remarks>
        /// 0.38.0 起面板层就是整数 sortingOrder，自定义值直接写在同一个字段里；引入「预设层 + 自定义层开关」
        /// 两个字段后，这类旧数据不会自动归位——预设下拉里选不到 450，之后误选预设就会丢失自定义值。
        /// 迁移把自定义值搬到自定义层字段、勾选开关，并把预设层字段归到最接近的预设。
        /// </remarks>
        [MenuItem("Tools/Aesir/Modules/Migrate Custom Panel Layers to Custom Field", false, 1001)]
        static void MigrateCustomPanelLayers()
        {
            if (!EditorUtility.DisplayDialog("迁移面板自定义层",
                    "将扫描 Assets 下全部 Prefab 与场景，把面板「预设层」字段里遗留的自定义 sortingOrder（如 450）" +
                    "迁到「自定义层」字段并勾选开关，预设层字段归到最接近的预设。\n\n" +
                    "请先提交或备份工程。此操作只应在升级后执行一次。是否继续？",
                    "迁移", "取消"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var panelCount = 0;
            var scenePaths = new HashSet<string>();
            var initialSceneCount = SceneManager.sceneCount;
            for (var i = 0; i < initialSceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded || string.IsNullOrEmpty(scene.path))
                {
                    continue;
                }

                scenePaths.Add(scene.path);
                if (!MigrateCustomScene(scene, ref panelCount))
                {
                    continue;
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefabRoot = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if (MigrateCustomHierarchy(prefabRoot, out var panels))
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                        panelCount += panels;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (scenePaths.Contains(path))
                {
                    continue;
                }

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                if (!MigrateCustomScene(scene, ref panelCount))
                {
                    EditorSceneManager.CloseScene(scene, true);
                    continue;
                }

                EditorSceneManager.MarkSceneDirty(scene);
                if (EditorSceneManager.SaveScene(scene))
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
                else
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.UIModuleTag,
                        $"面板自定义层迁移后保存场景失败，场景保持打开以便手动处理：{path}");
                }
            }

            AssetDatabase.SaveAssets();
            AesirModulesDebug.Log(AesirModulesDebug.UIModuleTag,
                $"面板自定义层迁移完成：{panelCount} 个面板。预设层字段已归到预设，自定义值已迁入自定义层字段并勾选开关");
        }

        static bool MigrateCustomScene(Scene scene, ref int panelCount)
        {
            var changed = false;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (!MigrateCustomHierarchy(root, out var panels))
                {
                    continue;
                }

                changed = true;
                panelCount += panels;
            }

            return changed;
        }

        internal static bool MigrateCustomHierarchy(GameObject root, out int migratedPanels)
        {
            migratedPanels = 0;
            foreach (var panel in root.GetComponentsInChildren<AesirBasePanel>(true))
            {
                var serializedPanel = new SerializedObject(panel);
                var layer = serializedPanel.FindProperty(AesirBasePanel.LayerFieldName);
                var useCustomLayer = serializedPanel.FindProperty(AesirBasePanel.UseCustomLayerFieldName);
                var customLayer = serializedPanel.FindProperty(AesirBasePanel.CustomLayerFieldName);
                if (layer == null || useCustomLayer == null || customLayer == null)
                {
                    continue;
                }

                // 已勾选开关或本来就是预设值：无需迁移（幂等，可重复执行）
                if (useCustomLayer.boolValue || UILayers.IsPreset(layer.intValue))
                {
                    continue;
                }

                var value = layer.intValue;
                customLayer.intValue = value;
                useCustomLayer.boolValue = true;
                layer.intValue = UILayers.GetNearestPreset(value);
                serializedPanel.ApplyModifiedPropertiesWithoutUndo();
                migratedPanels++;
            }

            return migratedPanels > 0;
        }
    }
}

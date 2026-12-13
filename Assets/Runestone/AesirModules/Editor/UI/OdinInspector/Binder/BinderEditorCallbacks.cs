using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// Binder 的编辑器生命周期回调：注册运行时骨架的委托桥、脚本重编译后的自动校验与自动挂载。
    /// </summary>
    [InitializeOnLoad]
    internal static class BinderEditorCallbacks
    {
        /// <summary>EditorPrefs 键: 待自动挂载的物体 InstanceID。</summary>
        internal const string PendingBindInstanceIdKey =
            "AesirModules.BinderAssistant.PendingBind.InstanceId";

        /// <summary>EditorPrefs 键: 待自动挂载的脚本类型完整名称。</summary>
        internal const string PendingBindTypeKey = "AesirModules.BinderAssistant.PendingBind.TypeFullName";

        static BinderEditorCallbacks()
        {
            BinderAssistant.BinderEditorHooks.ApplyPersistedDefaults =
                BinderEditorController.ApplyPersistedDefaults;
            BinderAssistant.BinderEditorHooks.ApplyDefaultNamespace =
                BinderEditorController.ApplyDefaultNamespace;
            BinderAssistant.BinderEditorHooks.SaveDefaultPartialSuffix =
                BinderEditorController.SaveDefaultPartialSuffix;
            BinderAssistant.BinderEditorHooks.SavePartialSuffixes =
                BinderEditorController.SavePartialSuffixes;
            BinderAssistant.BinderEditorHooks.GetPartialSuffixes = BinderEditorController.GetPartialSuffixes;
            BinderAssistant.BinderEditorHooks.ComposeDefaultFieldName =
                BinderEditorController.ComposeDefaultFieldName;
        }

        /// <summary>
        /// 脚本重编译后自动校验所有 BinderAssistant 的绑定信息是否有效。
        /// 检查项: 引用是否丢失、标记是否缺失、层级路径是否与实际层级一致、配置与字段名是否合法。
        /// </summary>
        [DidReloadScripts]
        static void CheckBinderUnit()
        {
            var assistants = Object.FindObjectsByType<BinderAssistant>(FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            foreach (var assistant in assistants)
            {
                if (!assistant.OpenAutoValidate)
                {
                    continue;
                }

                BinderEditorController.ValidateBindings(assistant);
            }
        }

        /// <summary>
        /// 脚本重编译后，把刚生成的脚本组件自动挂载到目标 GameObject 并执行一次绑定。
        /// 依赖生成流程写入的 EditorPrefs 暂存数据。
        /// </summary>
        [DidReloadScripts]
        static void AttachToGameObject()
        {
            if (!EditorPrefs.HasKey(PendingBindInstanceIdKey))
            {
                return;
            }

            var instanceId = EditorPrefs.GetInt(PendingBindInstanceIdKey);
            var typeFullName = EditorPrefs.GetString(PendingBindTypeKey);
            EditorPrefs.DeleteKey(PendingBindInstanceIdKey);
            EditorPrefs.DeleteKey(PendingBindTypeKey);

            var targetObj = EditorUtility.InstanceIDToObject(instanceId) as GameObject;
            if (!targetObj)
            {
                AesirModulesDebug.LogWarning(AesirModulesDebug.ObjectBinderTag, "自动挂载失败: 目标物体已不存在");
                return;
            }

            var scriptType = BinderEditorController.ResolveGeneratedType(typeFullName);
            if (scriptType == null)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.ObjectBinderTag,
                    $"自动挂载失败: 未找到类型 {typeFullName}，请确认脚本编译无错误");
                return;
            }

            var component = targetObj.GetComponent(scriptType);
            if (!component)
            {
                component = targetObj.AddComponent(scriptType);
            }

            if (component is IComponentBinder binder)
            {
                binder.BindComponents();
                EditorSceneManager.MarkSceneDirty(targetObj.scene);
            }

            Selection.activeObject = targetObj;
            AesirModulesDebug.Log(AesirModulesDebug.ObjectBinderTag,
                $"已自动挂载 {typeFullName} 并完成首次绑定: {targetObj.name}");
        }
    }
}

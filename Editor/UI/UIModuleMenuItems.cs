using UnityEditor;
using UnityEngine;

namespace Runestone.AesirModules.Editor
{
    /// <summary>
    /// UI 模块编辑器菜单项。提供快捷创建 UIRoot 和唯一 UI 模块配置资产的入口。
    /// </summary>
    public static class UIModuleMenuItems
    {
        /// <summary>
        /// 在 Hierarchy 窗口右键菜单中创建一个带完整层级结构的 UIRoot GameObject。
        /// 创建后自动调用 <see cref="UIRoot.Build" /> 构建分层 Canvas。
        /// </summary>
        [MenuItem("GameObject/Aesir Modules/UI/Create UIRoot", false, -99)]
        static void CreateUIRoot(MenuCommand command)
        {
            var go = new GameObject("UIRoot");
            var uiRoot = go.AddComponent<UIRoot>();
            uiRoot.Build();
            Undo.RegisterCreatedObjectUndo(go, "Create UIRoot");
            Selection.activeGameObject = go;
        }

        /// <summary>
        /// 在 Project 窗口的 Create 菜单中创建唯一的 <see cref="UIModuleConfigSO" /> 资产。
        /// 资产固定创建在 <see cref="UIModuleConfigSO.AssetPath" />，已存在时不重复创建。
        /// </summary>
        [MenuItem("Assets/Create/Aesir Modules/UI/UIModule Config", false, -99)]
        static void CreateUIModuleConfigAsset()
        {
            UIModuleConfigSO.EnsureAsset();
            AesirModulesDebug.Log(AesirModulesDebug.UIModuleTag,
                "已确保唯一的 UIModuleConfig 资产存在，路径为：" + UIModuleConfigSO.AssetPath);
        }
    }
}

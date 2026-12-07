using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// 在 <see cref="BinderAssistant" /> 的默认 Inspector 绘制之前插入三个操作按钮
    /// （构建绑定单元 / 生成脚本 / 检查绑定），替代原先定义在组件内部的 <c>[Button]</c> 方法。
    /// </summary>
    /// <remarks>
    /// 照本仓 <c>AesirTimerOdinDrawer</c> 的写法：先绘制自定义内容，再 <c>CallNextDrawer</c> 让默认绘制继续。
    /// </remarks>
    [DrawerPriority]
    internal sealed class BinderAssistantDrawer : OdinValueDrawer<BinderAssistant>
    {
        /// <summary>绘制按钮行，再交给 Odin 绘制剩余属性。</summary>
        protected override void DrawPropertyLayout(GUIContent label)
        {
            var assistant = ValueEntry.SmartValue;
            if (assistant != null)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("构建绑定单元"))
                    {
                        BinderEditorController.CreateUnits(assistant);
                    }

                    if (GUILayout.Button("生成脚本"))
                    {
                        BinderEditorController.GenerateCode(assistant);
                    }

                    if (GUILayout.Button("检查绑定"))
                    {
                        BinderEditorController.CheckBindings(assistant);
                    }
                }
            }

            CallNextDrawer(label);
        }
    }
}

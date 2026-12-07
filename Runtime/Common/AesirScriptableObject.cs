#if UNITY_EDITOR && ODIN_INSPECTOR
using Sirenix.OdinInspector;

#elif !UNITY_EDITOR && !ODIN_INSPECTOR_EDITOR_ONLY && ODIN_INSPECTOR
using Sirenix.OdinInspector;
#else
using UnityEngine;
#endif

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// RAA 标准 ScriptableObject 基类：编译期按宏选择基类，策略同 <see cref="AesirMonoBehaviour" />。
    /// </summary>
    /// <remarks>
    /// <b>定义 <c>ODIN_INSPECTOR_EDITOR_ONLY</c> 的代价</b>：编辑器走 Odin 序列化后端、构建回退为裸 Unity 序列化后端，
    /// 编辑器内经 Odin 录入而 Unity 无法原生序列化的数据在玩家构建中会<b>静默丢失</b>。
    /// </remarks>
    public abstract class AesirScriptableObject :
#if UNITY_EDITOR && ODIN_INSPECTOR
        SerializedScriptableObject
#elif !UNITY_EDITOR && !ODIN_INSPECTOR_EDITOR_ONLY && ODIN_INSPECTOR
        SerializedScriptableObject
#else
        ScriptableObject
#endif
    { }
}

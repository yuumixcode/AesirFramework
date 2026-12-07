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
    /// RAA 标准 MonoBehaviour 基类：编译期按宏选择基类，无运行时反射开销。
    /// </summary>
    /// <remarks>
    /// 编辑器 + <c>ODIN_INSPECTOR</c>，或运行时 + <c>ODIN_INSPECTOR</c> 且未定义 <c>ODIN_INSPECTOR_EDITOR_ONLY</c> 时继承
    /// <c>SerializedMonoBehaviour</c>（Odin 序列化）；其余情况继承 <c>MonoBehaviour</c>（Unity 默认序列化）。
    /// <para>
    /// <b>定义 <c>ODIN_INSPECTOR_EDITOR_ONLY</c> 的代价</b>：编辑器走 Odin 序列化后端、构建回退为裸 Unity 序列化后端，
    /// 编辑器内经 Odin 录入而 Unity 无法原生序列化的数据（字典、私有字段等）在玩家构建中会<b>静默丢失</b>。
    /// 用该宏前请确认序列化字段都是 Unity 原生可序列化形态。
    /// </para>
    /// </remarks>
    public abstract class AesirMonoBehaviour :
#if UNITY_EDITOR && ODIN_INSPECTOR
        SerializedMonoBehaviour
#elif !UNITY_EDITOR && !ODIN_INSPECTOR_EDITOR_ONLY && ODIN_INSPECTOR
SerializedMonoBehaviour
#else
MonoBehaviour
#endif
    { }
}

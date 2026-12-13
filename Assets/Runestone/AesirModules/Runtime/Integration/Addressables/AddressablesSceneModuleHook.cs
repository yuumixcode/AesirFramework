using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Runestone.AesirModules.Addressables
{
    /// <summary>
    /// 在程序集加载时把 <see cref="AddressablesSceneLoadHandler" /> 注册进 <see cref="SceneModule" />。
    /// <para>
    /// 编辑器阶段走 <c>[InitializeOnLoad]</c> 静态构造，运行时走
    /// <c>[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]</c>——与 InputSystemModuleHook 同款做法，
    /// 注册可发生在任意时刻，核心的默认 SceneManager 实现保证注册前的行为完全不变。
    /// </para>
    /// </summary>
#if UNITY_EDITOR
    [InitializeOnLoad]
#endif
    internal static class AddressablesSceneModuleHook
    {
        static AddressablesSceneModuleHook()
        {
            Register();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RuntimeInitialize()
        {
            Register();
        }

        static void Register()
        {
            SceneModule.RegisterSceneLoadHandler(AddressablesSceneLoadHandler.Instance);
        }
    }
}

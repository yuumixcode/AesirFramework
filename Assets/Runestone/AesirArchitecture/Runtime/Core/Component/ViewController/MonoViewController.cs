using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// View + Controller 双角色基类，不依赖 Odin：功能同 <see cref="AesirViewController{T}" />，但直接继承 <see cref="MonoBehaviour" />
    /// 。
    /// </summary>
    public abstract class MonoViewController<T> : MonoBehaviour, IView, IController<T>
        where T : AbstractContext<T>, new() { }
}

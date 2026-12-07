using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// View 基类，不依赖 Odin：功能同 <see cref="AesirView{T}" />，但直接继承 <see cref="MonoBehaviour" />。
    /// </summary>
    public abstract class MonoView<T> : MonoBehaviour, IView<T> where T : AbstractContext<T>, new() { }
}

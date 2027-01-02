namespace Runestone.AesirArchitecture
{
    // 每个 ICustomXXX 接口对应一个 MonoLifecycleEvent，方法以 OnCustom 前缀与 Unity 原生回调区分：
    // 实现任意 ICustomXXX 的对象经 MonoLifecycleProxy.RegisterAuto 自动注册到匹配事件；
    // MonoBehaviour 经 MonoLifecycleProxy.Register 注册时还会在所在 GameObject 销毁时自动退订。

    public interface ICustomFixedUpdate
    {
        void OnCustomFixedUpdate();
    }

    public interface ICustomBeforeUpdate
    {
        void OnCustomBeforeUpdate();
    }

    public interface ICustomUpdate
    {
        void OnCustomUpdate();
    }

    public interface ICustomLateUpdate
    {
        void OnCustomLateUpdate();
    }

    public interface ICustomAfterUpdate
    {
        void OnCustomAfterUpdate();
    }

    public interface ICustomOnApplicationFocus
    {
        /// <param name="focused">Unity 传入的获焦状态原值，不推断、不合并重复值。</param>
        void OnCustomApplicationFocus(bool focused);
    }

    public interface ICustomOnApplicationPause
    {
        /// <param name="paused">Unity 传入的暂停状态原值，不推断、不合并重复值。</param>
        void OnCustomApplicationPause(bool paused);
    }

    public interface ICustomOnApplicationQuit
    {
        void OnCustomApplicationQuit();
    }
}

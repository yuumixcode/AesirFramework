namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// Mono 生命周期事件类型。
    /// </summary>
    /// <remarks>
    /// 不含 Awake / OnEnable / OnDisable / OnDestroy / Start——<see cref="MonoLifecycleProxy" /> 是挂在
    /// DontDestroyOnLoad 物体上的懒创建单例，这些回调只在代理自身创建或退出时触发，外部无法有效订阅。
    /// <para>
    /// <see cref="BeforeUpdate" /> / <see cref="AfterUpdate" /> 由 <see cref="AesirPlayerLoop" /> 驱动
    /// （分别位于 Update 之前、PostLateUpdate 之后），其余由 <see cref="MonoLifecycleProxy" /> 在对应 Unity 回调中触发。
    /// </para>
    /// </remarks>
    public enum MonoLifecycleEvent
    {
        FixedUpdate = 0,
        BeforeUpdate = 1,
        Update = 2,
        LateUpdate = 3,
        AfterUpdate = 4,
        OnApplicationFocus = 5,
        OnApplicationPause = 6,
        OnApplicationQuit = 7
    }
}

#if UNITY_EDITOR // 示例仅编辑器内参与编译（运行时程序集保证场景可挂载，#if 保证构建剔除）
namespace Runestone.AesirArchitecture.Samples.MvpQuick
{
    /// <summary>
    /// MVP-1 快捷档示例 —— 计数器 Demo 上下文。
    /// </summary>
    /// <remarks>
    /// 默认档：最少概念理解被动视图。Context 按具体类注册 Model（不做接口抽象），
    /// Presenter 直写 Model 的可写可观察属性并订阅其通知，不建 Command、不建 Query。
    /// <para>
    /// 对照：标准档（Counter-Mvp-Standard）收窄为只读暴露 + 写方法；
    /// 严格档（Counter-Mvp-Strict）接口注册 + Command 写入 + Query 读取、不订阅。
    /// </para>
    /// <para>
    /// 与 MVC-1（Counter-Mvc-Quick）分级一致，差异在 View 边界：
    /// MVC 的 View 自己订阅 Model，MVP 的 View 被动、由 Presenter 订阅后机械赋值。
    /// </para>
    /// </remarks>
    /// <seealso cref="Runestone.AesirArchitecture.AbstractContext{T}" />
    [InternalContext]
    public sealed class SampleMvpQuickCounterContext : AbstractContext<SampleMvpQuickCounterContext>
    {
        /// <summary>
        /// 在上下文初始化时注册计数器 Model。
        /// </summary>
        protected override void Configure()
        {
            RegisterModel(new SampleMvpQuickCounterModel());
        }
    }
}
#endif

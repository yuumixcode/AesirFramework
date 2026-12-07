namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// 数据层接口：持状态（通常是 <see cref="ObservableValue{T}" />），可读其他 Model，不能执行 Command / Query。
    /// </summary>
    public interface IModel : IContextHolder, ICanSetContext, ICanGetModel, ICanInitialize { }
}

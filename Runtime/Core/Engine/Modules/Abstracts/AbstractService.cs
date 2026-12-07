using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// Service 基类：跨模块协调层，可读写 Model、调用其他 Service，但不含 Command / Query 执行能力。
    /// </summary>
    [Serializable]
    public abstract class AbstractService : AbstractSubmodule, IService { }
}

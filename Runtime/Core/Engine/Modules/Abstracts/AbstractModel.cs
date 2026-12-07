using System;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// Model 基类：数据层角色，经 <see cref="AbstractSubmodule" /> 获得生命周期管理。
    /// </summary>
    [Serializable]
    public abstract class AbstractModel : AbstractSubmodule, IModel { }
}

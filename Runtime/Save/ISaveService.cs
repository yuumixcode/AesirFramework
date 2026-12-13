using System;
using System.Collections.Generic;

namespace Runestone.AesirModules
{
    /// <summary>
    /// 保存模块的门面级服务接口。Aesir 默认实现由 <see cref="SaveModule" /> 承载，
    /// 可通过 <see cref="SaveModule.SetService" /> 在首次使用前替换为自定义保存服务。
    /// </summary>
    /// <remarks>
    /// 既有细粒度扩展接口 <see cref="ISaveSerializer" /> / <see cref="ISaveStorage" /> /
    /// <see cref="ISaveManager" /> / <see cref="ISaveTransform" /> 语义不变；
    /// 本接口只描述门面级的存取、批次、扩展点与自动保存能力。
    /// </remarks>
    public interface ISaveService
    {
        /// <summary>保存数据到存档槽（事务式写入）。</summary>
        SaveResult Save<T>(string key, T data, int dataVersion = 0);

        /// <summary>从存档槽加载数据，主存档缺失或损坏时回退备份。</summary>
        LoadResult<T> Load<T>(string key, int currentVersion = 0, ISaveMigrator<T> migrator = null);

        /// <summary>删除存档（主存档与备份）。</summary>
        void Delete(string key);

        /// <summary>存档是否存在。</summary>
        bool Exists(string key);

        /// <summary>枚举全部已提交存档的键。</summary>
        IReadOnlyList<string> GetKeys();

        /// <summary>批量保存：若干命名条目作为一个存档键一次事务提交。</summary>
        SaveResult SaveBatch(string batchKey, Action<SaveBatch> configure, int dataVersion = 0);

        /// <summary>加载批次并重新绑定序列化注册表。</summary>
        LoadResult<SaveBatch> LoadBatch(string batchKey, int currentVersion = 0,
            ISaveMigrator<SaveBatch> migrator = null);

        /// <summary>加载数据；失败时返回默认值。</summary>
        T LoadOrDefault<T>(string key, T defaultValue, int currentVersion = 0,
            ISaveMigrator<T> migrator = null);

        /// <summary>查询存档最后写入时间（UTC）。</summary>
        DateTime? GetTimestamp(string key);

        /// <summary>注册序列化器（同 Id 覆盖）。</summary>
        void RegisterSerializer(ISaveSerializer serializer);

        /// <summary>替换存储实现。</summary>
        void SetStorage(ISaveStorage storage);

        /// <summary>替换保存管理器。</summary>
        void SetManager(ISaveManager manager);

        /// <summary>设置字节变换链。</summary>
        void SetTransformChain(params ISaveTransform[] transforms);

        /// <summary>注册自动保存。</summary>
        void SetAutoSave(Action saveAction, float intervalSeconds);

        /// <summary>清除自动保存。</summary>
        void ClearAutoSave();

        /// <summary>替换运行时配置并重建存储与默认管理器。</summary>
        void ApplyConfig(SaveConfigSO config);
    }
}

#if UNITY_EDITOR // 示例仅编辑器内参与编译（运行时程序集保证场景可挂载，#if 保证构建剔除）
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Runestone.AesirModules.Samples.Save.BasicUsage
{
    /// <summary>
    /// Save 模块基础用法示例 —— OnGUI 面板驱动全部公开 API：
    /// 保存 / 加载 / 删除存档槽、自动保存开关、加载状态与来源展示、破坏主存档演示备份回退。
    /// </summary>
    /// <remarks>
    /// 本示例演示运行时自动创建路径：场景中无需预放置 SaveModule，首次调用静态 API 时
    /// 自动挂载到 [Aesir Modules] 宿主下。面板文字使用系统动态中文字体（与 Audio 示例同款）。
    /// 公开方法供编辑器脚本 / Bridge 驱动验证（OnGUI 按钮只是壳）。
    /// </remarks>
    [AddComponentMenu("")]
    public class SampleSaveController : MonoBehaviour
    {
        const string SlotKey = "demo-slot";

        static readonly string[] FontCandidates =
        {
            "Microsoft YaHei", // Windows 简体中文
            "Microsoft YaHei UI",
            "PingFang SC",      // macOS 简体中文
            "Noto Sans CJK SC", // Linux / 跨平台
            "WenQuanYi Zen Hei" // 部分 Linux 发行版
        };

        bool _autoSaveEnabled;

        Font _dynamicFont;

        /// <summary>最近一次加载结果的状态文本（Status / Source / Error）。</summary>
        public string StatusText { get; private set; } = "尚未保存";

        /// <summary>当前内存数据（验证用）。</summary>
        public DemoSaveData Data { get; private set; } = new DemoSaveData();

        void Awake()
        {
            foreach (var candidate in FontCandidates)
            {
                _dynamicFont = Font.CreateDynamicFontFromOSFont(candidate, 16);
                if (_dynamicFont != null)
                {
                    break;
                }
            }
        }

        void OnDestroy()
        {
            SaveModule.ClearAutoSave();
        }

        void OnGUI()
        {
            if (_dynamicFont != null)
            {
                GUI.skin.label.font = _dynamicFont;
                GUI.skin.button.font = _dynamicFont;
                GUI.skin.toggle.font = _dynamicFont;
            }

            GUILayout.BeginArea(new Rect(20, 20, 420, 400), GUI.skin.box);
            GUILayout.Label("Save 模块基础用法示例", GUI.skin.label);
            GUILayout.Space(6);
            GUILayout.Label($"内存数据：计数 {Data.counter}／背包 {Data.inventory.Count} 件");
            GUILayout.Label($"状态：{StatusText}");
            GUILayout.Space(6);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("计数 +1"))
            {
                Increment();
            }

            if (GUILayout.Button("加物品"))
            {
                AddItem();
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("保存"))
            {
                SaveDemo();
            }

            if (GUILayout.Button("加载"))
            {
                LoadDemo();
            }

            if (GUILayout.Button("删除"))
            {
                DeleteDemo();
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("批量会话 + 默认值 + 时间戳"))
            {
                SaveBatchDemo();
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            var autoSave = GUILayout.Toggle(_autoSaveEnabled, "自动保存（10 秒周期 + 切后台/退出）");
            if (autoSave != _autoSaveEnabled)
            {
                ToggleAutoSave();
            }

            GUILayout.Space(6);
            if (GUILayout.Button("破坏主存档（演示备份回退）"))
            {
                CorruptPrimarySave();
            }

            GUILayout.Label("流程：保存 → 计数+1 再保存 → 破坏主存档 → 加载（应显示来源 Backup）");
            GUILayout.EndArea();
        }

        /// <summary>计数器 +1（修改内存数据，尚未落盘）。</summary>
        public void Increment()
        {
            Data.counter++;
            StatusText = $"内存计数 {Data.counter}（未保存）";
        }

        /// <summary>向背包加一件物品。</summary>
        public void AddItem()
        {
            Data.inventory.Add($"物品{Data.inventory.Count + 1}");
            StatusText = $"背包 {Data.inventory.Count} 件（未保存）";
        }

        /// <summary>保存当前内存数据到存档槽（事务式写入）。</summary>
        public void SaveDemo()
        {
            var result = SaveModule.Save(SlotKey, Data);
            StatusText = result.IsSuccess
                ? $"已保存：计数 {Data.counter}、背包 {Data.inventory.Count} 件"
                : $"保存失败：{result.Error}";
        }

        /// <summary>加载存档槽（主存档损坏时自动回退备份，状态文本标明来源）。</summary>
        public void LoadDemo()
        {
            var result = SaveModule.Load<DemoSaveData>(SlotKey);
            switch (result.Status)
            {
                case LoadStatus.Success:
                    Data = result.Value;
                    StatusText = $"加载成功（来源 {result.Source}）：计数 {Data.counter}、背包 {Data.inventory.Count} 件";
                    break;
                case LoadStatus.NoSave:
                    StatusText = "无存档（NoSave）";
                    break;
                default:
                    StatusText = $"加载失败（{result.Status}）：{result.Error}";
                    break;
            }
        }

        /// <summary>批量会话：把计数与背包作为两个命名条目一次原子提交，再按名读回（默认值 + 时间戳一行用法）。</summary>
        public void SaveBatchDemo()
        {
            var save = SaveModule.SaveBatch("demo-batch", batch =>
            {
                batch.Set("meta", new DemoSaveData { counter = Data.counter, inventory = Data.inventory });
                batch.Set("bag", new DemoSaveData { inventory = Data.inventory });
            });
            if (!save.IsSuccess)
            {
                StatusText = $"批量保存失败：{save.Error}";
                return;
            }

            var loaded = SaveModule.LoadBatch("demo-batch");
            var meta = loaded.IsSuccess ? loaded.Value.Get<DemoSaveData>("meta") : new DemoSaveData();
            // LoadOrDefault：对从未保存的单条键取默认值，省去 switch(Status)
            var fallback = SaveModule.LoadOrDefault("never-saved", new DemoSaveData { counter = -1 });
            var savedAt = SaveModule.GetTimestamp("demo-batch");
            StatusText =
                $"批量会话（来源 {loaded.Source}）：计数 {meta.counter}、默认值 {fallback.counter}、保存时间 {(savedAt.HasValue ? savedAt.Value.ToLocalTime().ToString("T") : "无")}";
        }

        /// <summary>删除存档槽。</summary>
        public void DeleteDemo()
        {
            SaveModule.Delete(SlotKey);
            StatusText = "已删除存档";
        }

        /// <summary>切换自动保存（10 秒周期 + 切后台 / 退出钩子）。</summary>
        public void ToggleAutoSave()
        {
            _autoSaveEnabled = !_autoSaveEnabled;
            if (_autoSaveEnabled)
            {
                SaveModule.SetAutoSave(SaveDemo, 10f);
                StatusText = "自动保存已开启（10 秒周期）";
            }
            else
            {
                SaveModule.ClearAutoSave();
                StatusText = "自动保存已关闭";
            }
        }

        /// <summary>
        /// 破坏主存档字节（演示用）：下次加载应校验失败并自动回退备份。
        /// 直接写存储目录的主文件，模拟磁盘损坏 / 位翻转。
        /// </summary>
        public void CorruptPrimarySave()
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", SlotKey + ".sav");
            if (!File.Exists(path))
            {
                StatusText = "主存档不存在，先保存一次再破坏";
                return;
            }

            File.WriteAllBytes(path, new byte[] { 0xDE, 0xAD, 0xBE, 0xEF });
            StatusText = "主存档已破坏——点「加载」看备份回退";
        }

        /// <summary>示例存档数据（纯数据对象：计数器 + 背包）。</summary>
        [Serializable]
        public class DemoSaveData
        {
            public int counter;
            public List<string> inventory = new List<string>();
        }
    }
}
#endif

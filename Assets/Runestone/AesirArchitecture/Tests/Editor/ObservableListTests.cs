using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 验证 <see cref="ObservableList{T}" /> 的单轨变更通知（Add / Remove / Replace / Move / Reset）与无变更跳过行为。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     ObservableList 是 Model 层向 View 层暴露只读订阅的可观察列表载体，
    ///     写操作完成后才触发通知（回调中集合已是变更后状态）是其核心契约。
    ///     </para>
    ///     <para>纯 C# 逻辑，EditMode 即可运行。</para>
    /// </remarks>
    /// <seealso cref="ObservableList{T}" />
    public class ObservableListTests
    {
        /// <summary>
        /// 验证 Add 与 Insert 触发 Add 通知且索引、元素正确，回调中集合已含新元素。
        /// </summary>
        [Test]
        public void Add_And_Insert_FireAddWithCorrectIndex()
        {
            var list = new ObservableList<string>();
            var received = new List<CollectionChangedEventArgs<string>>();

            list.AddListener(received.Add);
            list.Add("a");
            list.Insert(0, "b");

            Assert.AreEqual(2, received.Count, "两次写操作应各触发一次 Add 通知");
            Assert.AreEqual(NotifyCollectionChangedAction.Add, received[0].Action);
            Assert.AreEqual(0, received[0].NewStartingIndex, "Add 的索引应为末尾");
            Assert.AreEqual("a", received[0].NewItem);
            Assert.AreEqual(NotifyCollectionChangedAction.Add, received[1].Action);
            Assert.AreEqual(0, received[1].NewStartingIndex, "Insert 的索引应为插入位置");
            Assert.AreEqual("b", received[1].NewItem);
            Assert.AreEqual(2, list.Count, "回调结束后集合应包含全部元素");
            AesirArchitectureDebug.LogTestInfo("Add/Insert: 索引与元素正确");
        }

        /// <summary>
        /// 验证 Remove 与 RemoveAt 触发 Remove 通知且参数为移除前的索引与元素。
        /// </summary>
        [Test]
        public void Remove_And_RemoveAt_FireRemoveWithPreRemovalState()
        {
            var list = new ObservableList<int> { 10, 20, 30 };
            var received = new List<CollectionChangedEventArgs<int>>();

            list.AddListener(received.Add);
            Assert.IsTrue(list.Remove(20), "移除存在的元素应返回 true");
            list.RemoveAt(1);

            Assert.AreEqual(2, received.Count, "两次移除应各触发一次 Remove 通知");
            Assert.AreEqual(NotifyCollectionChangedAction.Remove, received[0].Action);
            Assert.AreEqual(1, received[0].OldStartingIndex, "Remove 的索引应为元素移除前位置");
            Assert.AreEqual(20, received[0].OldItem);
            Assert.AreEqual(NotifyCollectionChangedAction.Remove, received[1].Action);
            Assert.AreEqual(1, received[1].OldStartingIndex, "RemoveAt 的索引应为元素移除前位置");
            Assert.AreEqual(30, received[1].OldItem);
            AesirArchitectureDebug.LogTestInfo("Remove/RemoveAt: 参数为移除前状态");
        }

        /// <summary>
        /// 验证索引器赋不同值触发 Replace 通知（含旧项与新项），赋相同值不触发。
        /// </summary>
        [Test]
        public void Indexer_DifferentValue_Replaces_SameValue_Skips()
        {
            var list = new ObservableList<string> { "old" };
            var received = new List<CollectionChangedEventArgs<string>>();

            list.AddListener(received.Add);
            list[0] = "old";
            Assert.AreEqual(0, received.Count, "赋相同值不应触发通知");

            list[0] = "new";
            Assert.AreEqual(1, received.Count, "赋不同值应触发一次 Replace 通知");
            Assert.AreEqual(NotifyCollectionChangedAction.Replace, received[0].Action);
            Assert.AreEqual(0, received[0].NewStartingIndex);
            Assert.AreEqual("old", received[0].OldItem);
            Assert.AreEqual("new", received[0].NewItem);
            AesirArchitectureDebug.LogTestInfo("索引器替换: 相同值跳过，不同值通知含新旧项");
        }

        /// <summary>
        /// 验证非空列表 Clear 触发 Reset，空列表 Clear 不触发。
        /// </summary>
        [Test]
        public void Clear_FiresResetOnlyWhenNotEmpty()
        {
            var list = new ObservableList<int> { 1, 2 };
            var received = new List<CollectionChangedEventArgs<int>>();

            list.AddListener(received.Add);

            list.Clear();
            Assert.AreEqual(1, received.Count, "非空列表清空应触发一次 Reset");
            Assert.AreEqual(NotifyCollectionChangedAction.Reset, received[0].Action);

            list.Clear();
            Assert.AreEqual(1, received.Count, "空列表清空不应触发通知");
            AesirArchitectureDebug.LogTestInfo("Clear: 仅非空清空触发 Reset");
        }

        /// <summary>
        /// 验证无变更操作不触发通知：Remove 不存在的元素返回 false。
        /// </summary>
        [Test]
        public void Remove_MissingItem_ReturnsFalseWithoutEvent()
        {
            var list = new ObservableList<int> { 1 };
            var received = new List<CollectionChangedEventArgs<int>>();

            list.AddListener(received.Add);
            Assert.IsFalse(list.Remove(99), "移除不存在的元素应返回 false");
            Assert.AreEqual(0, received.Count, "移除不存在的元素不应触发通知");
            Assert.AreEqual(1, list.Count, "集合内容不应变化");
            AesirArchitectureDebug.LogTestInfo("Remove 缺失项: 返回 false 且不触发");
        }

        /// <summary>
        /// 验证 AddRange 逐项触发 Add 通知且索引递增。
        /// </summary>
        [Test]
        public void AddRange_FiresAddPerItem()
        {
            var list = new ObservableList<int>();
            var received = new List<CollectionChangedEventArgs<int>>();

            list.AddListener(received.Add);
            list.AddRange(new[] { 7, 8, 9 });

            Assert.AreEqual(3, received.Count, "AddRange 应逐项触发 Add 通知");
            Assert.AreEqual(0, received[0].NewStartingIndex);
            Assert.AreEqual(7, received[0].NewItem);
            Assert.AreEqual(2, received[2].NewStartingIndex);
            Assert.AreEqual(9, received[2].NewItem);
            AesirArchitectureDebug.LogTestInfo("AddRange: 逐项触发 Add");
        }

        /// <summary>
        /// A2 回归：源集合自报 Count 与枚举结果不一致时，AddRange 按实际物化元素结算——
        /// 偏大不产生幽灵元素、偏小不丢弃元素也不越界（2026-12-06 审查）。
        /// </summary>
        [TestCase(4, 2)] // 自报偏大：实际只枚举出 2 个元素
        [TestCase(2, 4)] // 自报偏小：实际枚举出 4 个元素
        [TestCase(0, 3)] // 自报 0：偏小的极端，按自报数租借的数组长度为 0
        public void AddRange_SourceCountMismatch_SettlesByActualElements(int reportedCount, int actualCount)
        {
            var list = new ObservableList<string>();
            var received = new List<CollectionChangedEventArgs<string>>();
            list.AddListener(received.Add);

            list.AddRange(new MisreportedCollection(reportedCount, actualCount));

            Assert.AreEqual(actualCount, list.Count, "集合元素数必须等于实际枚举数，而非源集合自报计数");
            Assert.AreEqual(actualCount, received.Count, "Add 通知次数必须等于实际元素数");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.AreEqual($"item{i}", list[i], "元素须按枚举顺序完整写入");
                Assert.AreEqual($"item{i}", received[i].NewItem, "通知载荷须为实际元素");
            }

            AesirArchitectureDebug.LogTestInfo($"A2 计数结算: 自报 {reportedCount} 实际 {actualCount}，按实际物化结算");
        }

        /// <summary>
        /// 验证 Move 触发单次 Move 通知（不是 Remove + Add 两次），载荷含两个索引。
        /// </summary>
        [Test]
        public void Move_FiresSingleMoveEvent()
        {
            var list = new ObservableList<int> { 10, 20, 30 };
            var received = new List<CollectionChangedEventArgs<int>>();

            list.AddListener(received.Add);
            list.Move(0, 2);

            Assert.AreEqual(1, received.Count, "Move 应触发单次 Move 通知");
            Assert.AreEqual(NotifyCollectionChangedAction.Move, received[0].Action);
            Assert.AreEqual(10, received[0].NewItem);
            Assert.AreEqual(10, received[0].OldItem);
            Assert.AreEqual(2, received[0].NewStartingIndex);
            Assert.AreEqual(0, received[0].OldStartingIndex);
            AesirArchitectureDebug.LogTestInfo("Move: 单次 Move 通知含两个索引");
        }

        /// <summary>
        /// 验证监听句柄 Dispose 后不再收到通知，ClearListeners 清空全部监听。
        /// </summary>
        [Test]
        public void HandleDispose_And_ClearListeners_StopNotifications()
        {
            var list = new ObservableList<int>();
            var callCount = 0;

            void OnChanged(CollectionChangedEventArgs<int> _)
            {
                callCount++;
            }

            var handle = list.AddListener(OnChanged);
            list.Add(1);
            Assert.AreEqual(1, callCount, "移除前应正常收到通知");

            handle.Dispose();
            list.Add(2);
            Assert.AreEqual(1, callCount, "句柄 Dispose 后不应再收到通知");

            list.AddListener(OnChanged);
            list.ClearListeners();
            list.Add(3);
            Assert.AreEqual(1, callCount, "ClearListeners 清空全部监听后不应再收到通知");
            AesirArchitectureDebug.LogTestInfo("句柄/ClearListeners: 正确停止通知");
        }

        /// <summary>
        /// 验证带初始元素构造不触发任何通知，且枚举与只读访问可用。
        /// </summary>
        [Test]
        public void Constructor_WithInitialItems_NoEvents()
        {
            var callCount = 0;
            var list = new ObservableList<int>(new[] { 4, 5 });
            list.AddListener(_ => callCount++);

            Assert.AreEqual(0, callCount, "初始元素构造不应触发通知");
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(5, list[1]);

            var enumerated = new List<int>();
            foreach (var item in (IEnumerable<int>)list)
            {
                enumerated.Add(item);
            }

            CollectionAssert.AreEqual(new[] { 4, 5 }, enumerated, "枚举应按序返回全部元素");
            AesirArchitectureDebug.LogTestInfo("初始构造: 不触发通知且可枚举");
        }

        /// <summary>
        /// 验证通过组合接口 <see cref="IObservableList{T}" /> 访问 Count 与索引器不再有 IList/IReadOnlyList 双链多义性（CS0229）。
        /// </summary>
        /// <remarks>若接口未用 new 重声明统一双链成员，本测试将因编译多义性错误而失败。</remarks>
        [Test]
        public void CombinedInterface_Access_NoAmbiguity()
        {
            IObservableList<int> list = new ObservableList<int> { 1, 2 };

            Assert.AreEqual(2, list.Count, "组合接口访问 Count 应无多义性");
            Assert.AreEqual(1, list[0], "组合接口访问索引器应无多义性");
            list[1] = 3;
            Assert.AreEqual(3, list[1], "组合接口索引器应可写");
            AesirArchitectureDebug.LogTestInfo("组合接口访问: Count/索引器无多义性");
        }

        /// <summary>
        /// 验证 foreach 具体类型使用结构体枚举器按序遍历全部元素（零分配路径的行为正确性）。
        /// </summary>
        [Test]
        public void ForeachConcreteType_EnumeratesInOrder()
        {
            var list = new ObservableList<int> { 1, 2, 3 };

            var enumerated = new List<int>();
            foreach (var item in list)
            {
                enumerated.Add(item);
            }

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, enumerated, "结构体枚举器应按序返回全部元素");
            AesirArchitectureDebug.LogTestInfo("结构体枚举器: 具体类型 foreach 按序遍历");
        }

        /// <summary>
        /// 验证容量构造创建空列表且可正常增删。
        /// </summary>
        [Test]
        public void CapacityConstructor_CreatesEmptyUsableList()
        {
            var list = new ObservableList<int>(16);

            Assert.AreEqual(0, list.Count, "容量构造应为空列表");
            list.Add(1);
            Assert.AreEqual(1, list[0], "容量构造后应可正常添加");
            AesirArchitectureDebug.LogTestInfo("容量构造: 空列表且可正常使用");
        }

        /// <summary>
        /// 自报 Count 与实际枚举结果不一致的 <see cref="IReadOnlyCollection{T}" /> 源
        /// （非 <see cref="ICollection{T}" />，触发 CloneCollection 的枚举分支）。
        /// </summary>
        class MisreportedCollection : IReadOnlyCollection<string>
        {
            readonly int _reportedCount;
            readonly string[] _items;

            public MisreportedCollection(int reportedCount, int actualCount)
            {
                _reportedCount = reportedCount;
                _items = new string[actualCount];
                for (var i = 0; i < actualCount; i++)
                {
                    _items[i] = $"item{i}";
                }
            }

            public int Count => _reportedCount;

            public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)_items).GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 批量操作的数量结算回归守护：结算基准必须是「实际物化元素数」，而非源自报的 Count。
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     批量写入前会经 <c>CloneCollection</c> 把源序列物化为租借数组快照。源自报 Count 与
    ///     实际枚举结果不一致时（自报偏大／偏小），若按自报数结算就会凭空产生 default(T) 幽灵元素
    ///     或静默丢弃元素，并且广播的通知数量与实际变更元素数脱节。
    ///     </para>
    ///     <para>
    ///     源实现刻意只实现 <see cref="IReadOnlyCollection{T}" /> 而不实现 <see cref="ICollection{T}" />，
    ///     以命中 <c>CloneCollection</c> 的枚举分支（<see cref="ICollection{T}" /> 走 CopyTo 快路径，
    ///     其 Count 与拷贝元素数按契约恒等）。
    ///     </para>
    ///     <para>纯 C# 逻辑，EditMode 即可运行。</para>
    /// </remarks>
    public class ObservableBatchQuantityTests
    {
        /// <summary>
        /// 验证 ObservableList.AddRange：源自报 Count 与实际枚举结果不一致时，
        /// 元素数、元素内容与 Add 通知数量三者一致（偏大不产生幽灵元素、偏小不丢元素）。
        /// </summary>
        [TestCase(4, 2)] // 自报偏大：枚举出 2 个元素却按 4 个结算
        [TestCase(2, 4)] // 自报偏小：枚举出 4 个元素却按 2 个结算
        [TestCase(0, 3)] // 自报 0：偏小的极端，租借数组长度不足
        public void List_AddRange_MisreportedSourceCount_SettlesByActualElements(int reportedCount, int actualCount)
        {
            var list = new ObservableList<string>();
            var received = new List<CollectionChangedEventArgs<string>>();
            list.AddListener(received.Add);

            list.AddRange(new MisreportedCollection(reportedCount, actualCount));

            Assert.That(list.Count, Is.EqualTo(actualCount), "集合元素数必须等于实际枚举数，而非源自报 Count");
            Assert.That(received, Has.Count.EqualTo(actualCount), "Add 通知数量必须等于实际变更元素数");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.That(list[i], Is.EqualTo(ItemAt(i)), "元素须按枚举顺序完整写入");
                Assert.That(received[i].Action, Is.EqualTo(NotifyCollectionChangedAction.Add));
                Assert.That(received[i].NewItem, Is.EqualTo(ItemAt(i)), "通知载荷须为实际元素");
                Assert.That(received[i].NewStartingIndex, Is.EqualTo(i), "通知索引须对应实际写入位置");
            }

            AesirArchitectureDebug.LogTestInfo($"List.AddRange: 自报 {reportedCount} 实际 {actualCount}，按实际物化结算");
        }

        /// <summary>
        /// 验证 ObservableList.InsertRange：源自报 Count 与实际枚举结果不一致时，
        /// 元素数、元素顺序与 Add 通知数量三者一致。
        /// </summary>
        [TestCase(4, 2)] // 自报偏大
        [TestCase(2, 4)] // 自报偏小
        [TestCase(0, 3)] // 自报 0
        public void List_InsertRange_MisreportedSourceCount_SettlesByActualElements(int reportedCount, int actualCount)
        {
            var list = new ObservableList<string> { "head", "tail" };
            var received = new List<CollectionChangedEventArgs<string>>();
            list.AddListener(received.Add);

            list.InsertRange(1, new MisreportedCollection(reportedCount, actualCount));

            Assert.That(list.Count, Is.EqualTo(actualCount + 2), "集合元素数必须等于实际枚举数加原有元素");
            Assert.That(received, Has.Count.EqualTo(actualCount), "Add 通知数量必须等于实际插入元素数");
            Assert.That(list[0], Is.EqualTo("head"), "插入位置之前的元素不受影响");
            Assert.That(list[list.Count - 1], Is.EqualTo("tail"), "插入位置之后的元素不受影响");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.That(list[i + 1], Is.EqualTo(ItemAt(i)), "插入元素须按枚举顺序完整写入");
                Assert.That(received[i].Action, Is.EqualTo(NotifyCollectionChangedAction.Add));
                Assert.That(received[i].NewItem, Is.EqualTo(ItemAt(i)), "通知载荷须为实际元素");
                Assert.That(received[i].NewStartingIndex, Is.EqualTo(i + 1), "通知索引须对应实际插入位置");
            }

            AesirArchitectureDebug.LogTestInfo($"List.InsertRange: 自报 {reportedCount} 实际 {actualCount}，按实际物化结算");
        }

        /// <summary>
        /// 验证 ObservableHashSet.AddRange：源自报 Count 与实际枚举结果不一致时，
        /// 元素数、元素内容与 Add 通知数量三者一致（幽灵元素同样会进入集合）。
        /// </summary>
        [TestCase(4, 2)] // 自报偏大
        [TestCase(2, 4)] // 自报偏小
        [TestCase(0, 3)] // 自报 0
        public void HashSet_AddRange_MisreportedSourceCount_SettlesByActualElements(int reportedCount, int actualCount)
        {
            var set = new ObservableHashSet<string>();
            var received = new List<CollectionChangedEventArgs<string>>();
            set.AddListener(received.Add);

            set.AddRange(new MisreportedCollection(reportedCount, actualCount));

            Assert.That(set.Count, Is.EqualTo(actualCount), "集合元素数必须等于实际枚举数，而非源自报 Count");
            Assert.That(received, Has.Count.EqualTo(actualCount), "Add 通知数量必须等于实际新增元素数");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.That(set.Contains(ItemAt(i)), Is.True, "实际枚举到的元素须全部进入集合");
                Assert.That(received[i].Action, Is.EqualTo(NotifyCollectionChangedAction.Add));
                Assert.That(received[i].NewItem, Is.EqualTo(ItemAt(i)), "通知载荷须为实际元素");
            }

            AesirArchitectureDebug.LogTestInfo($"HashSet.AddRange: 自报 {reportedCount} 实际 {actualCount}，按实际物化结算");
        }

        /// <summary>
        /// 验证 ObservableHashSet.RemoveRange：源自报 Count 与实际枚举结果不一致时，
        /// 被移除元素数、剩余内容与 Remove 通知数量三者一致（偏小时元素被静默丢弃）。
        /// </summary>
        [TestCase(2, 4)] // 自报偏小：后两个元素被静默丢弃，集合残留元素
        public void HashSet_RemoveRange_MisreportedSourceCount_SettlesByActualElements(int reportedCount, int actualCount)
        {
            var set = new ObservableHashSet<string>();
            for (var i = 0; i < actualCount; i++)
            {
                set.Add(ItemAt(i));
            }

            set.Add("keep");
            var received = new List<CollectionChangedEventArgs<string>>();
            set.AddListener(received.Add);

            set.RemoveRange(new MisreportedCollection(reportedCount, actualCount));

            Assert.That(received, Has.Count.EqualTo(actualCount), "Remove 通知数量必须等于实际被移除元素数");
            Assert.That(set.Count, Is.EqualTo(1), "只应移除源中实际枚举到的元素");
            Assert.That(set.Contains("keep"), Is.True, "不在源中的元素不得被移除");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.That(set.Contains(ItemAt(i)), Is.False, "实际枚举到的元素须被移除");
                Assert.That(received[i].Action, Is.EqualTo(NotifyCollectionChangedAction.Remove));
                Assert.That(received[i].OldItem, Is.EqualTo(ItemAt(i)), "通知载荷须为实际被移除元素");
            }

            AesirArchitectureDebug.LogTestInfo($"HashSet.RemoveRange: 自报 {reportedCount} 实际 {actualCount}，按实际物化结算");
        }

        /// <summary>
        /// 验证 ObservableHashSet.RemoveRange 自报偏大时不会把 default(T) 幽灵元素当作待移除元素：
        /// 集合内预置 default(T) 元素（null），按自报数结算的旧实现会多移除它并多发一条 Remove 通知。
        /// </summary>
        [TestCase(4, 2)] // 自报偏大
        public void HashSet_RemoveRange_OverReportedCount_DoesNotRemoveGhostElements(int reportedCount, int actualCount)
        {
            var set = new ObservableHashSet<string>();
            for (var i = 0; i < actualCount; i++)
            {
                set.Add(ItemAt(i));
            }

            // 预置 default(T) 元素：按自报数结算会把它当成源元素移除，从而多发一条 Remove 通知
            set.Add(null);
            var received = new List<CollectionChangedEventArgs<string>>();
            set.AddListener(received.Add);

            set.RemoveRange(new MisreportedCollection(reportedCount, actualCount));

            Assert.That(received, Has.Count.EqualTo(actualCount), "Remove 通知数量必须等于实际被移除元素数，不含幽灵元素");
            Assert.That(set.Contains(null), Is.True, "不在源中的 default(T) 元素不得被移除");
            Assert.That(set.Count, Is.EqualTo(1), "只应移除源中实际枚举到的元素");
            for (var i = 0; i < actualCount; i++)
            {
                Assert.That(set.Contains(ItemAt(i)), Is.False, "实际枚举到的元素须被移除");
                Assert.That(received[i].OldItem, Is.EqualTo(ItemAt(i)), "通知载荷须为实际被移除元素");
            }

            AesirArchitectureDebug.LogTestInfo($"HashSet.RemoveRange: 自报 {reportedCount} 实际 {actualCount}，不误删 default(T) 元素");
        }

        /// <summary>
        /// 第 i 个元素的可辨识取值（与 default(T) 区分，便于断言幽灵元素）。
        /// </summary>
        static string ItemAt(int index) => $"item{index}";

        /// <summary>
        /// 自报 Count 与实际枚举结果不一致的 <see cref="IReadOnlyCollection{T}" /> 源
        /// （刻意不实现 <see cref="ICollection{T}" />，以命中 CloneCollection 的枚举分支）。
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
                    _items[i] = ItemAt(i);
                }
            }

            public int Count => _reportedCount;

            public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)_items).GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
        }
    }
}

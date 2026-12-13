using Runestone.AesirArchitecture;
using UnityEngine;

namespace Runestone.AesirModules
{
    /// <summary>
    /// UI 面板基类。子类覆写生命周期虚方法，通过 Context 访问 Model/Service。
    /// </summary>
    public abstract class AesirBasePanel : AesirMonoBehaviour, IUIPanel
    {
        internal const string LayerFieldName = nameof(layer);
        internal const string UseCustomLayerFieldName = nameof(useCustomLayer);
        internal const string CustomLayerFieldName = nameof(customLayer);
        internal const string DestroyOnHideFieldName = nameof(destroyOnHide);

        /// <summary>自定义层默认值：略高于预设顶层 Top=400，落在面板推荐区间 401–999 内。</summary>
        internal const int DefaultCustomLayer = 450;

        [Tooltip("面板所属层 Canvas 的 sortingOrder（预设层）。显示或预热时自动创建对应层；自定义层请勾选下方开关后填写")]
        [SerializeField]
        int layer = UILayers.Normal;

        [Tooltip("勾选后用自定义 sortingOrder 覆盖预设层；取消勾选时保留已填数值但不生效")]
        [SerializeField]
        bool useCustomLayer;

        [Tooltip("自定义层 Canvas 的 sortingOrder（面板推荐 401–999）。仅在勾选开关时生效")]
        [SerializeField]
        int customLayer = DefaultCustomLayer;

        [Tooltip("隐藏时是否销毁并回收实例（false 则隐藏复用）")]
        [SerializeField]
        bool destroyOnHide = true;

        /// <summary>
        /// 实例被销毁时的反清理回调（向 <see cref="UIModule" /> 注销注册表条目）。
        /// </summary>
        /// <remarks>
        /// 子类覆写本方法时必须调用 <c>base.OnDestroy()</c>：Unity 的消息派发只调用最派生类型的声明，
        /// 不调用 <c>base</c> 会使注册表残留已销毁实例。注册表另有自愈兜底
        /// （命中已销毁条目时按未注册处理并重建），但仍应保留 base 调用以维持时序与开销。
        /// </remarks>
        protected virtual void OnDestroy()
        {
            // 实例被销毁（外部 Destroy / 场景卸载 / DestroyPanel）时反向通知 UIModule 清理注册表，
            // 避免字典残留已销毁实例，导致后续 ShowPanel 命中无效条目
            UIModule.RemovePanelRecord(this);
        }

        /// <summary>
        /// 面板所属层 Canvas 的 sortingOrder。勾选自定义层开关时取 <c>customLayer</c> 覆盖预设层，否则取预设层 <c>layer</c>。
        /// 显示或预热时自动创建对应层。
        /// </summary>
        public int Layer => useCustomLayer ? customLayer : layer;

        /// <summary>
        /// 隐藏时是否销毁并回收实例。可在运行时修改（只改当前实例的值，不写回预制体资产）。
        /// </summary>
        public bool DestroyOnHide
        {
            get => destroyOnHide;
            set => destroyOnHide = value;
        }

        /// <summary>
        /// 当前是否处于显示状态。由 <see cref="UIModule" /> 驱动。
        /// </summary>
        public bool IsOpen { get; private set; }

        void IUIPanel.Initialize() => OnInit();

        void IUIPanel.Show(object payload)
        {
            IsOpen = true;
            OnShow(payload);
        }

        void IUIPanel.Hide()
        {
            IsOpen = false;
            OnHide();
        }

        void IUIPanel.DestroyPanel()
        {
            if (IsOpen)
            {
                OnHide();
            }

            OnClose();
            Destroy(gameObject);
        }

        /// <summary>
        /// 预设层数值列表。Inspector 下拉改用带「名字-数值」文案的 <c>GetPresetLayerItems()</c>
        /// （见 Odin 集成部分），本方法保留供包内工具与既有测试按数值断言。
        /// </summary>
        internal static int[] GetPresetLayers() => UILayers.Preset;

        /// <summary>
        /// 面板首次实例化后调用一次。子类可覆写进行一次性初始化。
        /// </summary>
        protected virtual void OnInit() { }

        /// <summary>
        /// 每次显示时调用（含首次）。默认实现为 <c>gameObject.SetActive(true)</c>。
        /// </summary>
        /// <param name="payload">外部传入的数据。</param>
        protected virtual void OnShow(object payload) => gameObject.SetActive(true);

        /// <summary>
        /// 面板被隐藏时调用（默认不销毁实例）。子类可覆写清理显示状态。
        /// </summary>
        protected virtual void OnHide() => gameObject.SetActive(false);

        /// <summary>
        /// 面板经 <see cref="UIModule.HidePanel" /> 受控销毁前调用（<see cref="IUIPanel.DestroyOnHide" /> 为 true 的关闭路径）。
        /// 子类可覆写释放资源、解绑事件等。
        /// </summary>
        /// <remarks>
        /// 仅受控销毁路径调用本方法；场景卸载、外部 <c>Destroy</c> 等非受控销毁只触发 <c>OnDestroy</c>。
        /// 因此事件解绑、订阅释放等必须放在 <c>OnDestroy</c> 中（或两处都写），
        /// 仅写在本方法会在场景卸载时泄漏。
        /// </remarks>
        protected virtual void OnClose() { }

        /// <summary>
        /// 便捷关闭自身，等价于 <c>UIModule.Instance.HidePanel(GetType())</c>。
        /// <para>
        /// 走非创建式获取：面板销毁/场景卸载阶段 UIModule 可能已随之消失，此时"关闭自己"无对象可关，
        /// 静默返回即可——若走 <see cref="UIModule.Instance" /> 会重建 DDOL 宿主（详见
        /// <see cref="UIModule.TryGetExisting" /> 的说明）。
        /// </para>
        /// </summary>
        protected void HideSelf()
        {
            if (!UIModule.TryGetExisting(out var module))
            {
                return;
            }

            module.HidePanel(GetType());
        }
    }
}

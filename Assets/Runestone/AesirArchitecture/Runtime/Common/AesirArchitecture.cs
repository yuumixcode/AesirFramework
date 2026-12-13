using UnityEngine;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// Aesir Architecture 的 DDOL 宿主物体：[Aesir Architecture] GameObject 的本体，承载框架的 Mono 组件
    /// （MonoLifecycleProxy、RemoveListenerOnSceneUnloadedTrigger 等）。
    /// </summary>
    /// <remarks>
    /// <b>本物体不初始化任何架构数据</b>——<see cref="AbstractContext{T}" /> 是纯 C# 懒加载单例，首次访问
    /// <c>Instance</c> 时自行创建并完成注册与初始化，不依赖本物体存在；仅在使用上述宿主挂载型组件时才需要预放置。
    /// <para>
    /// <c>[DefaultExecutionOrder(-999)]</c> 让 <c>Awake</c> 早于场景中其他 MonoBehaviour，尽早完成去重与 DDOL 决策。
    /// 是否跨场景持久由 <see cref="dontDestroyOnLoad" /> 控制：勾选（默认）时加入 DontDestroyOnLoad；
    /// 取消时随场景卸载销毁，需自行处理 Additive 多场景下的生命周期。
    /// </para>
    /// </remarks>
    [DefaultExecutionOrder(-999)]
    public class AesirArchitecture : AesirMonoBehaviour
    {
        static AesirArchitecture _instance;

        // 仅根物体生效（预放置为子物体时 DDOL 跟随宿主）。Inspector 的字段说明与关闭警告 InfoBox 由
        // AesirArchitectureAttributeProcessor 动态注入，运行时代码不持有任何 Inspector 样式特性。
        // 运行时自动创建的实例恒为默认 true——AddComponent 同步触发 Awake，无法在创建后改值。
        [SerializeField]
        bool dontDestroyOnLoad = true;

        /// <summary>
        /// DDOL 开关字段名，供 Odin AttributeProcessor 反射引用。
        /// </summary>
        public static string DontDestroyOnLoadFieldName => nameof(dontDestroyOnLoad);

        /// <summary>
        /// DDOL 开关的当前取值。用 <c>new</c> 有意隐藏同名的 <see cref="UnityEngine.Object.DontDestroyOnLoad(Object)" /> 静态方法。
        /// </summary>
        public new bool DontDestroyOnLoad => dontDestroyOnLoad;

        /// <summary>
        /// 全局唯一的架构宿主实例：优先复用场景中预放置的实例，否则运行时创建。
        /// </summary>
        public static AesirArchitecture Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                // 含未激活对象：未激活的预放置实例不被 Awake 赋值，Exclude 会让它被判为不存在而重复创建（Inspector 配置随之失效）
                _instance = FindAnyObjectByType<AesirArchitecture>(FindObjectsInactive.Include);
                if (_instance != null)
                {
                    return _instance;
                }

                // 未找到预放置实例 → 运行时创建；AddComponent 同步触发 Awake，
                // 由 dontDestroyOnLoad 默认值（true）决定自动加入 DDOL 场景
                var go = new GameObject("[Aesir Architecture]");
                _instance = go.AddComponent<AesirArchitecture>();
                return _instance;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                // 仅移除重复组件自身而非整个 GameObject，本组件可能被预放置在用户业务物体上
                Destroy(this);
                return;
            }

            _instance = this;

            // 仅根物体可加入 DDOL 场景；预放置为子物体时本字段不参与判断，DDOL 跟随宿主
            // （引擎对非根物体调用 DontDestroyOnLoad 只输出警告且不生效），与 UIModule / UIRoot 范式同形
            if (dontDestroyOnLoad && transform.root == transform)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public static T GetOrAddComponent<T>() where T : MonoBehaviour
        {
            var component = Instance.GetComponent<T>();
            if (component == null)
            {
                component = Instance.gameObject.AddComponent<T>();
            }

            return component;
        }

        /// <summary>
        /// 获取或为宿主物体创建指定名字的子物体并添加组件。
        /// </summary>
        /// <remarks>
        /// 已存在同名子物体但缺少目标组件时就地补齐组件，而不是另建一个同名子物体——
        /// <see cref="Transform.Find" /> 始终命中<b>最先</b>的同名子物体，若空壳不被认领，
        /// 每次调用都会再堆一个，使"获取或创建"失去幂等性。
        /// <para>
        /// 与 <c>AesirModules.GetOrAddChild&lt;T&gt;</c> 同构：子物体跟随宿主
        /// （<c>[Aesir Architecture]</c>）的 DDOL 决策，不单独加入 DontDestroyOnLoad。
        /// </para>
        /// </remarks>
        public static T GetOrAddChild<T>() where T : MonoBehaviour
        {
            var childName = typeof(T).Name;
            var child = Instance.transform.Find(childName);
            if (child != null)
            {
                var existing = child.GetComponent<T>();
                return existing != null ? existing : child.gameObject.AddComponent<T>();
            }

            var childGo = new GameObject(childName);
            childGo.transform.SetParent(Instance.transform, false);
            return childGo.AddComponent<T>();
        }

        // 非泛型类按框架铁律在类内声明 RIOLM 自重置；泛型类须经 ResetStaticsAssistant（泛型类中的 RIOLM 会被 Unity 静默跳过）。
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _instance = null;
        }
    }
}

using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// AesirArchitecture 内部日志工具。
    /// <para>
    /// 所有架构模块的日志输出应走此工具，以醒目的颜色和 [AesirArchitecture] 标识区分来源。
    /// </para>
    /// </summary>
    /// <remarks>
    /// 级别靠颜色区分：绿 = Log、橙 = Warning、红 = Error、蓝 = 测试日志（前缀为 [AesirArchitectureTest]）。
    /// <para>
    /// <c>Log</c> / <c>LogWarning</c> / <c>LogTestInfo</c> 系列标注 <c>[Conditional]</c>，构建时调用点被编译器整体移除，
    /// 非编辑器构建零开销（测试日志更进一步，只在定义了 <c>UNITY_INCLUDE_TESTS</c> 的程序集里保留调用）。
    /// <c>LogError</c> 系列不加，因为错误在生产环境同样需要可见。
    /// </para>
    /// <para>
    /// 带 <c>source</c> 参数的重载在消息前附加来源标识，约定传 <c>nameof(TypeName)</c> 以便定位日志产生的模块。
    /// </para>
    /// </remarks>
    public static class AesirArchitectureDebug
    {
        const string Tag = "<color=#00FF88><b>[AesirArchitecture]</b></color>";
        const string TagWarning = "<color=#FFA500><b>[AesirArchitecture]</b></color>";
        const string TagTest = "<color=#00BFFF><b>[AesirArchitectureTest]</b></color>";

        /// <summary>
        /// Error 级别前缀。公开供异常消息复用，使抛出的异常与控制台错误日志保持同一标识风格。
        /// </summary>
        public const string ErrorTag = "<color=#FF4444><b>[AesirArchitecture]</b></color>";

        [Conditional("UNITY_EDITOR")]
        public static void Log(string message)
        {
            Debug.Log($"{Tag} {message}");
        }

        [Conditional("UNITY_EDITOR")]
        public static void Log(object source, string message)
        {
            Debug.Log($"{Tag}<color=#00FF88>[{source}]</color> {message}");
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogWarning(string message)
        {
            Debug.LogWarning($"{TagWarning} {message}");
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogWarning(object source, string message)
        {
            Debug.LogWarning($"{TagWarning}<color=#FFA500>[{source}]</color> {message}");
        }

        public static void LogError(string message)
        {
            Debug.LogError($"{ErrorTag} {message}");
        }

        public static void LogError(object source, string message)
        {
            Debug.LogError($"{ErrorTag}<color=#FF4444>[{source}]</color> {message}");
        }

        [Conditional("UNITY_INCLUDE_TESTS")]
        public static void LogTestInfo(string message)
        {
            Debug.Log($"{TagTest} {message}");
        }

        [Conditional("UNITY_INCLUDE_TESTS")]
        public static void LogTestInfo(object source, string message)
        {
            Debug.Log($"{TagTest}<color=#00BFFF>[{source}]</color> {message}");
        }
    }
}

using System;
using System.Text;
using UnityEngine.LowLevel;

namespace Runestone.AesirArchitecture
{
    /// <summary>
    /// PlayerLoop 子系统的插入 / 查询 / 描述工具，不局限于 <see cref="AesirLifecyclePhase" /> 预定义阶段。
    /// </summary>
    public static class PlayerLoopUtility
    {
        /// <summary>
        /// 在指定子系统前插入；找不到目标时返回 false 且不改动 PlayerLoop。
        /// </summary>
        /// <typeparam name="TTarget">目标子系统的 type 标识，如 <c>typeof(UnityEngine.PlayerLoop.Update)</c></typeparam>
        public static bool InsertSystemBefore<TTarget>(PlayerLoopSystem system)
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            if (!InsertBeforeInternal(ref loop, typeof(TTarget), system))
            {
                return false;
            }

            PlayerLoop.SetPlayerLoop(loop);
            return true;
        }

        /// <summary>
        /// 在指定子系统后插入；找不到目标时返回 false 且不改动 PlayerLoop。
        /// </summary>
        /// <typeparam name="TTarget">目标子系统的 type 标识，如 <c>typeof(UnityEngine.PlayerLoop.Update)</c></typeparam>
        public static bool InsertSystemAfter<TTarget>(PlayerLoopSystem system)
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            if (!InsertAfterInternal(ref loop, typeof(TTarget), system))
            {
                return false;
            }

            PlayerLoop.SetPlayerLoop(loop);
            return true;
        }

        public static bool ContainsSystem<TTarget>()
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            return ContainsSystemInternal(ref loop, typeof(TTarget));
        }

        // 按执行顺序输出整棵子系统树，框架注入的子系统加 [Aesir Architecture] 前缀
        internal static string GetCurrentPlayerLoopDescription()
        {
            var sb = new StringBuilder();
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            AppendPlayerLoopSystemDescription(loop, 0, sb);
            return sb.ToString();
        }

        static bool InsertBeforeInternal(ref PlayerLoopSystem system,
            Type targetType,
            PlayerLoopSystem newSystem)
        {
            if (system.subSystemList == null)
            {
                return false;
            }

            for (var i = 0; i < system.subSystemList.Length; i++)
            {
                if (system.subSystemList[i].type == targetType)
                {
                    var newList = new PlayerLoopSystem[system.subSystemList.Length + 1];
                    Array.Copy(system.subSystemList, 0, newList, 0, i);
                    newList[i] = newSystem;
                    Array.Copy(system.subSystemList, i, newList, i + 1, system.subSystemList.Length - i);
                    system.subSystemList = newList;
                    return true;
                }

                if (InsertBeforeInternal(ref system.subSystemList[i], targetType, newSystem))
                {
                    return true;
                }
            }

            return false;
        }

        static bool InsertAfterInternal(ref PlayerLoopSystem system,
            Type targetType,
            PlayerLoopSystem newSystem)
        {
            if (system.subSystemList == null)
            {
                return false;
            }

            for (var i = 0; i < system.subSystemList.Length; i++)
            {
                if (system.subSystemList[i].type == targetType)
                {
                    var newList = new PlayerLoopSystem[system.subSystemList.Length + 1];
                    Array.Copy(system.subSystemList, 0, newList, 0, i + 1);
                    newList[i + 1] = newSystem;
                    Array.Copy(system.subSystemList, i + 1, newList, i + 2,
                        system.subSystemList.Length - i - 1);
                    system.subSystemList = newList;
                    return true;
                }

                if (InsertAfterInternal(ref system.subSystemList[i], targetType, newSystem))
                {
                    return true;
                }
            }

            return false;
        }

        static bool ContainsSystemInternal(ref PlayerLoopSystem system, Type targetType)
        {
            if (system.type == targetType)
            {
                return true;
            }

            if (system.subSystemList == null)
            {
                return false;
            }

            for (var i = 0; i < system.subSystemList.Length; i++)
            {
                if (ContainsSystemInternal(ref system.subSystemList[i], targetType))
                {
                    return true;
                }
            }

            return false;
        }

        static void AppendPlayerLoopSystemDescription(PlayerLoopSystem system, int depth, StringBuilder sb)
        {
            if (system.type != null)
            {
                var indent = new string(' ', depth * 4);
                // 前缀须与 AesirPlayerLoop 注入的系统类型名（AesirScriptRunBeforeUpdate / AfterUpdate）一致
                var isAesir = system.type.Name.StartsWith("AesirScriptRun");
                var name = system.type.Name;
                var prefix = isAesir ? "[Aesir Architecture] " : string.Empty;
                sb.AppendLine($"{indent}{prefix}{name}");
            }

            if (system.subSystemList == null)
            {
                return;
            }

            for (var i = 0; i < system.subSystemList.Length; i++)
            {
                AppendPlayerLoopSystemDescription(system.subSystemList[i], depth + 1, sb);
            }
        }
    }
}

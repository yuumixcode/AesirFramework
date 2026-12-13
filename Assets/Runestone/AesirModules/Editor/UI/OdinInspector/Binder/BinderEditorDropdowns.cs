using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Runestone.AesirArchitecture;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// Binder 的 Odin 下拉数据源与条件显隐谓词。
    /// <para>
    /// 全部为 public static：Odin 特性以「命名空间.类型.成员」字符串跨程序集解析静态成员，
    /// 因此承载类必须公开；运行时骨架通过 AttributeProcessor 追加特性指向这里。
    /// </para>
    /// </summary>
    public static class BinderEditorDropdowns
    {
        /// <summary>
        /// 已扫描的 <see cref="AbstractContext{T}" /> 派生类缓存。
        /// </summary>
        /// <remarks>
        /// 有意不随 Play 重置，也不做显式失效：缓存的更新时机与「域内类型集合的更新时机」天然绑定——
        /// 新增 / 删除派生类必须先经过脚本编译，而编译必然触发真正的域重载，静态字段随之归零。
        /// 关闭 Domain Reload 的 Play 会话不会改变类型集合，故不存在「缓存过期却未重扫」的可达场景。
        /// </remarks>
        static List<ValueDropdownItem<string>> _contextTypeChoicesCache;

        /// <summary>
        /// 可选基类下拉：内置 MonoBehaviour、Aesir 面板 / 窗口家族、以及所有被
        /// <see cref="BinderBaseTypeAttribute" /> 标注的 MonoBehaviour 派生类。
        /// </summary>
        public static ValueDropdownList<string> GetBaseTypes()
        {
            var list = new ValueDropdownList<string>
            {
                new ValueDropdownItem<string>(nameof(MonoBehaviour), typeof(MonoBehaviour).FullName)
            };

            AddBaseTypeCandidate(list, typeof(AesirBasePanel));
            AddBaseTypeCandidate(list, typeof(AesirBasePanelView<>));
            AddBaseTypeCandidate(list, typeof(AesirBasePanelViewController<>));
            AddBaseTypeCandidate(list, typeof(AesirBaseWindow));
            AddBaseTypeCandidate(list, typeof(AesirBaseWindowView<>));
            AddBaseTypeCandidate(list, typeof(AesirBaseWindowViewController<>));

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException)
                {
                    // 个别程序集类型加载失败时跳过，不影响下拉列表构建
                    continue;
                }

                foreach (var type in types)
                {
                    if (!typeof(MonoBehaviour).IsAssignableFrom(type) ||
                        !type.IsDefined(typeof(BinderBaseTypeAttribute), false))
                    {
                        continue;
                    }

                    AddBaseTypeCandidate(list, type);
                }
            }

            return list;
        }

        /// <summary>向基类下拉追加候选：泛型定义以 <c>&lt;T&gt;</c> 占位形式呈现，按值去重。</summary>
        static void AddBaseTypeCandidate(ValueDropdownList<string> list, Type type)
        {
            var value = type.IsGenericTypeDefinition
                ? BinderCodeGenerator.ConvertArityToPlaceholders(type.FullName)
                : type.FullName;

            if (list.All(item => item.Value != value))
            {
                var display = type.IsGenericTypeDefinition
                    ? BinderCodeGenerator.ConvertArityToPlaceholders(type.Name)
                    : type.Name;
                list.Add(new ValueDropdownItem<string>(display, value));
            }
        }

        /// <summary>
        /// 「Context 类型」下拉：项目内所有具体的 <see cref="AbstractContext{T}" /> 派生类，
        /// 排除 <see cref="InternalContextAttribute" /> 标记的框架内部 Context。
        /// </summary>
        public static ValueDropdownList<string> GetContextTypeChoices()
        {
            if (_contextTypeChoicesCache != null)
            {
                var cached = new ValueDropdownList<string>();
                foreach (var item in _contextTypeChoicesCache)
                {
                    cached.Add(item);
                }

                return cached;
            }

            var list = new ValueDropdownList<string>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException)
                {
                    continue;
                }

                foreach (var type in types)
                {
                    if (!type.IsClass || type.IsAbstract || !DerivesFromAbstractContext(type))
                    {
                        continue;
                    }

                    if (type.IsDefined(typeof(InternalContextAttribute), false))
                    {
                        continue;
                    }

                    if (list.All(item => item.Value != type.FullName))
                    {
                        list.Add(new ValueDropdownItem<string>(type.Name, type.FullName));
                    }
                }
            }

            _contextTypeChoicesCache = new List<ValueDropdownItem<string>>(list);
            return list;
        }

        /// <summary>沿基类链判断是否派生自开放泛型 <see cref="AbstractContext{T}" />。</summary>
        static bool DerivesFromAbstractContext(Type type)
        {
            var baseType = type.BaseType;
            while (baseType != null)
            {
                if (baseType.IsGenericType &&
                    baseType.GetGenericTypeDefinition() == typeof(AbstractContext<>))
                {
                    return true;
                }

                baseType = baseType.BaseType;
            }

            return false;
        }

        /// <summary>生成文件后缀的可选项（来自 ScriptableSingleton 持久化设置）。</summary>
        public static ValueDropdownList<string> GetPartialSuffixOptions()
        {
            var list = new ValueDropdownList<string>();
            foreach (var suffix in BinderEditorSettings.Settings.PartialSuffixes)
            {
                list.Add(suffix, suffix);
            }

            return list;
        }

        /// <summary>当前是否为 partial 分部类模式。</summary>
        public static bool IsPartialMode(BinderAssistant assistant) =>
            assistant != null && assistant.ScriptMode == BinderScriptMode.PartialClass;

        /// <summary>基类候选是否为 Aesir 泛型 UI 基类，决定「Context 类型」下拉是否显示。</summary>
        public static bool IsAesirGenericUiBase(BinderAssistant assistant)
        {
            var baseType = assistant?.BaseType;
            return baseType != null && (baseType.StartsWith("Runestone.AesirModules.AesirBasePanelView<") ||
                                        baseType.StartsWith(
                                            "Runestone.AesirModules.AesirBasePanelViewController<") ||
                                        baseType.StartsWith("Runestone.AesirModules.AesirBaseWindowView<") ||
                                        baseType.StartsWith(
                                            "Runestone.AesirModules.AesirBaseWindowViewController<"));
        }

        /// <summary>基类候选是否为用户自定义泛型基类（非 Aesir 面板 / 窗口家族的泛型占位）。</summary>
        public static bool IsUserGenericBase(BinderAssistant assistant) =>
            assistant != null && BinderCodeGenerator.HasGenericPlaceholder(assistant.BaseType) &&
            !IsAesirGenericUiBase(assistant);

        /// <summary>项目中是否不存在 <see cref="AbstractContext{T}" /> 派生类（用于空列表提示）。</summary>
        public static bool NoContextAvailable(BinderAssistant assistant) =>
            IsAesirGenericUiBase(assistant) && GetContextTypeChoices().Count == 0;

        /// <summary>校验是否报错（供绑定单元列表的错误信息框判定）。</summary>
        public static bool HasError(BinderAssistant assistant) => assistant != null && assistant.HasError;
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// 为运行时骨架 <see cref="BinderAssistant" /> 注入依赖编辑器程序集的字段装饰：
    /// 基类 / Context 下拉、条件显隐、错误提示、后缀变更持久化。
    /// <para>
    /// 那些字段的分组与标签仍在骨架上声明；这里只补「数据源与谓词在编辑器程序集」的特性。
    /// 条件一律用 Odin 的 <c>@</c> 表达式调用编辑器侧静态谓词——实测「命名空间.类型.成员」形式的
    /// 条件字符串在跨程序集时不会被解析（特性在场但条件恒真），表达式形式则能按强类型取到目标对象。
    /// </para>
    /// </summary>
    internal sealed class BinderAssistantAttributeProcessor : OdinAttributeProcessor<BinderAssistant>
    {
        /// <summary>编辑器侧公开静态类的完整前缀（Odin 表达式解析需要）。</summary>
        const string Dropdowns = "Runestone.AesirModules.Editor.OdinInspector.BinderEditorDropdowns.";

        /// <summary>构造调用编辑器侧静态谓词的 Odin 表达式，以当前属性所属组件为参数。</summary>
        static string Condition(string method) =>
            "@" + Dropdowns + method +
            "((Runestone.AesirModules.BinderAssistant)$property.Tree.WeakTargets[0])";

        /// <summary>按成员名注入特性；成员名匹配用 <c>nameof</c>，骨架字段改名时编译期即报错。</summary>
        public override void ProcessChildMemberAttributes(InspectorProperty parentProperty,
            MemberInfo member,
            List<Attribute> attributes)
        {
            switch (member.Name)
            {
                case nameof(BinderAssistant.BaseType):
                    attributes.Add(new ValueDropdownAttribute(Dropdowns +
                                                              nameof(BinderEditorDropdowns.GetBaseTypes)));
                    break;

                case nameof(BinderAssistant.ContextTypeName):
                    attributes.Add(
                        new ShowIfAttribute(Condition(nameof(BinderEditorDropdowns.IsAesirGenericUiBase))));
                    attributes.Add(new ValueDropdownAttribute(Dropdowns +
                                                              nameof(BinderEditorDropdowns
                                                                  .GetContextTypeChoices)));
                    attributes.Add(new InfoBoxAttribute("$NoContextHint", InfoMessageType.Warning,
                        Condition(nameof(BinderEditorDropdowns.NoContextAvailable))));
                    break;

                case nameof(BinderAssistant.BaseTypeArguments):
                    attributes.Add(
                        new ShowIfAttribute(Condition(nameof(BinderEditorDropdowns.IsUserGenericBase))));
                    break;

                case nameof(BinderAssistant.PartialSuffix):
                    attributes.Add(
                        new ShowIfAttribute(Condition(nameof(BinderEditorDropdowns.IsPartialMode))));
                    attributes.Add(
                        new ValueDropdownAttribute(nameof(BinderAssistant.GetPartialSuffixOptions)));
                    // 骨架的私有方法经 Odin 反射解析，此处用字符串而非 nameof（IVT 不开放 private）。
                    attributes.Add(new OnValueChangedAttribute("SaveDefaultPartialSuffix"));
                    break;

                case nameof(BinderAssistant.PartialSuffixList):
                    attributes.Add(
                        new ShowIfAttribute(Condition(nameof(BinderEditorDropdowns.IsPartialMode))));
                    break;

                case nameof(BinderAssistant.Units):
                    attributes.Add(new InfoBoxAttribute("$ErrorHint", InfoMessageType.Error,
                        Condition(nameof(BinderEditorDropdowns.HasError))));
                    break;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Runestone.AesirArchitecture;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runestone.AesirModules.Editor.OdinInspector
{
    /// <summary>
    /// Binder 编辑器工具链：绑定单元构建 / 校验、脚本生成与落盘、委托桥实现。
    /// <para>
    /// 全部操作作用于传入的 <see cref="BinderAssistant" /> 运行时骨架；骨架上的 internal 状态
    /// 经 <c>InternalsVisibleTo</c> 访问。本类只在编辑器程序集存在，不进玩家构建。
    /// </para>
    /// </summary>
    internal static class BinderEditorController
    {
        /// <summary>自动维护脚本的输出路径（partial 模式为 ScriptName + 所选后缀，增量模式为 *.cs）。</summary>
        static string GeneratedScriptPath(BinderAssistant assistant) => Path.Combine(assistant.FolderPath,
            assistant.ScriptName + (assistant.IsPartialMode ? assistant.PartialSuffix : ".cs"));

        /// <summary>开发者手写 partial 类的输出路径（仅 partial 模式使用）。</summary>
        static string ControllerScriptPath(BinderAssistant assistant) =>
            Path.Combine(assistant.FolderPath, assistant.ScriptName + ".cs");

        /// <summary>新建组件时补上持久化默认值（最近使用的命名空间与默认后缀）。</summary>
        internal static void ApplyPersistedDefaults(BinderAssistant assistant)
        {
            assistant.TargetNamespace = BinderEditorSettings.Settings.LastNamespace;
            assistant.PartialSuffix = BinderEditorSettings.Settings.DefaultPartialSuffix;
        }

        /// <summary>把命名空间重置为最近一次成功生成时使用的命名空间。</summary>
        internal static void ApplyDefaultNamespace(BinderAssistant assistant) =>
            assistant.TargetNamespace = BinderEditorSettings.Settings.LastNamespace;

        /// <summary>持久化当前选择的生成文件后缀，作为下次新建组件的默认值。</summary>
        internal static void SaveDefaultPartialSuffix(BinderAssistant assistant) =>
            BinderEditorSettings.Settings.SetDefaultPartialSuffix(assistant.PartialSuffix);

        /// <summary>立即落盘可选后缀列表。</summary>
        internal static void SavePartialSuffixes() => BinderEditorSettings.Settings.Save();

        /// <summary>供运行时骨架的「可选后缀列表」属性与后缀下拉读取。</summary>
        internal static List<string> GetPartialSuffixes() =>
            new List<string>(BinderEditorSettings.Settings.PartialSuffixes);

        /// <summary>合成默认字段名：由编辑器程序集的生成器完成（运行时骨架不引用生成器）。</summary>
        internal static void ComposeDefaultFieldName(BinderInfo unit) =>
            unit.FieldName = BinderCodeGenerator.ComposeDefaultFieldName(
                unit.LabelObj ? unit.LabelObj.name : "Element", unit.ComponentFullName);

        /// <summary>按子物体上的 BinderTag 标记增量构建绑定单元列表。</summary>
        internal static void CreateUnits(BinderAssistant assistant)
        {
            var tags = assistant.GetComponentsInChildren<BinderTag>(true);

            // 第一步: 刷新已有单元路径并统计每个标记名下的单元数量；
            // 标记已被移除（或物体已销毁）的单元直接删除
            var unitCountPerTag = new Dictionary<Object, int>();
            for (var i = assistant.Units.Count - 1; i >= 0; i--)
            {
                var unit = assistant.Units[i];
                if (unit.LabelObj && unit.LabelObj.TryGetComponent<BinderTag>(out var tag) &&
                    tags.Contains(tag))
                {
                    unit.UpdatePath(assistant);
                    unitCountPerTag[unit.LabelObj] = unitCountPerTag.GetValueOrDefault(unit.LabelObj) + 1;
                }
                else
                {
                    assistant.Units.RemoveAt(i);
                }
            }

            // 第二步: 按各标记声明的数量补齐差额或移除超额单元，保持列表与标记一致
            foreach (var label in tags)
            {
                var current = unitCountPerTag.GetValueOrDefault(label.SelfObj);
                while (current < label.ComponentNumber)
                {
                    var unit = new BinderInfo(assistant, label);
                    unit.FieldName = ComputeUniqueFieldName(assistant, unit);
                    assistant.Units.Add(unit);
                    current++;
                }

                while (current > label.ComponentNumber && RemoveLastUnitOf(assistant, label))
                {
                    current--;
                }
            }

            ValidateBindings(assistant);
        }

        /// <summary>校验生成配置与所有绑定单元，错误明细写入 Console 并刷新 HasError。</summary>
        internal static bool ValidateBindings(BinderAssistant assistant)
        {
            var errors = new List<string>();

            // 增量模式下目标文件已存在时，命名空间与基类由开发者脚本自行声明，跳过校验
            var scaffoldNeeded = assistant.IsPartialMode || !File.Exists(ControllerScriptPath(assistant));
            if (scaffoldNeeded)
            {
                if (!BinderCodeGenerator.IsValidNamespace(assistant.TargetNamespace))
                {
                    errors.Add($"命名空间 \"{assistant.TargetNamespace}\" 不是合法的 C# 命名空间");
                }

                if (string.IsNullOrEmpty(assistant.BaseType))
                {
                    errors.Add("基类不能为空");
                }
                else if (assistant.BaseType.Contains('`'))
                {
                    errors.Add("基类包含泛型元数后缀（`），请从「基类」下拉重新选择");
                }
                else if (BinderCodeGenerator.HasGenericPlaceholder(assistant.BaseType))
                {
                    var arguments = (assistant.EffectiveBaseTypeArguments ?? "").Trim();
                    if (arguments.Length == 0)
                    {
                        errors.Add($"泛型基类 \"{assistant.BaseType}\" 需填写具体类型参数" +
                                   "（Context 类型需继承 AbstractContext<T>，如 Game.HUDContext）");
                    }
                    else if (assistant.IsAesirGenericUiBase)
                    {
                        var contextType = ResolveTypeByFullName(arguments);
                        if (contextType == null)
                        {
                            errors.Add($"未找到 Context 类型 \"{arguments}\"");
                        }
                        else if (!DerivesFromAbstractContext(contextType))
                        {
                            errors.Add($"\"{arguments}\" 不是 AbstractContext 派生类");
                        }
                    }
                    else
                    {
                        var arity = BinderCodeGenerator.GetGenericPlaceholderArity(assistant.BaseType);
                        var argumentCount = arguments.Split(',').Length;
                        if (argumentCount != arity)
                        {
                            errors.Add($"泛型基类需要 {arity} 个类型参数，当前「泛型参数」填写了 {argumentCount} 个");
                        }
                    }
                }
            }

            if (!BinderCodeGenerator.IsValidIdentifier(assistant.ScriptName))
            {
                errors.Add($"脚本名 \"{assistant.ScriptName}\" 不是合法的 C# 标识符");
            }

            if (assistant.IsPartialMode)
            {
                if (string.IsNullOrEmpty(assistant.PartialSuffix))
                {
                    errors.Add("「生成文件后缀」不能为空");
                }
                else if (assistant.PartialSuffix == ".cs")
                {
                    errors.Add("「生成文件后缀」不能是 .cs（与手写 partial 文件冲突）");
                }
            }

            if (string.IsNullOrEmpty(assistant.FolderPath) || !assistant.FolderPath.StartsWith("Assets"))
            {
                errors.Add($"目标文件夹 \"{assistant.FolderPath}\" 必须位于 Assets/ 之下");
            }

            if (assistant.Units.Count == 0)
            {
                errors.Add("绑定单元列表为空，请先在子物体上挂 BinderTag 后点击「构建绑定单元」");
            }

            foreach (var unit in assistant.Units)
            {
                var displayName = unit.LabelObj ? unit.LabelObj.name : "<已丢失物体>";
                if (!unit.LabelObj)
                {
                    errors.Add($"[{displayName}] 绑定物体已丢失，请重新「构建绑定单元」");
                    continue;
                }

                if (!unit.LabelObj.TryGetComponent<BinderTag>(out _))
                {
                    errors.Add($"[{displayName}] 缺少 BinderTag 标记，请重新「构建绑定单元」");
                    continue;
                }

                // 空字符串表示绑定自身（标记与 Assistant 在同一物体上），是合法配置
                if (unit.HierarchyPath == null)
                {
                    errors.Add($"[{displayName}] 无法解析相对路径，请重新「构建绑定单元」");
                }

                if (!BinderCodeGenerator.IsValidIdentifier(unit.FieldName))
                {
                    errors.Add($"[{displayName}] 字段名 \"{unit.FieldName}\" 不是合法的 C# 标识符");
                }
            }

            if (BinderCodeGenerator.TryFindDuplicateFieldName(ToBindUnits(assistant), out var duplicate))
            {
                errors.Add($"字段名 \"{duplicate}\" 重复，请修改绑定单元的字段名");
            }

            assistant.LastValidationErrors = errors;
            assistant.HasError = errors.Count > 0;
            if (assistant.HasError)
            {
                foreach (var error in errors)
                {
                    AesirModulesDebug.LogWarning(AesirModulesDebug.ObjectBinderTag,
                        $"{assistant.name}: {error}");
                }
            }

            return !assistant.HasError;
        }

        /// <summary>校验按钮入口。</summary>
        internal static void CheckBindings(BinderAssistant assistant) => ValidateBindings(assistant);

        /// <summary>生成脚本按钮入口。</summary>
        internal static void GenerateCode(BinderAssistant assistant)
        {
            if (!ValidateBindings(assistant))
            {
                AesirModulesDebug.LogError(AesirModulesDebug.ObjectBinderTag,
                    $"{assistant.name}: 存在校验错误，已取消生成脚本");
                return;
            }

            try
            {
                EnsureFolderExists(assistant.FolderPath);
                BinderEditorSettings.Settings.SetLastNamespace(assistant.TargetNamespace);
                var config = BuildCodeGenConfig(assistant);

                if (assistant.IsPartialMode)
                {
                    WritePartialScripts(assistant, config);
                }
                else
                {
                    WriteIncrementalScript(assistant, config);
                }

                // 暂存目标物体与脚本类型，编译完成后由 BinderEditorCallbacks 自动挂载并绑定
                EditorPrefs.SetInt(BinderEditorCallbacks.PendingBindInstanceIdKey,
                    assistant.gameObject.GetInstanceID());
                EditorPrefs.SetString(BinderEditorCallbacks.PendingBindTypeKey,
                    ResolvePendingBindTypeName(assistant));

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                AesirModulesDebug.LogError(AesirModulesDebug.ObjectBinderTag, $"生成脚本失败: {ex.Message}");
            }
        }

        /// <summary>partial 分部类模式: generated 脚本整体覆盖，controller 脚本仅首次生成。</summary>
        static void WritePartialScripts(BinderAssistant assistant, BinderCodeGenerator.CodeGenConfig config)
        {
            var generatedPath = GeneratedScriptPath(assistant);
            var controllerPath = ControllerScriptPath(assistant);

            File.WriteAllText(generatedPath, BinderCodeGenerator.BuildGeneratedScript(config),
                new UTF8Encoding(false));

            var controllerCreated = false;
            if (!File.Exists(controllerPath))
            {
                File.WriteAllText(controllerPath, BinderCodeGenerator.BuildControllerScript(config),
                    new UTF8Encoding(false));
                controllerCreated = true;
            }

            AssetDatabase.ImportAsset(generatedPath);
            AssetDatabase.ImportAsset(controllerPath);
            AesirModulesDebug.Log(assistant, AesirModulesDebug.ObjectBinderTag,
                controllerCreated
                    ? $"成功生成脚本: {generatedPath}（含首次生成的 {controllerPath}）"
                    : $"成功生成脚本: {generatedPath}");
        }

        /// <summary>同一脚本增量模式: 目标文件不存在时创建脚手架，存在时仅替换 region 内容。</summary>
        static void WriteIncrementalScript(BinderAssistant assistant,
            BinderCodeGenerator.CodeGenConfig config)
        {
            var scriptPath = GeneratedScriptPath(assistant);

            if (!File.Exists(scriptPath))
            {
                File.WriteAllText(scriptPath, BinderCodeGenerator.BuildIncrementalScaffold(config),
                    new UTF8Encoding(false));
                AesirModulesDebug.Log(assistant, AesirModulesDebug.ObjectBinderTag,
                    $"已创建同一脚本增量模式脚手架: {scriptPath}");
            }
            else
            {
                var content = File.ReadAllText(scriptPath);
                if (!BinderCodeGenerator.TryReplaceRegion(content,
                        BinderCodeGenerator.BuildRegionBlock(config), out var updated))
                {
                    AesirModulesDebug.LogError(AesirModulesDebug.ObjectBinderTag,
                        $"{assistant.name}: 未在 {scriptPath} 中找到「{BinderCodeGenerator.BindFieldRegionName}」region，" +
                        $"请在类体内添加 {BinderCodeGenerator.RegionStartMarker} … {BinderCodeGenerator.RegionEndMarker} 后重试");
                    return;
                }

                File.WriteAllText(scriptPath, updated, new UTF8Encoding(false));
                AesirModulesDebug.Log(assistant, AesirModulesDebug.ObjectBinderTag,
                    $"已增量更新绑定 region: {scriptPath}");
            }

            AssetDatabase.ImportAsset(scriptPath);
        }

        /// <summary>为新增绑定单元生成唯一的默认字段名，重名时追加序号。</summary>
        static string ComputeUniqueFieldName(BinderAssistant assistant, BinderInfo unit)
        {
            var baseName = unit.FieldName;
            if (!IsFieldNameTaken(assistant, baseName, unit))
            {
                return baseName;
            }

            var suffix = 2;
            while (IsFieldNameTaken(assistant, baseName + suffix, unit))
            {
                suffix++;
            }

            return baseName + suffix;
        }

        static bool IsFieldNameTaken(BinderAssistant assistant, string fieldName, BinderInfo exclude) =>
            assistant.Units.Any(unit => unit != exclude && unit.FieldName == fieldName);

        static bool RemoveLastUnitOf(BinderAssistant assistant, BinderTag label)
        {
            for (var i = assistant.Units.Count - 1; i >= 0; i--)
            {
                if (assistant.Units[i].LabelObj != label.SelfObj)
                {
                    continue;
                }

                assistant.Units.RemoveAt(i);
                return true;
            }

            return false;
        }

        static BinderCodeGenerator.CodeGenConfig BuildCodeGenConfig(BinderAssistant assistant) =>
            new BinderCodeGenerator.CodeGenConfig(assistant.TargetNamespace, assistant.ScriptName,
                string.IsNullOrEmpty(assistant.BaseType)
                    ? typeof(MonoBehaviour).FullName
                    : assistant.BaseType, assistant.EffectiveBaseTypeArguments, assistant.PartialSuffix,
                assistant.name, assistant.CustomNamespaces, ToBindUnits(assistant));

        static List<BinderCodeGenerator.BindUnit> ToBindUnits(BinderAssistant assistant) =>
            assistant.Units.Select(unit =>
                    new BinderCodeGenerator.BindUnit(unit.ComponentFullName, unit.FieldName,
                        unit.HierarchyPath))
                .ToList();

        /// <summary>
        /// 计算自动挂载用的类型全名：增量模式下目标文件已存在时，从文件实际声明的命名空间解析——
        /// UI 的 TargetNamespace 可能落后于开发者事后对 namespace 的修改，直接拼 UI 值会导致类型解析失败。
        /// </summary>
        internal static string ResolvePendingBindTypeName(BinderAssistant assistant)
        {
            if (!assistant.IsPartialMode && File.Exists(ControllerScriptPath(assistant)))
            {
                var fileNamespace = ExtractNamespaceFromFile(ControllerScriptPath(assistant));
                if (!string.IsNullOrEmpty(fileNamespace))
                {
                    return fileNamespace + "." + assistant.ScriptName;
                }
            }

            return assistant.TargetNamespace + "." + assistant.ScriptName;
        }

        /// <summary>从源码文件提取首个命名空间声明（兼容 file-scoped 与块式两种写法）。</summary>
        static string ExtractNamespaceFromFile(string path)
        {
            foreach (var line in File.ReadLines(path))
            {
                var trimmed = line.TrimStart();
                if (!trimmed.StartsWith("namespace ", StringComparison.Ordinal))
                {
                    continue;
                }

                var declaration = trimmed.Substring("namespace ".Length).TrimEnd();
                var end = declaration.IndexOfAny(new[] { '{', ';' });
                if (end >= 0)
                {
                    declaration = declaration.Substring(0, end);
                }

                declaration = declaration.Trim();
                if (declaration.Length > 0)
                {
                    return declaration;
                }
            }

            return null;
        }

        /// <summary>在所有已加载的非动态程序集中按完整名称解析类型。</summary>
        internal static Type ResolveGeneratedType(string typeFullName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                {
                    continue;
                }

                var type = assembly.GetType(typeFullName, false);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }

        /// <summary>判断类型（沿基类链）是否派生自开放泛型 AbstractContext{T}。</summary>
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

        /// <summary>在所有已加载的非动态程序集中按完整名称解析类型（Context 类型校验用）。</summary>
        static Type ResolveTypeByFullName(string typeFullName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                {
                    continue;
                }

                var type = assembly.GetType(typeFullName, false);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }

        /// <summary>确保目标文件夹存在（自 Assets 起逐级创建）。</summary>
        static void EnsureFolderExists(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            var parts = folderPath.Split('/');
            if (parts.Length == 0 || parts[0] != "Assets")
            {
                throw new InvalidOperationException($"目标文件夹必须位于 Assets/ 之下: {folderPath}");
            }

            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}

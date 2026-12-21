using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed partial class Loader
    {
        internal sealed class OptimizeControllerNameDedupPatch : Patch<OptimizeControllerNameDedupPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            private static MethodInfo? Resolve(string methodName, string parameterTypeName) =>
                ReflectionUtils.FindType("VF.Service.MakeControllerNamesUniqueService")?
                    .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(method => method.Name == methodName
                                              && method.GetParameters().Length == 1
                                              && method.GetParameters()[0].ParameterType.Name == parameterTypeName);

            /// <summary>
            ///     Replaces the O(n^2) List.Contains uniqueness checks used by MakeControllerNamesUniqueService with an
            ///     incrementally maintained hash set. Both methods only append to the list they pass to MakeUnique.
            /// </summary>
            private static class NameDedupOptimizer
            {
                private static readonly ConditionalWeakTable<List<string>, NameSet> Caches = new();

                internal static string MakeUnique(string name, IEnumerable<string> existing, int? maxLength = null)
                {
                    if (existing is List<string> list)
                    {
                        var state = Caches.GetValue(list, static _ => new NameSet());
                        if (state.SyncedCount > list.Count
                            || (state.SyncedCount > 0
                                && !string.Equals(
                                    list[state.SyncedCount - 1], state.LastSyncedName, StringComparison.Ordinal)))
                        {
                            state.Names.Clear();
                            state.SyncedCount = 0;
                            state.LastSyncedName = null;
                        }
                        for (var i = state.SyncedCount; i < list.Count; i++)
                        {
                            state.Names.Add(list[i]);
                            state.LastSyncedName = list[i];
                        }
                        state.SyncedCount = list.Count;
                        return MakeUniqueCore(name, state.Names.Contains, maxLength);
                    }

                    var names = existing as ISet<string> ?? existing.ToHashSet();
                    return MakeUniqueCore(name, names.Contains, maxLength);
                }

                internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
                {
                    var replacement = ReflectionUtils.FindMethod(typeof(NameDedupOptimizer), nameof(MakeUnique));

                    foreach (var code in instructions)
                    {
                        if (replacement != null
                            && code.opcode == OpCodes.Call
                            && code.operand is MethodInfo method
                            && IsExpectedMakeUnique(method))
                        {
                            code.operand = replacement;
                        }
                        yield return code;
                    }
                }

                private static bool IsExpectedMakeUnique(MethodInfo method)
                {
                    if (method.Name != "MakeUnique"
                        || method.DeclaringType?.FullName != "VF.Utils.StringExtensions"
                        || method.ReturnType != typeof(string))
                        return false;
                    var parameters = method.GetParameters();
                    return parameters.Length == 3
                           && parameters[0].ParameterType == typeof(string)
                           && parameters[1].ParameterType == typeof(IEnumerable<string>)
                           && parameters[2].ParameterType == typeof(int?);
                }

                private static string MakeUniqueCore(string name, Func<string, bool> isUsed, int? maxLength)
                {
                    if (maxLength < 1) throw new ArgumentOutOfRangeException(nameof(maxLength));
                    name ??= "";
                    for (var i = 0; ; i++)
                    {
                        var suffix = i == 0 ? "" : "_" + (i + 1);
                        var remaining = (maxLength ?? int.MaxValue) - suffix.Length;
                        if (remaining < 0) throw new InvalidOperationException("The maximum length is too short for the suffix.");
                        var candidate = name.Substring(0, Math.Min(name.Length, remaining)) + suffix;
                        if (!isUsed(candidate)) return candidate;
                    }
                }

                private sealed class NameSet
                {
                    internal readonly HashSet<string> Names = new();
                    internal int SyncedCount;
                    internal string? LastSyncedName;
                }
            }

            [UsedImplicitly]
            private sealed class LayerNameDedup : PatchMethod<LayerNameDedup>
            {
                public override MethodInfo? TargetMethod => Resolve("MakeLayerNamesUnique", "VFController");

                private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                    NameDedupOptimizer.Transpiler(instructions);
            }

            [UsedImplicitly]
            private sealed class StateNameDedup : PatchMethod<StateNameDedup>
            {
                public override MethodInfo? TargetMethod => Resolve("MakeStateNamesUnique", "VFStateMachine");

                private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                    NameDedupOptimizer.Transpiler(instructions);
            }
        }

        internal sealed class DisableAnimationBindingReportPatch : Patch<DisableAnimationBindingReportPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class AnimationSources : PatchMethod<AnimationSources>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "AddAnimationSources");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

            [UsedImplicitly]
            private sealed class BindingChanges : PatchMethod<BindingChanges>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "AddChange");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

            [UsedImplicitly]
            private sealed class ReportWrite : PatchMethod<ReportWrite>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "WriteTo");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

            [UsedImplicitly]
            private sealed class BindingStateChanges : PatchMethod<BindingStateChanges>
            {
                public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                    ReflectionUtils.FindType("VF.Service.AvatarBindingStateService"), "get_RecordChanges");

                private static bool Prefix(ref bool __result)
                {
                    __result = false;
                    return false;
                }
            }
        }

        internal sealed class OptimizeProgressUpdatesPatch : Patch<OptimizeProgressUpdatesPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeProgressUpdates);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class ThrottleProgressWindowUpdates : PatchMethod<ThrottleProgressWindowUpdates>
            {
                public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                    ReflectionUtils.FindType("VF.VRCFProgressWindow"), "Progress");

                private static bool Prefix(object __instance, float current)
                {
                    return !ProgressThrottle.ShouldSkip(__instance, current);
                }
            }
        }

        internal sealed class OptimizeGetComponentPatch : Patch<OptimizeGetComponentPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeGetComponent);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class GetComponent : PatchMethod<GetComponent>
            {
                private static readonly Type? VFGameObjectType = ReflectionUtils.FindType("VF.Utils.VFGameObject");
                private static readonly FieldInfo? GameObjectField = VFGameObjectType?.GetField(
                    "_gameObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                public override MethodInfo? TargetMethod
                {
                    get
                    {
                        var type = ReflectionUtils.FindType("VF.Utils.VFGameObject");
                        if (type == null) return null;
                        foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                                                BindingFlags.NonPublic))
                        {
                            if (method.Name != "GetComponent" || method.IsGenericMethod) continue;
                            var parameters = method.GetParameters();
                            if (parameters.Length == 1 && parameters[0].ParameterType == typeof(Type))
                                return method;
                        }
                        return null;
                    }
                }

                private static bool Prefix(object __instance, Type t, ref UnityEngine.Component? __result)
                {
                    try
                    {
                        if (t == null || GameObjectField == null) return true;
                        if (GameObjectField.GetValue(__instance) is not UnityEngine.GameObject gameObject
                            || gameObject == null)
                            return true;

                        var component = gameObject.GetComponent(t);
                        if (component == null)
                        {
                            __result = null;
                            return false;
                        }
                        if (!t.IsInstanceOfType(component)
                            || component is not UnityEngine.Object unityComponent
                            || unityComponent == null)
                            return true;
                        __result = component;
                        return false;
                    }
                    catch
                    {
                        return true;
                    }
                }
            }
        }

        internal sealed class OptimizeShaderPropertyCachePatch : Patch<OptimizeShaderPropertyCachePatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeShaderPropertyCache);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class OnPostprocessAllAssets : PatchMethod<OnPostprocessAllAssets>
            {
                private static readonly Type? ShaderExtensionsType =
                    ReflectionUtils.FindType("VF.Utils.ShaderExtensions");

                private static readonly Type? PostprocessorType = ShaderExtensionsType?.GetNestedType(
                    "ShaderAssetPostprocessor", BindingFlags.Public | BindingFlags.NonPublic);

                private static readonly FieldInfo? CacheField = ShaderExtensionsType?.GetField(
                    "ShaderProperties", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                public override MethodInfo? TargetMethod => PostprocessorType?.GetMethod(
                    "OnPostprocessAllAssets", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                private static bool Prefix(
                    string[] importedAssets,
                    string[] deletedAssets,
                    string[] movedAssets,
                    string[] movedFromAssetPaths)
                {
                    if (!HasShaderChange(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths))
                        return false;
                    try
                    {
                        if (CacheField?.GetValue(null) is System.Collections.IDictionary cache)
                        {
                            cache.Clear();
                            return false;
                        }
                    }
                    catch
                    {
                        // Fall back to VRCFury's clearing behavior below.
                    }
                    return true;
                }

                private static bool HasShaderChange(params string[][] pathGroups)
                {
                    foreach (var paths in pathGroups)
                    {
                        if (paths == null) continue;
                        foreach (var path in paths)
                        {
                            if (string.IsNullOrEmpty(path)) continue;
                            var extension = System.IO.Path.GetExtension(path);
                            if (string.IsNullOrEmpty(extension)) continue;
                            switch (extension.ToLowerInvariant())
                            {
                                case ".shader":
                                case ".cginc":
                                case ".hlsl":
                                case ".hlslinc":
                                case ".shadergraph":
                                case ".shadersubgraph":
                                case ".compute":
                                    return true;
                            }
                        }
                    }
                    return false;
                }
            }
        }

        internal sealed class OptimizePreSaveVerifierPatch : Patch<OptimizePreSaveVerifierPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizePreSaveVerifier);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class OnWillSaveAssets : PatchMethod<OnWillSaveAssets>
            {
                private const string TempPrefix = "Packages/com.vrcfury.temp/";

                public override MethodInfo? TargetMethod => ReflectionUtils.FindType("VF.PreSaveVerifier")?.GetMethod(
                    "OnWillSaveAssets",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                private static void Prefix(ref string[] paths)
                {
                    if (paths == null || paths.Length == 0) return;
                    var filtered = new List<string>(paths.Length);
                    foreach (var path in paths)
                    {
                        if (!IsTempBuildPath(path)) filtered.Add(path);
                    }
                    if (filtered.Count != paths.Length) paths = filtered.ToArray();
                }

                private static bool IsTempBuildPath(string? path)
                {
                    if (string.IsNullOrEmpty(path)) return false;
                    var normalized = path!.Replace('\\', '/');
                    return normalized.StartsWith(TempPrefix, StringComparison.OrdinalIgnoreCase)
                           || normalized.Equals(TempPrefix.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
                }
            }
        }
    }
}

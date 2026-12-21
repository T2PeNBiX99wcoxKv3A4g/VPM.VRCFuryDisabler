using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    internal partial class VRCFuryBuilderPatch
    {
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

        /// <summary>Throttles progress UI updates so a build with thousands of actions does not repaint for each one.</summary>
        private static class ProgressThrottle
        {
            private static readonly long IntervalTicks = Math.Max(1, Stopwatch.Frequency / 20);
            private static readonly object RewriteOwner = new();

            private static object? _owner;
            private static long _lastTicks;

            internal static object RewriteProgressOwner => RewriteOwner;

            internal static bool ShouldSkip(object owner, float current)
            {
                var now = Stopwatch.GetTimestamp();
                if (!ReferenceEquals(owner, _owner))
                {
                    _owner = owner;
                    _lastTicks = now - IntervalTicks;
                }
                if (float.IsNaN(current) || float.IsInfinity(current) || current <= 0f || current >= 1f)
                {
                    _lastTicks = now;
                    return false;
                }
                if (now - _lastTicks < IntervalTicks) return true;
                _lastTicks = now;
                return false;
            }
        }

        [UsedImplicitly]
        private class OptimizeLayerNameDedup : PatchMethod<OptimizeLayerNameDedup>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

            public override MethodInfo? TargetMethod => Resolve("MakeLayerNamesUnique", "VFController");

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                NameDedupOptimizer.Transpiler(instructions);

            private static MethodInfo? Resolve(string methodName, string parameterTypeName) =>
                ReflectionUtils.FindType("VF.Service.MakeControllerNamesUniqueService")?
                    .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(method => method.Name == methodName
                                              && method.GetParameters().Length == 1
                                              && method.GetParameters()[0].ParameterType.Name == parameterTypeName);
        }

        [UsedImplicitly]
        private class OptimizeStateNameDedup : PatchMethod<OptimizeStateNameDedup>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

            public override MethodInfo? TargetMethod => Resolve("MakeStateNamesUnique", "VFStateMachine");

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                NameDedupOptimizer.Transpiler(instructions);

            private static MethodInfo? Resolve(string methodName, string parameterTypeName) =>
                ReflectionUtils.FindType("VF.Service.MakeControllerNamesUniqueService")?
                    .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(method => method.Name == methodName
                                              && method.GetParameters().Length == 1
                                              && method.GetParameters()[0].ParameterType.Name == parameterTypeName);
        }

        [UsedImplicitly]
        private class SkipAnimationBindingSources : PatchMethod<SkipAnimationBindingSources>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

            public override MethodInfo? TargetMethod =>
                SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "AddAnimationSources");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAnimationBindingChanges : PatchMethod<SkipAnimationBindingChanges>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

            public override MethodInfo? TargetMethod =>
                SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "AddChange");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAnimationBindingReportWrite : PatchMethod<SkipAnimationBindingReportWrite>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

            public override MethodInfo? TargetMethod =>
                SkipTarget.Resolve("VF.Service.AnimationBindingReportService", "WriteTo");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipBindingStateChangeRecording : PatchMethod<SkipBindingStateChangeRecording>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.AvatarBindingStateService"), "get_RecordChanges");

            private static bool Prefix(ref bool __result)
            {
                __result = false;
                return false;
            }
        }

        [UsedImplicitly]
        private class ThrottleProgressWindowUpdates : PatchMethod<ThrottleProgressWindowUpdates>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeProgressUpdates);

            public override MethodInfo? TargetMethod => ProgressMethod;

            private static bool Prefix(object __instance, float current)
            {
                return !ProgressThrottle.ShouldSkip(__instance, current);
            }
        }

        private static class ComponentLookupOptimizer
        {
            private static readonly Type? VFGameObjectType = ReflectionUtils.FindType("VF.Utils.VFGameObject");
            private static readonly FieldInfo? GameObjectField = VFGameObjectType?.GetField(
                "_gameObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            internal static bool TryGetComponent(object wrapper, Type componentType, out UnityEngine.Component? result)
            {
                result = null;
                if (componentType == null || GameObjectField == null) return false;
                if (GameObjectField.GetValue(wrapper) is not UnityEngine.GameObject gameObject || gameObject == null)
                    return false;

                var component = gameObject.GetComponent(componentType);
                if (component == null)
                {
                    return true;
                }
                if (!componentType.IsInstanceOfType(component)
                    || component is not UnityEngine.Object unityComponent
                    || unityComponent == null)
                {
                    return false;
                }
                result = component;
                return true;
            }
        }

        [UsedImplicitly]
        private class OptimizeGetComponent : PatchMethod<OptimizeGetComponent>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeGetComponent);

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
                    if (!ComponentLookupOptimizer.TryGetComponent(__instance, t, out var result)) return true;
                    __result = result;
                    return false;
                }
                catch
                {
                    return true;
                }
            }
        }

        private static class ShaderPropertyCacheOptimizer
        {
            private static readonly Type? ShaderExtensionsType =
                ReflectionUtils.FindType("VF.Utils.ShaderExtensions");

            internal static readonly Type? PostprocessorType = ShaderExtensionsType?.GetNestedType(
                "ShaderAssetPostprocessor", BindingFlags.Public | BindingFlags.NonPublic);

            private static readonly FieldInfo? CacheField = ShaderExtensionsType?.GetField(
                "ShaderProperties", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

            internal static bool HasShaderChange(params string[][] pathGroups)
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

            internal static bool ClearCache()
            {
                if (CacheField == null) return false;
                if (CacheField.GetValue(null) is not System.Collections.IDictionary cache) return false;
                cache.Clear();
                return true;
            }
        }

        [UsedImplicitly]
        private class OptimizeShaderPropertyCache : PatchMethod<OptimizeShaderPropertyCache>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeShaderPropertyCache);

            public override MethodInfo? TargetMethod => ShaderPropertyCacheOptimizer.PostprocessorType?.GetMethod(
                "OnPostprocessAllAssets",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

            private static bool Prefix(
                string[] importedAssets,
                string[] deletedAssets,
                string[] movedAssets,
                string[] movedFromAssetPaths)
            {
                if (!ShaderPropertyCacheOptimizer.HasShaderChange(
                        importedAssets, deletedAssets, movedAssets, movedFromAssetPaths))
                    return false;
                try
                {
                    if (ShaderPropertyCacheOptimizer.ClearCache()) return false;
                }
                catch
                {
                    // Fall back to VRCFury's clearing behavior below.
                }
                return true;
            }
        }

        private static class PreSavePathOptimizer
        {
            private const string TempPrefix = "Packages/com.vrcfury.temp/";

            internal static bool IsTempBuildPath(string? path)
            {
                if (string.IsNullOrEmpty(path)) return false;
                var normalized = path!.Replace('\\', '/');
                return normalized.StartsWith(TempPrefix, StringComparison.OrdinalIgnoreCase)
                       || normalized.Equals(TempPrefix.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
            }
        }

        [UsedImplicitly]
        private class OptimizePreSaveVerifier : PatchMethod<OptimizePreSaveVerifier>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizePreSaveVerifier);

            public override MethodInfo? TargetMethod => ReflectionUtils.FindType("VF.PreSaveVerifier")?.GetMethod(
                "OnWillSaveAssets",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

            private static void Prefix(ref string[] paths)
            {
                if (paths == null || paths.Length == 0) return;
                var filtered = new List<string>(paths.Length);
                foreach (var path in paths)
                {
                    if (!PreSavePathOptimizer.IsTempBuildPath(path)) filtered.Add(path);
                }
                if (filtered.Count != paths.Length) paths = filtered.ToArray();
            }
        }
    }
}

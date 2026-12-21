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
    }
}

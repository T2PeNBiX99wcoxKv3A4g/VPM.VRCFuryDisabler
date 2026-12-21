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
    /// <summary>
    ///     Patches <c>MakeControllerNamesUniqueService</c>. The disable switch and the deduplication optimization are
    ///     separate patch methods inside the same patch class.
    /// </summary>
    internal sealed class MakeControllerNamesUniqueServicePatch : Patch<MakeControllerNamesUniqueServicePatch>
    {
        private static readonly Type? TargetType =
            ReflectionUtils.FindType("VF.Service.MakeControllerNamesUniqueService");

        private static readonly MethodInfo? ApplyMethod =
            ReflectionUtils.FindMethod(TargetType, "Apply");

        private static readonly MethodInfo? LayerNameDedupMethod =
            Resolve("MakeLayerNamesUnique", "VFController");

        private static readonly MethodInfo? StateNameDedupMethod =
            Resolve("MakeStateNamesUnique", "VFStateMachine");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUniqueControllerNames)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        private static MethodInfo? Resolve(string methodName, string parameterTypeName) =>
            TargetType?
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

            [UsedImplicitly]
            internal static string MakeUnique(string? name, IEnumerable<string> existing, int? maxLength = null)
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

            private static string MakeUniqueCore(string? name, Func<string, bool> isUsed, int? maxLength)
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
        private sealed class SkipUniqueControllerNames : PatchMethod<SkipUniqueControllerNames>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUniqueControllerNames);

            public override MethodInfo? TargetMethod => ApplyMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class OptimizeLayerNameDedup : PatchMethod<OptimizeLayerNameDedup>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

            public override MethodInfo? TargetMethod => LayerNameDedupMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                NameDedupOptimizer.Transpiler(instructions);
        }

        [UsedImplicitly]
        private sealed class OptimizeStateNameDedup : PatchMethod<OptimizeStateNameDedup>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeControllerNameDedup);

            public override MethodInfo? TargetMethod => StateNameDedupMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                NameDedupOptimizer.Transpiler(instructions);
        }
    }
}
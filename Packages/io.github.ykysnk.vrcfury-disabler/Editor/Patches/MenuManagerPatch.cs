using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>MenuManager</c> menu folder parsing and path splitting.
    /// </summary>
    internal sealed class MenuManagerPatch : Patch<MenuManagerPatch>
    {
        private static readonly Type? TargetType =
            ReflectionUtils.FindType("VF.Utils.MenuManager");

        private static readonly MethodInfo? GetSubmenuMethod = FindGetSubmenuMethod();
        private static readonly MethodInfo? SplitPathMethod =
            ReflectionUtils.FindMethod(TargetType, "SplitPath");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuDupFolder)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeMenuPathSplit);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        private static MethodInfo? FindGetSubmenuMethod()
        {
            if (TargetType == null) return null;
            foreach (var method in TargetType.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                                          BindingFlags.NonPublic))
            {
                if (method.Name != "GetSubmenu") continue;
                var parameters = method.GetParameters();
                if (parameters.Length == 2 && parameters[0].ParameterType == typeof(IList<string>))
                    return method;
            }
            return null;
        }

        [UsedImplicitly]
        private sealed class GetSubmenu : PatchMethod<GetSubmenu>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuDupFolder);

            public override MethodInfo? TargetMethod => GetSubmenuMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var replacement = ReflectionUtils.FindMethod(typeof(MenuDupFix), nameof(MenuDupFix.FindDupIndex));
                foreach (var code in instructions)
                {
                    if (replacement != null
                        && (code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                        && code.operand is MethodInfo method
                        && method.DeclaringType == typeof(string)
                        && method.Name == nameof(string.IndexOf)
                        && method.ReturnType == typeof(int)
                        && !method.IsStatic)
                    {
                        var parameters = method.GetParameters();
                        if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                        {
                            code.opcode = OpCodes.Call;
                            code.operand = replacement;
                        }
                    }
                    yield return code;
                }
            }

            private static class MenuDupFix
            {
                [UsedImplicitly]
                internal static int FindDupIndex(string? folderName, string? marker)
                {
                    if (folderName == null || folderName.Length == 0 || marker != ".dup.") return -1;
                    var dupIndex = folderName.IndexOf(marker, StringComparison.Ordinal);
                    if (dupIndex < 0) return -1;
                    var suffix = folderName.Substring(dupIndex + marker.Length);
                    if (!int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var offset)
                        || offset < 0)
                        return -1;
                    return dupIndex;
                }
            }
        }

        [UsedImplicitly]
        private sealed class OptimizeSplitPath : PatchMethod<OptimizeSplitPath>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeMenuPathSplit);

            public override MethodInfo? TargetMethod => SplitPathMethod;

            [UsedImplicitly]
            private static bool Prefix(string? path, ref IList<string>? __result)
            {
                __result = SplitPathFast(path);
                return false;
            }

            internal static IList<string> SplitPathFast(string? path)
            {
                if (path == null || string.IsNullOrWhiteSpace(path)) return new string[] { };
                var result = new List<string>();
                var start = 0;
                for (var i = 0; i < path.Length; i++)
                {
                    if (path[i] != '/' || (i > 0 && path[i - 1] == '\\')) continue;
                    result.Add(Unescape(path.Substring(start, i - start)));
                    start = i + 1;
                }
                result.Add(Unescape(path.Substring(start)));
                return result.ToArray();
            }

            private static string Unescape(string value) =>
                value.IndexOf("\\/", StringComparison.Ordinal) >= 0
                    ? value.Replace("\\/", "/")
                    : value;
        }
    }
}

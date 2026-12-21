using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class FixMenuDupFolderPatch : Patch<FixMenuDupFolderPatch>
    {
        private static readonly MethodInfo? GetSubmenuMethod = FindGetSubmenuMethod();

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuDupFolder);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        private static MethodInfo? FindGetSubmenuMethod()
        {
            var type = ReflectionUtils.FindType("VF.Utils.MenuManager");
            if (type == null) return null;
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public |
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
    }
}
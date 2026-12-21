using System;
using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Optimizes generated asset filename sanitization.
    /// </summary>
    internal sealed class VRCFuryAssetDatabasePatch : Patch<VRCFuryAssetDatabasePatch>
    {
        private static readonly MethodInfo? MakeFilenameSafeMethod =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Utils.VRCFuryAssetDatabase"), "MakeFilenameSafe");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeAssetFilename);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class OptimizeMakeFilenameSafe : PatchMethod<OptimizeMakeFilenameSafe>
        {
            public override MethodInfo? TargetMethod => MakeFilenameSafeMethod;

            [UsedImplicitly]
            private static bool Prefix(string? str, int maxLen, ref string? __result)
            {
                if (str == null) return true;
                __result = MakeFilenameSafe(str, maxLen);
                return false;
            }

            private static string MakeFilenameSafe(string str, int maxLen)
            {
                if (maxLen < 4) maxLen = 4;

                var length = str.Length;
                var chars = new char[length];
                for (var i = 0; i < length; i++)
                {
                    var c = str[i];
                    chars[i] = (c >= 'a' && c <= 'z')
                               || (c >= 'A' && c <= 'Z')
                               || (c >= '0' && c <= '9')
                               || c == ' '
                               || c == '.'
                        ? c
                        : '_';
                }

                var start = 0;
                var end = length;
                if (end > maxLen)
                {
                    var startLength = (maxLen - 1) / 2;
                    var endLength = (maxLen - 1) - startLength;
                    var shortened = new char[startLength + 1 + endLength];
                    Array.Copy(chars, 0, shortened, 0, startLength);
                    shortened[startLength] = '_';
                    Array.Copy(chars, length - endLength, shortened, startLength + 1, endLength);
                    chars = shortened;
                    end = chars.Length;
                }

                while (start < end && (chars[start] == ' ' || chars[start] == '.')) start++;
                while (end > start && (chars[end - 1] == ' ' || chars[end - 1] == '.')) end--;

                if (start == end) return "Unknown";
                return new string(chars, start, end - start);
            }
        }
    }
}

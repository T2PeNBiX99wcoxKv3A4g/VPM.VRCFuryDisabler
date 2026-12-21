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
    internal sealed class OptimizePreSaveVerifierPatch : Patch<OptimizePreSaveVerifierPatch>
    {
        private static readonly MethodInfo? OnWillSaveAssetsMethod =
            ReflectionUtils.FindType("VF.PreSaveVerifier")?.GetMethod(
                "OnWillSaveAssets",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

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

            public override MethodInfo? TargetMethod => OnWillSaveAssetsMethod;

            [UsedImplicitly]
            private static void Prefix(ref string[]? paths)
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
                if (path == null || path.Length == 0) return false;
                var normalized = path.Replace('\\', '/');
                return normalized.StartsWith(TempPrefix, StringComparison.OrdinalIgnoreCase)
                       || normalized.Equals(TempPrefix.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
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
    internal sealed class OptimizeShaderPropertyCachePatch : Patch<OptimizeShaderPropertyCachePatch>
    {
        private static readonly Type? ShaderExtensionsType =
            ReflectionUtils.FindType("VF.Utils.ShaderExtensions");

        private static readonly Type? PostprocessorType = ShaderExtensionsType?.GetNestedType(
            "ShaderAssetPostprocessor", BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly FieldInfo? CacheField = ShaderExtensionsType?.GetField(
            "ShaderProperties", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly MethodInfo? OnPostprocessAllAssetsMethod = PostprocessorType?.GetMethod(
            "OnPostprocessAllAssets", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeShaderPropertyCache);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class OnPostprocessAllAssets : PatchMethod<OnPostprocessAllAssets>
        {
            public override MethodInfo? TargetMethod => OnPostprocessAllAssetsMethod;

            [UsedImplicitly]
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

            private static bool HasShaderChange(params string[]?[] pathGroups)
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
}
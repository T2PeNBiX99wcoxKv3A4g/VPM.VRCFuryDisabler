using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Optimizes renderer helper lookups.
    /// </summary>
    internal sealed class RendererExtensionsPatch : Patch<RendererExtensionsPatch>
    {
        private static readonly MethodInfo? GetBlendshapeNamesMethod =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Utils.RendererExtensions"), "GetBlendshapeNames");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeBlendshapeNames);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class OptimizeGetBlendshapeNames : PatchMethod<OptimizeGetBlendshapeNames>
        {
            public override MethodInfo? TargetMethod => GetBlendshapeNamesMethod;

            [UsedImplicitly]
            private static bool Prefix(Renderer? skin, ref ISet<string>? __result)
            {
                var mesh = GetAssignedMesh(skin);
                if (mesh == null)
                {
                    __result = new HashSet<string>();
                    return false;
                }

                var names = new HashSet<string>(mesh.blendShapeCount);
                for (var i = 0; i < mesh.blendShapeCount; i++)
                {
                    names.Add(mesh.GetBlendShapeName(i));
                }
                __result = names;
                return false;
            }

            private static Mesh? GetAssignedMesh(Renderer? renderer)
            {
                if (renderer is SkinnedMeshRenderer skin) return skin.sharedMesh;
                if (renderer is MeshRenderer && renderer.TryGetComponent<MeshFilter>(out var filter))
                    return filter.sharedMesh;
                return null;
            }
        }
    }
}

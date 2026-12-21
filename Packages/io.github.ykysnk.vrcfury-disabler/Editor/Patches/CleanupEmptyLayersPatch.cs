using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class CleanupEmptyLayersPatch : Patch<CleanupEmptyLayersPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.CleanupEmptyLayersService"), "Apply");

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdCleanupEmptyLayers);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipCleanupEmptyLayers : PatchMethod<SkipCleanupEmptyLayers>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
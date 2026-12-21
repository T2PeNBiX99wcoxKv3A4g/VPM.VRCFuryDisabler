using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class HideAnnoyingGizmosPatch : Patch<HideAnnoyingGizmosPatch>
    {
        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdHideAnnoyingGizmos);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipHideAnnoyingGizmosCollectExistingComponents : PatchMethod<SkipHideAnnoyingGizmosCollectExistingComponents>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.HideAnnoyingGizmosService"), "CollectExistingComponents");

            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipHideAnnoyingGizmosHideAddedComponents : PatchMethod<SkipHideAnnoyingGizmosHideAddedComponents>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.HideAnnoyingGizmosService"), "HideAddedComponents");

            private static bool Prefix() => false;
        }
    }
}

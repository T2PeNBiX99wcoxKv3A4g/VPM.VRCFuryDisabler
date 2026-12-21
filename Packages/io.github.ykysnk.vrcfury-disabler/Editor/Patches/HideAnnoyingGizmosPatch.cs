using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class HideAnnoyingGizmosPatch : Patch<HideAnnoyingGizmosPatch>
    {
        private static readonly System.Type? TargetType =
            ReflectionUtils.FindType("VF.Service.HideAnnoyingGizmosService");

        private static readonly MethodInfo? CollectExistingComponentsMethod =
            ReflectionUtils.FindMethod(TargetType, "CollectExistingComponents");

        private static readonly MethodInfo? HideAddedComponentsMethod =
            ReflectionUtils.FindMethod(TargetType, "HideAddedComponents");

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdHideAnnoyingGizmos);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipHideAnnoyingGizmosCollectExistingComponents : PatchMethod<SkipHideAnnoyingGizmosCollectExistingComponents>
        {
            public override MethodInfo? TargetMethod => CollectExistingComponentsMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipHideAnnoyingGizmosHideAddedComponents : PatchMethod<SkipHideAnnoyingGizmosHideAddedComponents>
        {
            public override MethodInfo? TargetMethod => HideAddedComponentsMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
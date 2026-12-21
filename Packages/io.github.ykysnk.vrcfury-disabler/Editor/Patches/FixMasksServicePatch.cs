using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>FixMasksService</c>. The two switches are separate patch methods inside the same patch class.
    /// </summary>
    internal sealed class FixMasksServicePatch : Patch<FixMasksServicePatch>
    {
        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipGestureFxLayerMove : PatchMethod<SkipGestureFxLayerMove>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove);

            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.Service.FixMasksService"), "FixGestureFxConflict");

            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipMaskBaseFix : PatchMethod<SkipMaskBaseFix>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.Service.FixMasksService"), "FixMasks");

            private static bool Prefix() => false;
        }
    }
}

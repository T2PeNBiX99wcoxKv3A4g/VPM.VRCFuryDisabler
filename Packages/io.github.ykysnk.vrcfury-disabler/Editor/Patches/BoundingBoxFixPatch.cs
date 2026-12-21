using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class BoundingBoxFixPatch : Patch<BoundingBoxFixPatch>
    {
        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdBoundingBoxFix);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipBoundingBoxFix : PatchMethod<SkipBoundingBoxFix>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.BoundingBoxFixService"), "Apply");

            private static bool Prefix() => false;
        }
    }
}

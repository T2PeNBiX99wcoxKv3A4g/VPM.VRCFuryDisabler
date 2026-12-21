using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class RemoveExtraDescriptorsPatch : Patch<RemoveExtraDescriptorsPatch>
    {
        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdRemoveExtraDescriptors);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipRemoveExtraDescriptors : PatchMethod<SkipRemoveExtraDescriptors>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.RemoveExtraDescriptorsService"), "Apply");

            private static bool Prefix() => false;
        }
    }
}

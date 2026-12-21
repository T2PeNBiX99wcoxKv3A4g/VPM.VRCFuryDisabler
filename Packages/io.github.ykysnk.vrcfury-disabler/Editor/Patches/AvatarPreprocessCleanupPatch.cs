using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class AvatarPreprocessCleanupPatch : Patch<AvatarPreprocessCleanupPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.CleanTmpDirService"), "Cleanup");

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAvatarPreprocessCleanup);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipAvatarPreprocessCleanup : PatchMethod<SkipAvatarPreprocessCleanup>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
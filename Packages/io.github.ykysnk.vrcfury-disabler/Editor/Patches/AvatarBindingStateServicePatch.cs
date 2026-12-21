using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>AvatarBindingStateService.RecordChanges</c> so the animation binding report stops recording
    ///     property changes.
    /// </summary>
    internal sealed class AvatarBindingStateServicePatch : Patch<AvatarBindingStateServicePatch>
    {
        private static readonly MethodInfo? RecordChangesGetter =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.AvatarBindingStateService"), "get_RecordChanges");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class SkipChangeRecording : PatchMethod<SkipChangeRecording>
        {
            public override MethodInfo? TargetMethod => RecordChangesGetter;

            [UsedImplicitly]
            private static bool Prefix(ref bool __result)
            {
                __result = false;
                return false;
            }
        }
    }
}
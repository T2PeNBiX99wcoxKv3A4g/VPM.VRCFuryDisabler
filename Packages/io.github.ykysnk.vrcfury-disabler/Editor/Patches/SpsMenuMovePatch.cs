using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class SpsMenuMovePatch : Patch<SpsMenuMovePatch>
    {
        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipSpsMenuMove : PatchMethod<SkipSpsMenuMove>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.SpsOptionsService"), "MoveMenus");

            private static bool Prefix() => false;
        }
    }
}

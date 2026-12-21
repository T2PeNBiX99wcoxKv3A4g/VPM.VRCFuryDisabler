using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class SuppressSdkWarningsPatch : Patch<SuppressSdkWarningsPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Hooks.VrcsdkFixes.AllowTooManyParametersHook"), "Prefix");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSuppressSdkWarnings);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class AllowTooManyParameters : PatchMethod<AllowTooManyParameters>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }
    }
}
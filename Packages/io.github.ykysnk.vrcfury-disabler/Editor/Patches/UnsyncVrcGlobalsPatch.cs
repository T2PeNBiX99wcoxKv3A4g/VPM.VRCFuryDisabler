using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class UnsyncVrcGlobalsPatch : Patch<UnsyncVrcGlobalsPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.RemoveVrcGlobalsFromExpressionParamsService"), "Apply");

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUnsyncVrcGlobals);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipUnsyncVrcGlobals : PatchMethod<SkipUnsyncVrcGlobals>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
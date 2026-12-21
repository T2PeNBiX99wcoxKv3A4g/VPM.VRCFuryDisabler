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
        private static readonly System.Type? TargetType =
            ReflectionUtils.FindType("VF.Service.FixMasksService");

        private static readonly MethodInfo? FixGestureFxConflictMethod =
            ReflectionUtils.FindMethod(TargetType, "FixGestureFxConflict");

        private static readonly MethodInfo? FixMasksMethod =
            ReflectionUtils.FindMethod(TargetType, "FixMasks");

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

            public override MethodInfo? TargetMethod => FixGestureFxConflictMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipMaskBaseFix : PatchMethod<SkipMaskBaseFix>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

            public override MethodInfo? TargetMethod => FixMasksMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
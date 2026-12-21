using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class DisableAnimationBindingReportPatch : Patch<DisableAnimationBindingReportPatch>
    {
        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class AnimationSources : PatchMethod<AnimationSources>
        {
            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.Service.AnimationBindingReportService"), "AddAnimationSources");

            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class BindingChanges : PatchMethod<BindingChanges>
        {
            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.Service.AnimationBindingReportService"), "AddChange");

            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class ReportWrite : PatchMethod<ReportWrite>
        {
            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.Service.AnimationBindingReportService"), "WriteTo");

            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class BindingStateChanges : PatchMethod<BindingStateChanges>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.AvatarBindingStateService"), "get_RecordChanges");

            private static bool Prefix(ref bool __result)
            {
                __result = false;
                return false;
            }
        }
    }
}

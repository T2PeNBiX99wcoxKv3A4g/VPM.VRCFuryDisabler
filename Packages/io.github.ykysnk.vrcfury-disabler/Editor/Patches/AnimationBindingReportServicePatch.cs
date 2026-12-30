using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>AnimationBindingReportService</c>'s animation-source collection and binding-change report.
    /// </summary>
    internal sealed class AnimationBindingReportServicePatch : Patch<AnimationBindingReportServicePatch>
    {
        private static readonly System.Type? TargetType =
            ReflectionUtils.FindType("VF.Service.AnimationBindingReportService");

        private static readonly MethodInfo? AnimationSourcesMethod =
            ReflectionUtils.FindMethod(TargetType, "CollectAnimationSources") ??
            ReflectionUtils.FindMethod(TargetType, "AddAnimationSources");

        private static readonly MethodInfo? AddChangeMethod =
            ReflectionUtils.FindMethod(TargetType, "AddChange");

        private static readonly MethodInfo? WriteToMethod =
            ReflectionUtils.FindMethod(TargetType, "WriteTo");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdDisableAnimationBindingReport);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipAnimationSources : PatchMethod<SkipAnimationSources>
        {
            public override MethodInfo? TargetMethod => AnimationSourcesMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipBindingChanges : PatchMethod<SkipBindingChanges>
        {
            public override MethodInfo? TargetMethod => AddChangeMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class SkipReportWrite : PatchMethod<SkipReportWrite>
        {
            public override MethodInfo? TargetMethod => WriteToMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
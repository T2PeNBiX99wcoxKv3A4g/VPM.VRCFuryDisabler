using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class PlaymodeSettingsPatch : Patch<PlaymodeSettingsPatch>
    {
        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdPlaymodeSettings);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipPlaymodeSettings : PatchMethod<SkipPlaymodeSettings>
        {
            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Hooks.UnityFixes.SetPlayModeSettingsHook"), "Init");

            private static bool Prefix() => false;
        }
    }
}

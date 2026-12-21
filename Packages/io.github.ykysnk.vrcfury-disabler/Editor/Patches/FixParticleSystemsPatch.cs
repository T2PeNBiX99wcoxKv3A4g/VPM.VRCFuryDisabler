using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class FixParticleSystemsPatch : Patch<FixParticleSystemsPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.ParticleSystemFixService"), "Apply");

        public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixParticleSystems);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipFixParticleSystems : PatchMethod<SkipFixParticleSystems>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}
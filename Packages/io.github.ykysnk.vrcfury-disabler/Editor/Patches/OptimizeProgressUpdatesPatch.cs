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
    internal sealed class OptimizeProgressUpdatesPatch : Patch<OptimizeProgressUpdatesPatch>
    {
        private static readonly MethodInfo? ProgressMethod =
            ReflectionUtils.FindMethod(ReflectionUtils.FindType("VF.VRCFProgressWindow"), "Progress");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeProgressUpdates);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class ThrottleProgressWindowUpdates : PatchMethod<ThrottleProgressWindowUpdates>
        {
            public override MethodInfo? TargetMethod => ProgressMethod;

            [UsedImplicitly]
            private static bool Prefix(object __instance, float current)
            {
                return !ProgressThrottle.ShouldSkip(__instance, current);
            }
        }
    }
}
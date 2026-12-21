#if VRCF_DISABLER_WORLDS
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
#endif
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>ApplyVrcfuryHook.Process</c> so world builds use Unity's native progress bar instead of
    ///     VRCFury's custom progress window.
    /// </summary>
    internal sealed class ApplyVrcfuryHookPatch : Patch<ApplyVrcfuryHookPatch>
    {
#if VRCF_DISABLER_WORLDS
        private static readonly MethodInfo? ProcessMethod = ReflectionUtils.GetNestedMethod(
            ReflectionUtils.FindType("VF.Hooks.ApplyVrcfuryHook"), nameof(Process));
#endif

        public override bool Enabled
        {
            get
            {
#if VRCF_DISABLER_WORLDS
                return VRCFuryDisablerSettings.ProgressWindowRewriteEnabled;
#else
                return false;
#endif
            }
        }

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

#if VRCF_DISABLER_WORLDS
        [UsedImplicitly]
        private sealed class Process : PatchMethod<Process>
        {
            public override MethodInfo? TargetMethod => ProcessMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                foreach (var code in instructions)
                {
                    if (code.opcode == OpCodes.Call && (MethodInfo?)code.operand == ProgressWindowRewriteUtility.CreateMethod)
                    {
                        code.opcode = OpCodes.Ldnull;
                        code.operand = null;
                    }
                    else if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                             && (MethodInfo?)code.operand == ProgressWindowRewriteUtility.CloseMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = ProgressWindowRewriteUtility.CloseReplaceMethod;
                    }
                    else if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                             && (MethodInfo?)code.operand == ProgressWindowRewriteUtility.ProgressMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = ProgressWindowRewriteUtility.ProgressReplaceMethod;
                    }

                    yield return code;
                }
            }
        }
#endif
    }
}
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>VRCFuryBuilder.Run</c> and its generated progress-update method to replace VRCFury's custom
    ///     progress window with Unity's native progress bar.
    /// </summary>
    internal sealed class VRCFuryBuilderPatch : Patch<VRCFuryBuilderPatch>
    {
#if VRCF_DISABLER_AVATARS
        private static readonly MethodInfo? RunMethod =
            ReflectionUtils.FindMethod(ProgressWindowRewriteUtility.BuilderType, nameof(Run));

        private static readonly MethodInfo? UpdateProgressMethod =
            ProgressWindowRewriteUtility.FindProgressUpdateMethod();
#endif

        public override bool Enabled
        {
            get
            {
#if VRCF_DISABLER_AVATARS
                return VRCFuryDisablerSettings.ProgressWindowRewriteEnabled;
#else
                return false;
#endif
            }
        }

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

#if VRCF_DISABLER_AVATARS
        [UsedImplicitly]
        private sealed class Run : PatchMethod<Run>
        {
            public override MethodInfo? TargetMethod => RunMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var codes = new List<CodeInstruction>(instructions);
                for (var i = 0; i < codes.Count; i++)
                {
                    var code = codes[i];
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
                        if (i >= 2
                            && codes[i - 1].opcode == OpCodes.Ldloc_0
                            && codes[i - 2].opcode.FlowControl == FlowControl.Cond_Branch
                            && codes[i - 2].operand is Label label
                            && i + 1 < codes.Count
                            && codes[i + 1].labels.Contains(label))
                        {
                            // The progress receiver is intentionally null now, so clear the native progress bar
                            // without letting the null check skip CloseReplace.
                            var pop = new CodeInstruction(OpCodes.Pop);
                            pop.labels.AddRange(codes[i - 2].labels);
                            codes[i - 2] = pop;
                        }
                    }
                }

                return codes;
            }
        }

        [UsedImplicitly]
        private sealed class UpdateProgress : PatchMethod<UpdateProgress>
        {
            public override MethodInfo? TargetMethod => UpdateProgressMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var codes = new List<CodeInstruction>(instructions);
                var progressFieldIndex = -1;
                var callIndex = -1;
                for (var i = 0; i < codes.Count; i++)
                {
                    var code = codes[i];
                    if (progressFieldIndex < 0
                        && code.opcode == OpCodes.Ldfld
                        && code.operand is FieldInfo field
                        && field.Name == "progress")
                        progressFieldIndex = i;
                    if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                        && (MethodInfo?)code.operand == ProgressWindowRewriteUtility.ProgressMethod)
                        callIndex = i;
                }

                if (callIndex >= 0)
                {
                    var strippedNullCheck = false;
                    if (progressFieldIndex >= 0
                        && callIndex == progressFieldIndex + 7
                        && codes[progressFieldIndex + 1].opcode == OpCodes.Dup
                        && codes[progressFieldIndex + 2].opcode.FlowControl == FlowControl.Cond_Branch
                        && codes[progressFieldIndex + 3].opcode == OpCodes.Pop
                        && codes[progressFieldIndex + 4].opcode == OpCodes.Ret)
                    {
                        // progress is intentionally null so the custom window is not created. Drop the
                        // null-conditional guard so ProgressReplace still receives the percentage and message.
                        codes.RemoveRange(progressFieldIndex + 1, 4);
                        callIndex -= 4;
                        strippedNullCheck = true;
                    }
                    else if (progressFieldIndex >= 0 && progressFieldIndex < callIndex)
                    {
                        Utils.LogWarning(nameof(VRCFuryBuilderPatch),
                            "Progress update null-check pattern was not recognized; progress output may remain suppressed.");
                    }

                    if (strippedNullCheck || progressFieldIndex < 0)
                    {
                        codes[callIndex].opcode = OpCodes.Call;
                        codes[callIndex].operand = ProgressWindowRewriteUtility.ProgressReplaceMethod;
                    }
                }

                return codes;
            }
        }
#endif
    }
}
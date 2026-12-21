using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal partial class VRCFuryBuilderPatch : Patch<VRCFuryBuilderPatch>
    {
        private static readonly Type? VRCFuryBuilderType = ReflectionUtils.FindType("VF.Builder.VRCFuryBuilder");
        private static readonly Type? VRCFProgressWindowType = ReflectionUtils.FindType("VF.VRCFProgressWindow");
        private static readonly Type EditorWindowType = typeof(EditorWindow);

        private static readonly MethodInfo? CreateMethod =
            ReflectionUtils.FindMethod(VRCFProgressWindowType, "Create");
        private static readonly MethodInfo? ProgressMethod =
            ReflectionUtils.FindMethod(VRCFProgressWindowType, "Progress");
        private static readonly MethodInfo? ProgressReplaceMethod =
            ReflectionUtils.FindMethod(ThisType, nameof(ProgressReplace));
        private static readonly MethodInfo? CloseMethod =
            ReflectionUtils.FindMethod(EditorWindowType, nameof(EditorWindow.Close));
        private static readonly MethodInfo? CloseReplaceMethod =
            ReflectionUtils.FindMethod(ThisType, nameof(CloseReplace));

        private static Harmony? _harmony;

        /// <summary>The patch group only runs while at least one user-facing switch is enabled.</summary>
        public override bool Enabled => VRCFuryDisablerSettings.AnyEnabled;

        internal static void Initialize(Harmony harmony)
        {
            _harmony = harmony;
            SyncWithSettings();
        }

        internal static void Shutdown()
        {
            _harmony = null;
        }

        internal static void SyncWithSettings()
        {
            if (_harmony == null) return;

            var anyEnabled = VRCFuryDisablerSettings.AnyEnabled;
            try
            {
                _harmony.UnpatchAll(_harmony.Id);
                if (!anyEnabled) return;
                ((IPatch)Instance).Run(_harmony);
            }
            catch (Exception e)
            {
                try
                {
                    _harmony.UnpatchAll(_harmony.Id);
                }
                catch
                {
                    // Keep the original error visible; a failed cleanup will be retried on the next sync.
                }
                Utils.LogError(nameof(VRCFuryBuilderPatch), $"Failed to update patches: {e.Message}\n{e.StackTrace}");
            }
        }

        protected override void Execute(Harmony harmony)
        {
        }

        private static void ProgressReplace(object _, float current, string info)
        {
            if (Application.isBatchMode) return;
            var progressValue = Mathf.Clamp01(current);
            if (VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeProgressUpdates)
                && ProgressThrottle.ShouldSkip(ProgressThrottle.RewriteProgressOwner, progressValue))
                return;

            var percent = Math.Round(progressValue * 100);
            Utils.Log("VRCFury", $"Progress ({percent}%): {info}");
            EditorUtility.DisplayProgressBar($"VRCFury Building... {percent}%", info, progressValue);
        }

        private static void CloseReplace(object _)
        {
            EditorUtility.ClearProgressBar();
        }

        private static MethodInfo? FindProgressUpdateMethod()
        {
            if (VRCFuryBuilderType == null) return null;
            foreach (var nested in VRCFuryBuilderType.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            {
                foreach (var method in nested.GetMethods(BindingFlags.Instance | BindingFlags.Static |
                                                         BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (!method.Name.Contains("UpdateProgress")) continue;
                    var parameters = method.GetParameters();
                    if (parameters.Length == 2
                        && parameters[0].ParameterType == typeof(float)
                        && parameters[1].ParameterType == typeof(string))
                        return method;
                }
            }
            return null;
        }

        [UsedImplicitly]
        private class Run : PatchMethod<Run>
        {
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

            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(VRCFuryBuilderType, nameof(Run));
            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var codes = new List<CodeInstruction>(instructions);
                for (var i = 0; i < codes.Count; i++)
                {
                    var code = codes[i];
                    if (code.opcode == OpCodes.Call && (MethodInfo?)code.operand == CreateMethod)
                    {
                        code.opcode = OpCodes.Ldnull;
                        code.operand = null;
                    }
                    else if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                             && (MethodInfo?)code.operand == CloseMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = CloseReplaceMethod;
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
        private class UpdateProgress : PatchMethod<UpdateProgress>
        {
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

            public override MethodInfo? TargetMethod => FindProgressUpdateMethod();

            public override string TranspilerMethod => nameof(Transpiler);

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
                        && (MethodInfo?)code.operand == ProgressMethod)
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
                        codes[callIndex].operand = ProgressReplaceMethod;
                    }
                }

                return codes;
            }
        }

        [UsedImplicitly]
        private class Process : PatchMethod<Process>
        {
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

            public override MethodInfo? TargetMethod => ReflectionUtils.GetNestedMethod(
                ReflectionUtils.FindType("VF.Hooks.ApplyVrcfuryHook"), nameof(Process));

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                foreach (var code in instructions)
                {
                    if (code.opcode == OpCodes.Call && (MethodInfo?)code.operand == CreateMethod)
                    {
                        code.opcode = OpCodes.Ldnull;
                        code.operand = null;
                    }
                    else if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                             && (MethodInfo?)code.operand == CloseMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = CloseReplaceMethod;
                    }
                    else if ((code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                             && (MethodInfo?)code.operand == ProgressMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = ProgressReplaceMethod;
                    }

                    yield return code;
                }
            }
        }
    }
}
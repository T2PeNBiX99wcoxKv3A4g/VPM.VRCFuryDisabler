using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    internal sealed partial class Loader
    {
        /// <summary>Throttles progress UI updates so a build with thousands of actions does not repaint for each one.</summary>
        private static class ProgressThrottle
        {
            private static readonly long IntervalTicks = Math.Max(1, Stopwatch.Frequency / 20);
            private static readonly object RewriteOwner = new();

            private static object? _owner;
            private static long _lastTicks;

            internal static object RewriteProgressOwner => RewriteOwner;

            internal static bool ShouldSkip(object owner, float current)
            {
                var now = Stopwatch.GetTimestamp();
                if (!ReferenceEquals(owner, _owner))
                {
                    _owner = owner;
                    _lastTicks = now - IntervalTicks;
                }
                if (float.IsNaN(current) || float.IsInfinity(current) || current <= 0f || current >= 1f)
                {
                    _lastTicks = now;
                    return false;
                }
                if (now - _lastTicks < IntervalTicks) return true;
                _lastTicks = now;
                return false;
            }
        }

        internal sealed class ProgressWindowRewritePatch : Patch<ProgressWindowRewritePatch>
        {
            private static readonly Type? VRCFuryBuilderType = ReflectionUtils.FindType("VF.Builder.VRCFuryBuilder");
            private static readonly Type? VRCFProgressWindowType = ReflectionUtils.FindType("VF.VRCFProgressWindow");
            private static readonly Type EditorWindowType = typeof(EditorWindow);

            private static readonly MethodInfo? CreateMethod =
                ReflectionUtils.FindMethod(VRCFProgressWindowType, "Create");
            private static readonly MethodInfo? ProgressMethod =
                ReflectionUtils.FindMethod(VRCFProgressWindowType, "Progress");
            private static readonly MethodInfo? ProgressReplaceMethod =
                ReflectionUtils.FindMethod(typeof(ProgressWindowRewritePatch), nameof(ProgressReplace));
            private static readonly MethodInfo? CloseMethod =
                ReflectionUtils.FindMethod(EditorWindowType, nameof(EditorWindow.Close));
            private static readonly MethodInfo? CloseReplaceMethod =
                ReflectionUtils.FindMethod(typeof(ProgressWindowRewritePatch), nameof(CloseReplace));

            public override bool Enabled => VRCFuryDisablerSettings.ProgressWindowRewriteEnabled;

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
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

#if VRCF_DISABLER_AVATARS
            [UsedImplicitly]
            private sealed class Run : PatchMethod<Run>
            {
                public override MethodInfo? TargetMethod =>
                    ReflectionUtils.FindMethod(VRCFuryBuilderType, nameof(Run));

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
            private sealed class UpdateProgress : PatchMethod<UpdateProgress>
            {
                public override MethodInfo? TargetMethod => FindProgressUpdateMethod();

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
                            Utils.LogWarning(nameof(Loader),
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
#endif

#if VRCF_DISABLER_WORLDS
            [UsedImplicitly]
            private sealed class Process : PatchMethod<Process>
            {
                public override MethodInfo? TargetMethod => ReflectionUtils.GetNestedMethod(
                    ReflectionUtils.FindType("VF.Hooks.ApplyVrcfuryHook"), nameof(Process));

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
#endif
        }
    }
}

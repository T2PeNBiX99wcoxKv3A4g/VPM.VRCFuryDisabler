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
    internal class VRCFuryBuilderPatch : Patch<VRCFuryBuilderPatch>
    {
        // Keep reflection off the startup path: these members are only resolved when the setting is enabled.
        private static class Members
        {
            internal static readonly Type? VRCFuryBuilderType = ReflectionUtils.FindType("VF.Builder.VRCFuryBuilder");
            internal static readonly Type? VRCFProgressWindowType = ReflectionUtils.FindType("VF.VRCFProgressWindow");
            private static readonly Type EditorWindowType = typeof(EditorWindow);

            internal static readonly MethodInfo? CreateMethod =
                ReflectionUtils.FindMethod(VRCFProgressWindowType, "Create");
            internal static readonly MethodInfo? ProgressMethod =
                ReflectionUtils.FindMethod(VRCFProgressWindowType, "Progress");
            internal static readonly MethodInfo? ProgressReplaceMethod =
                ReflectionUtils.FindMethod(typeof(VRCFuryBuilderPatch), nameof(ProgressReplace));
            internal static readonly MethodInfo? CloseMethod =
                ReflectionUtils.FindMethod(EditorWindowType, nameof(EditorWindow.Close));
            internal static readonly MethodInfo? CloseReplaceMethod =
                ReflectionUtils.FindMethod(typeof(VRCFuryBuilderPatch), nameof(CloseReplace));
        }

        private static Harmony? _harmony;
        private static bool _applied;
        private static float _lastProgress = -1f;
        private static string? _lastProgressInfo;

        /// <summary>The patch group only runs while the user-facing switch is enabled.</summary>
        public override bool Enabled => VRCFuryDisablerSettings.ProgressWindowRewriteEnabled;

        internal static void Initialize(Harmony harmony)
        {
            _harmony = harmony;
            SyncWithSettings();
        }

        internal static void Shutdown()
        {
            _harmony = null;
            _applied = false;
            ResetProgress();
        }

        internal static void SyncWithSettings()
        {
            if (_harmony == null) return;

            var enabled = VRCFuryDisablerSettings.ProgressWindowRewriteEnabled;
            if (enabled == _applied) return;

            try
            {
                if (enabled)
                {
                    ((IPatch)Instance).Run(_harmony);
                    _applied = true;
                }
                else
                {
                    _harmony.UnpatchAll(_harmony.Id);
                    _applied = false;
                    ResetProgress();
                }
            }
            catch (Exception e)
            {
                if (enabled)
                {
                    _harmony.UnpatchAll(_harmony.Id);
                    _applied = false;
                    ResetProgress();
                }

                Utils.LogError(nameof(VRCFuryBuilderPatch), $"Failed to update patches: {e.Message}\n{e.StackTrace}");
            }
        }

        protected override void Execute(Harmony harmony)
        {
        }

        private static void ResetProgress()
        {
            _lastProgress = -1f;
            _lastProgressInfo = null;
        }

        private static void ProgressReplace(object? _, float current, string info)
        {
            var progressValue = Mathf.Clamp01(current);
            if (Mathf.Approximately(progressValue, _lastProgress) && info == _lastProgressInfo) return;

            _lastProgress = progressValue;
            _lastProgressInfo = info;
            var percent = Math.Round(progressValue * 100);
            EditorUtility.DisplayProgressBar($"VRCFury Building... {percent}%", info, progressValue);
        }

        private static void CloseReplace(object? _) => ClearProgress();

        private static void ClearProgress()
        {
            ResetProgress();
            EditorUtility.ClearProgressBar();
        }

        private static IEnumerable<CodeInstruction> RewriteProgressWindow(
            IEnumerable<CodeInstruction> instructions)
        {
            foreach (var code in instructions)
            {
                if (code.operand is MethodInfo method)
                {
                    if (method == Members.CreateMethod && code.opcode == OpCodes.Call)
                    {
                        code.opcode = OpCodes.Ldnull;
                        code.operand = null;
                    }
                    else if (method == Members.CloseMethod && code.opcode == OpCodes.Callvirt)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = Members.CloseReplaceMethod;
                    }
                    else if (method == Members.ProgressMethod && code.opcode == OpCodes.Callvirt)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = Members.ProgressReplaceMethod;
                    }
                }

                yield return code;
            }
        }

        [UsedImplicitly]
        private class Run : PatchMethod<Run>
        {
            public override bool Enabled
            {
                get
                {
#if VRCF_DISABLER_AVATARS
                    return true;
#else
                    return false;
#endif
                }
            }

            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(Members.VRCFuryBuilderType, nameof(Run));

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                RewriteProgressWindow(instructions);

            // `progress?.Close()` is skipped when Create is replaced with null, so clear the bar at the end too.
            private static void Finalizer() => ClearProgress();
        }

        [UsedImplicitly]
        private class ApplyFuryConfigs : PatchMethod<ApplyFuryConfigs>
        {
            public override bool Enabled
            {
                get
                {
#if VRCF_DISABLER_AVATARS
                    return true;
#else
                    return false;
#endif
                }
            }

            public override MethodInfo? TargetMethod =>
                ReflectionUtils.FindMethod(Members.VRCFuryBuilderType, nameof(ApplyFuryConfigs));

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                RewriteProgressWindow(instructions);
        }

        [UsedImplicitly]
        private class UpdateProgress : PatchMethod<UpdateProgress>
        {
            private static readonly Lazy<MethodInfo?> Target = new(() =>
                ReflectionUtils.GetNestedMethod(
                    Members.VRCFuryBuilderType, nameof(ApplyFuryConfigs), nameof(UpdateProgress)));

            public override bool Enabled
            {
                get
                {
#if VRCF_DISABLER_AVATARS
                    return Target.Value != null;
#else
                    return false;
#endif
                }
            }

            // Newer VRCFury versions put the Progress call in the local function UpdateProgress.
            public override MethodInfo? TargetMethod => Target.Value;

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                RewriteProgressWindow(instructions);
        }

        [UsedImplicitly]
        private class Process : PatchMethod<Process>
        {
            public override bool Enabled
            {
                get
                {
#if VRCF_DISABLER_WORLDS
                    return true;
#else
                    return false;
#endif
                }
            }

            public override MethodInfo? TargetMethod => ReflectionUtils.GetNestedMethod(
                ReflectionUtils.FindType("VF.Hooks.ApplyVrcfuryHook"), nameof(Process));

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
                RewriteProgressWindow(instructions);

            private static void Finalizer() => ClearProgress();
        }
    }
}

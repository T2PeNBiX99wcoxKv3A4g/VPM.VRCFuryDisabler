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
        private static bool _applied;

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
            _applied = false;
        }

        internal static void SyncWithSettings()
        {
            if (_harmony == null) return;

            var anyEnabled = VRCFuryDisablerSettings.AnyEnabled;
            if (!_applied && !anyEnabled) return;

            try
            {
                _harmony.UnpatchAll(_harmony.Id);
                _applied = false;
                if (!anyEnabled) return;
                ((IPatch)Instance).Run(_harmony);
                _applied = true;
            }
            catch (Exception e)
            {
                _applied = false;
                Utils.LogError(nameof(VRCFuryBuilderPatch), $"Failed to update patches: {e.Message}\n{e.StackTrace}");
            }
        }

        protected override void Execute(Harmony harmony)
        {
        }

        private static void ProgressReplace(object _, float current, string info)
        {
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
                foreach (var code in instructions)
                {
                    if (code.opcode == OpCodes.Call && (MethodInfo?)code.operand == CreateMethod)
                    {
                        code.opcode = OpCodes.Ldnull;
                        code.operand = null;
                    }
                    else if (code.opcode == OpCodes.Callvirt && (MethodInfo?)code.operand == CloseMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = CloseReplaceMethod;
                    }

                    yield return code;
                }
            }
        }

        [UsedImplicitly]
        private class ApplyFuryConfigs : PatchMethod<ApplyFuryConfigs>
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
                ReflectionUtils.FindMethod(VRCFuryBuilderType, nameof(ApplyFuryConfigs));

            public override string TranspilerMethod => nameof(Transpiler);

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                foreach (var code in instructions)
                {
                    if (code.opcode == OpCodes.Callvirt && (MethodInfo?)code.operand == ProgressMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = ProgressReplaceMethod;
                    }

                    yield return code;
                }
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
                    else if (code.opcode == OpCodes.Callvirt && (MethodInfo?)code.operand == CloseMethod)
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = CloseReplaceMethod;
                    }
                    else if (code.opcode == OpCodes.Callvirt && (MethodInfo?)code.operand == ProgressMethod)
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
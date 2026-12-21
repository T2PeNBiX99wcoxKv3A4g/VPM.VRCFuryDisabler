using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class VFInitFilterPatch : Patch<VFInitFilterPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Hooks.VFInitHook"), "IsValid");

        private static readonly Dictionary<string, string> HookGroups = new(StringComparer.Ordinal)
        {
            // Av3Emulator and Gesture Manager compatibility hooks.
            ["VF.Hooks.Av3EmuFixes.Av3EmuAdvancedContactsFixHook"] = VRCFuryDisablerSettings.IdHooksAv3Gesture,
            ["VF.Hooks.Av3EmuFixes.Av3EmuSyncTimeFixHook"] = VRCFuryDisablerSettings.IdHooksAv3Gesture,
            ["VF.Hooks.GestureManagerFixes.DisableGestureManagerPlayerIdHook"] =
                VRCFuryDisablerSettings.IdHooksAv3Gesture,
            ["VF.Hooks.GestureManagerFixes.FixGestureManagerAdvancedContactsHook"] =
                VRCFuryDisablerSettings.IdHooksAv3Gesture,

            // Other third-party package hooks and plugin callback guards.
            ["VF.Hooks.ThryAutoAnchorHook"] = VRCFuryDisablerSettings.IdHooksOtherPackages,
            ["VF.Hooks.WholesomeSpsConfiguratorHook"] = VRCFuryDisablerSettings.IdHooksOtherPackages,
            ["VF.Hooks.FixTxlPlayerLimitHook"] = VRCFuryDisablerSettings.IdHooksOtherPackages,
            ["VF.Hooks.DisablePluginsWhenNotUploadingHook"] = VRCFuryDisablerSettings.IdHooksOtherPackages,

            // VRChat SDK control panel and inspector hooks.
            ["VF.Hooks.VrcsdkFixes.AllowSdkControlPanelInPlayModeHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.DefaultToBuilderTabHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.HideUnity2022RecommendationHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.HideXrSettingsHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixExpressionParameterInspectorHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixInspectorSavingHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixLayerMaskUndoHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixDestroyedAvatarSelectorEntriesHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixTestUploadThumbnailErrorHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.RefreshContactReceiverInspectorHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.RemoveDeadEditorsHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.SkipTmpEssentialsPromptHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.SuppressBlueprintWarningHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkValidatorWrongPlatform"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.AbortAfterClearingUnownedAvatarHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,
            ["VF.Hooks.VrcsdkFixes.AllowMissingAnimatorHook"] = VRCFuryDisablerSettings.IdHooksSdkUi,

            // Unity editor UI and menu hooks.
            ["VF.Hooks.EditorMenuHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.AvatarComponentMenuHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.CompactCollapsedInspectorHeadersHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.CacheBlendTreeEditorParameterRangesHook"] =
                VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.FixAnimatorLayerScrollHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.FixBlendTreeParameterSyncHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.FocusProjectOnAssetPingHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.InputFieldOnValidateDuringRefreshHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.OpenAnimationClipHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.PreventStateDragInLiveLinkHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.ReleaseDisposedListBindingHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.SpsSelectionOutlineHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.UnityFixes.FixAnimatorPreviewBreakingInPlayModeHook"] =
                VRCFuryDisablerSettings.IdHooksUnityUi,
            ["VF.Hooks.VrcsdkFixes.FixDupAnimatorWindowHook"] = VRCFuryDisablerSettings.IdHooksUnityUi,

            // VRChat SDK avatar runtime, import, and validation fixes.
            ["VF.Hooks.ConstraintUpgradeHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.CacheDynamicsParameterLookupHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.DisableColliderUpdateInPlayModeHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixColliderMirroringHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixContactManagerStopwatchNull"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixContactPerformanceStatsHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixContactsCrashHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixMaterialContactPlayerIdsHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixNotPlayingWarningHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixOverlappingContactReceiverHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixPendingContactReceiverHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixVrcDynamicsNotWorking"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkNonenglishLocaleCrashHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkSavingEverythingOnDomainReloadHook"] =
                VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.FixXrSettingsSavingHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.SuppressAmplitudeErrorsHook"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,
            ["VF.Hooks.VrcsdkFixes.WhitelistPatch"] = VRCFuryDisablerSettings.IdHooksSdkAvatarFixes,

            // VRChat SDK world, ClientSim, and UdonSharp fixes.
            ["VF.Hooks.RestoreUdonMaterialsForPlayModeHook"] = VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.ClientSimDestroyEditorOnlyFromStartHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.ClientSimNetworkingUtilitiesResetHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.ClientSimPlayerObjectStorageSaveGateHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.DisableUdonBehaviourOnDisableOutsidePlaymodeHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.FixBuildAndReloadDoesntSetBuildFlagHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.SpeedUpUdonSharpUpgradesHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.SuppressUdonConsoleSpamHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.UdonSharpCreateScriptSavePanelHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.UdonSharpInspectorFirstDrawFixHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,
            ["VF.Hooks.VrcsdkFixes.ValueCannotBeNullFixHook"] =
                VRCFuryDisablerSettings.IdHooksSdkWorldFixes,

            // Generic Unity editor fixes.
            ["VF.Hooks.UnityFixes.DisableAutoSaveHook"] = VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.DoNotImportBadPackagesHook"] = VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.FixEditorFontAtlasHook"] = VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.FixMissingScriptsHook"] = VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.FixNullTransformAccessArrayWarningHook"] =
                VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.FixUnityWakeUpExceptionHook"] = VRCFuryDisablerSettings.IdHooksUnityFixes,
            ["VF.Hooks.UnityFixes.SkipAssetPostprocessorsForVrcfAssetWritesHook"] =
                VRCFuryDisablerSettings.IdHooksUnityFixes,

            // VRCFury build and preprocessing helper hooks.
            ["VF.Hooks.PrefabFixHook"] = VRCFuryDisablerSettings.IdHooksInternalBuild,
            ["VF.Hooks.RunPreprocessorsOnlyOncePatch"] = VRCFuryDisablerSettings.IdHooksInternalBuild,
            ["VF.Hooks.LogAvatarPreprocessorsHook"] = VRCFuryDisablerSettings.IdHooksInternalBuild,
            ["VF.Hooks.PreventComponentDeletionHook"] = VRCFuryDisablerSettings.IdHooksInternalBuild,
            ["VF.Hooks.WhenBlueprintIdReadyHook"] = VRCFuryDisablerSettings.IdHooksInternalBuild,
        };

        public override bool Enabled =>
            VRCFuryDisablerSettings.HookGroupIds.Any(VRCFuryDisablerSettings.Get);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        [UsedImplicitly]
        private sealed class SkipDisabledHook : PatchMethod<SkipDisabledHook>
        {
            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix(MethodInfo? __0, ref bool __result)
            {
                var typeName = __0?.DeclaringType?.FullName;
                if (typeName == null || !HookGroups.TryGetValue(typeName, out var settingId)) return true;
                if (!VRCFuryDisablerSettings.Get(settingId)) return true;

                __result = false;
                return false;
            }
        }
    }
}

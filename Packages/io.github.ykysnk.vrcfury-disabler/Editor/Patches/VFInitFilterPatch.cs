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
            ["VF.Hooks.Av3EmuFixes.Av3EmuAdvancedContactsFixHook"] = VRCFuryDisablerSettings.IdHookAv3EmuAdvancedContactsFix,
            ["VF.Hooks.Av3EmuFixes.Av3EmuSyncTimeFixHook"] = VRCFuryDisablerSettings.IdHookAv3EmuSyncTimeFix,
            ["VF.Hooks.GestureManagerFixes.DisableGestureManagerPlayerIdHook"] = VRCFuryDisablerSettings.IdHookDisableGestureManagerPlayerId,
            ["VF.Hooks.GestureManagerFixes.FixGestureManagerAdvancedContactsHook"] = VRCFuryDisablerSettings.IdHookFixGestureManagerAdvancedContacts,
            ["VF.Hooks.ThryAutoAnchorHook"] = VRCFuryDisablerSettings.IdHookThryAutoAnchor,
            ["VF.Hooks.WholesomeSpsConfiguratorHook"] = VRCFuryDisablerSettings.IdHookWholesomeSpsConfigurator,
            ["VF.Hooks.FixTxlPlayerLimitHook"] = VRCFuryDisablerSettings.IdHookFixTxlPlayerLimit,
            ["VF.Hooks.DisablePluginsWhenNotUploadingHook"] = VRCFuryDisablerSettings.IdHookDisablePluginsWhenNotUploading,
            ["VF.Hooks.VrcsdkFixes.AllowSdkControlPanelInPlayModeHook"] = VRCFuryDisablerSettings.IdHookAllowSdkControlPanelInPlayMode,
            ["VF.Hooks.VrcsdkFixes.DefaultToBuilderTabHook"] = VRCFuryDisablerSettings.IdHookDefaultToBuilderTab,
            ["VF.Hooks.VrcsdkFixes.HideUnity2022RecommendationHook"] = VRCFuryDisablerSettings.IdHookHideUnity2022Recommendation,
            ["VF.Hooks.VrcsdkFixes.HideXrSettingsHook"] = VRCFuryDisablerSettings.IdHookHideXrSettings,
            ["VF.Hooks.VrcsdkFixes.FixExpressionParameterInspectorHook"] = VRCFuryDisablerSettings.IdHookFixExpressionParameterInspector,
            ["VF.Hooks.VrcsdkFixes.FixInspectorSavingHook"] = VRCFuryDisablerSettings.IdHookFixInspectorSaving,
            ["VF.Hooks.VrcsdkFixes.FixLayerMaskUndoHook"] = VRCFuryDisablerSettings.IdHookFixLayerMaskUndo,
            ["VF.Hooks.VrcsdkFixes.FixDestroyedAvatarSelectorEntriesHook"] = VRCFuryDisablerSettings.IdHookFixDestroyedAvatarSelectorEntries,
            ["VF.Hooks.VrcsdkFixes.FixTestUploadThumbnailErrorHook"] = VRCFuryDisablerSettings.IdHookFixTestUploadThumbnailError,
            ["VF.Hooks.RefreshContactReceiverInspectorHook"] = VRCFuryDisablerSettings.IdHookRefreshContactReceiverInspector,
            ["VF.Hooks.VrcsdkFixes.RemoveDeadEditorsHook"] = VRCFuryDisablerSettings.IdHookRemoveDeadEditors,
            ["VF.Hooks.VrcsdkFixes.SkipTmpEssentialsPromptHook"] = VRCFuryDisablerSettings.IdHookSkipTmpEssentialsPrompt,
            ["VF.Hooks.VrcsdkFixes.SuppressBlueprintWarningHook"] = VRCFuryDisablerSettings.IdHookSuppressBlueprintWarning,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkValidatorWrongPlatform"] = VRCFuryDisablerSettings.IdHookFixVrcsdkValidatorWrongPlatform,
            ["VF.Hooks.VrcsdkFixes.AbortAfterClearingUnownedAvatarHook"] = VRCFuryDisablerSettings.IdHookAbortAfterClearingUnownedAvatar,
            ["VF.Hooks.VrcsdkFixes.AllowMissingAnimatorHook"] = VRCFuryDisablerSettings.IdHookAllowMissingAnimator,
            ["VF.Hooks.EditorMenuHook"] = VRCFuryDisablerSettings.IdHookEditorMenu,
            ["VF.Hooks.AvatarComponentMenuHook"] = VRCFuryDisablerSettings.IdHookAvatarComponentMenu,
            ["VF.Hooks.UnityFixes.CompactCollapsedInspectorHeadersHook"] = VRCFuryDisablerSettings.IdHookCompactCollapsedInspectorHeaders,
            ["VF.Hooks.UnityFixes.CacheBlendTreeEditorParameterRangesHook"] = VRCFuryDisablerSettings.IdHookCacheBlendTreeEditorParameterRanges,
            ["VF.Hooks.UnityFixes.FixAnimatorLayerScrollHook"] = VRCFuryDisablerSettings.IdHookFixAnimatorLayerScroll,
            ["VF.Hooks.UnityFixes.FixBlendTreeParameterSyncHook"] = VRCFuryDisablerSettings.IdHookFixBlendTreeParameterSync,
            ["VF.Hooks.UnityFixes.FocusProjectOnAssetPingHook"] = VRCFuryDisablerSettings.IdHookFocusProjectOnAssetPing,
            ["VF.Hooks.UnityFixes.InputFieldOnValidateDuringRefreshHook"] = VRCFuryDisablerSettings.IdHookInputFieldOnValidateDuringRefresh,
            ["VF.Hooks.UnityFixes.OpenAnimationClipHook"] = VRCFuryDisablerSettings.IdHookOpenAnimationClip,
            ["VF.Hooks.UnityFixes.PreventStateDragInLiveLinkHook"] = VRCFuryDisablerSettings.IdHookPreventStateDragInLiveLink,
            ["VF.Hooks.UnityFixes.ReleaseDisposedListBindingHook"] = VRCFuryDisablerSettings.IdHookReleaseDisposedListBinding,
            ["VF.Hooks.UnityFixes.SpsSelectionOutlineHook"] = VRCFuryDisablerSettings.IdHookSpsSelectionOutline,
            ["VF.Hooks.UnityFixes.FixAnimatorPreviewBreakingInPlayModeHook"] = VRCFuryDisablerSettings.IdHookFixAnimatorPreviewBreakingInPlayMode,
            ["VF.Hooks.VrcsdkFixes.FixDupAnimatorWindowHook"] = VRCFuryDisablerSettings.IdHookFixDupAnimatorWindow,
            ["VF.Hooks.ConstraintUpgradeHook"] = VRCFuryDisablerSettings.IdHookConstraintUpgrade,
            ["VF.Hooks.VrcsdkFixes.CacheDynamicsParameterLookupHook"] = VRCFuryDisablerSettings.IdHookCacheDynamicsParameterLookup,
            ["VF.Hooks.VrcsdkFixes.DisableColliderUpdateInPlayModeHook"] = VRCFuryDisablerSettings.IdHookDisableColliderUpdateInPlayMode,
            ["VF.Hooks.VrcsdkFixes.FixColliderMirroringHook"] = VRCFuryDisablerSettings.IdHookFixColliderMirroring,
            ["VF.Hooks.VrcsdkFixes.FixContactManagerStopwatchNull"] = VRCFuryDisablerSettings.IdHookFixContactManagerStopwatchNull,
            ["VF.Hooks.VrcsdkFixes.FixContactPerformanceStatsHook"] = VRCFuryDisablerSettings.IdHookFixContactPerformanceStats,
            ["VF.Hooks.VrcsdkFixes.FixContactsCrashHook"] = VRCFuryDisablerSettings.IdHookFixContactsCrash,
            ["VF.Hooks.VrcsdkFixes.FixMaterialContactPlayerIdsHook"] = VRCFuryDisablerSettings.IdHookFixMaterialContactPlayerIds,
            ["VF.Hooks.VrcsdkFixes.FixNotPlayingWarningHook"] = VRCFuryDisablerSettings.IdHookFixNotPlayingWarning,
            ["VF.Hooks.VrcsdkFixes.FixOverlappingContactReceiverHook"] = VRCFuryDisablerSettings.IdHookFixOverlappingContactReceiver,
            ["VF.Hooks.VrcsdkFixes.FixPendingContactReceiverHook"] = VRCFuryDisablerSettings.IdHookFixPendingContactReceiver,
            ["VF.Hooks.VrcsdkFixes.FixVrcDynamicsNotWorking"] = VRCFuryDisablerSettings.IdHookFixVrcDynamicsNotWorking,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkNonenglishLocaleCrashHook"] = VRCFuryDisablerSettings.IdHookFixVrcsdkNonenglishLocaleCrash,
            ["VF.Hooks.VrcsdkFixes.FixVrcsdkSavingEverythingOnDomainReloadHook"] = VRCFuryDisablerSettings.IdHookFixVrcsdkSavingEverythingOnDomainReload,
            ["VF.Hooks.VrcsdkFixes.FixXrSettingsSavingHook"] = VRCFuryDisablerSettings.IdHookFixXrSettingsSaving,
            ["VF.Hooks.VrcsdkFixes.SuppressAmplitudeErrorsHook"] = VRCFuryDisablerSettings.IdHookSuppressAmplitudeErrors,
            ["VF.Hooks.VrcsdkFixes.WhitelistPatch"] = VRCFuryDisablerSettings.IdHookWhitelistPatch,
            ["VF.Hooks.RestoreUdonMaterialsForPlayModeHook"] = VRCFuryDisablerSettings.IdHookRestoreUdonMaterialsForPlayMode,
            ["VF.Hooks.VrcsdkFixes.ClientSimDestroyEditorOnlyFromStartHook"] = VRCFuryDisablerSettings.IdHookClientSimDestroyEditorOnlyFromStart,
            ["VF.Hooks.VrcsdkFixes.ClientSimNetworkingUtilitiesResetHook"] = VRCFuryDisablerSettings.IdHookClientSimNetworkingUtilitiesReset,
            ["VF.Hooks.VrcsdkFixes.ClientSimPlayerObjectStorageSaveGateHook"] = VRCFuryDisablerSettings.IdHookClientSimPlayerObjectStorageSaveGate,
            ["VF.Hooks.VrcsdkFixes.DisableUdonBehaviourOnDisableOutsidePlaymodeHook"] = VRCFuryDisablerSettings.IdHookDisableUdonBehaviourOnDisableOutsidePlaymode,
            ["VF.Hooks.VrcsdkFixes.FixBuildAndReloadDoesntSetBuildFlagHook"] = VRCFuryDisablerSettings.IdHookFixBuildAndReloadDoesntSetBuildFlag,
            ["VF.Hooks.VrcsdkFixes.SpeedUpUdonSharpUpgradesHook"] = VRCFuryDisablerSettings.IdHookSpeedUpUdonSharpUpgrades,
            ["VF.Hooks.VrcsdkFixes.SuppressUdonConsoleSpamHook"] = VRCFuryDisablerSettings.IdHookSuppressUdonConsoleSpam,
            ["VF.Hooks.VrcsdkFixes.UdonSharpCreateScriptSavePanelHook"] = VRCFuryDisablerSettings.IdHookUdonSharpCreateScriptSavePanel,
            ["VF.Hooks.VrcsdkFixes.UdonSharpInspectorFirstDrawFixHook"] = VRCFuryDisablerSettings.IdHookUdonSharpInspectorFirstDrawFix,
            ["VF.Hooks.VrcsdkFixes.ValueCannotBeNullFixHook"] = VRCFuryDisablerSettings.IdHookValueCannotBeNullFix,
            ["VF.Hooks.UnityFixes.DisableAutoSaveHook"] = VRCFuryDisablerSettings.IdHookDisableAutoSave,
            ["VF.Hooks.UnityFixes.DoNotImportBadPackagesHook"] = VRCFuryDisablerSettings.IdHookDoNotImportBadPackages,
            ["VF.Hooks.UnityFixes.FixEditorFontAtlasHook"] = VRCFuryDisablerSettings.IdHookFixEditorFontAtlas,
            ["VF.Hooks.UnityFixes.FixMissingScriptsHook"] = VRCFuryDisablerSettings.IdHookFixMissingScripts,
            ["VF.Hooks.UnityFixes.FixNullTransformAccessArrayWarningHook"] = VRCFuryDisablerSettings.IdHookFixNullTransformAccessArrayWarning,
            ["VF.Hooks.UnityFixes.FixUnityWakeUpExceptionHook"] = VRCFuryDisablerSettings.IdHookFixUnityWakeUpException,
            ["VF.Hooks.UnityFixes.SkipAssetPostprocessorsForVrcfAssetWritesHook"] = VRCFuryDisablerSettings.IdHookSkipAssetPostprocessorsForVrcfAssetWrites,
            ["VF.Hooks.PrefabFixHook"] = VRCFuryDisablerSettings.IdHookPrefabFix,
            ["VF.Hooks.RunPreprocessorsOnlyOncePatch"] = VRCFuryDisablerSettings.IdHookRunPreprocessorsOnlyOncePatch,
            ["VF.Hooks.LogAvatarPreprocessorsHook"] = VRCFuryDisablerSettings.IdHookLogAvatarPreprocessors,
            ["VF.Hooks.PreventComponentDeletionHook"] = VRCFuryDisablerSettings.IdHookPreventComponentDeletion,
            ["VF.Hooks.WhenBlueprintIdReadyHook"] = VRCFuryDisablerSettings.IdHookWhenBlueprintIdReady,
        };

        public override bool Enabled =>
            HookGroups.Values.Any(VRCFuryDisablerSettings.Get);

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

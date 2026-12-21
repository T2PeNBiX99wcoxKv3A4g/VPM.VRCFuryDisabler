using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    internal sealed class VRCFuryDisablerToggle
    {
        internal readonly string GroupKey;
        internal readonly string Id;
        internal readonly string LabelKey;
        internal readonly bool RequiresReload;

        internal VRCFuryDisablerToggle(string id, string labelKey, string groupKey, bool requiresReload = false)
        {
            Id = id;
            LabelKey = labelKey;
            GroupKey = groupKey;
            RequiresReload = requiresReload;
        }
    }

    /// <summary>
    ///     User preferences for the disabler. Every switch defaults to off because each one changes native behavior.
    ///     Values are stored in EditorPrefs so they are shared across projects.
    /// </summary>
    internal static class VRCFuryDisablerSettings
    {
        private const string Prefix = "io.github.ykysnk.vrcfury-disabler.";

        internal const string GroupWindow = "window";
        internal const string GroupFixes = "fixes";
        internal const string GroupAvatar = "avatar";
        internal const string GroupControllers = "controllers";
        internal const string GroupAssets = "assets";
        internal const string GroupHooks = "hooks";
        internal const string GroupOptimize = "optimize";

        internal const string IdProgressWindowRewrite = "progress-window-rewrite";
        internal const string IdGestureFxLayerMove = "gesture_fx_layer_move";
        internal const string IdFixGestureParameterLayers = "fix_gesture_parameter_layers";
        internal const string IdMaskBaseFix = "mask_base_fix";
        internal const string IdAnimationSafeRename = "animation_safe_rename";
        internal const string IdPrefabOverrideRevert = "prefab_override_revert";
        internal const string IdRemoveExtraDescriptors = "remove_extra_descriptors";
        internal const string IdFixInvalidAnimator = "fix_invalid_animator";
        internal const string IdRemoveDefaultControllers = "remove_default_controllers";
        internal const string IdFixHumanoidHips = "fix_humanoid_hips";
        internal const string IdFixInvalidLayers = "fix_invalid_layers";
        internal const string IdFillUnsetPlayableLayers = "fill_unset_playable_layers";
        internal const string IdCleanupEmptyLayers = "cleanup_empty_layers";
        internal const string IdFixWriteDefaults = "fix_write_defaults";
        internal const string IdFixBadControllerParams = "fix_bad_controller_params";
        internal const string IdUniqueControllerNames = "unique_controller_names";
        internal const string IdUnsyncAapParameters = "unsync_aap_parameters";
        internal const string IdUnsyncVrcGlobals = "unsync_vrc_globals";
        internal const string IdLocalSyncedDrivers = "local_synced_drivers";
        internal const string IdFlattenTrees = "flatten_trees";
        internal const string IdLayerToTree = "layer_to_tree";
        internal const string IdFixPartiallyWeightedAaps = "fix_partially_weighted_aaps";
        internal const string IdFixTreeLength = "fix_tree_length";
        internal const string IdFixEmptyMotion = "fix_empty_motion";
        internal const string IdSeparateDescriptorBlendshapes = "separate_descriptor_blendshapes";
        internal const string IdFixAnimatedPhysbones = "fix_animated_physbones";
        internal const string IdFixParticleSystems = "fix_particle_systems";
        internal const string IdFixAudio = "fix_audio";
        internal const string IdActionConflictResolver = "action_conflict_resolver";
        internal const string IdTrackingConflictResolver = "tracking_conflict_resolver";
        internal const string IdFinalizeMenu = "finalize_menu";
        internal const string IdFixMenuIconTextures = "fix_menu_icon_textures";
        internal const string IdFixMipmapStreaming = "fix_mipmap_streaming";
        internal const string IdAddDebugParameter = "add_debug_parameter";
        internal const string IdHideAnnoyingGizmos = "hide_annoying_gizmos";
        internal const string IdParameterCompressor = "parameter_compressor";
        internal const string IdUpgradeToVrcConstraints = "upgrade_to_vrc_constraints";
        internal const string IdAutoUpgradeSps = "auto_upgrade_sps";
        internal const string IdBoundingBoxFix = "bounding_box_fix";
        internal const string IdOriginalContactsFix = "original_contacts_fix";
        internal const string IdAvatarPreprocessCleanup = "avatar_preprocess_cleanup";
        internal const string IdSuppressSdkWarnings = "suppress_sdk_warnings";
        internal const string IdSaneUnitySettings = "sane_unity_settings";
        internal const string IdPlaymodeSettings = "playmode_settings";
        internal const string IdKeepEditorOnlyLonger = "keep_editoronly_longer";
        internal const string IdSpsMenuMove = "sps_menu_move";
        internal const string IdSpsMenuMoveOnlyWhenUsed = "sps_menu_move_only_when_used";
        internal const string IdFixDebugHashSet = "fix_debug_hashset";
        internal const string IdFixMenuDupFolder = "fix_menu_dup_folder";
        internal const string IdOptimizeControllerNameDedup = "optimize_controller_name_dedup";
        internal const string IdDisableAnimationBindingReport = "disable_animation_binding_report";
        internal const string IdOptimizeProgressUpdates = "optimize_progress_updates";
        internal const string IdOptimizeGetComponent = "optimize_get_component";
        internal const string IdOptimizeShaderPropertyCache = "optimize_shader_property_cache";
        internal const string IdOptimizePreSaveVerifier = "optimize_presave_verifier";
        internal const string IdOptimizeMenuPathSplit = "optimize_menu_path_split";
        internal const string IdOptimizeAssetFilename = "optimize_asset_filename";
        internal const string IdOptimizeGizmoSelection = "optimize_gizmo_selection";
        internal const string IdOptimizeBlendshapeNames = "optimize_blendshape_names";
        internal const string IdHookAv3EmuAdvancedContactsFix = "hook_av_3_emu_advanced_contacts_fix";
        internal const string IdHookAv3EmuSyncTimeFix = "hook_av_3_emu_sync_time_fix";
        internal const string IdHookDisableGestureManagerPlayerId = "hook_disable_gesture_manager_player_id";
        internal const string IdHookFixGestureManagerAdvancedContacts = "hook_fix_gesture_manager_advanced_contacts";
        internal const string IdHookThryAutoAnchor = "hook_thry_auto_anchor";
        internal const string IdHookWholesomeSpsConfigurator = "hook_wholesome_sps_configurator";
        internal const string IdHookFixTxlPlayerLimit = "hook_fix_txl_player_limit";
        internal const string IdHookDisablePluginsWhenNotUploading = "hook_disable_plugins_when_not_uploading";
        internal const string IdHookAudioLinkPlayModeRefresh = "hook_audio_link_play_mode_refresh";
        internal const string IdHookAllowSdkControlPanelInPlayMode = "hook_allow_sdk_control_panel_in_play_mode";
        internal const string IdHookDefaultToBuilderTab = "hook_default_to_builder_tab";
        internal const string IdHookHideUnity2022Recommendation = "hook_hide_unity_2022_recommendation";
        internal const string IdHookHideXrSettings = "hook_hide_xr_settings";
        internal const string IdHookFixExpressionParameterInspector = "hook_fix_expression_parameter_inspector";
        internal const string IdHookFixInspectorSaving = "hook_fix_inspector_saving";
        internal const string IdHookFixLayerMaskUndo = "hook_fix_layer_mask_undo";
        internal const string IdHookFixDestroyedAvatarSelectorEntries = "hook_fix_destroyed_avatar_selector_entries";
        internal const string IdHookFixTestUploadThumbnailError = "hook_fix_test_upload_thumbnail_error";
        internal const string IdHookRefreshContactReceiverInspector = "hook_refresh_contact_receiver_inspector";
        internal const string IdHookRemoveDeadEditors = "hook_remove_dead_editors";
        internal const string IdHookSkipTmpEssentialsPrompt = "hook_skip_tmp_essentials_prompt";
        internal const string IdHookSuppressBlueprintWarning = "hook_suppress_blueprint_warning";
        internal const string IdHookFixVrcsdkValidatorWrongPlatform = "hook_fix_vrcsdk_validator_wrong_platform";
        internal const string IdHookAbortAfterClearingUnownedAvatar = "hook_abort_after_clearing_unowned_avatar";
        internal const string IdHookAllowMissingAnimator = "hook_allow_missing_animator";
        internal const string IdHookEditorMenu = "hook_editor_menu";
        internal const string IdHookAvatarComponentMenu = "hook_avatar_component_menu";
        internal const string IdHookCompactCollapsedInspectorHeaders = "hook_compact_collapsed_inspector_headers";
        internal const string IdHookCacheBlendTreeEditorParameterRanges = "hook_cache_blend_tree_editor_parameter_ranges";
        internal const string IdHookFixAnimatorLayerScroll = "hook_fix_animator_layer_scroll";
        internal const string IdHookFixBlendTreeParameterSync = "hook_fix_blend_tree_parameter_sync";
        internal const string IdHookFocusProjectOnAssetPing = "hook_focus_project_on_asset_ping";
        internal const string IdHookInputFieldOnValidateDuringRefresh = "hook_input_field_on_validate_during_refresh";
        internal const string IdHookOpenAnimationClip = "hook_open_animation_clip";
        internal const string IdHookPreventStateDragInLiveLink = "hook_prevent_state_drag_in_live_link";
        internal const string IdHookReleaseDisposedListBinding = "hook_release_disposed_list_binding";
        internal const string IdHookSpsSelectionOutline = "hook_sps_selection_outline";
        internal const string IdHookFixAnimatorPreviewBreakingInPlayMode = "hook_fix_animator_preview_breaking_in_play_mode";
        internal const string IdHookFixDupAnimatorWindow = "hook_fix_dup_animator_window";
        internal const string IdHookConstraintUpgrade = "hook_constraint_upgrade";
        internal const string IdHookCacheDynamicsParameterLookup = "hook_cache_dynamics_parameter_lookup";
        internal const string IdHookDisableColliderUpdateInPlayMode = "hook_disable_collider_update_in_play_mode";
        internal const string IdHookFixColliderMirroring = "hook_fix_collider_mirroring";
        internal const string IdHookFixContactManagerStopwatchNull = "hook_fix_contact_manager_stopwatch_null";
        internal const string IdHookFixContactPerformanceStats = "hook_fix_contact_performance_stats";
        internal const string IdHookFixContactsCrash = "hook_fix_contacts_crash";
        internal const string IdHookFixMaterialContactPlayerIds = "hook_fix_material_contact_player_ids";
        internal const string IdHookFixNotPlayingWarning = "hook_fix_not_playing_warning";
        internal const string IdHookFixOverlappingContactReceiver = "hook_fix_overlapping_contact_receiver";
        internal const string IdHookFixPendingContactReceiver = "hook_fix_pending_contact_receiver";
        internal const string IdHookFixVrcDynamicsNotWorking = "hook_fix_vrc_dynamics_not_working";
        internal const string IdHookFixVrcsdkNonenglishLocaleCrash = "hook_fix_vrcsdk_nonenglish_locale_crash";
        internal const string IdHookFixVrcsdkSavingEverythingOnDomainReload = "hook_fix_vrcsdk_saving_everything_on_domain_reload";
        internal const string IdHookFixXrSettingsSaving = "hook_fix_xr_settings_saving";
        internal const string IdHookSuppressAmplitudeErrors = "hook_suppress_amplitude_errors";
        internal const string IdHookWhitelistPatch = "hook_whitelist_patch";
        internal const string IdHookFixParallelImportSettings = "hook_fix_parallel_import_settings";
        internal const string IdHookRestoreUdonMaterialsForPlayMode = "hook_restore_udon_materials_for_play_mode";
        internal const string IdHookClientSimDestroyEditorOnlyFromStart = "hook_client_sim_destroy_editor_only_from_start";
        internal const string IdHookClientSimNetworkingUtilitiesReset = "hook_client_sim_networking_utilities_reset";
        internal const string IdHookClientSimPlayerObjectStorageSaveGate = "hook_client_sim_player_object_storage_save_gate";
        internal const string IdHookDisableUdonBehaviourOnDisableOutsidePlaymode = "hook_disable_udon_behaviour_on_disable_outside_playmode";
        internal const string IdHookFixBuildAndReloadDoesntSetBuildFlag = "hook_fix_build_and_reload_doesnt_set_build_flag";
        internal const string IdHookSpeedUpUdonSharpUpgrades = "hook_speed_up_udon_sharp_upgrades";
        internal const string IdHookSuppressUdonConsoleSpam = "hook_suppress_udon_console_spam";
        internal const string IdHookUdonSharpCreateScriptSavePanel = "hook_udon_sharp_create_script_save_panel";
        internal const string IdHookUdonSharpInspectorFirstDrawFix = "hook_udon_sharp_inspector_first_draw_fix";
        internal const string IdHookValueCannotBeNullFix = "hook_value_cannot_be_null_fix";
        internal const string IdHookDisableAutoSave = "hook_disable_auto_save";
        internal const string IdHookDoNotImportBadPackages = "hook_do_not_import_bad_packages";
        internal const string IdHookFixEditorFontAtlas = "hook_fix_editor_font_atlas";
        internal const string IdHookFixMissingScripts = "hook_fix_missing_scripts";
        internal const string IdHookFixNullTransformAccessArrayWarning = "hook_fix_null_transform_access_array_warning";
        internal const string IdHookFixUnityWakeUpException = "hook_fix_unity_wake_up_exception";
        internal const string IdHookSkipAssetPostprocessorsForVrcfAssetWrites = "hook_skip_asset_postprocessors_for_vrcf_asset_writes";
        internal const string IdHookPrefabFix = "hook_prefab_fix";
        internal const string IdHookRunPreprocessorsOnlyOncePatch = "hook_run_preprocessors_only_once_patch";
        internal const string IdHookLogAvatarPreprocessors = "hook_log_avatar_preprocessors";
        internal const string IdHookPreventComponentDeletion = "hook_prevent_component_deletion";
        internal const string IdHookWhenBlueprintIdReady = "hook_when_blueprint_id_ready";

        internal static readonly string[] GroupOrder =
        {
            GroupWindow, GroupOptimize, GroupFixes, GroupAvatar, GroupControllers, GroupAssets, GroupHooks
        };

        internal static readonly VRCFuryDisablerToggle[] Toggles =
        {
            new(IdProgressWindowRewrite, "label.vrcfury_disabler.progress_window_rewrite", GroupWindow),
            new(IdGestureFxLayerMove, "label.vrcfury_disabler.gesture_fx_layer_move", GroupAvatar),
            new(IdFixGestureParameterLayers, "label.vrcfury_disabler.fix_gesture_parameter_layers", GroupFixes),
            new(IdMaskBaseFix, "label.vrcfury_disabler.mask_base_fix", GroupAvatar),
            new(IdAnimationSafeRename, "label.vrcfury_disabler.animation_safe_rename", GroupAvatar),
            new(IdPrefabOverrideRevert, "label.vrcfury_disabler.prefab_override_revert", GroupAvatar),
            new(IdRemoveExtraDescriptors, "label.vrcfury_disabler.remove_extra_descriptors", GroupAvatar),
            new(IdFixInvalidAnimator, "label.vrcfury_disabler.fix_invalid_animator", GroupAvatar),
            new(IdFixDebugHashSet, "label.vrcfury_disabler.fix_debug_hashset", GroupFixes),
            new(IdRemoveDefaultControllers, "label.vrcfury_disabler.remove_default_controllers", GroupAvatar),
            new(IdFixHumanoidHips, "label.vrcfury_disabler.fix_humanoid_hips", GroupAvatar),
            new(IdFixInvalidLayers, "label.vrcfury_disabler.fix_invalid_layers", GroupAvatar),
            new(IdFillUnsetPlayableLayers, "label.vrcfury_disabler.fill_unset_playable_layers", GroupAvatar),
            new(IdCleanupEmptyLayers, "label.vrcfury_disabler.cleanup_empty_layers", GroupAvatar),
            new(IdFixWriteDefaults, "label.vrcfury_disabler.fix_write_defaults", GroupAvatar),
            new(IdFixBadControllerParams, "label.vrcfury_disabler.fix_bad_controller_params", GroupAvatar),
            new(IdUniqueControllerNames, "label.vrcfury_disabler.unique_controller_names", GroupAvatar),
            new(IdUnsyncAapParameters, "label.vrcfury_disabler.unsync_aap_parameters", GroupControllers),
            new(IdUnsyncVrcGlobals, "label.vrcfury_disabler.unsync_vrc_globals", GroupControllers),
            new(IdLocalSyncedDrivers, "label.vrcfury_disabler.local_synced_drivers", GroupControllers),
            new(IdFlattenTrees, "label.vrcfury_disabler.flatten_trees", GroupControllers),
            new(IdLayerToTree, "label.vrcfury_disabler.layer_to_tree", GroupControllers),
            new(IdFixPartiallyWeightedAaps, "label.vrcfury_disabler.fix_partially_weighted_aaps", GroupControllers),
            new(IdFixTreeLength, "label.vrcfury_disabler.fix_tree_length", GroupControllers),
            new(IdFixEmptyMotion, "label.vrcfury_disabler.fix_empty_motion", GroupControllers), new(
                IdSeparateDescriptorBlendshapes,
                "label.vrcfury_disabler.separate_descriptor_blendshapes", GroupControllers),
            new(IdActionConflictResolver, "label.vrcfury_disabler.action_conflict_resolver", GroupControllers),
            new(IdTrackingConflictResolver, "label.vrcfury_disabler.tracking_conflict_resolver", GroupControllers),
            new(IdFinalizeMenu, "label.vrcfury_disabler.finalize_menu", GroupControllers),
            new(IdFixAnimatedPhysbones, "label.vrcfury_disabler.fix_animated_physbones", GroupAssets),
            new(IdFixParticleSystems, "label.vrcfury_disabler.fix_particle_systems", GroupAssets),
            new(IdFixAudio, "label.vrcfury_disabler.fix_audio", GroupAssets),
            new(IdFixMenuIconTextures, "label.vrcfury_disabler.fix_menu_icon_textures", GroupAssets),
            new(IdFixMenuDupFolder, "label.vrcfury_disabler.fix_menu_dup_folder", GroupFixes),
            new(IdFixMipmapStreaming, "label.vrcfury_disabler.fix_mipmap_streaming", GroupAssets),
            new(IdAddDebugParameter, "label.vrcfury_disabler.add_debug_parameter", GroupAssets),
            new(IdHideAnnoyingGizmos, "label.vrcfury_disabler.hide_annoying_gizmos", GroupAssets),
            new(IdSpsMenuMove, "label.vrcfury_disabler.sps_menu_move", GroupAssets),
            new(IdSpsMenuMoveOnlyWhenUsed, "label.vrcfury_disabler.sps_menu_move_only_when_used", GroupFixes),
            new(IdParameterCompressor, "label.vrcfury_disabler.parameter_compressor", GroupHooks),
            new(IdUpgradeToVrcConstraints, "label.vrcfury_disabler.upgrade_to_vrc_constraints", GroupHooks),
            new(IdAutoUpgradeSps, "label.vrcfury_disabler.auto_upgrade_sps", GroupHooks),
            new(IdBoundingBoxFix, "label.vrcfury_disabler.bounding_box_fix", GroupHooks),
            new(IdOriginalContactsFix, "label.vrcfury_disabler.original_contacts_fix", GroupHooks),
            new(IdAvatarPreprocessCleanup, "label.vrcfury_disabler.avatar_preprocess_cleanup", GroupHooks),
            new(IdSuppressSdkWarnings, "label.vrcfury_disabler.suppress_sdk_warnings", GroupHooks),
            new(IdSaneUnitySettings, "label.vrcfury_disabler.sane_unity_settings", GroupHooks,
                requiresReload: true),
            new(IdPlaymodeSettings, "label.vrcfury_disabler.playmode_settings", GroupHooks,
                requiresReload: true),
            new(IdKeepEditorOnlyLonger, "label.vrcfury_disabler.keep_editoronly_longer", GroupHooks,
                requiresReload: true),
            new(IdHookAv3EmuAdvancedContactsFix, "label.vrcfury_disabler.hook_av_3_emu_advanced_contacts_fix", GroupHooks, requiresReload: true),
            new(IdHookAv3EmuSyncTimeFix, "label.vrcfury_disabler.hook_av_3_emu_sync_time_fix", GroupHooks, requiresReload: true),
            new(IdHookDisableGestureManagerPlayerId, "label.vrcfury_disabler.hook_disable_gesture_manager_player_id", GroupHooks, requiresReload: true),
            new(IdHookFixGestureManagerAdvancedContacts, "label.vrcfury_disabler.hook_fix_gesture_manager_advanced_contacts", GroupHooks, requiresReload: true),
            new(IdHookThryAutoAnchor, "label.vrcfury_disabler.hook_thry_auto_anchor", GroupHooks, requiresReload: true),
            new(IdHookWholesomeSpsConfigurator, "label.vrcfury_disabler.hook_wholesome_sps_configurator", GroupHooks, requiresReload: true),
            new(IdHookFixTxlPlayerLimit, "label.vrcfury_disabler.hook_fix_txl_player_limit", GroupHooks, requiresReload: true),
            new(IdHookDisablePluginsWhenNotUploading, "label.vrcfury_disabler.hook_disable_plugins_when_not_uploading", GroupHooks, requiresReload: true),
            new(IdHookAudioLinkPlayModeRefresh, "label.vrcfury_disabler.hook_audio_link_play_mode_refresh", GroupHooks, requiresReload: true),
            new(IdHookAllowSdkControlPanelInPlayMode, "label.vrcfury_disabler.hook_allow_sdk_control_panel_in_play_mode", GroupHooks, requiresReload: true),
            new(IdHookDefaultToBuilderTab, "label.vrcfury_disabler.hook_default_to_builder_tab", GroupHooks, requiresReload: true),
            new(IdHookHideUnity2022Recommendation, "label.vrcfury_disabler.hook_hide_unity_2022_recommendation", GroupHooks, requiresReload: true),
            new(IdHookHideXrSettings, "label.vrcfury_disabler.hook_hide_xr_settings", GroupHooks, requiresReload: true),
            new(IdHookFixExpressionParameterInspector, "label.vrcfury_disabler.hook_fix_expression_parameter_inspector", GroupHooks, requiresReload: true),
            new(IdHookFixInspectorSaving, "label.vrcfury_disabler.hook_fix_inspector_saving", GroupHooks, requiresReload: true),
            new(IdHookFixLayerMaskUndo, "label.vrcfury_disabler.hook_fix_layer_mask_undo", GroupHooks, requiresReload: true),
            new(IdHookFixDestroyedAvatarSelectorEntries, "label.vrcfury_disabler.hook_fix_destroyed_avatar_selector_entries", GroupHooks, requiresReload: true),
            new(IdHookFixTestUploadThumbnailError, "label.vrcfury_disabler.hook_fix_test_upload_thumbnail_error", GroupHooks, requiresReload: true),
            new(IdHookRefreshContactReceiverInspector, "label.vrcfury_disabler.hook_refresh_contact_receiver_inspector", GroupHooks, requiresReload: true),
            new(IdHookRemoveDeadEditors, "label.vrcfury_disabler.hook_remove_dead_editors", GroupHooks, requiresReload: true),
            new(IdHookSkipTmpEssentialsPrompt, "label.vrcfury_disabler.hook_skip_tmp_essentials_prompt", GroupHooks, requiresReload: true),
            new(IdHookSuppressBlueprintWarning, "label.vrcfury_disabler.hook_suppress_blueprint_warning", GroupHooks, requiresReload: true),
            new(IdHookFixVrcsdkValidatorWrongPlatform, "label.vrcfury_disabler.hook_fix_vrcsdk_validator_wrong_platform", GroupHooks, requiresReload: true),
            new(IdHookAbortAfterClearingUnownedAvatar, "label.vrcfury_disabler.hook_abort_after_clearing_unowned_avatar", GroupHooks, requiresReload: true),
            new(IdHookAllowMissingAnimator, "label.vrcfury_disabler.hook_allow_missing_animator", GroupHooks, requiresReload: true),
            new(IdHookEditorMenu, "label.vrcfury_disabler.hook_editor_menu", GroupHooks, requiresReload: true),
            new(IdHookAvatarComponentMenu, "label.vrcfury_disabler.hook_avatar_component_menu", GroupHooks, requiresReload: true),
            new(IdHookCompactCollapsedInspectorHeaders, "label.vrcfury_disabler.hook_compact_collapsed_inspector_headers", GroupHooks, requiresReload: true),
            new(IdHookCacheBlendTreeEditorParameterRanges, "label.vrcfury_disabler.hook_cache_blend_tree_editor_parameter_ranges", GroupHooks, requiresReload: true),
            new(IdHookFixAnimatorLayerScroll, "label.vrcfury_disabler.hook_fix_animator_layer_scroll", GroupHooks, requiresReload: true),
            new(IdHookFixBlendTreeParameterSync, "label.vrcfury_disabler.hook_fix_blend_tree_parameter_sync", GroupHooks, requiresReload: true),
            new(IdHookFocusProjectOnAssetPing, "label.vrcfury_disabler.hook_focus_project_on_asset_ping", GroupHooks, requiresReload: true),
            new(IdHookInputFieldOnValidateDuringRefresh, "label.vrcfury_disabler.hook_input_field_on_validate_during_refresh", GroupHooks, requiresReload: true),
            new(IdHookOpenAnimationClip, "label.vrcfury_disabler.hook_open_animation_clip", GroupHooks, requiresReload: true),
            new(IdHookPreventStateDragInLiveLink, "label.vrcfury_disabler.hook_prevent_state_drag_in_live_link", GroupHooks, requiresReload: true),
            new(IdHookReleaseDisposedListBinding, "label.vrcfury_disabler.hook_release_disposed_list_binding", GroupHooks, requiresReload: true),
            new(IdHookSpsSelectionOutline, "label.vrcfury_disabler.hook_sps_selection_outline", GroupHooks, requiresReload: true),
            new(IdHookFixAnimatorPreviewBreakingInPlayMode, "label.vrcfury_disabler.hook_fix_animator_preview_breaking_in_play_mode", GroupHooks, requiresReload: true),
            new(IdHookFixDupAnimatorWindow, "label.vrcfury_disabler.hook_fix_dup_animator_window", GroupHooks, requiresReload: true),
            new(IdHookConstraintUpgrade, "label.vrcfury_disabler.hook_constraint_upgrade", GroupHooks, requiresReload: true),
            new(IdHookCacheDynamicsParameterLookup, "label.vrcfury_disabler.hook_cache_dynamics_parameter_lookup", GroupHooks, requiresReload: true),
            new(IdHookDisableColliderUpdateInPlayMode, "label.vrcfury_disabler.hook_disable_collider_update_in_play_mode", GroupHooks, requiresReload: true),
            new(IdHookFixColliderMirroring, "label.vrcfury_disabler.hook_fix_collider_mirroring", GroupHooks, requiresReload: true),
            new(IdHookFixContactManagerStopwatchNull, "label.vrcfury_disabler.hook_fix_contact_manager_stopwatch_null", GroupHooks, requiresReload: true),
            new(IdHookFixContactPerformanceStats, "label.vrcfury_disabler.hook_fix_contact_performance_stats", GroupHooks, requiresReload: true),
            new(IdHookFixContactsCrash, "label.vrcfury_disabler.hook_fix_contacts_crash", GroupHooks, requiresReload: true),
            new(IdHookFixMaterialContactPlayerIds, "label.vrcfury_disabler.hook_fix_material_contact_player_ids", GroupHooks, requiresReload: true),
            new(IdHookFixNotPlayingWarning, "label.vrcfury_disabler.hook_fix_not_playing_warning", GroupHooks, requiresReload: true),
            new(IdHookFixOverlappingContactReceiver, "label.vrcfury_disabler.hook_fix_overlapping_contact_receiver", GroupHooks, requiresReload: true),
            new(IdHookFixPendingContactReceiver, "label.vrcfury_disabler.hook_fix_pending_contact_receiver", GroupHooks, requiresReload: true),
            new(IdHookFixVrcDynamicsNotWorking, "label.vrcfury_disabler.hook_fix_vrc_dynamics_not_working", GroupHooks, requiresReload: true),
            new(IdHookFixVrcsdkNonenglishLocaleCrash, "label.vrcfury_disabler.hook_fix_vrcsdk_nonenglish_locale_crash", GroupHooks, requiresReload: true),
            new(IdHookFixVrcsdkSavingEverythingOnDomainReload, "label.vrcfury_disabler.hook_fix_vrcsdk_saving_everything_on_domain_reload", GroupHooks, requiresReload: true),
            new(IdHookFixXrSettingsSaving, "label.vrcfury_disabler.hook_fix_xr_settings_saving", GroupHooks, requiresReload: true),
            new(IdHookSuppressAmplitudeErrors, "label.vrcfury_disabler.hook_suppress_amplitude_errors", GroupHooks, requiresReload: true),
            new(IdHookWhitelistPatch, "label.vrcfury_disabler.hook_whitelist_patch", GroupHooks, requiresReload: true),
            new(IdHookFixParallelImportSettings, "label.vrcfury_disabler.hook_fix_parallel_import_settings", GroupHooks, requiresReload: true),
            new(IdHookRestoreUdonMaterialsForPlayMode, "label.vrcfury_disabler.hook_restore_udon_materials_for_play_mode", GroupHooks, requiresReload: true),
            new(IdHookClientSimDestroyEditorOnlyFromStart, "label.vrcfury_disabler.hook_client_sim_destroy_editor_only_from_start", GroupHooks, requiresReload: true),
            new(IdHookClientSimNetworkingUtilitiesReset, "label.vrcfury_disabler.hook_client_sim_networking_utilities_reset", GroupHooks, requiresReload: true),
            new(IdHookClientSimPlayerObjectStorageSaveGate, "label.vrcfury_disabler.hook_client_sim_player_object_storage_save_gate", GroupHooks, requiresReload: true),
            new(IdHookDisableUdonBehaviourOnDisableOutsidePlaymode, "label.vrcfury_disabler.hook_disable_udon_behaviour_on_disable_outside_playmode", GroupHooks, requiresReload: true),
            new(IdHookFixBuildAndReloadDoesntSetBuildFlag, "label.vrcfury_disabler.hook_fix_build_and_reload_doesnt_set_build_flag", GroupHooks, requiresReload: true),
            new(IdHookSpeedUpUdonSharpUpgrades, "label.vrcfury_disabler.hook_speed_up_udon_sharp_upgrades", GroupHooks, requiresReload: true),
            new(IdHookSuppressUdonConsoleSpam, "label.vrcfury_disabler.hook_suppress_udon_console_spam", GroupHooks, requiresReload: true),
            new(IdHookUdonSharpCreateScriptSavePanel, "label.vrcfury_disabler.hook_udon_sharp_create_script_save_panel", GroupHooks, requiresReload: true),
            new(IdHookUdonSharpInspectorFirstDrawFix, "label.vrcfury_disabler.hook_udon_sharp_inspector_first_draw_fix", GroupHooks, requiresReload: true),
            new(IdHookValueCannotBeNullFix, "label.vrcfury_disabler.hook_value_cannot_be_null_fix", GroupHooks, requiresReload: true),
            new(IdHookDisableAutoSave, "label.vrcfury_disabler.hook_disable_auto_save", GroupHooks, requiresReload: true),
            new(IdHookDoNotImportBadPackages, "label.vrcfury_disabler.hook_do_not_import_bad_packages", GroupHooks, requiresReload: true),
            new(IdHookFixEditorFontAtlas, "label.vrcfury_disabler.hook_fix_editor_font_atlas", GroupHooks, requiresReload: true),
            new(IdHookFixMissingScripts, "label.vrcfury_disabler.hook_fix_missing_scripts", GroupHooks, requiresReload: true),
            new(IdHookFixNullTransformAccessArrayWarning, "label.vrcfury_disabler.hook_fix_null_transform_access_array_warning", GroupHooks, requiresReload: true),
            new(IdHookFixUnityWakeUpException, "label.vrcfury_disabler.hook_fix_unity_wake_up_exception", GroupHooks, requiresReload: true),
            new(IdHookSkipAssetPostprocessorsForVrcfAssetWrites, "label.vrcfury_disabler.hook_skip_asset_postprocessors_for_vrcf_asset_writes", GroupHooks, requiresReload: true),
            new(IdHookPrefabFix, "label.vrcfury_disabler.hook_prefab_fix", GroupHooks, requiresReload: true),
            new(IdHookRunPreprocessorsOnlyOncePatch, "label.vrcfury_disabler.hook_run_preprocessors_only_once_patch", GroupHooks, requiresReload: true),
            new(IdHookLogAvatarPreprocessors, "label.vrcfury_disabler.hook_log_avatar_preprocessors", GroupHooks, requiresReload: true),
            new(IdHookPreventComponentDeletion, "label.vrcfury_disabler.hook_prevent_component_deletion", GroupHooks, requiresReload: true),
            new(IdHookWhenBlueprintIdReady, "label.vrcfury_disabler.hook_when_blueprint_id_ready", GroupHooks, requiresReload: true),
            new(
                IdOptimizeControllerNameDedup,
                "label.vrcfury_disabler.optimize_controller_name_dedup", GroupOptimize),
            new(IdDisableAnimationBindingReport,
                "label.vrcfury_disabler.disable_animation_binding_report", GroupOptimize),
            new(IdOptimizeProgressUpdates, "label.vrcfury_disabler.optimize_progress_updates", GroupOptimize),
            new(IdOptimizeGetComponent, "label.vrcfury_disabler.optimize_get_component", GroupOptimize), new(
                IdOptimizeShaderPropertyCache, "label.vrcfury_disabler.optimize_shader_property_cache",
                GroupOptimize),
            new(IdOptimizePreSaveVerifier, "label.vrcfury_disabler.optimize_presave_verifier", GroupOptimize),
            new(IdOptimizeMenuPathSplit, "label.vrcfury_disabler.optimize_menu_path_split", GroupOptimize),
            new(IdOptimizeAssetFilename, "label.vrcfury_disabler.optimize_asset_filename", GroupOptimize),
            new(IdOptimizeGizmoSelection, "label.vrcfury_disabler.optimize_gizmo_selection", GroupOptimize),
            new(IdOptimizeBlendshapeNames, "label.vrcfury_disabler.optimize_blendshape_names", GroupOptimize),
        };

        internal static bool AnyEnabled => Toggles.Any(toggle => Get(toggle.Id));

        internal static bool ProgressWindowRewriteEnabled
        {
            get => Get(IdProgressWindowRewrite);
            set => Set(IdProgressWindowRewrite, value);
        }

        internal static event Action<string, bool>? Changed;
        internal static event Action<bool>? PendingReloadChanged;

        private static Dictionary<string, bool>? _reloadBaseline;
        private static bool _hasPendingReload;

        internal static bool HasPendingReload
        {
            get
            {
                EnsureReloadBaseline();
                return _hasPendingReload;
            }
        }

        internal static bool Get(string id) => EditorPrefs.GetBool(Prefix + id, false);

        internal static void Set(string id, bool value)
        {
            EnsureReloadBaseline();
            EditorPrefs.SetBool(Prefix + id, value);
            Changed?.Invoke(id, value);
            UpdatePendingReload();
        }

        internal static void SetMany(IEnumerable<string> ids, bool value)
        {
            EnsureReloadBaseline();
            var list = ids.ToList();
            if (list.Count == 0) return;
            foreach (var id in list) EditorPrefs.SetBool(Prefix + id, value);
            foreach (var id in list) Changed?.Invoke(id, value);
            UpdatePendingReload();
        }

        private static void EnsureReloadBaseline()
        {
            if (_reloadBaseline != null) return;
            _reloadBaseline = new Dictionary<string, bool>(StringComparer.Ordinal);
            foreach (var toggle in Toggles.Where(toggle => toggle.RequiresReload))
                _reloadBaseline[toggle.Id] = EditorPrefs.GetBool(Prefix + toggle.Id, false);
            _hasPendingReload = false;
        }

        private static void UpdatePendingReload()
        {
            EnsureReloadBaseline();
            if (_reloadBaseline == null) return;
            var pending = _reloadBaseline.Any(pair => EditorPrefs.GetBool(Prefix + pair.Key, false) != pair.Value);
            if (_hasPendingReload == pending) return;
            _hasPendingReload = pending;
            PendingReloadChanged?.Invoke(pending);
        }

        internal static string GroupLabelKey(string groupKey) => "label.vrcfury_disabler.group." + groupKey;
    }
}
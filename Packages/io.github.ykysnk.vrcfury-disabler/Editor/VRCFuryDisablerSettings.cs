using System;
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
        internal const string IdHooksAv3Gesture = "hooks_av3_gesture";
        internal const string IdHooksOtherPackages = "hooks_other_packages";
        internal const string IdHooksSdkUi = "hooks_sdk_ui";
        internal const string IdHooksUnityUi = "hooks_unity_ui";
        internal const string IdHooksSdkAvatarFixes = "hooks_sdk_avatar_fixes";
        internal const string IdHooksSdkWorldFixes = "hooks_sdk_world_fixes";
        internal const string IdHooksUnityFixes = "hooks_unity_fixes";
        internal const string IdHooksInternalBuild = "hooks_internal_build";

        internal static readonly string[] HookGroupIds =
        {
            IdHooksAv3Gesture,
            IdHooksOtherPackages,
            IdHooksSdkUi,
            IdHooksUnityUi,
            IdHooksSdkAvatarFixes,
            IdHooksSdkWorldFixes,
            IdHooksUnityFixes,
            IdHooksInternalBuild,
        };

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
            new(IdHooksAv3Gesture, "label.vrcfury_disabler.hooks_av3_gesture", GroupHooks,
                requiresReload: true),
            new(IdHooksOtherPackages, "label.vrcfury_disabler.hooks_other_packages", GroupHooks,
                requiresReload: true),
            new(IdHooksSdkUi, "label.vrcfury_disabler.hooks_sdk_ui", GroupHooks, requiresReload: true),
            new(IdHooksUnityUi, "label.vrcfury_disabler.hooks_unity_ui", GroupHooks, requiresReload: true),
            new(IdHooksSdkAvatarFixes, "label.vrcfury_disabler.hooks_sdk_avatar_fixes", GroupHooks,
                requiresReload: true),
            new(IdHooksSdkWorldFixes, "label.vrcfury_disabler.hooks_sdk_world_fixes", GroupHooks,
                requiresReload: true),
            new(IdHooksUnityFixes, "label.vrcfury_disabler.hooks_unity_fixes", GroupHooks,
                requiresReload: true),
            new(IdHooksInternalBuild, "label.vrcfury_disabler.hooks_internal_build", GroupHooks,
                requiresReload: true), new(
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

        internal static bool Get(string id) => EditorPrefs.GetBool(Prefix + id, false);

        internal static void Set(string id, bool value)
        {
            EditorPrefs.SetBool(Prefix + id, value);
            Changed?.Invoke(id, value);
        }

        internal static string GroupLabelKey(string groupKey) => "label.vrcfury_disabler.group." + groupKey;
    }
}
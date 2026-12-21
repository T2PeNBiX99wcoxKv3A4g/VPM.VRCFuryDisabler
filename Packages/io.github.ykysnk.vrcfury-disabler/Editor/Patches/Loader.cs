using System;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Loads every patch group of the package. Each group is a <see cref="Patch{T}" /> in its own file and
    ///     exposes its switch or switches through its own <see cref="Patch{T}.Enabled" /> property.
    /// </summary>
    internal sealed class Loader : PatchLoader<Loader>
    {
        private static Loader? _active;

        public override string QualifiedName => "io.github.ykysnk.vrcfury-disabler.patches";
        public override string DisplayName => "VRCFury Disabler Patches";

        public override void Load(Harmony harmony)
        {
            _active = this;
            Reload();
        }

        public override void Unload(Harmony harmony)
        {
            _active = null;
        }

        internal static void SyncWithSettings()
        {
            _active?.Reload();
        }

        private void Reload()
        {
            var harmony = ThisHarmony;
            if (harmony == null) return;

            try
            {
                harmony.UnpatchAll(harmony.Id);
                RunAll();
            }
            catch (Exception e)
            {
                try
                {
                    harmony.UnpatchAll(harmony.Id);
                }
                catch
                {
                    // Keep the original error visible; a failed cleanup will be retried on the next sync.
                }
                Utils.LogError(nameof(Loader), $"Failed to update patches: {e.Message}\n{e.StackTrace}");
            }
        }

        private void RunAll()
        {
            Run(VRCFuryBuilderPatch.Instance);
            Run(ApplyVrcfuryHookPatch.Instance);
            Run(FixMasksServicePatch.Instance);
            Run(MenuManagerPatch.Instance);
            Run(AnimationSafeRenamePatch.Instance);
            Run(PrefabOverrideRevertPatch.Instance);
            Run(RemoveExtraDescriptorsPatch.Instance);
            Run(FixInvalidAnimatorPatch.Instance);
            Run(FixDebugHashSetPatch.Instance);
            Run(RemoveDefaultControllersPatch.Instance);
            Run(FixHumanoidHipsPatch.Instance);
            Run(FixInvalidLayersPatch.Instance);
            Run(FillUnsetPlayableLayersPatch.Instance);
            Run(CleanupEmptyLayersPatch.Instance);
            Run(FixWriteDefaultsPatch.Instance);
            Run(FixBadControllerParamsPatch.Instance);

            Run(UnsyncAapParametersPatch.Instance);
            Run(UnsyncVrcGlobalsPatch.Instance);
            Run(LocalSyncedDriversPatch.Instance);
            Run(FlattenTreesPatch.Instance);
            Run(LayerToTreePatch.Instance);
            Run(FixPartiallyWeightedAapsPatch.Instance);
            Run(FixTreeLengthPatch.Instance);
            Run(FixEmptyMotionPatch.Instance);
            Run(SeparateDescriptorBlendshapesPatch.Instance);
            Run(ActionConflictResolverPatch.Instance);
            Run(TrackingConflictResolverPatch.Instance);
            Run(FinalizeMenuPatch.Instance);
            Run(FixAnimatedPhysbonesPatch.Instance);
            Run(RendererExtensionsPatch.Instance);
            Run(FixParticleSystemsPatch.Instance);
            Run(FixAudioPatch.Instance);
            Run(FixMenuIconTexturesPatch.Instance);
            Run(VRCFuryAssetDatabasePatch.Instance);
            Run(FixMipmapStreamingPatch.Instance);
            Run(AddDebugParameterPatch.Instance);
            Run(HideAnnoyingGizmosPatch.Instance);
            Run(SpsMenuMovePatch.Instance);
            Run(ParameterCompressorPatch.Instance);
            Run(UpgradeToVrcConstraintsPatch.Instance);
            Run(AutoUpgradeSpsPatch.Instance);
            Run(BoundingBoxFixPatch.Instance);
            Run(OriginalContactsFixPatch.Instance);
            Run(AvatarPreprocessCleanupPatch.Instance);
            Run(SuppressSdkWarningsPatch.Instance);
            Run(SaneUnitySettingsPatch.Instance);
            Run(PlaymodeSettingsPatch.Instance);
            Run(KeepEditorOnlyLongerPatch.Instance);
            Run(VFInitFilterPatch.Instance);
            Run(AudioLinkPlayModeRefreshPatch.Instance);
            Run(FixParallelImportSettingsPatch.Instance);
            Run(MakeControllerNamesUniqueServicePatch.Instance);
            Run(AnimationBindingReportServicePatch.Instance);
            Run(AvatarBindingStateServicePatch.Instance);
            Run(OptimizeProgressUpdatesPatch.Instance);
            Run(OptimizeGetComponentPatch.Instance);
            Run(VRCFuryHideGizmoUnlessSelectedPatch.Instance);
            Run(OptimizeShaderPropertyCachePatch.Instance);
            Run(OptimizePreSaveVerifierPatch.Instance);
        }
    }
}

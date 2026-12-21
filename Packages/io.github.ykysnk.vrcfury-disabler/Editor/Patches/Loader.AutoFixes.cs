using System;
using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed partial class Loader
    {
        internal sealed class GestureFxLayerMovePatch : Patch<GestureFxLayerMovePatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixMasksService", "FixGestureFxConflict");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class MaskBaseFixPatch : Patch<MaskBaseFixPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixMasksService", "FixMasks");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class AnimationSafeRenamePatch : Patch<AnimationSafeRenamePatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAnimationSafeRename);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.EnsureAnimationSafeNamesService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class PrefabOverrideRevertPatch : Patch<PrefabOverrideRevertPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdPrefabOverrideRevert);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Builder.VRCFPrefabFixer", "Fix");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class RemoveExtraDescriptorsPatch : Patch<RemoveExtraDescriptorsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdRemoveExtraDescriptors);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.RemoveExtraDescriptorsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixInvalidAnimatorPatch : Patch<FixInvalidAnimatorPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixInvalidAnimator);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixInvalidAnimatorService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class RemoveDefaultControllersPatch : Patch<RemoveDefaultControllersPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdRemoveDefaultControllers);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.RemoveDefaultControllersService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixHumanoidHipsPatch : Patch<FixHumanoidHipsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixHumanoidHips);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixHumanoidHipsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixInvalidLayersPatch : Patch<FixInvalidLayersPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixInvalidLayers);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixDoubleFxService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FillUnsetPlayableLayersPatch : Patch<FillUnsetPlayableLayersPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFillUnsetPlayableLayers);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.NoUnsetPlayableLayersService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class CleanupEmptyLayersPatch : Patch<CleanupEmptyLayersPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdCleanupEmptyLayers);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.CleanupEmptyLayersService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixBadControllerParamsPatch : Patch<FixBadControllerParamsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixBadControllerParams);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.NoBadControllerParamsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class UniqueControllerNamesPatch : Patch<UniqueControllerNamesPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUniqueControllerNames);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.MakeControllerNamesUniqueService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class UnsyncAapParametersPatch : Patch<UnsyncAapParametersPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUnsyncAapParameters);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.DisableSyncForAapsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class UnsyncVrcGlobalsPatch : Patch<UnsyncVrcGlobalsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUnsyncVrcGlobals);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.RemoveVrcGlobalsFromExpressionParamsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class LocalSyncedDriversPatch : Patch<LocalSyncedDriversPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdLocalSyncedDrivers);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.MakeAllSyncedDriversLocalService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FlattenTreesPatch : Patch<FlattenTreesPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFlattenTrees);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.TreeFlatteningService", "Optimize");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class LayerToTreePatch : Patch<LayerToTreePatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdLayerToTree);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.LayerToTreeService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixPartiallyWeightedAapsPatch : Patch<FixPartiallyWeightedAapsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixPartiallyWeightedAaps);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixPartiallyWeightedAapsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixTreeLengthPatch : Patch<FixTreeLengthPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixTreeLength);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixTreeLengthService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixEmptyMotionPatch : Patch<FixEmptyMotionPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixEmptyMotion);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixEmptyMotionService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class SeparateDescriptorBlendshapesPatch : Patch<SeparateDescriptorBlendshapesPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSeparateDescriptorBlendshapes);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.SeparateDescriptorBlendshapesService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixAnimatedPhysbonesPatch : Patch<FixAnimatedPhysbonesPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixAnimatedPhysbones);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixAnimatedPhysbonesService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixParticleSystemsPatch : Patch<FixParticleSystemsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixParticleSystems);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.ParticleSystemFixService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixAudioPatch : Patch<FixAudioPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixAudio);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixAudioService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class ActionConflictResolverPatch : Patch<ActionConflictResolverPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdActionConflictResolver);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.ActionConflictResolverService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class TrackingConflictResolverPatch : Patch<TrackingConflictResolverPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdTrackingConflictResolver);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.TrackingConflictResolverService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FinalizeMenuPatch : Patch<FinalizeMenuPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFinalizeMenu);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FinalizeMenuService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixMenuIconTexturesPatch : Patch<FixMenuIconTexturesPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuIconTextures);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixMenuIconTexturesService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixMipmapStreamingPatch : Patch<FixMipmapStreamingPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMipmapStreaming);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FixMipmapStreamingService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class AddDebugParameterPatch : Patch<AddDebugParameterPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAddDebugParameter);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.AddDebugParamService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class HideAnnoyingGizmosPatch : Patch<HideAnnoyingGizmosPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdHideAnnoyingGizmos);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class CollectExistingComponents : PatchMethod<CollectExistingComponents>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.HideAnnoyingGizmosService", "CollectExistingComponents");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

            [UsedImplicitly]
            private sealed class HideAddedComponents : PatchMethod<HideAddedComponents>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.HideAnnoyingGizmosService", "HideAddedComponents");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class SpsMenuMovePatch : Patch<SpsMenuMovePatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.SpsOptionsService", "MoveMenus");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class ParameterCompressorPatch : Patch<ParameterCompressorPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdParameterCompressor);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.Compressor.ParameterCompressorService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class UpgradeToVrcConstraintsPatch : Patch<UpgradeToVrcConstraintsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUpgradeToVrcConstraints);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.UpgradeToVrcConstraintsService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class AutoUpgradeSpsPatch : Patch<AutoUpgradeSpsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAutoUpgradeSps);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.SpsAutoUpgradeService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class BoundingBoxFixPatch : Patch<BoundingBoxFixPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdBoundingBoxFix);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.BoundingBoxFixService", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class OriginalContactsFixPatch : Patch<OriginalContactsFixPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOriginalContactsFix);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Hooks.OriginalContactsHook", "FixInvalidDescriptorColliderInfo");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class AvatarPreprocessCleanupPatch : Patch<AvatarPreprocessCleanupPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAvatarPreprocessCleanup);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.CleanTmpDirService", "Cleanup");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class SaneUnitySettingsPatch : Patch<SaneUnitySettingsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSaneUnitySettings);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Hooks.UnityFixes.SaneUnitySettingsHook", "Apply");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class PlaymodeSettingsPatch : Patch<PlaymodeSettingsPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdPlaymodeSettings);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Hooks.UnityFixes.SetPlayModeSettingsHook", "Init");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class KeepEditorOnlyLongerPatch : Patch<KeepEditorOnlyLongerPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdKeepEditorOnlyLonger);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch methods do the work.
            }

            [UsedImplicitly]
            private sealed class Skip : PatchMethod<Skip>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Hooks.VrcsdkFixes.KeepEditorOnlyComponentsLongerHook", "Init");

                public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
            }

        }

        internal sealed class FixWriteDefaultsPatch : Patch<FixWriteDefaultsPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixWriteDefaults);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class DetermineWriteDefaultsStrategy : PatchMethod<DetermineWriteDefaultsStrategy>
            {
                private const BindingFlags InstanceFlags =
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                    ReflectionUtils.FindType("VF.Service.FixWriteDefaultsService"), "DetermineWriteDefaultsStrategy");

                private static bool Prefix(object __instance)
                {
                    try
                    {
                        if (HasExplicitWriteDefaultsStrategy(__instance)) return true;
                        ForceDisabledStrategy(__instance);
                        return false;
                    }
                    catch (Exception e)
                    {
                        Utils.LogError(nameof(FixWriteDefaultsPatch),
                            $"Failed to skip automatic Write Defaults repair: {e.Message}");
                        return true;
                    }
                }

                private static bool HasExplicitWriteDefaultsStrategy(object service)
                {
                    var type = service.GetType();
                    var globals = type.GetField("globals", InstanceFlags)?.GetValue(service);
                    if (globals == null) return false;
                    var builders = globals.GetType().GetField("allBuildersInRun", InstanceFlags)?.GetValue(globals)
                        as System.Collections.IEnumerable;
                    if (builders == null) return false;
                    foreach (var builder in builders)
                    {
                        if (builder == null) continue;
                        var typeName = builder.GetType().FullName;
                        if (typeName == "VF.Feature.MmdCompatibilityBuilder"
                            || typeName == "VF.Feature.FixWriteDefaultsBuilder")
                            return true;
                    }
                    return false;
                }

                private static void ForceDisabledStrategy(object service)
                {
                    var type = service.GetType();
                    var avatar = type.GetField("avatar", InstanceFlags)?.GetValue(service)
                                 ?? throw new MissingFieldException(type.FullName, "avatar");
                    var detect = type.GetMethod("DetectExistingWriteDefaults",
                                     BindingFlags.Static | BindingFlags.Public)
                                 ?? throw new MissingMethodException(type.FullName, "DetectExistingWriteDefaults");
                    var analysis = detect.Invoke(null, new[] { avatar })
                                   ?? throw new InvalidOperationException("Write Defaults analysis returned null.");
                    var analysisType = analysis.GetType();
                    var isBroken = (bool)(analysisType.GetField("isBroken")?.GetValue(analysis) ?? false);
                    var useWriteDefaults =
                        (bool)(analysisType.GetField("shouldBeOnIfWeAreNotInControl")?.GetValue(analysis) ?? false);

                    var settingsType = type.GetNestedType("BuildSettings", BindingFlags.NonPublic)
                                       ?? throw new MissingMemberException(type.FullName, "BuildSettings");
                    var settings = Activator.CreateInstance(settingsType, true)
                                   ?? throw new InvalidOperationException("Failed to create BuildSettings.");
                    settingsType.GetField("applyToUnmanagedLayers", InstanceFlags)?.SetValue(settings, false);
                    settingsType.GetField("useWriteDefaults", InstanceFlags)?.SetValue(settings, useWriteDefaults);
                    settingsType.GetField("ignoredBroken", InstanceFlags)?.SetValue(settings, isBroken);
                    type.GetField("_buildSettings", InstanceFlags)?.SetValue(service, settings);
                }
            }
        }

        internal sealed class SuppressSdkWarningsPatch : Patch<SuppressSdkWarningsPatch>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSuppressSdkWarnings);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class AllowTooManyParameters : PatchMethod<AllowTooManyParameters>
            {
                public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                    ReflectionUtils.FindType("VF.Hooks.VrcsdkFixes.AllowTooManyParametersHook"), "Prefix");

                private static bool Prefix(ref bool __result)
                {
                    __result = true;
                    return false;
                }
            }
        }
    }
}

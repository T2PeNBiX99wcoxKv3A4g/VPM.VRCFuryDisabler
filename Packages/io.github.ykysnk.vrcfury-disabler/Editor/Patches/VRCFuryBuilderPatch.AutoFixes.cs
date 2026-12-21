using System;
using System.Reflection;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal partial class VRCFuryBuilderPatch
    {
        private static class SkipOriginal
        {
            internal static bool Prefix() => false;
        }

        private static class SkipTarget
        {
            internal static MethodInfo? Prefix =>
                ReflectionUtils.FindMethod(typeof(SkipOriginal), nameof(SkipOriginal.Prefix));

            internal static MethodInfo? Resolve(string typeName, string methodName) =>
                ReflectionUtils.FindMethod(ReflectionUtils.FindType(typeName), methodName);
        }

        [UsedImplicitly]
        private class SkipGestureFxLayerMove : PatchMethod<SkipGestureFxLayerMove>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixMasksService", "FixGestureFxConflict");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipMaskBaseFix : PatchMethod<SkipMaskBaseFix>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixMasksService", "FixMasks");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAnimationSafeRename : PatchMethod<SkipAnimationSafeRename>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAnimationSafeRename);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.EnsureAnimationSafeNamesService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipPrefabOverrideRevert : PatchMethod<SkipPrefabOverrideRevert>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdPrefabOverrideRevert);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Builder.VRCFPrefabFixer", "Fix");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipRemoveExtraDescriptors : PatchMethod<SkipRemoveExtraDescriptors>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdRemoveExtraDescriptors);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.RemoveExtraDescriptorsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixInvalidAnimator : PatchMethod<SkipFixInvalidAnimator>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixInvalidAnimator);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixInvalidAnimatorService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipRemoveDefaultControllers : PatchMethod<SkipRemoveDefaultControllers>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdRemoveDefaultControllers);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.RemoveDefaultControllersService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixHumanoidHips : PatchMethod<SkipFixHumanoidHips>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixHumanoidHips);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixHumanoidHipsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixInvalidLayers : PatchMethod<SkipFixInvalidLayers>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixInvalidLayers);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixDoubleFxService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFillUnsetPlayableLayers : PatchMethod<SkipFillUnsetPlayableLayers>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFillUnsetPlayableLayers);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.NoUnsetPlayableLayersService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipCleanupEmptyLayers : PatchMethod<SkipCleanupEmptyLayers>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdCleanupEmptyLayers);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.CleanupEmptyLayersService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixBadControllerParams : PatchMethod<SkipFixBadControllerParams>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixBadControllerParams);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.NoBadControllerParamsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipUniqueControllerNames : PatchMethod<SkipUniqueControllerNames>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUniqueControllerNames);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.MakeControllerNamesUniqueService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipUnsyncAapParameters : PatchMethod<SkipUnsyncAapParameters>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUnsyncAapParameters);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.DisableSyncForAapsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipUnsyncVrcGlobals : PatchMethod<SkipUnsyncVrcGlobals>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUnsyncVrcGlobals);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.RemoveVrcGlobalsFromExpressionParamsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipLocalSyncedDrivers : PatchMethod<SkipLocalSyncedDrivers>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdLocalSyncedDrivers);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.MakeAllSyncedDriversLocalService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFlattenTrees : PatchMethod<SkipFlattenTrees>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFlattenTrees);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.TreeFlatteningService", "Optimize");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipLayerToTree : PatchMethod<SkipLayerToTree>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdLayerToTree);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.LayerToTreeService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixPartiallyWeightedAaps : PatchMethod<SkipFixPartiallyWeightedAaps>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixPartiallyWeightedAaps);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixPartiallyWeightedAapsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixTreeLength : PatchMethod<SkipFixTreeLength>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixTreeLength);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixTreeLengthService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixEmptyMotion : PatchMethod<SkipFixEmptyMotion>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixEmptyMotion);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixEmptyMotionService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipSeparateDescriptorBlendshapes : PatchMethod<SkipSeparateDescriptorBlendshapes>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSeparateDescriptorBlendshapes);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.SeparateDescriptorBlendshapesService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixAnimatedPhysbones : PatchMethod<SkipFixAnimatedPhysbones>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixAnimatedPhysbones);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixAnimatedPhysbonesService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixParticleSystems : PatchMethod<SkipFixParticleSystems>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixParticleSystems);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.ParticleSystemFixService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixAudio : PatchMethod<SkipFixAudio>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixAudio);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixAudioService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipActionConflictResolver : PatchMethod<SkipActionConflictResolver>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdActionConflictResolver);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.ActionConflictResolverService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipTrackingConflictResolver : PatchMethod<SkipTrackingConflictResolver>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdTrackingConflictResolver);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.TrackingConflictResolverService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFinalizeMenu : PatchMethod<SkipFinalizeMenu>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFinalizeMenu);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FinalizeMenuService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixMenuIconTextures : PatchMethod<SkipFixMenuIconTextures>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuIconTextures);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixMenuIconTexturesService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipFixMipmapStreaming : PatchMethod<SkipFixMipmapStreaming>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMipmapStreaming);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.FixMipmapStreamingService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAddDebugParameter : PatchMethod<SkipAddDebugParameter>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAddDebugParameter);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.AddDebugParamService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipHideAnnoyingGizmosCollect : PatchMethod<SkipHideAnnoyingGizmosCollect>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdHideAnnoyingGizmos);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.HideAnnoyingGizmosService", "CollectExistingComponents");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipHideAnnoyingGizmosHide : PatchMethod<SkipHideAnnoyingGizmosHide>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdHideAnnoyingGizmos);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.HideAnnoyingGizmosService", "HideAddedComponents");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipSpsMenuMove : PatchMethod<SkipSpsMenuMove>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.SpsOptionsService", "MoveMenus");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipParameterCompressor : PatchMethod<SkipParameterCompressor>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdParameterCompressor);

            public override MethodInfo? TargetMethod =>
                SkipTarget.Resolve("VF.Service.Compressor.ParameterCompressorService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipUpgradeToVrcConstraints : PatchMethod<SkipUpgradeToVrcConstraints>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdUpgradeToVrcConstraints);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.UpgradeToVrcConstraintsService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAutoUpgradeSps : PatchMethod<SkipAutoUpgradeSps>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAutoUpgradeSps);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.SpsAutoUpgradeService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipBoundingBoxFix : PatchMethod<SkipBoundingBoxFix>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdBoundingBoxFix);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.BoundingBoxFixService", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipOriginalContactsFix : PatchMethod<SkipOriginalContactsFix>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOriginalContactsFix);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Hooks.OriginalContactsHook", "FixInvalidDescriptorColliderInfo");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAvatarPreprocessCleanup : PatchMethod<SkipAvatarPreprocessCleanup>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdAvatarPreprocessCleanup);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Service.CleanTmpDirService", "Cleanup");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipSaneUnitySettings : PatchMethod<SkipSaneUnitySettings>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSaneUnitySettings);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Hooks.UnityFixes.SaneUnitySettingsHook", "Apply");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipPlaymodeSettings : PatchMethod<SkipPlaymodeSettings>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdPlaymodeSettings);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Hooks.UnityFixes.SetPlayModeSettingsHook", "Init");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipKeepEditorOnlyLonger : PatchMethod<SkipKeepEditorOnlyLonger>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdKeepEditorOnlyLonger);

            public override MethodInfo? TargetMethod => SkipTarget.Resolve("VF.Hooks.VrcsdkFixes.KeepEditorOnlyComponentsLongerHook", "Init");

            public override MethodInfo? TargetPrefix => SkipTarget.Prefix;
        }

        [UsedImplicitly]
        private class SkipAllowTooManyWarnings : PatchMethod<SkipAllowTooManyWarnings>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSuppressSdkWarnings);

            public override MethodInfo? TargetMethod => ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Hooks.VrcsdkFixes.AllowTooManyParametersHook"), "Prefix");

            private static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [UsedImplicitly]
        private class SkipWriteDefaultsAutoFix : PatchMethod<SkipWriteDefaultsAutoFix>
        {
            private const BindingFlags InstanceFlags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixWriteDefaults);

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
                    Utils.LogError(nameof(VRCFuryBuilderPatch),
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
}

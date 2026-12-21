using System;
using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class FixWriteDefaultsPatch : Patch<FixWriteDefaultsPatch>
    {
        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(
                ReflectionUtils.FindType("VF.Service.FixWriteDefaultsService"), "DetermineWriteDefaultsStrategy");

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

            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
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
}
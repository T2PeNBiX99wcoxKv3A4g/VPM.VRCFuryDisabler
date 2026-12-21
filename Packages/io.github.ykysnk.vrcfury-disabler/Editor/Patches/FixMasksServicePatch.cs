using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>FixMasksService</c>. The disable switches and the Gesture parameter-layer fix are
    ///     separate patch methods inside the same patch class.
    /// </summary>
    internal sealed class FixMasksServicePatch : Patch<FixMasksServicePatch>
    {
        private static readonly Type? TargetType =
            ReflectionUtils.FindType("VF.Service.FixMasksService");

        private static readonly MethodInfo? FixGestureFxConflictMethod =
            ReflectionUtils.FindMethod(TargetType, "FixGestureFxConflict");

        private static readonly MethodInfo? FixMasksMethod =
            ReflectionUtils.FindMethod(TargetType, "FixMasks");

        private static readonly Type? VFControllerType =
            ReflectionUtils.FindType("VF.Utils.Controller.VFController");

        private static readonly Type? VFAParamType =
            ReflectionUtils.FindType("VF.Utils.Controller.VFAParam");

        private static readonly MethodInfo? RewriteParametersMethod = VFControllerType?.GetMethod(
            "RewriteParameters",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly PropertyInfo? ParametersProperty = VFControllerType?.GetProperty(
            "parameters",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly PropertyInfo? ParameterNameProperty = VFAParamType?.GetProperty(
            "name",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixGestureParameterLayers);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipGestureFxLayerMove : PatchMethod<SkipGestureFxLayerMove>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdGestureFxLayerMove);

            public override MethodInfo? TargetMethod => FixGestureFxConflictMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class KeepGestureParameterLayers : PatchMethod<KeepGestureParameterLayers>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixGestureParameterLayers);

            public override MethodInfo? TargetMethod => FixGestureFxConflictMethod;

            [UsedImplicitly]
            private static IEnumerable<CodeInstruction> Transpiler(
                IEnumerable<CodeInstruction> instructions,
                ILGenerator generator)
            {
                var codes = instructions.ToList();
                var helper = typeof(FixMasksServicePatch).GetMethod(
                    nameof(ShouldKeepGestureLayer),
                    BindingFlags.Static | BindingFlags.NonPublic);
                if (helper == null) return codes;

                for (var i = 3; i + 1 < codes.Count; i++)
                {
                    var branch = codes[i];
                    if (branch.opcode != OpCodes.Brfalse && branch.opcode != OpCodes.Brfalse_S) continue;
                    if (codes[i - 1].opcode != OpCodes.Callvirt
                        || codes[i - 1].operand is not MethodInfo containsMethod
                        || containsMethod.Name != "Contains"
                        || containsMethod.DeclaringType?.Name != "ImmutableHashSet`1"
                        || codes[i - 2].opcode != OpCodes.Ldc_I4_1)
                        continue;

                    // This is the Aap check that decides whether the Gesture layer also stays in Gesture.
                    // Keep the layer in both controllers when it references a parameter declared on Gesture.
                    var keepLabel = generator.DefineLabel();
                    codes[i + 1].labels.Add(keepLabel);
                    var replacement = new[]
                    {
                        new CodeInstruction(OpCodes.Brtrue, keepLabel),
                        new CodeInstruction(OpCodes.Ldloc_0),
                        new CodeInstruction(OpCodes.Ldloc_3),
                        new CodeInstruction(OpCodes.Call, helper),
                        branch.Clone()
                    };
                    codes.RemoveAt(i);
                    codes.InsertRange(i, replacement);
                    break;
                }

                return codes;
            }
        }

        [UsedImplicitly]
        private static bool ShouldKeepGestureLayer(object gesture, object layer)
        {
            try
            {
                if (RewriteParametersMethod == null
                    || ParametersProperty == null
                    || ParameterNameProperty == null)
                    return false;

                var gestureParams = GetParameterNames(gesture);
                if (gestureParams.Count == 0) return false;

                var layerSetType = typeof(HashSet<>).MakeGenericType(layer.GetType());
                var layerSet = Activator.CreateInstance(layerSetType);
                if (layerSet == null) return false;
                layerSetType.GetMethod("Add")?.Invoke(layerSet, new[] { layer });

                var referenced = new HashSet<string>(StringComparer.Ordinal);
                var rewriter = new Func<string, string>(name =>
                {
                    if (!string.IsNullOrEmpty(name)) referenced.Add(name);
                    return name;
                });
                RewriteParametersMethod.Invoke(gesture, new object?[] { rewriter, true, layerSet });

                foreach (var name in referenced)
                {
                    if (gestureParams.Contains(name)) return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private static HashSet<string> GetParameterNames(object controller)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            if (ParametersProperty?.GetValue(controller) is not Array parameters) return names;
            foreach (var parameter in parameters)
            {
                if (parameter == null) continue;
                if (ParameterNameProperty?.GetValue(parameter) is string name && name.Length > 0)
                    names.Add(name);
            }
            return names;
        }

        [UsedImplicitly]
        private sealed class SkipMaskBaseFix : PatchMethod<SkipMaskBaseFix>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdMaskBaseFix);

            public override MethodInfo? TargetMethod => FixMasksMethod;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }
    }
}

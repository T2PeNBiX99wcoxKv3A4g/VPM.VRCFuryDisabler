using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Optimizes selection updates for VRCFury's generated gizmo-hiding components.
    /// </summary>
    internal sealed class VRCFuryHideGizmoUnlessSelectedPatch : Patch<VRCFuryHideGizmoUnlessSelectedPatch>
    {
        private static readonly Type? TargetType =
            ReflectionUtils.FindType("VF.Component.VRCFuryHideGizmoUnlessSelected");

        private static readonly MethodInfo? OnSelectionChangedMethod =
            ReflectionUtils.FindMethod(TargetType, "OnSelectionChanged");

        private static readonly MethodInfo? OnDisableMethod =
            ReflectionUtils.FindMethod(TargetType, "OnDisable");

        private static readonly ConditionalWeakTable<object, GizmoVisibilityState> States = new();

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeGizmoSelection);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        private sealed class GizmoVisibilityState
        {
            internal bool Initialized;
            internal bool Shown;
        }

        [UsedImplicitly]
        private sealed class OptimizeSelectionChanged : PatchMethod<OptimizeSelectionChanged>
        {
            public override MethodInfo? TargetMethod => OnSelectionChangedMethod;

            [UsedImplicitly]
            private static bool Prefix(object __instance)
            {
                if (!(__instance is Behaviour behaviour)) return true;
                var gameObject = behaviour.gameObject;
                if (gameObject == null) return false;

                var show = !behaviour.isActiveAndEnabled || Selection.Contains(gameObject);
                var state = States.GetValue(__instance, static _ => new GizmoVisibilityState());
                if (state.Initialized && state.Shown == show) return false;

                state.Initialized = true;
                state.Shown = show;
                foreach (var component in gameObject.GetComponents<Component>())
                {
                    if (component is Transform || ReferenceEquals(component, behaviour)) continue;
                    if (show) component.hideFlags &= ~HideFlags.HideInHierarchy;
                    else component.hideFlags |= HideFlags.HideInHierarchy;
                }
                return false;
            }
        }

        [UsedImplicitly]
        private sealed class TrackVisibilityOnDisable : PatchMethod<TrackVisibilityOnDisable>
        {
            public override MethodInfo? TargetMethod => OnDisableMethod;

            [UsedImplicitly]
            private static bool Prefix(object __instance)
            {
                if (__instance is Behaviour)
                {
                    var state = States.GetValue(__instance, static _ => new GizmoVisibilityState());
                    state.Initialized = true;
                    state.Shown = true;
                }
                return true;
            }
        }
    }
}

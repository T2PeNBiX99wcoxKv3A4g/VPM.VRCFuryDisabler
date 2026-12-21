using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed class OptimizeGetComponentPatch : Patch<OptimizeGetComponentPatch>
    {
        private static readonly Type? VFGameObjectType = ReflectionUtils.FindType("VF.Utils.VFGameObject");

        private static readonly FieldInfo? GameObjectField = VFGameObjectType?.GetField(
            "_gameObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly MethodInfo? GetComponentMethod = FindGetComponentMethod();

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeGetComponent);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch method does the work.
        }

        private static MethodInfo? FindGetComponentMethod()
        {
            if (VFGameObjectType == null) return null;
            foreach (var method in VFGameObjectType.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                                               BindingFlags.NonPublic))
            {
                if (method.Name != "GetComponent" || method.IsGenericMethod) continue;
                var parameters = method.GetParameters();
                if (parameters.Length == 1 && parameters[0].ParameterType == typeof(Type))
                    return method;
            }
            return null;
        }

        [UsedImplicitly]
        private sealed class GetComponent : PatchMethod<GetComponent>
        {
            public override MethodInfo? TargetMethod => GetComponentMethod;

            [UsedImplicitly]
            private static bool Prefix(object __instance, Type? t, ref UnityEngine.Component? __result)
            {
                try
                {
                    if (t == null || GameObjectField == null) return true;
                    if (GameObjectField.GetValue(__instance) is not UnityEngine.GameObject gameObject
                        || gameObject == null)
                        return true;

                    var component = gameObject.GetComponent(t);
                    if (component == null)
                    {
                        __result = null;
                        return false;
                    }
                    if (!t.IsInstanceOfType(component)
                        || component is not UnityEngine.Object unityComponent
                        || unityComponent == null)
                        return true;
                    __result = component;
                    return false;
                }
                catch
                {
                    return true;
                }
            }
        }
    }
}
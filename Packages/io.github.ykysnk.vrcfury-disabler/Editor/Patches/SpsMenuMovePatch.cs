using System.Reflection;
using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Patches <c>SpsOptionsService.MoveMenus</c>. One switch disables the menu move entirely and the
    ///     other only limits it to avatars that actually use SPS.
    /// </summary>
    internal sealed class SpsMenuMovePatch : Patch<SpsMenuMovePatch>
    {
        private static readonly System.Type? ServiceType =
            ReflectionUtils.FindType("VF.Service.SpsOptionsService");

        private static readonly MethodInfo? TargetMethodInfo =
            ReflectionUtils.FindMethod(ServiceType, "MoveMenus");

        private static readonly MethodInfo? GetOptionsBuilderMethod = ServiceType?.GetMethod(
            "GetOptionsBuilder",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly FieldInfo? GlobalsField = ServiceType?.GetField(
            "globals",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly FieldInfo? AvatarObjectField =
            ReflectionUtils.FindType("VF.Service.GlobalsService")?.GetField(
                "avatarObject",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly FieldInfo? VFGameObjectField =
            ReflectionUtils.FindType("VF.Utils.VFGameObject")?.GetField(
                "_gameObject",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly System.Type? PlugType =
            ReflectionUtils.FindType("VF.Component.VRCFuryHapticPlug");

        private static readonly System.Type? SocketType =
            ReflectionUtils.FindType("VF.Component.VRCFuryHapticSocket");

        public override bool Enabled =>
            VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove)
            || VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMoveOnlyWhenUsed);

        protected override void Execute(Harmony harmony)
        {
            // The nested patch methods do the work.
        }

        [UsedImplicitly]
        private sealed class SkipSpsMenuMove : PatchMethod<SkipSpsMenuMove>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove);

            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix() => false;
        }

        [UsedImplicitly]
        private sealed class MoveSpsMenusOnlyWhenUsed : PatchMethod<MoveSpsMenusOnlyWhenUsed>
        {
            public override bool Enabled =>
                VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMoveOnlyWhenUsed);

            public override MethodInfo? TargetMethod => TargetMethodInfo;

            [UsedImplicitly]
            private static bool Prefix(object __instance)
            {
                if (VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdSpsMenuMove)) return false;
                return HasSps(__instance);
            }
        }

        [UsedImplicitly]
        private static bool HasSps(object service)
        {
            try
            {
                if (GetOptionsBuilderMethod?.Invoke(service, null) != null) return true;

                var globals = GlobalsField?.GetValue(service);
                if (globals == null) return true;
                var avatar = AvatarObjectField?.GetValue(globals);
                if (avatar == null) return true;
                var gameObject = VFGameObjectField?.GetValue(avatar) as GameObject;
                if (gameObject == null) return true;

                if (PlugType != null
                    && gameObject.GetComponentsInChildren(PlugType, true).Length > 0)
                    return true;
                if (SocketType != null
                    && gameObject.GetComponentsInChildren(SocketType, true).Length > 0)
                    return true;
                return false;
            }
            catch
            {
                return true;
            }
        }
    }
}

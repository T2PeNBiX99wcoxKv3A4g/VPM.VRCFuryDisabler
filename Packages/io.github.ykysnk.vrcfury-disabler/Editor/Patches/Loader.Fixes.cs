using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal sealed partial class Loader
    {
        internal sealed class FixDebugHashSetPatch : Patch<FixDebugHashSetPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixDebugHashSet);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class RebuildDebugHashes : PatchMethod<RebuildDebugHashes>
            {
                public override MethodInfo? TargetMethod =>
                    SkipTarget.Resolve("VF.Service.FinalizeAvatarDescriptorService", "RebuildDebugHashes");

                private static bool Prefix(object __0)
                {
                    try
                    {
                        AvatarDebugHashFix.Clear(__0);
                    }
                    catch (Exception e)
                    {
                        Utils.LogWarning(nameof(FixDebugHashSetPatch),
                            $"Failed to clear avatar debug hashes: {e.Message}");
                    }
                    return true;
                }

                private static void Postfix(object __0)
                {
                    try
                    {
                        AvatarDebugHashFix.Deduplicate(__0);
                    }
                    catch (Exception e)
                    {
                        Utils.LogWarning(nameof(FixDebugHashSetPatch),
                            $"Failed to deduplicate avatar debug hashes: {e.Message}");
                    }
                }

                private static class AvatarDebugHashFix
                {
                    private static readonly Type? AvatarType =
                        ReflectionUtils.FindType("VRC.SDK3.Avatars.Components.VRCAvatarDescriptor");

                    private static readonly FieldInfo? HashSetField = FindMember<FieldInfo>(
                        AvatarType, "animationHashSet", type => type.GetField(
                            "animationHashSet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));

                    private static readonly PropertyInfo? HashSetProperty = FindMember<PropertyInfo>(
                        AvatarType, "animationHashSet", type => type.GetProperty(
                            "animationHashSet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));

                    private static Type? _itemType;
                    private static FieldInfo? _hashField;
                    private static FieldInfo? _nameField;
                    private static PropertyInfo? _hashProperty;
                    private static PropertyInfo? _nameProperty;
                    private static bool _membersResolved;

                    internal static bool Clear(object avatar)
                    {
                        var list = GetList(avatar);
                        if (list == null) return false;
                        list.Clear();
                        return true;
                    }

                    internal static void Deduplicate(object avatar)
                    {
                        var list = GetList(avatar);
                        if (list == null || list.Count < 2) return;
                        var seen = new HashSet<string>(StringComparer.Ordinal);
                        for (var i = 0; i < list.Count;)
                        {
                            var item = list[i];
                            if (item == null)
                            {
                                i++;
                                continue;
                            }
                            if (!TryGetKey(item, out var key))
                            {
                                return;
                            }
                            if (seen.Add(key))
                            {
                                i++;
                                continue;
                            }
                            list.RemoveAt(i);
                        }
                    }

                    private static System.Collections.IList? GetList(object avatar)
                    {
                        var value = HashSetField != null
                            ? HashSetField.GetValue(avatar)
                            : HashSetProperty?.GetValue(avatar);
                        return value as System.Collections.IList;
                    }

                    private static T? FindMember<T>(Type? type, string name, Func<Type, T?> getter) where T : MemberInfo
                    {
                        for (var current = type; current != null; current = current.BaseType)
                        {
                            var member = getter(current);
                            if (member != null) return member;
                        }
                        return null;
                    }

                    private static bool TryGetKey(object item, out string key)
                    {
                        var itemType = item.GetType();
                        if (!_membersResolved || itemType != _itemType)
                        {
                            _itemType = itemType;
                            _hashField = FindMember<FieldInfo>(itemType, "hash", type => type.GetField(
                                "hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
                            _nameField = FindMember<FieldInfo>(itemType, "name", type => type.GetField(
                                "name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
                            _hashProperty = FindMember<PropertyInfo>(itemType, "hash", type => type.GetProperty(
                                "hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
                            _nameProperty = FindMember<PropertyInfo>(itemType, "name", type => type.GetProperty(
                                "name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
                            _membersResolved = _hashField != null || _hashProperty != null
                                                              || _nameField != null || _nameProperty != null;
                        }
                        if (!_membersResolved)
                        {
                            key = string.Empty;
                            return false;
                        }
                        var hash = _hashField != null ? _hashField.GetValue(item) : _hashProperty?.GetValue(item);
                        var name = _nameField != null ? _nameField.GetValue(item) : _nameProperty?.GetValue(item);
                        key = Convert.ToString(hash, CultureInfo.InvariantCulture)
                              + "\0"
                              + Convert.ToString(name, CultureInfo.InvariantCulture);
                        return true;
                    }
                }
            }
        }

        internal sealed class FixMenuDupFolderPatch : Patch<FixMenuDupFolderPatch>
        {
            public override bool Enabled => VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdFixMenuDupFolder);

            protected override void Execute(Harmony harmony)
            {
                // The nested patch method does the work.
            }

            [UsedImplicitly]
            private sealed class GetSubmenu : PatchMethod<GetSubmenu>
            {
                public override MethodInfo? TargetMethod => FindGetSubmenuMethod();

                private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
                {
                    var replacement = ReflectionUtils.FindMethod(typeof(MenuDupFix), nameof(MenuDupFix.FindDupIndex));
                    foreach (var code in instructions)
                    {
                        if (replacement != null
                            && (code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt)
                            && code.operand is MethodInfo method
                            && method.DeclaringType == typeof(string)
                            && method.Name == nameof(string.IndexOf)
                            && method.ReturnType == typeof(int)
                            && !method.IsStatic)
                        {
                            var parameters = method.GetParameters();
                            if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                            {
                                code.opcode = OpCodes.Call;
                                code.operand = replacement;
                            }
                        }
                        yield return code;
                    }
                }

                private static MethodInfo? FindGetSubmenuMethod()
                {
                    var type = ReflectionUtils.FindType("VF.Utils.MenuManager");
                    if (type == null) return null;
                    foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                                           BindingFlags.NonPublic))
                    {
                        if (method.Name != "GetSubmenu") continue;
                        var parameters = method.GetParameters();
                        if (parameters.Length == 2 && parameters[0].ParameterType == typeof(IList<string>))
                            return method;
                    }
                    return null;
                }

                private static class MenuDupFix
                {
                    internal static int FindDupIndex(string folderName, string marker)
                    {
                        if (string.IsNullOrEmpty(folderName) || marker != ".dup.") return -1;
                        var dupIndex = folderName.IndexOf(marker, StringComparison.Ordinal);
                        if (dupIndex < 0) return -1;
                        var suffix = folderName.Substring(dupIndex + marker.Length);
                        if (!int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var offset)
                            || offset < 0)
                            return -1;
                        return dupIndex;
                    }
                }
            }
        }
    }
}

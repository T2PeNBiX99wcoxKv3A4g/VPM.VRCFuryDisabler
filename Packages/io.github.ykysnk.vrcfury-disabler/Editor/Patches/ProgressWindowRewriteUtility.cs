using System;
using System.Reflection;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    /// <summary>
    ///     Shared reflection and native progress-bar replacements for the avatar and world progress-window patches.
    /// </summary>
    internal static class ProgressWindowRewriteUtility
    {
        internal static readonly Type? BuilderType = ReflectionUtils.FindType("VF.Builder.VRCFuryBuilder");
        internal static readonly Type? ProgressWindowType = ReflectionUtils.FindType("VF.VRCFProgressWindow");
        internal static readonly Type EditorWindowType = typeof(EditorWindow);

        internal static readonly MethodInfo? CreateMethod =
            ReflectionUtils.FindMethod(ProgressWindowType, "Create");

        internal static readonly MethodInfo? ProgressMethod =
            ReflectionUtils.FindMethod(ProgressWindowType, "Progress");

        internal static readonly MethodInfo? ProgressReplaceMethod =
            ReflectionUtils.FindMethod(typeof(ProgressWindowRewriteUtility), nameof(ProgressReplace));

        internal static readonly MethodInfo? CloseMethod =
            ReflectionUtils.FindMethod(EditorWindowType, nameof(EditorWindow.Close));

        internal static readonly MethodInfo? CloseReplaceMethod =
            ReflectionUtils.FindMethod(typeof(ProgressWindowRewriteUtility), nameof(CloseReplace));

        [UsedImplicitly]
        internal static void ProgressReplace(object? _, float current, string info)
        {
            if (Application.isBatchMode) return;
            var progressValue = Mathf.Clamp01(current);
            if (VRCFuryDisablerSettings.Get(VRCFuryDisablerSettings.IdOptimizeProgressUpdates)
                && ProgressThrottle.ShouldSkip(ProgressThrottle.RewriteProgressOwner, progressValue))
                return;

            var percent = Math.Round(progressValue * 100);
            Utils.Log("VRCFury", $"Progress ({percent}%): {info}");
            EditorUtility.DisplayProgressBar($"VRCFury Building... {percent}%", info, progressValue);
        }

        [UsedImplicitly]
        internal static void CloseReplace(object? _)
        {
            EditorUtility.ClearProgressBar();
        }

        internal static MethodInfo? FindProgressUpdateMethod()
        {
            if (BuilderType == null) return null;
            foreach (var nested in BuilderType.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            {
                foreach (var method in nested.GetMethods(BindingFlags.Instance | BindingFlags.Static |
                                                         BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (!method.Name.Contains("UpdateProgress")) continue;
                    var parameters = method.GetParameters();
                    if (parameters.Length == 2
                        && parameters[0].ParameterType == typeof(float)
                        && parameters[1].ParameterType == typeof(string))
                        return method;
                }
            }
            return null;
        }
    }
}

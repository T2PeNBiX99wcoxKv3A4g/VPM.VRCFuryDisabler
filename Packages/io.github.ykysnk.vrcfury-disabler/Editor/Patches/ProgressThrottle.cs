using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using io.github.ykysnk.utils;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.utils.NonUdon;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal static class ProgressThrottle
    {
        private static readonly long IntervalTicks = Math.Max(1, Stopwatch.Frequency / 20);
        private static readonly object RewriteOwner = new();

        private static object? _owner;
        private static long _lastTicks;

        internal static object RewriteProgressOwner => RewriteOwner;

        internal static bool ShouldSkip(object owner, float current)
        {
            var now = Stopwatch.GetTimestamp();
            if (!ReferenceEquals(owner, _owner))
            {
                _owner = owner;
                _lastTicks = now - IntervalTicks;
            }
            if (float.IsNaN(current) || float.IsInfinity(current) || current <= 0f || current >= 1f)
            {
                _lastTicks = now;
                return false;
            }
            if (now - _lastTicks < IntervalTicks) return true;
            _lastTicks = now;
            return false;
        }
    }
}

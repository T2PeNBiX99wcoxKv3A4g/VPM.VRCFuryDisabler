using UnityEditor;
using UnityEngine;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    /// <summary>Icons shipped in <c>Editor/Icons</c>, next to the SVG sources.</summary>
    internal static class VRCFuryDisablerIcons
    {
        private const string Folder = "Packages/io.github.ykysnk.vrcfury-disabler/Editor/Icons/";

        internal static Texture2D? Load(string name) =>
            AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + name + ".png");

        internal static GUIContent Content(string text, string name = "vrcfury-disabler")
        {
            var texture = Load(name);
            return texture == null ? new GUIContent(text) : new GUIContent(text, texture);
        }
    }
}

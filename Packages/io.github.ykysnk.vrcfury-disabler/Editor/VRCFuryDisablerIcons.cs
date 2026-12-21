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
            // The title bar draws a 16 px image, so a dedicated export with a smaller glyph and more margin reads
            // better there than the 64 px icon the Preferences header uses.
            var texture = Load(name + "-title") ?? Load(name);
            return texture == null ? new GUIContent(text) : new GUIContent(text, texture);
        }
    }
}

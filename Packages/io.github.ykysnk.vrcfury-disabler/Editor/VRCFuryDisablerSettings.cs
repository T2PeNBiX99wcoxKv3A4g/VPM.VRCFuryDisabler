using UnityEditor;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    /// <summary>
    ///     User preferences for the disabler. Every switch defaults to off because each one changes native behavior.
    ///     Values are stored in EditorPrefs so they are shared across projects.
    /// </summary>
    internal static class VRCFuryDisablerSettings
    {
        private const string ProgressWindowRewriteKey =
            "io.github.ykysnk.vrcfury-disabler.progress-window-rewrite";

        internal static bool ProgressWindowRewriteEnabled
        {
            get => EditorPrefs.GetBool(ProgressWindowRewriteKey, false);
            set => EditorPrefs.SetBool(ProgressWindowRewriteKey, value);
        }
    }
}

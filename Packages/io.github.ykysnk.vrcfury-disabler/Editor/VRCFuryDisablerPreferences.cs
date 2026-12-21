using System.Collections.Generic;
using io.github.ykysnk.utils.Editor;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine.UIElements;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    internal static class VRCFuryDisablerPreferences
    {
        internal const string PreferencesPath = "Preferences/VRCFury Disabler";

        [UsedImplicitly]
        [SettingsProvider]
        private static SettingsProvider CreateSettingsProvider()
        {
            return new SettingsProvider(PreferencesPath, SettingsScope.User)
            {
                label = "VRCFury Disabler",
                keywords = new HashSet<string> { "VRCFury", "Disabler", "Progress", "Window" },
                activateHandler = (_, root) =>
                {
                    var tree = VRCFuryDisablerView.Create(true);
                    if (tree == null)
                    {
                        root.Add(BasicEditor.CreateUxmlImportErrorUI());
                        return;
                    }

                    root.Add(tree);
                }
            };
        }
    }
}

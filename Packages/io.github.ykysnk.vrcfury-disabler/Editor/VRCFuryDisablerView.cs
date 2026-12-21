using io.github.ykysnk.Localization.Editor;
using io.github.ykysnk.VRCFuryDisabler.Editor.Patches;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    /// <summary>Builds the settings UI shared by the standalone window and the Preferences page.</summary>
    internal static class VRCFuryDisablerView
    {
        private const string UxmlPath =
            "Packages/io.github.ykysnk.vrcfury-disabler/Editor/VRCFuryDisablerWindow.uxml";

        internal static VisualElement? Create(bool showTitle)
        {
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (uxml == null) return null;

            var tree = uxml.CloneTree();
            var root = tree.Q<VisualElement>(className: "vrcf-disabler-root") ?? tree;
            tree.style.flexGrow = 1;
            root.style.flexGrow = 1;

            var header = tree.Q<VisualElement>("header");
            if (header != null)
            {
                header.style.display = showTitle ? DisplayStyle.Flex : DisplayStyle.None;
                var icon = header.Q<Image>("headerIcon");
                if (icon != null)
                {
                    var texture = VRCFuryDisablerIcons.Load("vrcfury-disabler");
                    if (texture == null)
                    {
                        icon.style.display = DisplayStyle.None;
                    }
                    else
                    {
                        icon.image = texture;
                        icon.scaleMode = ScaleMode.ScaleToFit;
                    }
                }
            }

            root.UILocalize(true);

            var toggle = tree.Q<Toggle>("progressWindowRewrite");
            if (toggle != null)
            {
                toggle.SetValueWithoutNotify(VRCFuryDisablerSettings.ProgressWindowRewriteEnabled);
                toggle.RegisterValueChangedCallback(evt =>
                {
                    VRCFuryDisablerSettings.ProgressWindowRewriteEnabled = evt.newValue;
                    VRCFuryBuilderPatch.SyncWithSettings();
                });
            }

            return tree;
        }
    }
}

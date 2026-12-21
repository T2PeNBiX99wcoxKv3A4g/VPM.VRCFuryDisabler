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

            BuildToggles(tree);

            root.UILocalize(false);
            LocalizationHelper.For(typeof(VRCFuryDisablerView)).SelectLanguageElement(root, 8);

            return tree;
        }

        private static void BuildToggles(VisualElement tree)
        {
            var cards = tree.Q<VisualElement>("cards") ?? tree;
            foreach (var groupKey in VRCFuryDisablerSettings.GroupOrder)
            {
                var card = new VisualElement();
                card.AddToClassList("vrcf-disabler-card");

                var title = new Label(VRCFuryDisablerSettings.GroupLabelKey(groupKey));
                title.AddToClassList("vrcf-disabler-group-title");
                card.Add(title);

                var addedAny = false;
                foreach (var definition in VRCFuryDisablerSettings.Toggles)
                {
                    if (definition.GroupKey != groupKey) continue;

                    var id = definition.Id;
                    var item = new VisualElement();
                    item.AddToClassList("vrcf-disabler-toggle-item");

                    var toggle = new Toggle { label = definition.LabelKey };
                    toggle.AddToClassList("vrcf-disabler-toggle");
                    toggle.SetValueWithoutNotify(VRCFuryDisablerSettings.Get(id));
                    toggle.RegisterValueChangedCallback(evt =>
                    {
                        VRCFuryDisablerSettings.Set(id, evt.newValue);
                        VRCFuryBuilderPatch.SyncWithSettings();
                    });

                    var description = new Label(definition.LabelKey + ":tooltip");
                    description.AddToClassList("vrcf-disabler-toggle-description");

                    item.Add(toggle);
                    item.Add(description);
                    card.Add(item);
                    addedAny = true;
                }

                if (addedAny) cards.Add(card);
            }
        }
    }
}

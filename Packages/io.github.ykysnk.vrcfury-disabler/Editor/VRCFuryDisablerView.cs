using System.Collections.Generic;
using System.Linq;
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
                var headerTitle = header.Q<VisualElement>("headerTitle");
                if (headerTitle != null)
                {
                    headerTitle.style.display = showTitle ? DisplayStyle.Flex : DisplayStyle.None;
                    var icon = headerTitle.Q<Image>("headerIcon");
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
            }

            BuildToggles(tree);
            BindReloadBar(tree);

            root.UILocalize(false);
            var languageSlot = root.Q<VisualElement>("languageSlot");
            if (languageSlot != null)
            {
                languageSlot.Add(LocalizationHelper.For(typeof(VRCFuryDisablerView)).CreateLanguagePicker());
            }

            return tree;
        }

        private static void BuildToggles(VisualElement tree)
        {
            var toggles = new Dictionary<string, Toggle>();
            var cards = tree.Q<VisualElement>("cards") ?? tree;
            foreach (var groupKey in VRCFuryDisablerSettings.GroupOrder)
            {
                var groupDefinitions = VRCFuryDisablerSettings.Toggles
                    .Where(definition => definition.GroupKey == groupKey)
                    .ToArray();
                if (groupDefinitions.Length == 0) continue;

                var card = new VisualElement();
                card.AddToClassList("vrcf-disabler-card");

                var groupHeader = new VisualElement();
                groupHeader.AddToClassList("vrcf-disabler-group-header");

                var title = new Label(VRCFuryDisablerSettings.GroupLabelKey(groupKey));
                title.AddToClassList("vrcf-disabler-group-title");
                groupHeader.Add(title);

                var groupActions = new VisualElement();
                groupActions.AddToClassList("vrcf-disabler-group-actions");

                var selectAllButton = new Button { text = "label.vrcfury_disabler.select_all" };
                selectAllButton.AddToClassList("vrcf-disabler-select-all");
                groupActions.Add(selectAllButton);

                var deselectAllButton = new Button { text = "label.vrcfury_disabler.deselect_all" };
                deselectAllButton.AddToClassList("vrcf-disabler-select-all");
                groupActions.Add(deselectAllButton);
                groupHeader.Add(groupActions);
                card.Add(groupHeader);

                var groupIds = new List<string>();
                selectAllButton.clicked += () =>
                {
                    VRCFuryDisablerSettings.SetMany(groupIds, true);
                    Loader.SyncWithSettings();
                };
                deselectAllButton.clicked += () =>
                {
                    VRCFuryDisablerSettings.SetMany(groupIds, false);
                    Loader.SyncWithSettings();
                };

                foreach (var definition in groupDefinitions)
                {
                    var id = definition.Id;
                    var item = new VisualElement();
                    item.AddToClassList("vrcf-disabler-toggle-item");

                    var toggle = new Toggle { label = definition.LabelKey };
                    toggle.AddToClassList("vrcf-disabler-toggle");
                    toggle.SetValueWithoutNotify(VRCFuryDisablerSettings.Get(id));
                    toggle.RegisterValueChangedCallback(evt =>
                    {
                        VRCFuryDisablerSettings.Set(id, evt.newValue);
                        Loader.SyncWithSettings();
                    });
                    toggles[id] = toggle;
                    groupIds.Add(id);

                    var description = new VisualElement();
                    description.AddToClassList("vrcf-disabler-toggle-description");
                    BuildDescription(description, definition.LabelKey + ":tooltip");

                    item.Add(toggle);
                    item.Add(description);
                    if (definition.RequiresReload)
                    {
                        var reloadHint = new Label();
                        reloadHint.AddToClassList("vrcf-disabler-toggle-reload");
                        var reloadRegistration = UpdateHelper.Bind("label.vrcfury_disabler.requires_reload",
                            (text, _) => reloadHint.text = text, reloadHint);
                        reloadHint.RegisterCallback<DetachFromPanelEvent>(_ => reloadRegistration.Dispose());
                        item.Add(reloadHint);
                    }
                    card.Add(item);
                }

                cards.Add(card);
            }

            var subscribed = true;
            void Sync(string id, bool value)
            {
                if (toggles.TryGetValue(id, out var toggle) && toggle.value != value)
                    toggle.SetValueWithoutNotify(value);
            }
            void Subscribe()
            {
                if (subscribed) return;
                subscribed = true;
                VRCFuryDisablerSettings.Changed += Sync;
                foreach (var pair in toggles)
                {
                    var value = VRCFuryDisablerSettings.Get(pair.Key);
                    if (pair.Value.value != value) pair.Value.SetValueWithoutNotify(value);
                }
            }
            void Unsubscribe()
            {
                if (!subscribed) return;
                subscribed = false;
                VRCFuryDisablerSettings.Changed -= Sync;
            }
            VRCFuryDisablerSettings.Changed += Sync;
            tree.RegisterCallback<DetachFromPanelEvent>(_ => Unsubscribe());
            tree.RegisterCallback<AttachToPanelEvent>(_ => Subscribe());
        }

        private static void BindReloadBar(VisualElement tree)
        {
            var reloadBar = tree.Q<VisualElement>("reloadBar");
            var reloadButton = tree.Q<Button>("reloadButton");
            if (reloadBar == null || reloadButton == null) return;

            void Refresh()
            {
                reloadBar.style.display = VRCFuryDisablerSettings.HasPendingReload
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            }

            void OnPendingChanged(bool _) => Refresh();

            var subscribed = true;
            void Subscribe()
            {
                if (subscribed) return;
                subscribed = true;
                VRCFuryDisablerSettings.PendingReloadChanged += OnPendingChanged;
                Refresh();
            }
            void Unsubscribe()
            {
                if (!subscribed) return;
                subscribed = false;
                VRCFuryDisablerSettings.PendingReloadChanged -= OnPendingChanged;
            }

            VRCFuryDisablerSettings.PendingReloadChanged += OnPendingChanged;
            reloadButton.clicked += () => EditorUtility.RequestScriptReload();
            tree.RegisterCallback<DetachFromPanelEvent>(_ => Unsubscribe());
            tree.RegisterCallback<AttachToPanelEvent>(_ => Subscribe());
            Refresh();
        }

        private static void BuildDescription(VisualElement container, string textKey)
        {
            var lines = new List<Label>();
            var registration = UpdateHelper.Bind(textKey, (text, _) =>
            {
                var parts = string.IsNullOrEmpty(text) ? new[] { "" } : text.Split('\n');
                while (lines.Count > parts.Length)
                {
                    var last = lines[lines.Count - 1];
                    container.Remove(last);
                    lines.RemoveAt(lines.Count - 1);
                }
                while (lines.Count < parts.Length)
                {
                    var label = new Label();
                    lines.Add(label);
                    container.Add(label);
                }
                for (var i = 0; i < parts.Length; i++)
                {
                    var label = lines[i];
                    label.text = parts[i];
                    var isImpact = parts.Length >= 2 && i == parts.Length - 1;
                    label.EnableInClassList("vrcf-disabler-toggle-description-line", !isImpact);
                    label.EnableInClassList("vrcf-disabler-toggle-impact", isImpact);
                }
            }, container);
            container.RegisterCallback<DetachFromPanelEvent>(_ => registration.Dispose());
        }
    }
}

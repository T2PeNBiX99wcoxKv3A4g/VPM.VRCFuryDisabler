using io.github.ykysnk.Localization.Editor;
using io.github.ykysnk.utils.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace io.github.ykysnk.VRCFuryDisabler.Editor
{
    /// <summary>
    ///     Settings window for VRCFury Disabler. Reached from Tools/VRCFury Disabler.
    /// </summary>
    internal sealed class VRCFuryDisablerWindow : EditorWindow
    {
        private LocalizationHelper? _localization;

        private LocalizationHelper Localization =>
            _localization ??= LocalizationHelper.For(typeof(VRCFuryDisablerWindow));

        private void OnEnable()
        {
            Localization.OnLocalizationChanged += UpdateTitle;
        }

        private void OnDisable()
        {
            Localization.OnLocalizationChanged -= UpdateTitle;
        }

        [MenuItem("Tools/VRCFury Disabler", false, 1300)]
        private static void ShowWindow()
        {
            var window = GetWindow<VRCFuryDisablerWindow>();
            window.titleContent = VRCFuryDisablerIcons.Content("label.vrcfury_disabler.window_title".S());
            window.minSize = new Vector2(420, 220);
        }

        private void CreateGUI()
        {
            var tree = VRCFuryDisablerView.Create(false);
            if (tree == null)
            {
                rootVisualElement.Add(BasicEditor.CreateUxmlImportErrorUI());
                return;
            }

            rootVisualElement.Add(tree);
            UpdateTitle(Localization.SelectedLanguage);
        }

        private void UpdateTitle(string _)
        {
            titleContent = VRCFuryDisablerIcons.Content("label.vrcfury_disabler.window_title".S());
        }
    }
}

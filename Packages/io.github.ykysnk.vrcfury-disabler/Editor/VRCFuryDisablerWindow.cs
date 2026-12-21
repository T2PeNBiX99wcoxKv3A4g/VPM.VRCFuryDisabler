using io.github.ykysnk.Localization.Editor;
using io.github.ykysnk.utils.Editor;
using JetBrains.Annotations;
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
        [UsedImplicitly]
        private void OnEnable()
        {
            LocalizationHelper.For(typeof(VRCFuryDisablerWindow)).OnLocalizationChanged += UpdateTitle;
        }

        [UsedImplicitly]
        private void OnDisable()
        {
            LocalizationHelper.For(typeof(VRCFuryDisablerWindow)).OnLocalizationChanged -= UpdateTitle;
        }

        [MenuItem("Tools/VRCFury Disabler", false, 1300)]
        private static void ShowWindow()
        {
            var window = GetWindow<VRCFuryDisablerWindow>();
            window.titleContent = VRCFuryDisablerIcons.Content("label.vrcfury_disabler.window_title".S());
            window.minSize = new Vector2(460, 360);
        }

        [UsedImplicitly]
        private void CreateGUI()
        {
            var tree = VRCFuryDisablerView.Create(false);
            if (tree == null)
            {
                rootVisualElement.Add(BasicEditor.CreateUxmlImportErrorUI());
                return;
            }

            rootVisualElement.Add(tree);
            UpdateTitle(LocalizationHelper.For(typeof(VRCFuryDisablerWindow)).SelectedLanguage);
        }

        private void UpdateTitle(string _)
        {
            titleContent = VRCFuryDisablerIcons.Content("label.vrcfury_disabler.window_title".S());
        }
    }
}

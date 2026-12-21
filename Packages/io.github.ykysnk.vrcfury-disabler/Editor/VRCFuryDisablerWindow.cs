using io.github.ykysnk.VRCFuryDisabler.Editor.Patches;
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
        private const string UxmlPath =
            "Packages/io.github.ykysnk.vrcfury-disabler/Editor/VRCFuryDisablerWindow.uxml";

        private Toggle? _progressWindowRewrite;

        [MenuItem("Tools/VRCFury Disabler", false, 1300)]
        private static void ShowWindow()
        {
            var window = GetWindow<VRCFuryDisablerWindow>();
            window.titleContent = new GUIContent("VRCFury Disabler");
            window.minSize = new Vector2(420, 220);
        }

        private void CreateGUI()
        {
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (uxml == null)
            {
                rootVisualElement.Add(new Label($"Failed to load {UxmlPath}"));
                return;
            }

            var tree = uxml.CloneTree();
            tree.style.flexGrow = 1;
            rootVisualElement.Add(tree);

            _progressWindowRewrite = tree.Q<Toggle>("progressWindowRewrite");
            _progressWindowRewrite.SetValueWithoutNotify(
                VRCFuryDisablerSettings.ProgressWindowRewriteEnabled);
            _progressWindowRewrite.RegisterValueChangedCallback(evt =>
            {
                VRCFuryDisablerSettings.ProgressWindowRewriteEnabled = evt.newValue;
                VRCFuryBuilderPatch.SyncWithSettings();
            });
        }
    }
}

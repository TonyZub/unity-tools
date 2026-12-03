using System.Linq;
using UnityEditor;
using UnityEngine;

namespace EditorTools.Settings
{
    internal static class EditorToolsSettingsProvider
    {
        private static readonly GUIStyle PagePadding = new() { margin = new RectOffset(10, 10, 10, 10) };

        [SettingsProvider]
        private static SettingsProvider Create() =>
            new("Preferences/Editor Tools", SettingsScope.User)
            {
                guiHandler = _ => DrawGui(),
                keywords = EditorToolsPreferences.All.Select(toggle => toggle.Label)
            };

        private static void DrawGui()
        {
            using (new EditorGUILayout.VerticalScope(PagePadding))
            {
                EditorGUILayout.LabelField("Main Toolbar", EditorStyles.boldLabel);
                foreach (var toggle in EditorToolsPreferences.All)
                    toggle.Enabled = EditorGUILayout.Toggle(toggle.Label, toggle.Enabled);

                EditorGUILayout.Space();
                EditorGUILayout.HelpBox(
                    "These switches hide tools completely. Position and visibility of enabled tools " +
                    "are controlled by Unity's own toolbar customization (right-click the main toolbar).",
                    MessageType.None);

                if (GUILayout.Button("Restore Defaults", GUILayout.Width(130)))
                {
                    foreach (var toggle in EditorToolsPreferences.All)
                        toggle.ResetToDefault();
                }
            }
        }
    }
}

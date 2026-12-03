using EditorTools.Settings;
using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEditor.Toolbars;
using UnityEngine;

namespace EditorTools.SelectionHistory
{
    /// <summary>
    /// Back/forward toolbar buttons and shortcuts (Alt+Left / Alt+Right by default, rebindable in Shortcuts).
    /// History lives in memory and is cleared by a domain reload.
    /// </summary>
    [InitializeOnLoad]
    internal static class SelectionHistoryToolbar
    {
        private const string BackId = "Editor Tools/Selection Back";
        private const string ForwardId = "Editor Tools/Selection Forward";
        private const int Capacity = 50;

        private static readonly NavigationHistory History = new(Capacity);

        static SelectionHistoryToolbar()
        {
            Selection.selectionChanged += OnSelectionChanged;
            EditorToolsPreferences.SelectionHistory.Changed += RefreshAll;
            History.Record(Selection.objects);
        }

        [MainToolbarElement(BackId, defaultDockPosition = MainToolbarDockPosition.Left)]
        private static MainToolbarElement CreateBack() =>
            CreateButton("←", "Previous selection (Alt+Left)", History.CanGoBack, GoBack);

        [MainToolbarElement(ForwardId, defaultDockPosition = MainToolbarDockPosition.Left)]
        private static MainToolbarElement CreateForward() =>
            CreateButton("→", "Next selection (Alt+Right)", History.CanGoForward, GoForward);

        [Shortcut(BackId, KeyCode.LeftArrow, ShortcutModifiers.Alt)]
        private static void GoBack()
        {
            if (EditorToolsPreferences.SelectionHistory.Enabled && History.TryGoBack(out var selection))
                Select(selection);
        }

        [Shortcut(ForwardId, KeyCode.RightArrow, ShortcutModifiers.Alt)]
        private static void GoForward()
        {
            if (EditorToolsPreferences.SelectionHistory.Enabled && History.TryGoForward(out var selection))
                Select(selection);
        }

        private static MainToolbarElement CreateButton(string text, string tooltip, bool enabled, System.Action action) =>
            new MainToolbarButton(new MainToolbarContent(text, tooltip), action)
            {
                enabled = enabled,
                displayed = EditorToolsPreferences.SelectionHistory.Enabled
            };

        private static void Select(Object[] selection)
        {
            Selection.objects = selection;
            if (selection.Length > 0)
                EditorGUIUtility.PingObject(selection[0]);
            RefreshAll();
        }

        private static void OnSelectionChanged()
        {
            if (!EditorToolsPreferences.SelectionHistory.Enabled)
                return;

            History.Record(Selection.objects);
            RefreshAll();
        }

        private static void RefreshAll()
        {
            MainToolbar.Refresh(BackId);
            MainToolbar.Refresh(ForwardId);
        }
    }
}

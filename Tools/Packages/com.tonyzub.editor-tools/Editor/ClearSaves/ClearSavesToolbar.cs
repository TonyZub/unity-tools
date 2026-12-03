using EditorTools.Settings;
using UnityEditor;
using UnityEditor.Toolbars;

namespace EditorTools.ClearSaves
{
    [InitializeOnLoad]
    internal static class ClearSavesToolbar
    {
        private const string Id = "Editor Tools/Clear Saves";

        static ClearSavesToolbar()
        {
            EditorToolsPreferences.ClearSaves.Changed += () => MainToolbar.Refresh(Id);
        }

        [MainToolbarElement(Id, defaultDockPosition = MainToolbarDockPosition.Right)]
        private static MainToolbarElement Create()
        {
            var content = new MainToolbarContent("Clear Saves", "Delete PlayerPrefs and run the project's [ClearSavesHandler] methods. Right-click to open the save folder.");
            return new MainToolbarButton(content, SaveCleaner.ClearWithConfirmation)
            {
                displayed = EditorToolsPreferences.ClearSaves.Enabled,
                populateContextMenu = menu => menu.AppendAction("Open Save Folder", _ => SaveCleaner.OpenSaveFolder())
            };
        }
    }
}

using EditorTools.Settings;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EditorTools.Scenes
{
    /// <summary>
    /// Main toolbar dropdown that shows the active scene and opens any scene under Assets/,
    /// whether or not it is in Build Profiles.
    /// </summary>
    [InitializeOnLoad]
    internal static class SceneSelectorToolbar
    {
        private const string Id = "Editor Tools/Scenes";

        private static readonly SceneCatalog Catalog = new(SceneCatalog.FindProjectScenes);

        static SceneSelectorToolbar()
        {
            EditorApplication.projectChanged += Catalog.MarkDirty;

            EditorApplication.playModeStateChanged += _ => Refresh();
            EditorToolsPreferences.SceneSelector.Changed += Refresh;
            SceneManager.activeSceneChanged += (_, _) => Refresh();
            EditorSceneManager.activeSceneChangedInEditMode += (_, _) => Refresh();
            EditorSceneManager.sceneOpened += (_, _) => Refresh();
            EditorSceneManager.sceneClosed += _ => Refresh();
            EditorSceneManager.newSceneCreated += (_, _, _) => Refresh();
            EditorSceneManager.sceneSaved += _ => Refresh();
        }

        [MainToolbarElement(Id, defaultDockPosition = MainToolbarDockPosition.Left)]
        private static MainToolbarElement Create()
        {
            var activeScene = SceneManager.GetActiveScene();
            var name = string.IsNullOrEmpty(activeScene.name) ? "Untitled" : activeScene.name;
            var tooltip = string.IsNullOrEmpty(activeScene.path) ? "Unsaved scene" : activeScene.path;

            return new MainToolbarDropdown(new MainToolbarContent(name, tooltip), ShowMenu)
            {
                enabled = !EditorApplication.isPlaying,
                displayed = EditorToolsPreferences.SceneSelector.Enabled
            };
        }

        private static void ShowMenu(Rect dropdownRect)
        {
            var menu = new GenericMenu();
            var scenes = Catalog.Scenes;

            if (scenes.Count == 0)
                menu.AddDisabledItem(new GUIContent("No scenes found"));

            foreach (var scene in scenes)
                menu.AddItem(new GUIContent(scene.MenuPath), SceneOpenService.IsLoaded(scene.Path), () => SceneOpenService.Open(scene));

            menu.AddSeparator("");
            menu.AddItem(new GUIContent("Refresh List"), false, Catalog.MarkDirty);
            menu.DropDown(dropdownRect);
        }

        private static void Refresh() => MainToolbar.Refresh(Id);
    }
}

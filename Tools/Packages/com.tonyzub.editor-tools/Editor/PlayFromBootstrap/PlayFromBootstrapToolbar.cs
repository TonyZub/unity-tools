using System.IO;
using EditorTools.Settings;
using UnityEditor;
using UnityEditor.Toolbars;

namespace EditorTools.PlayFromBootstrap
{
    [InitializeOnLoad]
    internal static class PlayFromBootstrapToolbar
    {
        private const string Id = "Editor Tools/Play From Bootstrap";

        static PlayFromBootstrapToolbar()
        {
            BootstrapPlayMode.Changed += () => MainToolbar.Refresh(Id);
            EditorApplication.playModeStateChanged += _ => MainToolbar.Refresh(Id);
            EditorToolsPreferences.PlayFromBootstrap.Changed += OnFeatureToggled;
        }

        [MainToolbarElement(Id, defaultDockPosition = MainToolbarDockPosition.Middle)]
        private static MainToolbarElement Create()
        {
            var scenePath = BootstrapPlayMode.BootstrapScenePath;
            var tooltip = scenePath == null
                ? "Add a scene to Build Profiles to play from it."
                : $"Play starts from '{Path.GetFileNameWithoutExtension(scenePath)}' (first scene in Build Profiles).";

            return new MainToolbarToggle(new MainToolbarContent("Bootstrap", tooltip), BootstrapPlayMode.IsActive, active => BootstrapPlayMode.IsActive = active)
            {
                enabled = scenePath != null && !EditorApplication.isPlaying,
                displayed = EditorToolsPreferences.PlayFromBootstrap.Enabled
            };
        }

        private static void OnFeatureToggled()
        {
            // A hidden switch must not keep changing how Play Mode starts.
            if (!EditorToolsPreferences.PlayFromBootstrap.Enabled)
                BootstrapPlayMode.IsActive = false;
            MainToolbar.Refresh(Id);
        }
    }
}

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace EditorTools.PlayFromBootstrap
{
    /// <summary>
    /// When active, Play Mode starts from the first enabled scene in Build Profiles via
    /// <see cref="EditorSceneManager.playModeStartScene"/>; Unity returns to the edited scenes after Stop.
    /// The switch is per project. A start scene set by someone else is restored when the switch goes off.
    /// </summary>
    [InitializeOnLoad]
    internal static class BootstrapPlayMode
    {
        private const string KeyPrefix = "com.tonyzub.editor-tools.PlayFromBootstrap.";
        private const string AssignedPathKey = KeyPrefix + "AssignedPath";
        private const string PreviousPathKey = KeyPrefix + "PreviousPath";

        static BootstrapPlayMode()
        {
            EditorBuildSettings.sceneListChanged += Apply;
            // Assets are not guaranteed to be loadable inside InitializeOnLoad.
            EditorApplication.delayCall += Apply;
        }

        public static event Action Changed;

        public static bool IsActive
        {
            get => EditorPrefs.GetBool(ActiveKey, false);
            set
            {
                EditorPrefs.SetBool(ActiveKey, value);
                Apply();
            }
        }

        public static string BootstrapScenePath =>
            EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled && !string.IsNullOrEmpty(scene.path))?.path;

        // EditorPrefs are per user, so the project GUID keeps the switch separate for every project.
        private static string ActiveKey => KeyPrefix + PlayerSettings.productGUID + ".Active";

        private static void Apply()
        {
            var bootstrap = IsActive && BootstrapScenePath != null
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScenePath)
                : null;

            if (bootstrap != null)
                Assign(bootstrap);
            else
                Release();

            Changed?.Invoke();
        }

        private static void Assign(SceneAsset scene)
        {
            var currentPath = CurrentStartScenePath();
            if (currentPath == AssetDatabase.GetAssetPath(scene))
                return;

            if (currentPath != SessionState.GetString(AssignedPathKey, ""))
                SessionState.SetString(PreviousPathKey, currentPath);

            EditorSceneManager.playModeStartScene = scene;
            SessionState.SetString(AssignedPathKey, AssetDatabase.GetAssetPath(scene));
        }

        private static void Release()
        {
            var assignedPath = SessionState.GetString(AssignedPathKey, "");
            if (assignedPath == "")
                return;

            if (CurrentStartScenePath() == assignedPath)
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(SessionState.GetString(PreviousPathKey, ""));

            SessionState.EraseString(AssignedPathKey);
            SessionState.EraseString(PreviousPathKey);
        }

        private static string CurrentStartScenePath() =>
            EditorSceneManager.playModeStartScene != null ? AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) : "";
    }
}

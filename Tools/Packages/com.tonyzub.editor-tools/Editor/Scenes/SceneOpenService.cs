using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace EditorTools.Scenes
{
    /// <summary>
    /// Opens a scene in Edit Mode the way a user would: unsaved changes always go through Unity's own save prompt.
    /// </summary>
    internal static class SceneOpenService
    {
        private const string DialogTitle = "Open Scene";

        public static bool IsLoaded(string path) => SceneManager.GetSceneByPath(path).isLoaded;

        public static void Open(SceneInfo scene)
        {
            var blockReason = GetBlockReason();
            if (blockReason != null)
            {
                EditorUtility.DisplayDialog(DialogTitle, blockReason, "OK");
                return;
            }

            // The catalog may be stale: resolve the current path by GUID.
            var path = AssetDatabase.GUIDToAssetPath(scene.Guid);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                EditorUtility.DisplayDialog(DialogTitle, $"Scene '{scene.Path}' no longer exists.", "OK");
                return;
            }

            // Selecting an already loaded scene only makes it active, so a multi-scene setup stays intact.
            var loadedScene = SceneManager.GetSceneByPath(path);
            if (loadedScene.isLoaded)
            {
                SceneManager.SetActiveScene(loadedScene);
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }

        private static string GetBlockReason()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return "Scenes can't be switched in Play Mode.";
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return "Wait until Unity finishes compiling and importing.";
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                return "Close Prefab Mode before switching scenes.";
            return null;
        }
    }
}

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace EditorTools.PlayFromBootstrap
{
    /// <summary>
    /// When active, Play Mode starts from the first enabled scene in Build Profiles via
    /// <see cref="EditorSceneManager.playModeStartScene"/>; Unity returns to the edited scenes after Stop.
    /// The switch is per project. A start scene set by someone else is restored when the switch goes off.
    /// PlayMode test runs are left alone: the start scene is lifted for the run and put back afterwards.
    /// </summary>
    [InitializeOnLoad]
    internal static class BootstrapPlayMode
    {
        private const string KeyPrefix = "com.tonyzub.editor-tools.PlayFromBootstrap.";
        private const string AssignedPathKey = KeyPrefix + "AssignedPath";
        private const string PreviousPathKey = KeyPrefix + "PreviousPath";
        private const string SuspendedForTestsKey = KeyPrefix + "SuspendedForTests";

        // Unity Test Framework saves its PlayMode entry scene as "Assets/InitTestScene<guid>.unity".
        // Its run callbacks fire only after Play Mode has started, too late to change the start scene.
        private const string TestRunnerScenePrefix = "Assets/InitTestScene";

        static BootstrapPlayMode()
        {
            EditorBuildSettings.sceneListChanged += Apply;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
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
                SuspendedForTests = false;
                Apply();
            }
        }

        public static string BootstrapScenePath =>
            EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled && !string.IsNullOrEmpty(scene.path))?.path;

        // EditorPrefs are per user, so the project GUID keeps the switch separate for every project.
        private static string ActiveKey => KeyPrefix + PlayerSettings.productGUID + ".Active";

        // SessionState, because the test run reloads the domain on entering and leaving Play Mode.
        private static bool SuspendedForTests
        {
            get => SessionState.GetBool(SuspendedForTestsKey, false);
            set => SessionState.SetBool(SuspendedForTestsKey, value);
        }

        internal static bool IsTestRunnerScene(string scenePath) =>
            scenePath.StartsWith(TestRunnerScenePrefix, StringComparison.Ordinal);

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode && IsTestRunnerScene(SceneManager.GetActiveScene().path))
                SuspendForTestRun();
            else if (state == PlayModeStateChange.EnteredEditMode && SuspendedForTests)
            {
                SuspendedForTests = false;
                Apply();
            }
        }

        private static void SuspendForTestRun()
        {
            var assignedPath = SessionState.GetString(AssignedPathKey, "");
            if (assignedPath == "" || CurrentStartScenePath() != assignedPath)
                return;

            SuspendedForTests = true;
            EditorSceneManager.playModeStartScene = null;
        }

        private static void Apply()
        {
            if (SuspendedForTests)
                return;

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
            var scenePath = AssetDatabase.GetAssetPath(scene);
            if (currentPath == scenePath)
                return;

            // Remember someone else's start scene only when taking over, not when switching our own.
            if (SessionState.GetString(AssignedPathKey, "") == "")
                SessionState.SetString(PreviousPathKey, currentPath);

            EditorSceneManager.playModeStartScene = scene;
            SessionState.SetString(AssignedPathKey, scenePath);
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

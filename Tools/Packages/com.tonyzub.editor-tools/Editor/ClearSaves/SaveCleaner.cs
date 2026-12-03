using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using EditorTools.Core;
using UnityEditor;
using UnityEngine;

namespace EditorTools.ClearSaves
{
    /// <summary>
    /// Deletes PlayerPrefs and runs every <see cref="ClearSavesHandlerAttribute"/> method.
    /// </summary>
    public static class SaveCleaner
    {
        /// <summary>
        /// Clears saves without asking, for scripts, tests and automation. The toolbar button asks first.
        /// </summary>
        /// <returns>False if any handler threw; the exceptions are logged.</returns>
        public static bool Clear() => Clear(AttributedMethods.FindStaticParameterless<ClearSavesHandlerAttribute>());

        internal static void ClearWithConfirmation()
        {
            var handlers = AttributedMethods.FindStaticParameterless<ClearSavesHandlerAttribute>();
            if (EditorUtility.DisplayDialog("Clear Saves", BuildConfirmationMessage(handlers), "Clear", "Cancel"))
                Clear(handlers);
        }

        internal static void OpenSaveFolder()
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            EditorUtility.OpenWithDefaultApp(Application.persistentDataPath);
        }

        private static bool Clear(List<MethodInfo> handlers)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            var failed = handlers.Count(handler => !AttributedMethods.TryInvoke(handler));
            if (failed == 0)
                Debug.Log($"[Editor Tools] Saves cleared: PlayerPrefs and {handlers.Count} handler(s).");
            else
                Debug.LogError($"[Editor Tools] Saves cleared with errors: {failed} of {handlers.Count} handler(s) failed, see exceptions above.");
            return failed == 0;
        }

        private static string BuildConfirmationMessage(List<MethodInfo> handlers)
        {
            var playModeWarning = EditorApplication.isPlaying
                ? "\n\nThe game is running and may write its saves again."
                : "";

            if (handlers.Count == 0)
                return "Delete all PlayerPrefs of this project?\n\nNo [ClearSavesHandler] methods found." + playModeWarning;

            return "Delete all PlayerPrefs of this project and run:\n\n"
                   + string.Join("\n", handlers.Select(AttributedMethods.Describe))
                   + playModeWarning;
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace EditorTools.ClearSaves
{
    /// <summary>
    /// Deletes PlayerPrefs and runs every <see cref="ClearSavesHandlerAttribute"/> method, after user confirmation.
    /// </summary>
    internal static class SaveCleaner
    {
        public static void ClearWithConfirmation()
        {
            var handlers = FindHandlers();
            if (!EditorUtility.DisplayDialog("Clear Saves", BuildConfirmationMessage(handlers), "Clear", "Cancel"))
                return;

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            var failed = handlers.Count(handler => !TryInvoke(handler));
            if (failed == 0)
                Debug.Log($"[Editor Tools] Saves cleared: PlayerPrefs and {handlers.Count} handler(s).");
            else
                Debug.LogError($"[Editor Tools] Saves cleared with errors: {failed} of {handlers.Count} handler(s) failed, see exceptions above.");
        }

        internal static bool IsValidHandler(MethodInfo method) =>
            method.IsStatic && !method.ContainsGenericParameters && method.GetParameters().Length == 0;

        internal static string Describe(MethodInfo method) => $"{method.DeclaringType?.FullName}.{method.Name}";

        private static List<MethodInfo> FindHandlers()
        {
            var handlers = new List<MethodInfo>();
            foreach (var method in TypeCache.GetMethodsWithAttribute<ClearSavesHandlerAttribute>())
            {
                if (IsValidHandler(method))
                    handlers.Add(method);
                else
                    Debug.LogError($"[Editor Tools] [ClearSavesHandler] {Describe(method)} is skipped: it must be static and have no parameters.");
            }

            return handlers;
        }

        private static string BuildConfirmationMessage(List<MethodInfo> handlers)
        {
            var playModeWarning = EditorApplication.isPlaying
                ? "\n\nThe game is running and may write its saves again."
                : "";

            if (handlers.Count == 0)
                return "Delete all PlayerPrefs of this project?\n\nNo [ClearSavesHandler] methods found." + playModeWarning;

            return "Delete all PlayerPrefs of this project and run:\n\n"
                   + string.Join("\n", handlers.Select(Describe))
                   + playModeWarning;
        }

        private static bool TryInvoke(MethodInfo handler)
        {
            try
            {
                handler.Invoke(null, null);
                return true;
            }
            catch (TargetInvocationException exception)
            {
                Debug.LogException(exception.InnerException ?? exception);
                return false;
            }
        }
    }
}

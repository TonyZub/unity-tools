using System;
using System.Linq;
using System.Reflection;
using EditorTools.Core;
using EditorTools.Settings;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// Main toolbar dropdown listing the project's <see cref="DebugCommandAttribute"/> methods. Commands run only in Play Mode.
    /// </summary>
    [InitializeOnLoad]
    internal static class DebugCommandsToolbar
    {
        private const string Id = "Editor Tools/Debug Commands";

        static DebugCommandsToolbar()
        {
            EditorApplication.playModeStateChanged += _ => MainToolbar.Refresh(Id);
            EditorToolsPreferences.DebugCommands.Changed += () => MainToolbar.Refresh(Id);
        }

        [MainToolbarElement(Id, defaultDockPosition = MainToolbarDockPosition.Right)]
        private static MainToolbarElement Create()
        {
            var content = new MainToolbarContent("Commands", "Run the project's [DebugCommand] methods (Play Mode only).");
            return new MainToolbarDropdown(content, ShowMenu)
            {
                enabled = EditorApplication.isPlaying,
                displayed = EditorToolsPreferences.DebugCommands.Enabled
            };
        }

        private static void ShowMenu(Rect dropdownRect)
        {
            var commands = AttributedMethods.FindStaticParameterless<DebugCommandAttribute>()
                .Select(method => (path: MenuPath(method), method))
                .OrderBy(command => command.path, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var menu = new GenericMenu();
            if (commands.Count == 0)
                menu.AddDisabledItem(new GUIContent("No [DebugCommand] methods found"));

            foreach (var (path, method) in commands)
                menu.AddItem(new GUIContent(path), false, () => Run(method));

            menu.DropDown(dropdownRect);
        }

        private static string MenuPath(MethodInfo method)
        {
            var path = method.GetCustomAttribute<DebugCommandAttribute>().Path;
            return string.IsNullOrWhiteSpace(path) ? AttributedMethods.Describe(method) : path;
        }

        private static void Run(MethodInfo method)
        {
            // The game may have stopped while the menu was open.
            if (EditorApplication.isPlaying)
                AttributedMethods.TryInvoke(method);
        }
    }
}

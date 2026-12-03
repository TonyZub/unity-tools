using System;
using System.Collections.Generic;
using System.Linq;
using EditorTools.Core;
using EditorTools.Settings;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// Main toolbar dropdown listing the project's <see cref="DebugCommandAttribute"/> methods. Commands run only in Play Mode:
    /// without parameters on click, with parameters through <see cref="DebugCommandWindow"/>.
    /// The first item repeats the last command with its last values.
    /// </summary>
    [InitializeOnLoad]
    internal static class DebugCommandsToolbar
    {
        private const string Id = "Editor Tools/Debug Commands";

        // GenericMenu treats '/' as a submenu separator; this look-alike keeps it inside one item.
        private const char MenuSafeSlash = '∕';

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
            // Converted now, while the toolbar's GUI context is current; menu callbacks run without it.
            var anchor = GUIUtility.GUIToScreenRect(dropdownRect);
            var commands = AttributedMethods.FindStatic<DebugCommandAttribute>()
                .Select(DebugCommand.Create)
                .OrderBy(command => command.Path, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var menu = new GenericMenu();
            AddRepeatLast(menu, commands);

            if (commands.Count == 0)
                menu.AddDisabledItem(new GUIContent("No [DebugCommand] methods found"));

            foreach (var command in commands)
            {
                if (command.IsSupported)
                    menu.AddItem(new GUIContent(command.Path), false, () => Run(command, anchor));
                else
                    menu.AddDisabledItem(new GUIContent($"{command.Path}  ({MenuSafe(command.UnsupportedReason)})"));
            }

            menu.DropDown(dropdownRect);
        }

        private static void AddRepeatLast(GenericMenu menu, List<DebugCommand> commands)
        {
            var last = commands.FirstOrDefault(command => command.IsSupported && command.Id == DebugValues.LastCommandId);
            if (last == null)
                return;

            var values = DebugValues.Load(last);
            var arguments = values.Length == 0 ? "" : $" ({string.Join(", ", values.Select(DebugValues.ToString))})";
            menu.AddItem(new GUIContent($"↻ {MenuSafe(last.Path + arguments)}"), false, () => Invoke(last, values));
            menu.AddSeparator("");
        }

        private static void Run(DebugCommand command, Rect anchor)
        {
            if (command.Parameters.Count == 0)
                Invoke(command, Array.Empty<object>());
            else if (EditorApplication.isPlaying)
                DebugCommandWindow.Open(command, anchor);
        }

        private static void Invoke(DebugCommand command, object[] values)
        {
            // The game may have stopped while the menu was open.
            if (!EditorApplication.isPlaying)
                return;

            DebugValues.LastCommandId = command.Id;
            AttributedMethods.TryInvoke(command.Method, values);
        }

        private static string MenuSafe(string text) => text.Replace('/', MenuSafeSlash);
    }
}

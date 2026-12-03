using System;
using System.Collections.Generic;
using System.Linq;
using EditorTools.Core;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// Small window with a field per command parameter. Run or Enter runs the command and closes the window;
    /// if the command throws, the window stays open to fix the values. Esc closes it.
    /// A utility window rather than a popup: popups close on focus loss, and the options dropdown takes focus.
    /// </summary>
    internal sealed class DebugCommandWindow : EditorWindow
    {
        private const float Width = 340f;
        private const float RowHeight = 22f;

        private DebugCommand _command;
        private readonly List<Func<object>> _readers = new();

        public static void Open(DebugCommand command, Rect anchorScreenRect)
        {
            foreach (var existing in Resources.FindObjectsOfTypeAll<DebugCommandWindow>())
                existing.Close();

            var window = CreateInstance<DebugCommandWindow>();
            window._command = command;
            window.titleContent = new GUIContent(command.Path);
            var height = RowHeight * (command.Parameters.Count + 2) + 16f;
            window.position = new Rect(anchorScreenRect.x, anchorScreenRect.yMax, Width, height);
            window.minSize = window.maxSize = new Vector2(Width, height);
            window.ShowUtility();
            window.Focus();
        }

        private void OnEnable() => EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        private void OnDisable() => EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;

        private void CreateGUI()
        {
            // After a script reload the command is gone; there is nothing to run.
            if (_command == null)
            {
                EditorApplication.delayCall += Close;
                return;
            }

            var root = rootVisualElement;
            root.style.paddingLeft = root.style.paddingRight = root.style.paddingTop = root.style.paddingBottom = 6;
            root.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);

            var values = DebugValues.Load(_command);
            for (var i = 0; i < _command.Parameters.Count; i++)
                root.Add(CreateField(_command.Parameters[i], values[i]));

            var runButton = new Button(Run) { text = "Run" };
            runButton.style.marginTop = 6;
            root.Add(runButton);

            root.schedule.Execute(() => root.Query<VisualElement>().Where(element => element.focusable && element.canGrabFocus).First()?.Focus());
        }

        private VisualElement CreateField(DebugParameter parameter, object value)
        {
            if (parameter.OptionsSource != null)
                return CreateOptionsField(parameter, (string)value);

            var label = parameter.Label;
            switch (value)
            {
                case int number: return Track(new IntegerField(label) { value = number });
                case long number: return Track(new LongField(label) { value = number });
                case float number: return Track(new FloatField(label) { value = number });
                case double number: return Track(new DoubleField(label) { value = number });
                case bool flag: return Track(new Toggle(label) { value = flag });
                case string text: return Track(new TextField(label) { value = text });
                case Enum enumValue when parameter.Type.IsDefined(typeof(FlagsAttribute), false):
                    return Track(new EnumFlagsField(label, enumValue));
                case Enum enumValue:
                    return Track(new EnumField(label, enumValue));
                default:
                    throw new NotSupportedException(parameter.Type.Name);
            }
        }

        // A text field, so any value can still be typed, plus a button that opens the searchable list.
        private VisualElement CreateOptionsField(DebugParameter parameter, string value)
        {
            var field = new TextField(parameter.Label) { value = value };
            var options = parameter.LoadOptions();
            var pickButton = new Button { text = "▾", tooltip = $"{options.Count} option(s)" };
            pickButton.clicked += () =>
                new OptionsDropdown(parameter.Label, options, option => field.value = option).Show(pickButton.worldBound);
            field.Add(pickButton);
            return Track(field);
        }

        private VisualElement Track<T>(BaseField<T> field)
        {
            _readers.Add(() => field.value);
            return field;
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode is KeyCode.Return or KeyCode.KeypadEnter)
                Run();
            else if (evt.keyCode == KeyCode.Escape)
                Close();
            else
                return;

            evt.StopPropagation();
        }

        private void Run()
        {
            if (!EditorApplication.isPlaying)
            {
                Close();
                return;
            }

            var values = _readers.Select(read => read()).ToArray();
            DebugValues.Save(_command, values);
            DebugValues.LastCommandId = _command.Id;

            if (AttributedMethods.TryInvoke(_command.Method, values))
                Close();
        }

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
                Close();
        }
    }
}

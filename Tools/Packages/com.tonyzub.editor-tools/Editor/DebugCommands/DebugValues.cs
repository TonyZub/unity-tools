using System;
using System.Globalization;
using System.Linq;
using UnityEditor;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// Parameter values: defaults, conversion and the per-session memory of the last values and the last command.
    /// Values are stored as invariant strings in SessionState, so they survive script reloads until Unity closes.
    /// </summary>
    internal static class DebugValues
    {
        private const string KeyPrefix = "com.tonyzub.editor-tools.DebugCommands.";
        private const string LastCommandKey = KeyPrefix + "LastCommand";

        public static string LastCommandId
        {
            get => SessionState.GetString(LastCommandKey, "");
            set => SessionState.SetString(LastCommandKey, value);
        }

        public static object[] Load(DebugCommand command) =>
            command.Parameters.Select(parameter =>
                FromString(SessionState.GetString(Key(command, parameter), null), parameter.Type, parameter.DefaultValue)).ToArray();

        public static void Save(DebugCommand command, object[] values)
        {
            for (var i = 0; i < values.Length; i++)
                SessionState.SetString(Key(command, command.Parameters[i]), ToString(values[i]));
        }

        public static string ToString(object value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        public static object FromString(string text, Type type, object fallback)
        {
            if (text == null)
                return fallback;

            try
            {
                return type.IsEnum ? Enum.Parse(type, text) : Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
            }
            catch (Exception exception) when (exception is FormatException or ArgumentException or OverflowException or InvalidCastException)
            {
                return fallback;
            }
        }

        public static object DefaultOf(Type type)
        {
            if (type == typeof(string))
                return "";
            if (type.IsEnum)
                return Enum.GetValues(type).Length > 0 ? Enum.GetValues(type).GetValue(0) : Activator.CreateInstance(type);
            return Activator.CreateInstance(type);
        }

        // C# default values arrive as the declared literal type (an enum default comes as its underlying integer).
        public static object Normalize(object value, Type type)
        {
            if (value == null)
                return DefaultOf(type);
            return type.IsEnum ? Enum.ToObject(type, value) : Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }

        private static string Key(DebugCommand command, DebugParameter parameter) => $"{KeyPrefix}{command.Id}.{parameter.Name}";
    }
}

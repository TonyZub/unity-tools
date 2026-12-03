using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// One parameter of a debug command: its editor field type, initial value and optional list of options.
    /// </summary>
    internal sealed class DebugParameter
    {
        private static readonly Type[] SupportedTypes = { typeof(int), typeof(long), typeof(float), typeof(double), typeof(string), typeof(bool) };

        private DebugParameter(ParameterInfo parameter, MethodInfo optionsSource)
        {
            Name = parameter.Name;
            Label = ObjectNames.NicifyVariableName(parameter.Name);
            Type = parameter.ParameterType;
            DefaultValue = parameter.HasDefaultValue ? DebugValues.Normalize(parameter.DefaultValue, Type) : DebugValues.DefaultOf(Type);
            OptionsSource = optionsSource;
        }

        public string Name { get; }
        public string Label { get; }
        public Type Type { get; }
        public object DefaultValue { get; }
        public MethodInfo OptionsSource { get; }

        public static DebugParameter Create(ParameterInfo parameter, out string error)
        {
            var type = parameter.ParameterType;
            if (!type.IsEnum && !SupportedTypes.Contains(type))
            {
                error = $"parameter '{parameter.Name}' has unsupported type {type.Name}";
                return null;
            }

            var options = parameter.GetCustomAttribute<DebugOptionsAttribute>();
            MethodInfo optionsSource = null;
            if (options != null && !TryFindOptionsSource(parameter, options.MethodName, out optionsSource, out error))
                return null;

            error = null;
            return new DebugParameter(parameter, optionsSource);
        }

        /// <summary>Calls the options source; returns an empty list and logs if it throws.</summary>
        public IReadOnlyList<string> LoadOptions()
        {
            try
            {
                return ((IEnumerable<string>)OptionsSource.Invoke(null, null))?.Where(option => option != null).ToList() ?? new List<string>();
            }
            catch (TargetInvocationException exception)
            {
                UnityEngine.Debug.LogException(exception.InnerException ?? exception);
                return new List<string>();
            }
        }

        private static bool TryFindOptionsSource(ParameterInfo parameter, string methodName, out MethodInfo source, out string error)
        {
            source = null;
            var owner = parameter.Member.DeclaringType;
            var where = $"[DebugOptions(\"{methodName}\")] on '{parameter.Name}'";

            if (parameter.ParameterType != typeof(string))
            {
                error = $"{where}: options work only with string parameters";
                return false;
            }

            source = owner?.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
            if (source == null)
            {
                error = $"{where}: no static parameterless method '{methodName}' in {owner?.Name}";
                return false;
            }

            if (!typeof(IEnumerable<string>).IsAssignableFrom(source.ReturnType))
            {
                error = $"{where}: '{methodName}' must return IEnumerable<string>";
                source = null;
                return false;
            }

            error = null;
            return true;
        }
    }
}

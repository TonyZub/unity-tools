using System.Collections.Generic;
using System.Reflection;
using EditorTools.Core;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// A <see cref="DebugCommandAttribute"/> method with its menu path and parsed parameters.
    /// An unsupported command stays in the menu, disabled, with <see cref="UnsupportedReason"/> explaining why.
    /// </summary>
    internal sealed class DebugCommand
    {
        private DebugCommand(MethodInfo method, string path, IReadOnlyList<DebugParameter> parameters, string unsupportedReason)
        {
            Method = method;
            Path = path;
            Parameters = parameters;
            UnsupportedReason = unsupportedReason;
        }

        public MethodInfo Method { get; }
        public string Path { get; }
        public string Id => AttributedMethods.Describe(Method);
        public IReadOnlyList<DebugParameter> Parameters { get; }
        public string UnsupportedReason { get; }
        public bool IsSupported => UnsupportedReason == null;

        public static DebugCommand Create(MethodInfo method)
        {
            var path = method.GetCustomAttribute<DebugCommandAttribute>()?.Path;
            return Create(method, string.IsNullOrWhiteSpace(path) ? AttributedMethods.Describe(method) : path);
        }

        internal static DebugCommand Create(MethodInfo method, string path)
        {
            var parameters = new List<DebugParameter>();
            foreach (var parameterInfo in method.GetParameters())
            {
                var parameter = DebugParameter.Create(parameterInfo, out var error);
                if (parameter == null)
                    return new DebugCommand(method, path, parameters, error);
                parameters.Add(parameter);
            }

            return new DebugCommand(method, path, parameters, null);
        }
    }
}

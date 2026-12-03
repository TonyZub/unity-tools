using System;
using System.Diagnostics;

namespace EditorTools
{
    /// <summary>
    /// Adds a static parameterless method to the Debug Commands toolbar dropdown (Play Mode only).
    /// Slashes in the path create submenus.
    /// <code>
    /// [DebugCommand("Cheats/Add 1000 Gold")]
    /// private static void AddGold() => Wallet.Instance.Add(1000);
    /// </code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [Conditional("UNITY_EDITOR")]
    public sealed class DebugCommandAttribute : Attribute
    {
        public DebugCommandAttribute(string path) => Path = path;

        public string Path { get; }
    }
}

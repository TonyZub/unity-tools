using System;
using System.Diagnostics;

namespace EditorTools
{
    /// <summary>
    /// Adds a static method to the Debug Commands toolbar dropdown (Play Mode only). Slashes in the path create submenus.
    /// A method without parameters runs on click; a method with parameters opens a window with a field for each one.
    /// Supported parameter types: int, long, float, double, string, bool and enums.
    /// <code>
    /// [DebugCommand("Cheats/Add Gold")]
    /// private static void AddGold(int amount = 1000) => Wallet.Instance.Add(amount);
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

using System;
using System.Diagnostics;

namespace EditorTools
{
    /// <summary>
    /// Marks a static parameterless method that the Clear Saves toolbar button calls to delete the game's saves.
    /// <code>
    /// [ClearSavesHandler]
    /// private static void DeleteSaves() => SaveSystem.DeleteAll();
    /// </code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [Conditional("UNITY_EDITOR")]
    public sealed class ClearSavesHandlerAttribute : Attribute
    {
    }
}

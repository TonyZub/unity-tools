using System;

namespace EditorTools.ClearSaves
{
    /// <summary>
    /// Marks a static parameterless method that the Clear Saves toolbar button calls to delete the game's saves.
    /// Put it in an Editor assembly of your project:
    /// <code>
    /// [ClearSavesHandler]
    /// private static void DeleteSaves() => SaveSystem.DeleteAll();
    /// </code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ClearSavesHandlerAttribute : Attribute
    {
    }
}

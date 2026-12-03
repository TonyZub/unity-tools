using System;
using System.Diagnostics;

namespace EditorTools
{
    /// <summary>
    /// Turns a <c>string</c> parameter of a <see cref="DebugCommandAttribute"/> method into a searchable dropdown.
    /// The options come from a static parameterless method of the same class returning <c>IEnumerable&lt;string&gt;</c>,
    /// called when the command window opens (in Play Mode, so it can read the live game).
    /// <code>
    /// [DebugCommand("Items/Give")]
    /// private static void Give([DebugOptions(nameof(ItemIds))] string id) => Inventory.Give(id);
    ///
    /// private static IEnumerable&lt;string&gt; ItemIds() => ItemDatabase.AllIds;
    /// </code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    [Conditional("UNITY_EDITOR")]
    public sealed class DebugOptionsAttribute : Attribute
    {
        public DebugOptionsAttribute(string methodName) => MethodName = methodName;

        public string MethodName { get; }
    }
}

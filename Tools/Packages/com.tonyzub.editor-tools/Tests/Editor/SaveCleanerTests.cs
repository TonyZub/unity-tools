using EditorTools.ClearSaves;
using NUnit.Framework;

namespace EditorTools.Tests
{
    public class SaveCleanerTests
    {
        // Deliberately not marked [ClearSavesHandler]: the real button would call them.
        private static void StaticNoParameters() { }
        private static void StaticWithParameter(int _) { }
        private void Instance() { }
        private static void Generic<T>() { }

        [TestCase(nameof(StaticNoParameters), true)]
        [TestCase(nameof(StaticWithParameter), false)]
        [TestCase(nameof(Instance), false)]
        [TestCase(nameof(Generic), false)]
        public void IsValidHandler(string methodName, bool expected)
        {
            var method = typeof(SaveCleanerTests).GetMethod(methodName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance);

            Assert.That(SaveCleaner.IsValidHandler(method), Is.EqualTo(expected));
        }
    }
}

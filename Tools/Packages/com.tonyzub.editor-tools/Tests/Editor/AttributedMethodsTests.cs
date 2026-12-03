using EditorTools.Core;
using NUnit.Framework;

namespace EditorTools.Tests
{
    public class AttributedMethodsTests
    {
        // Deliberately not marked with any package attribute: the real toolbar would call them.
        private static void StaticNoParameters() { }
        private static void StaticWithParameter(int _) { }
        private void Instance() { }
        private static void Generic<T>() { }

        [TestCase(nameof(StaticNoParameters), true)]
        [TestCase(nameof(StaticWithParameter), false)]
        [TestCase(nameof(Instance), false)]
        [TestCase(nameof(Generic), false)]
        public void IsStaticParameterless(string methodName, bool expected)
        {
            var method = typeof(AttributedMethodsTests).GetMethod(methodName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance);

            Assert.That(AttributedMethods.IsStaticParameterless(method), Is.EqualTo(expected));
        }
    }
}

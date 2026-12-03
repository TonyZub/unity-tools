using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EditorTools.DebugCommands;
using NUnit.Framework;
using UnityEngine;

namespace EditorTools.Tests
{
    public class DebugCommandTests
    {
        private enum Color { Red, Green, Blue }

        [Flags]
        private enum Layers { None = 0, A = 1, B = 2 }

        // Deliberately not marked [DebugCommand]: the real toolbar would list them.
        private static void NoParameters() { }
        private static void AllSupported(int i = 5, long l = 6, float f = 1.5f, double d = 2.5, string s = "hi", bool b = true, Color c = Color.Blue) { }
        private static void NoDefaults(int i, string s, Color c) { }
        private static void Unsupported(int ok, Vector3 position) { }
        private static void WithOptions([DebugOptions(nameof(Options))] string id) { }
        private static void MissingOptions([DebugOptions("Nope")] string id) { }
        private static void WrongOptionsType([DebugOptions(nameof(NotStrings))] string id) { }
        private static void OptionsOnInt([DebugOptions(nameof(Options))] int id) { }
        private static void ThrowingOptions([DebugOptions(nameof(Throws))] string id) { }

        private static IEnumerable<string> Options() => new[] { "sword", "shield" };
        private static int NotStrings() => 0;
        private static IEnumerable<string> Throws() => throw new InvalidOperationException("boom");

        private static DebugCommand Create(string methodName) =>
            DebugCommand.Create(typeof(DebugCommandTests).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static), "Test/" + methodName);

        [Test]
        public void ParameterlessCommandIsSupported()
        {
            var command = Create(nameof(NoParameters));

            Assert.That(command.IsSupported, Is.True);
            Assert.That(command.Parameters, Is.Empty);
        }

        [Test]
        public void DefaultValuesComeFromCSharpDefaults()
        {
            var command = Create(nameof(AllSupported));

            Assert.That(command.IsSupported, Is.True);
            Assert.That(command.Parameters.Select(parameter => parameter.DefaultValue),
                Is.EqualTo(new object[] { 5, 6L, 1.5f, 2.5, "hi", true, Color.Blue }));
        }

        [Test]
        public void MissingDefaultsUseTypeDefaults()
        {
            var command = Create(nameof(NoDefaults));

            Assert.That(command.Parameters.Select(parameter => parameter.DefaultValue), Is.EqualTo(new object[] { 0, "", Color.Red }));
        }

        [Test]
        public void LabelIsNicifiedParameterName()
        {
            Assert.That(Create(nameof(NoDefaults)).Parameters[0].Label, Is.EqualTo("I"));
        }

        [Test]
        public void UnsupportedTypeExplainsWhy()
        {
            var command = Create(nameof(Unsupported));

            Assert.That(command.IsSupported, Is.False);
            Assert.That(command.UnsupportedReason, Does.Contain("position").And.Contain("Vector3"));
        }

        [Test]
        public void OptionsSourceIsFoundAndLoaded()
        {
            var command = Create(nameof(WithOptions));

            Assert.That(command.IsSupported, Is.True);
            Assert.That(command.Parameters[0].LoadOptions(), Is.EqualTo(new[] { "sword", "shield" }));
        }

        [TestCase(nameof(MissingOptions), "Nope")]
        [TestCase(nameof(WrongOptionsType), "IEnumerable<string>")]
        [TestCase(nameof(OptionsOnInt), "string parameters")]
        public void InvalidOptionsExplainWhy(string methodName, string expectedReason)
        {
            var command = Create(methodName);

            Assert.That(command.IsSupported, Is.False);
            Assert.That(command.UnsupportedReason, Does.Contain(expectedReason));
        }

        [Test]
        public void ThrowingOptionsSourceGivesEmptyList()
        {
            UnityEngine.TestTools.LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("boom"));

            Assert.That(Create(nameof(ThrowingOptions)).Parameters[0].LoadOptions(), Is.Empty);
        }

        [TestCase(typeof(int), 42)]
        [TestCase(typeof(long), 9000000000L)]
        [TestCase(typeof(float), 0.25f)]
        [TestCase(typeof(double), 1.125)]
        [TestCase(typeof(bool), true)]
        [TestCase(typeof(string), "a b/c")]
        [TestCase(typeof(Color), Color.Green)]
        [TestCase(typeof(Layers), Layers.A | Layers.B)]
        public void ValuesRoundTripThroughStrings(Type type, object value)
        {
            Assert.That(DebugValues.FromString(DebugValues.ToString(value), type, null), Is.EqualTo(value));
        }

        [Test]
        public void UnparsableStoredValueFallsBack()
        {
            Assert.That(DebugValues.FromString("not a number", typeof(int), 7), Is.EqualTo(7));
        }
    }
}

using EditorTools.Settings;
using NUnit.Framework;
using UnityEditor;

namespace EditorTools.Tests
{
    public class FeatureToggleTests
    {
        private const string Key = "com.tonyzub.editor-tools.Tests.Toggle";

        [SetUp]
        [TearDown]
        public void DeleteKey() => EditorPrefs.DeleteKey(Key);

        [Test]
        public void IsEnabledByDefault()
        {
            Assert.That(new FeatureToggle(Key, "Test").Enabled, Is.True);
        }

        [Test]
        public void PersistsValueAndRaisesChangedOnce()
        {
            var toggle = new FeatureToggle(Key, "Test");
            var changes = 0;
            toggle.Changed += () => changes++;

            toggle.Enabled = false;
            toggle.Enabled = false;

            Assert.That(new FeatureToggle(Key, "Test").Enabled, Is.False);
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void ResetToDefaultEnablesAgain()
        {
            var toggle = new FeatureToggle(Key, "Test") { Enabled = false };

            toggle.ResetToDefault();

            Assert.That(toggle.Enabled, Is.True);
        }
    }
}

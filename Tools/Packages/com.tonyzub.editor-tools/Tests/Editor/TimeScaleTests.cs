using EditorTools.TimeScale;
using NUnit.Framework;

namespace EditorTools.Tests
{
    public class TimeScaleTests
    {
        [TestCase(0f, true)]
        [TestCase(1f, true)]
        [TestCase(100f, true)]
        [TestCase(-0.1f, false)]
        [TestCase(100.1f, false)]
        [TestCase(float.NaN, false)]
        [TestCase(float.PositiveInfinity, false)]
        [TestCase(float.NegativeInfinity, false)]
        public void IsValidValue(float value, bool expected)
        {
            Assert.That(TimeScaleController.IsValidValue(value), Is.EqualTo(expected));
        }

        [Test]
        public void Ownership_RemembersValueBeforeFirstWriteOnly()
        {
            var ownership = new TimeScaleOwnership();

            ownership.RecordWrite(0.7f, 2f);
            ownership.RecordWrite(2f, 3f);

            Assert.That(ownership.IsOwner, Is.True);
            Assert.That(ownership.OriginalValue, Is.EqualTo(0.7f));
            Assert.That(ownership.LastWrittenValue, Is.EqualTo(3f));
        }

        [Test]
        public void Ownership_RestoresWhenValueIsStillOurs()
        {
            var ownership = new TimeScaleOwnership();
            ownership.RecordWrite(1f, 2f);

            Assert.That(ownership.ShouldRestore(2f), Is.True);
        }

        [Test]
        public void Ownership_DoesNotRestoreWhenGameChangedValue()
        {
            var ownership = new TimeScaleOwnership();
            ownership.RecordWrite(1f, 2f);

            Assert.That(ownership.ShouldRestore(0.5f), Is.False);
        }

        [Test]
        public void Ownership_DoesNotRestoreWithoutWrites()
        {
            Assert.That(new TimeScaleOwnership().ShouldRestore(0f), Is.False);
        }
    }
}

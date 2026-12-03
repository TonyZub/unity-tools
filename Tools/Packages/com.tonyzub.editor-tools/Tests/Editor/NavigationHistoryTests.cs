using EditorTools.SelectionHistory;
using NUnit.Framework;
using UnityEngine;

namespace EditorTools.Tests
{
    public class NavigationHistoryTests
    {
        private ScriptableObject _a;
        private ScriptableObject _b;
        private ScriptableObject _c;

        [SetUp]
        public void CreateObjects()
        {
            _a = ScriptableObject.CreateInstance<ScriptableObject>();
            _b = ScriptableObject.CreateInstance<ScriptableObject>();
            _c = ScriptableObject.CreateInstance<ScriptableObject>();
        }

        [TearDown]
        public void DestroyObjects()
        {
            foreach (var item in new Object[] { _a, _b, _c })
            {
                if (item != null)
                    Object.DestroyImmediate(item);
            }
        }

        [Test]
        public void GoesBackAndForward()
        {
            var history = new NavigationHistory(10);
            history.Record(new Object[] { _a });
            history.Record(new Object[] { _b });

            Assert.That(history.TryGoBack(out var back), Is.True);
            Assert.That(back, Is.EqualTo(new Object[] { _a }));
            Assert.That(history.TryGoForward(out var forward), Is.True);
            Assert.That(forward, Is.EqualTo(new Object[] { _b }));
            Assert.That(history.CanGoForward, Is.False);
        }

        [Test]
        public void IgnoresEmptyAndRepeatedSelections()
        {
            var history = new NavigationHistory(10);
            history.Record(new Object[] { _a });
            history.Record(new Object[0]);
            history.Record(new Object[] { _a });

            Assert.That(history.CanGoBack, Is.False);
        }

        [Test]
        public void SelectingAfterGoingBackDropsForwardEntries()
        {
            var history = new NavigationHistory(10);
            history.Record(new Object[] { _a });
            history.Record(new Object[] { _b });
            history.TryGoBack(out _);

            history.Record(new Object[] { _c });

            Assert.That(history.CanGoForward, Is.False);
            Assert.That(history.TryGoBack(out var back), Is.True);
            Assert.That(back, Is.EqualTo(new Object[] { _a }));
        }

        [Test]
        public void SkipsDestroyedObjects()
        {
            var history = new NavigationHistory(10);
            history.Record(new Object[] { _a });
            history.Record(new Object[] { _b });
            history.Record(new Object[] { _c });
            Object.DestroyImmediate(_b);

            Assert.That(history.TryGoBack(out var back), Is.True);
            Assert.That(back, Is.EqualTo(new Object[] { _a }));
        }

        [Test]
        public void DropsOldestEntriesOverCapacity()
        {
            var history = new NavigationHistory(2);
            history.Record(new Object[] { _a });
            history.Record(new Object[] { _b });
            history.Record(new Object[] { _c });

            Assert.That(history.TryGoBack(out var back), Is.True);
            Assert.That(back, Is.EqualTo(new Object[] { _b }));
            Assert.That(history.CanGoBack, Is.False);
        }
    }
}

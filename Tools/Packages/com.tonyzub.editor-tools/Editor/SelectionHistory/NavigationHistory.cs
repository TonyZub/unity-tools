using System.Collections.Generic;
using System.Linq;
using Object = UnityEngine.Object;

namespace EditorTools.SelectionHistory
{
    /// <summary>
    /// Browser-like back/forward history of selections. Entries whose objects were all destroyed are skipped.
    /// Going back and then selecting something new drops the forward entries.
    /// </summary>
    internal sealed class NavigationHistory
    {
        private readonly int _capacity;
        private readonly List<Object[]> _entries = new();
        private int _current = -1;

        public NavigationHistory(int capacity) => _capacity = capacity;

        public bool CanGoBack => FindAlive(_current - 1, -1) >= 0;
        public bool CanGoForward => FindAlive(_current + 1, +1) >= 0;

        public void Record(Object[] selection)
        {
            // Navigating also changes the selection; it arrives here equal to the current entry and is ignored.
            if (selection.Length == 0 || (_current >= 0 && _entries[_current].SequenceEqual(selection)))
                return;

            _entries.RemoveRange(_current + 1, _entries.Count - _current - 1);
            _entries.Add(selection);
            if (_entries.Count > _capacity)
                _entries.RemoveAt(0);
            _current = _entries.Count - 1;
        }

        public bool TryGoBack(out Object[] selection) => TryMove(-1, out selection);

        public bool TryGoForward(out Object[] selection) => TryMove(+1, out selection);

        private bool TryMove(int step, out Object[] selection)
        {
            var target = FindAlive(_current + step, step);
            if (target < 0)
            {
                selection = null;
                return false;
            }

            _current = target;
            selection = _entries[target].Where(item => item != null).ToArray();
            return true;
        }

        private int FindAlive(int start, int step)
        {
            for (var i = start; i >= 0 && i < _entries.Count; i += step)
            {
                if (_entries[i].Any(item => item != null))
                    return i;
            }

            return -1;
        }
    }
}

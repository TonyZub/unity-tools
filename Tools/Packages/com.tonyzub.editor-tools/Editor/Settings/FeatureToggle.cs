using System;
using UnityEditor;

namespace EditorTools.Settings
{
    internal sealed class FeatureToggle
    {
        private const bool DefaultValue = true;

        private readonly string _key;

        public FeatureToggle(string key, string label)
        {
            _key = key;
            Label = label;
        }

        public event Action Changed;

        public string Label { get; }

        public bool Enabled
        {
            get => EditorPrefs.GetBool(_key, DefaultValue);
            set
            {
                if (value == Enabled)
                    return;

                EditorPrefs.SetBool(_key, value);
                Changed?.Invoke();
            }
        }

        public void ResetToDefault()
        {
            var wasEnabled = Enabled;
            EditorPrefs.DeleteKey(_key);
            if (wasEnabled != Enabled)
                Changed?.Invoke();
        }
    }
}

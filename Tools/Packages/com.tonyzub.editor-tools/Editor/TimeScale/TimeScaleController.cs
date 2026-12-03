using System;
using EditorTools.Settings;
using UnityEditor;

namespace EditorTools.TimeScale
{
    /// <summary>
    /// Writes <see cref="UnityEngine.Time.timeScale"/> on user request during Play Mode.
    /// The engine value is the source of truth: the tool never re-applies its value over game code,
    /// and on leaving Play Mode it restores the original value only if nobody changed it since.
    /// Ownership lives in SessionState so it survives script recompilation during Play Mode.
    /// </summary>
    [InitializeOnLoad]
    internal static class TimeScaleController
    {
        public const float DefaultValue = 1f;

        private const float MaxEngineValue = 100f;
        private const double PollIntervalSeconds = 0.15;

        private const string OwnedKey = "com.tonyzub.editor-tools.TimeScale.Owned";
        private const string OriginalValueKey = "com.tonyzub.editor-tools.TimeScale.OriginalValue";
        private const string LastWrittenValueKey = "com.tonyzub.editor-tools.TimeScale.LastWrittenValue";

        private static double _nextPollTime;
        private static float _lastSeenValue;

        static TimeScaleController()
        {
            _lastSeenValue = Value;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.update += PollExternalChanges;
            EditorToolsPreferences.TimeScale.Changed += OnFeatureToggled;
        }

        public static event Action ExternalChange;

        public static float Value => UnityEngine.Time.timeScale;

        public static bool CanEdit => EditorApplication.isPlaying && EditorToolsPreferences.TimeScale.Enabled;

        public static void Set(float value)
        {
            if (!CanEdit || !IsValidValue(value))
                return;

            var ownership = LoadOwnership();
            ownership.RecordWrite(Value, value);
            SaveOwnership(ownership);

            UnityEngine.Time.timeScale = value;
            _lastSeenValue = value;
        }

        // Written as range checks so that NaN fails too.
        internal static bool IsValidValue(float value) => value >= 0f && value <= MaxEngineValue;

        private static void PollExternalChanges()
        {
            if (!CanEdit || EditorApplication.timeSinceStartup < _nextPollTime)
                return;

            _nextPollTime = EditorApplication.timeSinceStartup + PollIntervalSeconds;
            if (Value == _lastSeenValue)
                return;

            _lastSeenValue = Value;
            ExternalChange?.Invoke();
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                case PlayModeStateChange.EnteredPlayMode:
                    // Leftovers of an interrupted session must never be restored into a new one.
                    ClearOwnership();
                    _lastSeenValue = Value;
                    break;
                case PlayModeStateChange.ExitingPlayMode:
                    ReleaseOwnership();
                    break;
            }
        }

        private static void OnFeatureToggled()
        {
            if (!EditorToolsPreferences.TimeScale.Enabled && EditorApplication.isPlaying)
                ReleaseOwnership();
        }

        private static void ReleaseOwnership()
        {
            var ownership = LoadOwnership();
            if (ownership.ShouldRestore(Value))
            {
                UnityEngine.Time.timeScale = ownership.OriginalValue;
                _lastSeenValue = ownership.OriginalValue;
            }

            ClearOwnership();
        }

        private static TimeScaleOwnership LoadOwnership() =>
            new(SessionState.GetBool(OwnedKey, false),
                SessionState.GetFloat(OriginalValueKey, DefaultValue),
                SessionState.GetFloat(LastWrittenValueKey, DefaultValue));

        private static void SaveOwnership(TimeScaleOwnership ownership)
        {
            SessionState.SetBool(OwnedKey, ownership.IsOwner);
            SessionState.SetFloat(OriginalValueKey, ownership.OriginalValue);
            SessionState.SetFloat(LastWrittenValueKey, ownership.LastWrittenValue);
        }

        private static void ClearOwnership()
        {
            SessionState.EraseBool(OwnedKey);
            SessionState.EraseFloat(OriginalValueKey);
            SessionState.EraseFloat(LastWrittenValueKey);
        }
    }
}

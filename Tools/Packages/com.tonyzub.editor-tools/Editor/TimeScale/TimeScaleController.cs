using System;
using EditorTools.Settings;
using UnityEditor;

namespace EditorTools.TimeScale
{
    /// <summary>
    /// The user's chosen value is kept as a "start value" until Unity closes and applied whenever Play Mode starts.
    /// In Edit Mode only the start value changes: there Time.timeScale is a project setting (TimeManager.asset) that would end up in git and builds.
    /// In Play Mode the engine value is the source of truth: the tool never re-applies its value over game code,
    /// and on leaving Play Mode it restores the original value only if nobody changed it since.
    /// All state lives in SessionState so it survives script recompilation.
    /// </summary>
    [InitializeOnLoad]
    internal static class TimeScaleController
    {
        public const float DefaultValue = 1f;

        private const float MaxEngineValue = 100f;
        private const double PollIntervalSeconds = 0.15;

        private const string StartValueKey = "com.tonyzub.editor-tools.TimeScale.StartValue";
        private const string OwnedKey = "com.tonyzub.editor-tools.TimeScale.Owned";
        private const string OriginalValueKey = "com.tonyzub.editor-tools.TimeScale.OriginalValue";
        private const string LastWrittenValueKey = "com.tonyzub.editor-tools.TimeScale.LastWrittenValue";

        private static double _nextPollTime;
        private static float _lastSeenValue;

        static TimeScaleController()
        {
            _lastSeenValue = UnityEngine.Time.timeScale;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.update += PollExternalChanges;
            EditorToolsPreferences.TimeScale.Changed += OnFeatureToggled;
        }

        /// <summary>Raised when the value changes by anything other than <see cref="Set"/>.</summary>
        public static event Action ValueChanged;

        public static float Value =>
            !EditorApplication.isPlaying && IsValidValue(StartValue) ? StartValue : UnityEngine.Time.timeScale;

        private static bool IsEnabled => EditorToolsPreferences.TimeScale.Enabled;

        // NaN when the user has not picked a value in this editor session.
        private static float StartValue => SessionState.GetFloat(StartValueKey, float.NaN);

        public static void Set(float value)
        {
            if (!IsEnabled || !IsValidValue(value))
                return;

            SessionState.SetFloat(StartValueKey, value);
            if (EditorApplication.isPlaying)
                Write(value);
        }

        // Written as range checks so that NaN fails too.
        internal static bool IsValidValue(float value) => value >= 0f && value <= MaxEngineValue;

        private static void Write(float value)
        {
            var ownership = LoadOwnership();
            ownership.RecordWrite(UnityEngine.Time.timeScale, value);
            SaveOwnership(ownership);

            UnityEngine.Time.timeScale = value;
            _lastSeenValue = value;
        }

        private static void PollExternalChanges()
        {
            if (!IsEnabled || !EditorApplication.isPlaying || EditorApplication.timeSinceStartup < _nextPollTime)
                return;

            _nextPollTime = EditorApplication.timeSinceStartup + PollIntervalSeconds;
            if (UnityEngine.Time.timeScale == _lastSeenValue)
                return;

            _lastSeenValue = UnityEngine.Time.timeScale;
            ValueChanged?.Invoke();
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                case PlayModeStateChange.EnteredPlayMode:
                    // Leftovers of an interrupted session must never be restored into a new one.
                    ClearOwnership();
                    _lastSeenValue = UnityEngine.Time.timeScale;
                    if (IsEnabled && IsValidValue(StartValue))
                    {
                        Write(StartValue);
                        ValueChanged?.Invoke();
                    }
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
            if (ownership.ShouldRestore(UnityEngine.Time.timeScale))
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

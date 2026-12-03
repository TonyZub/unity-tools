using System;

namespace EditorTools.TimeScale
{
    /// <summary>
    /// Remembers what the tool changed during a Play Mode session, so that on release it undoes
    /// only its own change and leaves values written by game code alone.
    /// </summary>
    internal sealed class TimeScaleOwnership
    {
        private const float Tolerance = 0.0001f;

        public TimeScaleOwnership(bool isOwner = false, float originalValue = 0f, float lastWrittenValue = 0f)
        {
            IsOwner = isOwner;
            OriginalValue = originalValue;
            LastWrittenValue = lastWrittenValue;
        }

        public bool IsOwner { get; private set; }
        public float OriginalValue { get; private set; }
        public float LastWrittenValue { get; private set; }

        public void RecordWrite(float valueBeforeWrite, float writtenValue)
        {
            if (!IsOwner)
            {
                IsOwner = true;
                OriginalValue = valueBeforeWrite;
            }

            LastWrittenValue = writtenValue;
        }

        public bool ShouldRestore(float currentValue) =>
            IsOwner && Math.Abs(currentValue - LastWrittenValue) <= Tolerance;
    }
}

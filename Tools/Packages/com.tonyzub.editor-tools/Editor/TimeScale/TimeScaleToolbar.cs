using System.Globalization;
using EditorTools.Settings;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.UIElements;

namespace EditorTools.TimeScale
{
    /// <summary>
    /// Two main toolbar elements: a slider and a button that shows the current value and resets it to 1×.
    /// Right-click either of them for presets.
    /// </summary>
    [InitializeOnLoad]
    internal static class TimeScaleToolbar
    {
        private const string SliderId = "Editor Tools/Time Scale";
        private const string ValueButtonId = "Editor Tools/Reset Time Scale";

        private const float SliderMin = 0f;
        private const float SliderMax = 5f;
        private static readonly float[] Presets = { 0f, 0.25f, 0.5f, 1f, 2f, 5f };

        static TimeScaleToolbar()
        {
            EditorApplication.playModeStateChanged += _ => RefreshAll();
            EditorToolsPreferences.TimeScale.Changed += RefreshAll;
            TimeScaleController.ExternalChange += RefreshAll;
        }

        [MainToolbarElement(SliderId, defaultDockPosition = MainToolbarDockPosition.Middle)]
        private static MainToolbarElement CreateSlider()
        {
            var value = TimeScaleController.Value;
            var content = new MainToolbarContent("Time", "Time.timeScale (Play Mode only)");
            // A value above the default range, set by game code, widens the slider instead of being clamped.
            var slider = new MainToolbarSlider(content, value, SliderMin, Mathf.Max(SliderMax, value), OnSliderMoved);
            return Configure(slider);
        }

        [MainToolbarElement(ValueButtonId, defaultDockPosition = MainToolbarDockPosition.Middle)]
        private static MainToolbarElement CreateValueButton()
        {
            var content = new MainToolbarContent(Format(TimeScaleController.Value), "Reset time scale to 1×. Right-click for presets.");
            return Configure(new MainToolbarButton(content, () => Apply(TimeScaleController.DefaultValue)));
        }

        private static MainToolbarElement Configure(MainToolbarElement element)
        {
            element.enabled = TimeScaleController.CanEdit;
            element.displayed = EditorToolsPreferences.TimeScale.Enabled;
            element.populateContextMenu = AddPresets;
            return element;
        }

        private static void OnSliderMoved(float value)
        {
            TimeScaleController.Set(value);
            // The slider already shows the dragged value; only the value label needs an update.
            MainToolbar.Refresh(ValueButtonId);
        }

        private static void Apply(float value)
        {
            TimeScaleController.Set(value);
            RefreshAll();
        }

        private static void AddPresets(DropdownMenu menu)
        {
            foreach (var preset in Presets)
                menu.AppendAction(Format(preset), _ => Apply(preset), _ => PresetStatus());
        }

        private static DropdownMenuAction.Status PresetStatus() =>
            TimeScaleController.CanEdit ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;

        private static string Format(float value) => value.ToString("0.##", CultureInfo.InvariantCulture) + "×";

        private static void RefreshAll()
        {
            MainToolbar.Refresh(SliderId);
            MainToolbar.Refresh(ValueButtonId);
        }
    }
}

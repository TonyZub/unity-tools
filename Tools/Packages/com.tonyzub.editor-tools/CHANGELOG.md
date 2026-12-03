# Changelog

All notable changes to this package are documented here. Versions follow [SemVer](https://semver.org).

## [0.1.0] - 2026-12-04

### Added
- Time Scale slider and reset/value button in the main toolbar, with presets in the context menu. In Edit Mode it sets the start value for the next Play Mode.
- Scene Selector dropdown that lists every scene under `Assets/` and opens it through the standard save prompt.
- Clear Saves button: deletes PlayerPrefs and calls `[ClearSavesHandler]` methods.
- Preferences → Editor Tools page with a switch for every tool.
- Debug Commands dropdown for `[DebugCommand("Path")]` methods (Play Mode). Parameters (int, long, float, double, string, bool, enum) get a window with fields; `[DebugOptions]` gives a string a searchable list; "↻" repeats the last command.
- Play From Bootstrap toggle: Play starts from the first Build Profiles scene.
- Selection History: back/forward through selections (toolbar + Alt+Left/Right).
- Clear Saves: "Open Save Folder" in the context menu and public `SaveCleaner.Clear()` for code without the dialog.
- `EditorTools.Attributes` assembly with `[ClearSavesHandler]`, `[DebugCommand]` and `[DebugOptions]` usable from game code.

### Fixed
- Play From Bootstrap no longer breaks PlayMode test runs: the start scene is lifted for the run.

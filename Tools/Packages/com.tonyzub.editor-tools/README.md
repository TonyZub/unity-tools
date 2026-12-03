# Editor Tools

Small quality-of-life tools for the Unity Editor main toolbar. All logic is Editor-only; player builds get only the empty attribute classes from `EditorTools.Attributes`.

| Tool | Where | What it does |
|---|---|---|
| **Scene Selector** | left side | Shows the active scene; opens any scene under `Assets/`, even if it is not in Build Profiles. |
| **Selection History** | left side | ← / → buttons and Alt+Left / Alt+Right: back and forward through what you selected, like in a browser. |
| **Time Scale** | middle | Slider + value button for `Time.timeScale`. In Edit Mode it sets the speed the next Play Mode starts with. Click the value to reset to 1×, right-click for presets. |
| **Clear Saves** | right side | Deletes PlayerPrefs and runs your game's own `[ClearSavesHandler]` methods. |
| **Debug Commands** | right side | Dropdown with your game's `[DebugCommand("Cheats/Add Gold")]` methods, runs them in Play Mode. |
| **Play From Bootstrap** | middle | Toggle: Play starts from the first scene in Build Profiles, then Unity returns to the scenes you were editing. |

Requires **Unity 6.3 LTS (6000.3)** or newer. Newer versions are expected to work but are verified only after a smoke test.

> `com.tonyzub.editor-tools` is the package ID. No license has been chosen yet.

## Installation

Package Manager → `+` → **Install package from git URL**:

```text
https://github.com/TonyZub/unity-tools.git?path=/Tools/Packages/com.tonyzub.editor-tools#v0.1.0
```

Or add to `Packages/manifest.json`:

```json
"com.tonyzub.editor-tools": "https://github.com/TonyZub/unity-tools.git?path=/Tools/Packages/com.tonyzub.editor-tools#v0.1.0"
```

Pin a tag (`#v0.1.0`) or a full commit SHA. Without one you get whatever `main` was at install time, and `packages-lock.json` keeps it there. To update, change the tag and commit the consuming project's lock file.

## Showing and hiding tools

- **Preferences → Editor Tools** has a switch for every tool. A switched-off tool is hidden and stops all its background work.
- Position and visibility of enabled tools belong to Unity's own toolbar customization. If a tool does not appear after install, right-click the main toolbar and enable it there.

## Time Scale

- Always available. The value you pick is remembered until Unity closes and is applied every time Play Mode starts.
- In Edit Mode only that start value changes. `Time.timeScale` there is a project setting (`TimeManager.asset`), so the tool never writes it outside Play Mode and nothing ends up in git or builds.
- If you have not picked a value in this editor session, Play Mode starts with the project's own time scale.
- Shows the real `Time.timeScale`. If game code changes it, the toolbar follows within ~0.15 s and does not overwrite it. A value above 5 widens the slider instead of being clamped.
- 0× stops scaled time only. It is not Editor Pause.
- When Play Mode ends, the value from before the tool's first change is restored, but only if the current value is still the one the tool wrote. Changes made by game code are left alone.
- Only `Time.timeScale` is changed. `fixedDeltaTime`, `maximumDeltaTime` and physics settings are never touched.

## Scene Selector

- Lists every scene under `Assets/`, grouped by folder. Package scenes are not listed.
- The list is cached and rescanned after any project change. **Refresh List** forces a rescan.
- Opening a scene goes through Unity's standard "save modified scenes?" prompt. Cancel leaves everything as it was.
- Picking a scene that is already loaded only makes it active, so your multi-scene setup stays intact.
- Disabled in Play Mode. Refuses to switch while compiling or while Prefab Mode is open.

## Clear Saves

The button asks for confirmation and then:

1. Calls `PlayerPrefs.DeleteAll()`.
2. Calls every static parameterless method marked `[ClearSavesHandler]`.

Hook up your game's save system right in your game code:

```csharp
using EditorTools;

public static class SaveSystem
{
    [ClearSavesHandler]
    private static void DeleteAll() { /* delete your save files */ }
}
```

The attributes live in the tiny `EditorTools.Attributes` assembly. It is referenced automatically by `Assembly-CSharp`; if your code is in its own asmdef, add `EditorTools.Attributes` to its references. The attributes are `[Conditional("UNITY_EDITOR")]`, so their usages are stripped from player builds.

Right-click **Clear Saves** → **Open Save Folder** opens `Application.persistentDataPath`.

Files in `Application.persistentDataPath` are not deleted automatically. Delete them in your handler if your game stores saves there. Handler exceptions are logged and do not stop the other handlers.

## Debug Commands

Mark any static parameterless method in your game code:

```csharp
using EditorTools;

public static class Cheats
{
    [DebugCommand("Cheats/Add 1000 Gold")]
    private static void AddGold() => Wallet.Instance.Add(1000);
}
```

It appears in the **Commands** dropdown, and slashes create submenus. Commands run only in Play Mode. Exceptions are logged to the Console.

## Play From Bootstrap

- When **Bootstrap** is on, Play Mode starts from the first enabled scene in Build Profiles. After Stop, Unity returns to the scenes you were editing, unsaved changes included.
- The switch is remembered per project and per user, and is off by default.
- It uses the public `EditorSceneManager.playModeStartScene`. If another tool had set a start scene, it is restored when you switch Bootstrap off.
- Disabled while there are no scenes in Build Profiles, and during Play Mode.

## Selection History

- Remembers the last 50 selections in the Hierarchy, Project window and other views. Empty selections are not recorded.
- **←** / **→** in the toolbar, or **Alt+Left** / **Alt+Right**. Rebind them in Edit → Shortcuts → Editor Tools.
- Destroyed objects are skipped. The history is cleared by a script reload.

## Known limitations

- Scene Selector uses a plain nested menu. A searchable popup for very large projects is planned.

## Development

See the repository root: `AGENTS.md` (spec), `docs/` (decisions and status).

# Unity Editor Tools

Quality-of-life tools that live in the Unity Editor **main toolbar**. Install them once by Git URL and get them in any Unity 6.3+ project, with no setup and nothing added to your scenes or player builds.

| | Tool | Why you want it |
|---|---|---|
| 🎬 | [**Scene Selector**](#scene-selector) | Open any scene in one click, even scenes that are not in Build Profiles. No more digging through the Project window. |
| ↔️ | [**Selection History**](#selection-history) | Back / forward through what you selected, like in a browser. `Alt+←` / `Alt+→`. |
| ⏱️ | [**Time Scale**](#time-scale) | Slow down or speed up the game from the toolbar, with no debug scripts in the scene. |
| 🚀 | [**Play From Bootstrap**](#play-from-bootstrap) | Press Play from any scene and the game still starts from your bootstrap scene. |
| 🧹 | [**Clear Saves**](#clear-saves) | Wipe PlayerPrefs **and your own save files** with one button. |
| 🛠️ | [**Debug Commands**](#debug-commands) | Turn any static method into a toolbar cheat: `[DebugCommand("Cheats/Add Gold")]`. |

**Requirements:** Unity **6.3 LTS (6000.3)** or newer. Package ID: `com.tonyzub.editor-tools`.

---

## Installation

1. Open **Window → Package Manager**.
2. Click **+ → Install package from git URL…**
3. Paste:

   ```text
   https://github.com/TonyZub/unity-tools.git?path=/Tools/Packages/com.tonyzub.editor-tools#v0.1.0
   ```

4. If the tools are not visible, **right-click the main toolbar** and enable the **Editor Tools** elements you want.

Alternatively, add a line to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.tonyzub.editor-tools": "https://github.com/TonyZub/unity-tools.git?path=/Tools/Packages/com.tonyzub.editor-tools#v0.1.0"
  }
}
```

> **Versions.** `#v0.1.0` pins a release; see [Releases](https://github.com/TonyZub/unity-tools/releases) and the [CHANGELOG](Tools/Packages/com.tonyzub.editor-tools/CHANGELOG.md) for newer ones. Use `#main` only if you want the latest unreleased changes. Unity records the installed revision in `packages-lock.json`, so nothing updates silently. To update, change the tag in `manifest.json` and commit the lock file.

### Removing

Remove the package in Package Manager. Delete any `[DebugCommand]` / `[ClearSavesHandler]` attributes from your code first, or the project will not compile without the package.

---

## The tools

### Scene Selector

A dropdown with the name of the active scene. Click it to see **every scene under `Assets/`**, grouped by folder.

- Opens scenes the safe way: if something is unsaved, you get Unity's standard *Save / Don't Save / Cancel* prompt. **Cancel** leaves everything as it was.
- Picking a scene that is already loaded just makes it active, so your multi-scene setup is not closed.
- Scenes with the same name in different folders are told apart by their folder path.
- New, moved and deleted scenes show up automatically. **Refresh List** at the bottom forces a rescan.
- Disabled in Play Mode. Refuses to switch while Unity is compiling or while Prefab Mode is open.

### Selection History

The **←** and **→** buttons, or **`Alt+←`** / **`Alt+→`**, move back and forward through your recent selections in the Hierarchy, Project window and other views.

- Remembers the last 50 selections. Empty selections are not recorded.
- Destroyed objects are skipped.
- Shortcuts can be rebound in **Edit → Shortcuts → Editor Tools**.
- The history is cleared when scripts recompile.

### Time Scale

A slider plus a value button for `Time.timeScale`.

| Action | Result |
|---|---|
| Drag the slider (0–5×) | Changes the game speed |
| Click the value button (e.g. `0.5×`) | Resets to **1×** |
| Right-click either element | Presets: 0×, 0.25×, 0.5×, 1×, 2×, 5× |
| Set a value in **Edit Mode** | That value is applied when Play Mode starts |

How it treats your project:

- **Never changes Project Settings.** In Edit Mode `Time.timeScale` is stored in `ProjectSettings/TimeManager.asset`, so the tool only remembers the value until Unity closes and applies it on Play.
- **Respects your game code.** If the game changes `Time.timeScale` itself, the toolbar follows within ~0.15 s and does not fight it. A value above 5 widens the slider instead of being clamped.
- **Cleans up after itself.** On Stop, the time scale from before the tool's first change is restored, unless your game changed it in the meantime.
- Only `Time.timeScale` is touched. `fixedDeltaTime` and physics settings are not. 0× stops scaled time but is not Editor Pause.

### Play From Bootstrap

The **Bootstrap** toggle. When it is on, pressing Play starts the game from the **first enabled scene in Build Profiles**, and after Stop Unity returns to the scenes you were editing, unsaved changes included.

- Off by default. The setting is remembered per project.
- Disabled when Build Profiles has no scenes. Hover over the toggle to see which scene will be used.
- Built on the public `EditorSceneManager.playModeStartScene`. If another tool had set a start scene, it is restored when you switch Bootstrap off.

### Clear Saves

The **Clear Saves** button asks for confirmation, then:

1. deletes all **PlayerPrefs** of the project;
2. calls every method in your code marked with **`[ClearSavesHandler]`**.

The dialog lists exactly which methods will run. **Right-click → Open Save Folder** opens `Application.persistentDataPath`.

```csharp
using EditorTools;

public static class SaveSystem
{
    [ClearSavesHandler]
    private static void DeleteAll()
    {
        // Delete your save files here, e.g. from Application.persistentDataPath.
    }
}
```

**From code** (editor scripts, tests, automation), clear without the dialog:

```csharp
bool ok = EditorTools.ClearSaves.SaveCleaner.Clear(); // false if a handler threw (exceptions are logged)
```

Files in `persistentDataPath` are **not** deleted automatically. Your handler decides what is a save. If one handler throws, the error is logged and the other handlers still run.

### Debug Commands

The **Commands** dropdown lists every method in your code marked with **`[DebugCommand]`**. Slashes in the name create submenus.

```csharp
using System.Collections.Generic;
using EditorTools;

public static class Cheats
{
    // No parameters: runs on click.
    [DebugCommand("Levels/Unlock All")]
    private static void UnlockAllLevels() => Progress.UnlockAll();

    // Parameters: a small window opens with a field for each one.
    [DebugCommand("Money/Add")]
    private static void AddMoney(int amount = 100) => Wallet.Instance.Add(amount);

    // [DebugOptions] turns a string into a searchable dropdown, filled by a method of the same class.
    [DebugCommand("Items/Give")]
    private static void GiveItem([DebugOptions(nameof(ItemIds))] string id, int count = 1) => Inventory.Give(id, count);

    private static IEnumerable<string> ItemIds() => ItemDatabase.AllIds;
}
```

| Parameter type | Field |
|---|---|
| `int`, `long`, `float`, `double` | number field |
| `string` | text field |
| `string` with `[DebugOptions(nameof(Source))]` | text field + **▾** searchable list. `Source` is a static parameterless method of the same class returning `IEnumerable<string>`, called when the window opens, so it can read the live game |
| `bool` | toggle |
| `enum` | dropdown, or a multi-select dropdown for `[Flags]` enums |

- Fields start with the C# default values (`amount = 100`), then remember what you entered last until Unity closes.
- In the window, **Enter** or **Run** runs the command and closes it, and **Esc** closes it. If the command throws, the exception goes to the Console and the window stays open so you can fix the values.
- The first menu item, **↻**, repeats the last command with its last values, for example `↻ Money∕Add (250)`.
- A command with an unsupported parameter type is shown greyed out, with the reason next to it.
- Commands run **only in Play Mode**. In Edit Mode the dropdown is disabled.

---

## Using the attributes in your code

`[ClearSavesHandler]` and `[DebugCommand]` rules:

- The method must be **`static`** and not generic. `[ClearSavesHandler]` methods must have no parameters; `[DebugCommand]` methods may have parameters (see above). Any access modifier works, `private` included. Invalid methods are skipped with an error in the Console.
- Put them anywhere: in runtime game code or in Editor scripts.
- **Assembly definitions:** the attributes (`[ClearSavesHandler]`, `[DebugCommand]`, `[DebugOptions]`) live in the tiny `EditorTools.Attributes` assembly. Code in the default `Assembly-CSharp` sees it automatically. If your code has its own `.asmdef`, add **`EditorTools.Attributes`** to its references.
- **Zero cost in builds:** the attributes are marked `[Conditional("UNITY_EDITOR")]`, so player builds do not contain them on your methods. The only things in a build are three empty attribute classes, and all tool logic is in an Editor-only assembly.

---

## Settings

**Edit → Preferences → Editor Tools** has a **Show …** switch for every tool. A switched-off tool is hidden and stops all its background work. These switches are per user and apply to every project.

Where each tool sits and whether it is visible is controlled by Unity's own toolbar customization: right-click the main toolbar.

---

## FAQ

**I installed the package but see nothing in the toolbar.**
Right-click the main toolbar and enable the *Editor Tools* elements. Also check that they are switched on in *Preferences → Editor Tools*.

**Does it change my project settings or scenes?**
No. The tools change nothing on their own. Scenes are opened only through Unity's save prompt, Time Scale never writes Project Settings, and Bootstrap uses an in-memory editor setting that is not saved to the project.

**Does any of this end up in my game build?**
Only the three empty attribute classes. Everything else is Editor-only.

**Can I use it on Unity 2022 / Unity 6.0–6.2?**
No. The tools use the main toolbar API introduced in Unity 6.3.

---

## Contributing / development

The repository is a Unity 6.3 project (`Tools/`) with the package embedded at `Tools/Packages/com.tonyzub.editor-tools/`. Open `Tools/` in Unity and edits to the package compile immediately. Users installing by Git URL get only the package folder.

| Path | What |
|---|---|
| `Tools/Packages/com.tonyzub.editor-tools/` | The package: `Runtime/` (attributes), `Editor/<Tool>/` (one folder per tool), `Tests/` |
| `Tools/Assets/DevSamples/` | Sample `[DebugCommand]` / `[ClearSavesHandler]` methods for manual testing |
| `AGENTS.md`, `docs/` | Spec, owner decisions and current status |

Tests: open `Tools/` → **Window → General → Test Runner → EditMode → Run All**.

Changes are listed in [CHANGELOG](Tools/Packages/com.tonyzub.editor-tools/CHANGELOG.md).

## License

[MIT](LICENSE): free to use, modify and distribute, including in commercial projects.

# Editor Tools

Quality-of-life tools in the Unity Editor main toolbar: Scene Selector, Selection History, Time Scale, Play From Bootstrap, Clear Saves and Debug Commands.

**Full documentation:** https://github.com/TonyZub/unity-tools#readme

- Requires Unity 6.3 LTS (6000.3) or newer.
- Tools not visible? Right-click the main toolbar and enable the *Editor Tools* elements.
- Settings: Edit → Preferences → Editor Tools.
- Hook up game code with `[ClearSavesHandler]` (static, no parameters) and `[DebugCommand("Path/Name")]` (static, parameters allowed, `[DebugOptions]` for string lists), `using EditorTools;`. Code in its own asmdef must reference `EditorTools.Attributes`.

namespace EditorTools.Settings
{
    /// <summary>
    /// Per-user (not per-project) switches for every tool, stored in EditorPrefs.
    /// </summary>
    internal static class EditorToolsPreferences
    {
        private const string KeyPrefix = "com.tonyzub.editor-tools.";

        public static readonly FeatureToggle TimeScale = new(KeyPrefix + "TimeScale.Enabled", "Show Time Scale");
        public static readonly FeatureToggle SceneSelector = new(KeyPrefix + "SceneSelector.Enabled", "Show Scene Selector");
        public static readonly FeatureToggle ClearSaves = new(KeyPrefix + "ClearSaves.Enabled", "Show Clear Saves");
        public static readonly FeatureToggle DebugCommands = new(KeyPrefix + "DebugCommands.Enabled", "Show Debug Commands");
        public static readonly FeatureToggle PlayFromBootstrap = new(KeyPrefix + "PlayFromBootstrap.Enabled", "Show Play From Bootstrap");
        public static readonly FeatureToggle SelectionHistory = new(KeyPrefix + "SelectionHistory.Enabled", "Show Selection History");

        public static readonly FeatureToggle[] All = { TimeScale, SceneSelector, ClearSaves, DebugCommands, PlayFromBootstrap, SelectionHistory };
    }
}

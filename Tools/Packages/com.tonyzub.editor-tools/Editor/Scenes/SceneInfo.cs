namespace EditorTools.Scenes
{
    /// <summary>
    /// GUID is the stable identity (survives rename/move); Path is only where the scene was when the catalog was built.
    /// </summary>
    internal sealed class SceneInfo
    {
        public SceneInfo(string guid, string path, string menuPath)
        {
            Guid = guid;
            Path = path;
            MenuPath = menuPath;
        }

        public string Guid { get; }
        public string Path { get; }
        public string MenuPath { get; }
    }
}

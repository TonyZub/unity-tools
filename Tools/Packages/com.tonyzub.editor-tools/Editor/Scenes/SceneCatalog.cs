using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace EditorTools.Scenes
{
    /// <summary>
    /// Lazily cached list of scenes under Assets/. The cache is rebuilt on the first request after <see cref="MarkDirty"/>.
    /// </summary>
    internal sealed class SceneCatalog
    {
        private const string AssetsPrefix = "Assets/";
        private const string SceneExtension = ".unity";

        private readonly Func<IEnumerable<(string guid, string path)>> _findScenes;
        private IReadOnlyList<SceneInfo> _scenes;

        public SceneCatalog(Func<IEnumerable<(string guid, string path)>> findScenes) => _findScenes = findScenes;

        public IReadOnlyList<SceneInfo> Scenes => _scenes ??= Build(_findScenes());

        public void MarkDirty() => _scenes = null;

        public static IEnumerable<(string guid, string path)> FindProjectScenes() =>
            AssetDatabase.FindAssets("t:SceneAsset", new[] { "Assets" })
                .Select(guid => (guid, AssetDatabase.GUIDToAssetPath(guid)));

        internal static IReadOnlyList<SceneInfo> Build(IEnumerable<(string guid, string path)> scenes)
        {
            var valid = scenes
                .Where(scene => IsProjectScene(scene.path))
                .OrderBy(scene => scene.path, StringComparer.OrdinalIgnoreCase)
                .ThenBy(scene => scene.path, StringComparer.Ordinal)
                .ToList();

            var folders = new HashSet<string>(valid.SelectMany(scene => FolderMenuPaths(ToMenuPath(scene.path))));

            return valid
                .Select(scene => new SceneInfo(scene.guid, scene.path, UniqueMenuPath(scene.path, folders)))
                .ToList();
        }

        private static bool IsProjectScene(string path) =>
            !string.IsNullOrEmpty(path)
            && path.StartsWith(AssetsPrefix, StringComparison.Ordinal)
            && path.EndsWith(SceneExtension, StringComparison.OrdinalIgnoreCase);

        private static string ToMenuPath(string path) =>
            path.Substring(AssetsPrefix.Length, path.Length - AssetsPrefix.Length - SceneExtension.Length);

        // A scene named like a sibling folder ("Levels.unity" next to "Levels/") would merge with
        // the folder's submenu, so such scenes keep their extension.
        private static string UniqueMenuPath(string path, HashSet<string> folders)
        {
            var menuPath = ToMenuPath(path);
            return folders.Contains(menuPath) ? path.Substring(AssetsPrefix.Length) : menuPath;
        }

        private static IEnumerable<string> FolderMenuPaths(string menuPath)
        {
            for (var slash = menuPath.IndexOf('/'); slash >= 0; slash = menuPath.IndexOf('/', slash + 1))
                yield return menuPath.Substring(0, slash);
        }
    }
}

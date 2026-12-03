using System.Collections.Generic;
using System.Linq;
using EditorTools.Scenes;
using NUnit.Framework;

namespace EditorTools.Tests
{
    public class SceneCatalogTests
    {
        [Test]
        public void Build_KeepsOnlyScenesUnderAssets()
        {
            var scenes = SceneCatalog.Build(new[]
            {
                ("1", "Assets/Main.unity"),
                ("2", "Packages/com.some.package/Sample.unity"),
                ("3", "Assets/NotAScene.prefab"),
                ("4", "")
            });

            Assert.That(scenes.Select(scene => scene.Guid), Is.EqualTo(new[] { "1" }));
        }

        [Test]
        public void Build_SortsByPathCaseInsensitively()
        {
            var scenes = SceneCatalog.Build(new[]
            {
                ("1", "Assets/b.unity"),
                ("2", "Assets/C.unity"),
                ("3", "Assets/a.unity")
            });

            Assert.That(scenes.Select(scene => scene.Path), Is.EqualTo(new[] { "Assets/a.unity", "Assets/b.unity", "Assets/C.unity" }));
        }

        [Test]
        public void Build_ScenesWithSameNameHaveDistinctMenuPaths()
        {
            var scenes = SceneCatalog.Build(new[]
            {
                ("1", "Assets/Levels/Main.unity"),
                ("2", "Assets/Tests/Main.unity")
            });

            Assert.That(scenes.Select(scene => scene.MenuPath), Is.EqualTo(new[] { "Levels/Main", "Tests/Main" }));
        }

        [Test]
        public void Build_SceneNamedLikeFolderKeepsExtension()
        {
            var scenes = SceneCatalog.Build(new[]
            {
                ("1", "Assets/Levels.unity"),
                ("2", "Assets/Levels/One.unity")
            });

            Assert.That(scenes.Select(scene => scene.MenuPath), Is.EqualTo(new[] { "Levels.unity", "Levels/One" }));
        }

        [Test]
        public void Scenes_AreCachedUntilMarkedDirty()
        {
            var findCalls = 0;
            var paths = new List<(string, string)> { ("1", "Assets/A.unity") };
            var catalog = new SceneCatalog(() =>
            {
                findCalls++;
                return paths.ToList();
            });

            Assert.That(catalog.Scenes.Count, Is.EqualTo(1));
            paths.Add(("2", "Assets/B.unity"));
            Assert.That(catalog.Scenes.Count, Is.EqualTo(1));
            Assert.That(findCalls, Is.EqualTo(1));

            catalog.MarkDirty();

            Assert.That(catalog.Scenes.Count, Is.EqualTo(2));
            Assert.That(findCalls, Is.EqualTo(2));
        }
    }
}

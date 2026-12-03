using EditorTools.PlayFromBootstrap;
using NUnit.Framework;

namespace EditorTools.Tests
{
    public class BootstrapPlayModeTests
    {
        [TestCase("Assets/InitTestScene0f3c2a1e-1111-2222-3333-444455556666.unity", true)]
        [TestCase("Assets/Scenes/InitTestScene.unity", false)]
        [TestCase("Assets/Scenes/Bootstrap.unity", false)]
        [TestCase("", false)]
        public void IsTestRunnerScene(string path, bool expected)
        {
            Assert.That(BootstrapPlayMode.IsTestRunnerScene(path), Is.EqualTo(expected));
        }
    }
}

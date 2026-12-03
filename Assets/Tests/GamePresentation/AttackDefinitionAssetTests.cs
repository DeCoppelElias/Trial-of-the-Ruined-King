using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace GamePresentation.Tests
{
    // Every attack asset can draw its attack, as the attack presenter checks at startup.
    // See docs/adr/attacks.md.
    [TestFixture]
    public class AttackDefinitionAssetTests
    {
        private static IEnumerable<TestCaseData> AllDefinitions()
        {
            return AssetDatabase.FindAssets("t:" + nameof(AttackDefinitionAssetBase))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => new TestCaseData(path).SetName(System.IO.Path.GetFileNameWithoutExtension(path)));
        }

        [Test]
        public void DefinitionAssetsExist()
        {
            Assert.IsNotEmpty(AllDefinitions().ToList(), "no attack definition assets were found");
        }

        [TestCaseSource(nameof(AllDefinitions))]
        public void Definition_CanDrawItsAttack(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<AttackDefinitionAssetBase>(path);

            Assert.IsInstanceOf<AttackDefinitionAsset>(asset);
            Assert.DoesNotThrow(((AttackDefinitionAsset)asset).CheckPresentation);
        }
    }
}

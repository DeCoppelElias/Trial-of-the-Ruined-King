using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Gameplay.Tests
{
    // Checks the run's assets themselves. Step parameters are [SerializeReference], so
    // renaming or moving a parameter type empties them silently. Building the run's
    // settings throws on any broken asset, as the game does at startup.
    // See docs/adr/domain-spawning.md.
    [TestFixture]
    public class AttackSequenceAssetTests
    {
        private const string RunSettingsPath = "Assets/Scriptable Objects/Run Settings.asset";

        private static RunSettings LoadRunSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<RunSettings>(RunSettingsPath);
            Assert.IsNotNull(settings, $"no Run Settings asset at {RunSettingsPath}");
            return settings;
        }

        private static IEnumerable<TestCaseData> AllSequences()
        {
            return AssetDatabase.FindAssets("t:" + nameof(AttackSequenceDefinition))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => new TestCaseData(path).SetName(System.IO.Path.GetFileNameWithoutExtension(path)));
        }

        [Test]
        public void SequenceAssetsExist()
        {
            Assert.IsNotEmpty(AllSequences().ToList(), "no attack sequence assets were found");
        }

        // Also covers sequences the Run Settings asset does not list yet.
        [TestCaseSource(nameof(AllSequences))]
        public void Sequence_BuildsInTheRunsArena(string path)
        {
            var settings = LoadRunSettings();
            var sequence = AssetDatabase.LoadAssetAtPath<AttackSequenceDefinition>(path);
            var arena = new RectangleArena(settings.arenaWidth, settings.arenaHeight);

            AttackSequence built = null;
            Assert.DoesNotThrow(() => built = sequence.ToAttackSequence(arena));
            foreach (SequenceStep step in built.Steps)
                AssertTimingHoldsAcrossTheRun(settings, step.Timing);
        }

        private static IEnumerable<TestCaseData> AllDefinitions()
        {
            return AssetDatabase.FindAssets("t:" + nameof(AttackDefinitionBase))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => new TestCaseData(path).SetName(System.IO.Path.GetFileNameWithoutExtension(path)));
        }

        // Also covers definitions the Run Settings asset does not list yet.
        [TestCaseSource(nameof(AllDefinitions))]
        public void Definition_TimingHoldsAcrossTheRun(string path)
        {
            var definition = AssetDatabase.LoadAssetAtPath<AttackDefinitionBase>(path);

            AssertTimingHoldsAcrossTheRun(LoadRunSettings(), definition.attackTiming);
        }

        // Also covers definitions the Run Settings asset does not list yet.
        [TestCaseSource(nameof(AllDefinitions))]
        public void Definition_BuildsItsOption(string path)
        {
            var definition = AssetDatabase.LoadAssetAtPath<AttackDefinitionBase>(path);

            Assert.DoesNotThrow(() => definition.BuildOption());
        }

        // At both ends of the run's difficulty, as building the run checks for listed assets.
        private static void AssertTimingHoldsAcrossTheRun(RunSettings settings, AttackTiming timing)
        {
            Assert.DoesNotThrow(() => timing.Multiply(settings.attackTimingMultiplier).ToStages());
            Assert.DoesNotThrow(() => timing.Multiply(settings.minAttackTimingMultiplier).ToStages());
        }

        [Test]
        public void RunSettings_BuildsTheRun()
        {
            var settings = LoadRunSettings();
            var arena = new RectangleArena(settings.arenaWidth, settings.arenaHeight);
            var random = new RandomSource(1);

            Assert.DoesNotThrow(() =>
            {
                var player = new Player(settings.playerHealth, settings.playerStart, null, settings.playerHitWidth);
                SpawnSettings spawn = settings.BuildSpawnSettings(arena);
                new AttackSpawner(spawn, new AttackService(),
                    AttackFactoryRegistry.Standard(arena, random, spawn, player.HitWidth), random);
            });
            Assert.DoesNotThrow(() => settings.BuildCoinSettings());
            Assert.AreEqual(TileType.Floor, arena.GetTileType(settings.playerStart), "the player start is a floor tile");
        }

        // Grid positions are serialized by field name inside the step parameters.
        [Test]
        public void HammerPositions_LoadFromTheAsset()
        {
            var sequence = AssetDatabase.LoadAssetAtPath<AttackSequenceDefinition>(
                "Assets/Scriptable Objects/Attacks/Attack Sequences/Hammer Corner Top Right Easy.asset");

            var positions = sequence.steps
                .Select(step => step.parameters)
                .OfType<HammerParameters>()
                .Select(hammer => hammer.hammerPosition)
                .ToList();

            CollectionAssert.AreEqual(
                new[] { new GridPosition(0, 0), new GridPosition(2, 1), new GridPosition(0, 2) },
                positions);
        }
    }
}

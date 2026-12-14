using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Gameplay.Tests
{
    // Checks the run's assets themselves. Placements are [SerializeReference], so
    // renaming or moving a placement type empties steps silently. Building the run's
    // settings throws on any broken asset, as the game does at startup.
    // See docs/adr/attacks.md.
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

        private static IEnumerable<TestCaseData> AllOf(string typeName)
        {
            return AssetDatabase.FindAssets("t:" + typeName)
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => new TestCaseData(path).SetName(System.IO.Path.GetFileNameWithoutExtension(path)));
        }

        private static IEnumerable<TestCaseData> AllSequences() => AllOf(nameof(AttackSequenceDefinition));
        private static IEnumerable<TestCaseData> AllDefinitions() => AllOf(nameof(AttackDefinitionAssetBase));

        // Every attack asset in the project, built as the run would build it.
        private static Dictionary<AttackDefinitionAssetBase, AttackDefinition> BuildEveryDefinition(RunSettings settings)
        {
            var arena = new RectangleArena(settings.arenaWidth, settings.arenaHeight);
            return AssetDatabase.FindAssets("t:" + nameof(AttackDefinitionAssetBase))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<AttackDefinitionAssetBase>)
                .ToDictionary(asset => asset, asset => asset.BuildDefinition(arena, settings.playerHitWidth));
        }

        // At both ends of the run's difficulty, as building the run checks for listed assets.
        private static void AssertStagesHoldAcrossTheRun(RunSettings settings, AttackDefinition definition)
        {
            var floors = new TimingFloors(settings.minReadTime, settings.minWarningTime);
            Assert.DoesNotThrow(() => definition.StagesAt(settings.attackTimingMultiplier, floors));
            Assert.DoesNotThrow(() => definition.StagesAt(settings.minAttackTimingMultiplier, floors));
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

            AttackSequence built = null;
            Assert.DoesNotThrow(() => built = sequence.ToAttackSequence(BuildEveryDefinition(settings)));
            foreach (SequenceStep step in built.Steps)
                AssertStagesHoldAcrossTheRun(settings, step.Definition);
        }

        // An emptied step is what a renamed placement type leaves behind.
        [TestCaseSource(nameof(AllSequences))]
        public void Sequence_EveryStepHasAnAttackAndAPlacement(string path)
        {
            var sequence = AssetDatabase.LoadAssetAtPath<AttackSequenceDefinition>(path);

            Assert.IsNotEmpty(sequence.steps);
            for (int i = 0; i < sequence.steps.Count; i++)
            {
                Assert.IsNotNull(sequence.steps[i].definition, $"step {i} has no attack");
                Assert.IsNotNull(sequence.steps[i].placement, $"step {i} has no placement");
            }
        }

        // Also covers definitions the Run Settings asset does not list yet.
        [TestCaseSource(nameof(AllDefinitions))]
        public void Definition_BuildsAndHoldsAcrossTheRun(string path)
        {
            var settings = LoadRunSettings();
            var asset = AssetDatabase.LoadAssetAtPath<AttackDefinitionAssetBase>(path);
            var arena = new RectangleArena(settings.arenaWidth, settings.arenaHeight);

            AttackDefinition definition = null;
            Assert.DoesNotThrow(() => definition = asset.BuildDefinition(arena, settings.playerHitWidth));
            AssertStagesHoldAcrossTheRun(settings, definition);
        }

        [Test]
        public void RunSettings_BuildsTheRun()
        {
            var settings = LoadRunSettings();
            var arena = new RectangleArena(settings.arenaWidth, settings.arenaHeight);

            Assert.DoesNotThrow(() =>
            {
                var player = new Player(settings.playerHealth, settings.playerStart, null, settings.playerHitWidth);
                var definitions = settings.BuildAttackDefinitions(arena, player.HitWidth);
                SpawnSettings spawn = settings.BuildSpawnSettings(definitions);
                new AttackSpawner(spawn, new AttackService(), arena, new RandomSource(1));
            });
            Assert.DoesNotThrow(() => settings.BuildCoinSettings());
            Assert.DoesNotThrow(() => settings.BuildMoveSettings());
            Assert.AreEqual(TileType.Floor, arena.GetTileType(settings.playerStart), "the player start is a floor tile");
        }

        [Test]
        public void TheRunSettingsAsset_BuildsItsHolds()
        {
            RunSettings settings = LoadRunSettings();

            TimeHoldSettings holds = settings.BuildTimeHoldSettings();

            Assert.AreEqual(settings.hitStop, holds.HitStop);
            Assert.AreEqual(settings.deathRamp, holds.DeathRamp);
        }

        // Every sequence asset can appear in a run.
        [Test]
        public void RunSettings_ListsEverySequence()
        {
            var listed = LoadRunSettings().attackSequences.Select(AssetDatabase.GetAssetPath);

            CollectionAssert.AreEquivalent(AllSequences().Select(data => (string)data.Arguments[0]), listed);
        }

        // A mistyped rating line loads silently as medium, or unlocked from the start.
        [TestCase("Top To Bottom", Intensity.Light, 0f)]
        [TestCase("Bottom To Top", Intensity.Light, 0f)]
        [TestCase("Column Sweep", Intensity.Light, 0f)]
        [TestCase("Hammer Echo", Intensity.Light, 0f)]
        [TestCase("Hammer Lane", Intensity.Light, 0f)]
        [TestCase("Alternating Rows", Intensity.Medium, 0f)]
        [TestCase("Hammer Zigzag", Intensity.Medium, 0f)]
        [TestCase("Alternating Columns", Intensity.Medium, 0.2f)]
        [TestCase("Pincer", Intensity.Medium, 0.2f)]
        [TestCase("Double Cross", Intensity.Medium, 0f)]
        [TestCase("4 Corners", Intensity.Heavy, 0f)]
        [TestCase("Closing Walls", Intensity.Heavy, 0f)]
        [TestCase("Crossfire", Intensity.Heavy, 0.3f)]
        [TestCase("4 Corners Twice", Intensity.Heavy, 0.5f)]
        public void Sequence_LoadsItsRating(string name, Intensity intensity, float unlockDifficulty)
        {
            var sequence = AssetDatabase.LoadAssetAtPath<AttackSequenceDefinition>(
                $"Assets/Scriptable Objects/Attacks/Attack Sequences/{name}.asset");

            Assert.IsNotNull(sequence, $"no sequence asset named {name}");
            Assert.AreEqual(intensity, sequence.intensity);
            Assert.AreEqual(unlockDifficulty, sequence.unlockDifficulty, 1e-5f);
        }

        // Grid positions are serialized by field name inside the placements.
        [Test]
        public void HammerPositions_LoadFromTheAsset()
        {
            var sequence = AssetDatabase.LoadAssetAtPath<AttackSequenceDefinition>(
                "Assets/Scriptable Objects/Attacks/Attack Sequences/Hammer Zigzag.asset");

            var positions = sequence.steps
                .Select(step => step.placement)
                .OfType<HammerPlacement>()
                .Select(hammer => hammer.Middle)
                .ToList();

            CollectionAssert.AreEqual(
                new[] { new GridPosition(0, 0), new GridPosition(2, 1), new GridPosition(0, 2) },
                positions);
        }
    }
}

using Domain.Models;
using NUnit.Framework;
using System;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class SpawningModelTests
    {
        private readonly RectangleArena _arena = new RectangleArena(3, 4);

        [Test]
        public void FairnessSettings_WithABrokenValue_Throws()
        {
            Assert.Throws<ArgumentException>(() => new FairnessSettings(-0.1f, true, 0.5f, 0.2f));
            Assert.Throws<ArgumentException>(() => new FairnessSettings(1.1f, true, 0.5f, 0.2f));
            Assert.Throws<ArgumentException>(() => new FairnessSettings(float.NaN, true, 0.5f, 0.2f));
            Assert.Throws<ArgumentException>(() => new FairnessSettings(0.25f, true, -1f, 0.2f));
            Assert.Throws<ArgumentException>(() => new FairnessSettings(0.25f, true, 0.5f, float.NaN));
            Assert.Throws<ArgumentException>(() => new FairnessSettings(0.25f, true, float.PositiveInfinity, 0.2f));
        }

        [Test]
        public void FairnessSettings_KeepTheirValues()
        {
            var fairness = new FairnessSettings(0.25f, true, 0.5f, 0.2f);

            Assert.AreEqual(0.25f, fairness.MinFreeShare);
            Assert.IsTrue(fairness.BlockDuplicates);
            Assert.AreEqual(0.5f, fairness.Floors.ReadTime);
            Assert.AreEqual(0.2f, fairness.Floors.WarningTime);
        }

        [Test]
        public void Sequence_WithNoSteps_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena));
        }

        [Test]
        public void Sequence_WithANegativeDelay_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (-1f, TestSettings.Hammer(0, 0))));
        }

        [Test]
        public void Sequence_OutsideTheArena_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (0f, new SpearPlacement(SpearDirection.LeftToRight, 4))));
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (0f, new SpearPlacement(SpearDirection.TopToBottom, 3))));
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (0f, TestSettings.Hammer(3, 0))));
        }

        [Test]
        public void Sequence_KeepsItsRating()
        {
            var sequence = new AttackSequence("rated", Intensity.Heavy, 0.3f,
                new[] { new SequenceStep(0f, TestSettings.HammerDef(_arena), TestSettings.Hammer(0, 0)) });

            Assert.AreEqual(Intensity.Heavy, sequence.Intensity);
            Assert.AreEqual(0.3f, sequence.UnlockDifficulty);
        }

        [Test]
        public void Sequence_WithAnUnlockDifficultyOutsideTheCurve_Throws()
        {
            var steps = new[] { new SequenceStep(0f, TestSettings.HammerDef(_arena), TestSettings.Hammer(0, 0)) };

            Assert.Throws<ArgumentException>(() => new AttackSequence("early", Intensity.Light, -0.1f, steps));
            Assert.Throws<ArgumentException>(() => new AttackSequence("late", Intensity.Light, 1.1f, steps));
            Assert.Throws<ArgumentException>(() => new AttackSequence("broken", Intensity.Light, float.NaN, steps));
        }

        [Test]
        public void Sequence_OrdersItsStepsByDelay()
        {
            var sequence = TestSettings.Sequence(_arena, (2f, TestSettings.Hammer(0, 0)), (1f, TestSettings.Hammer(1, 1)));

            CollectionAssert.AreEqual(new[] { 1f, 2f }, sequence.Steps.Select(step => step.Delay));
        }

        [Test]
        public void Difficulty_HoldsAtZero_ThenEasesOutToItsTop()
        {
            var curve = new DifficultyCurve(30f, 180f, 3f, 1f, 1f, 0.5f);

            Assert.AreEqual(0f, curve.LevelAt(0f));
            Assert.AreEqual(0f, curve.LevelAt(30f));
            Assert.AreEqual(0.36f, curve.LevelAt(60f), 1e-5f);
            Assert.AreEqual(0.84f, curve.LevelAt(120f), 1e-5f);
            Assert.AreEqual(1f, curve.LevelAt(180f));
            Assert.AreEqual(1f, curve.LevelAt(500f), "it stays at its top");
            Assert.AreEqual(2f, curve.GapAt(0.5f), 1e-5f);
            Assert.AreEqual(0.75f, curve.MultiplierAt(0.5f), 1e-5f);
        }

        [Test]
        public void Difficulty_WithNoHoldOrRamp_IsAtItsTop()
        {
            Assert.AreEqual(1f, new DifficultyCurve(0f, 0f, 3f, 1f, 1f, 0.5f).LevelAt(0f));
        }

        [Test]
        public void Difficulty_WithItsTopAtTheEndOfTheHold_StepsFromZeroToOne()
        {
            var curve = new DifficultyCurve(30f, 30f, 3f, 1f, 1f, 0.5f);

            Assert.AreEqual(0f, curve.LevelAt(29.9f));
            Assert.AreEqual(1f, curve.LevelAt(30f));
        }

        [Test]
        public void Difficulty_WithANegativeHold_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(-1f, 10f, 3f, 1f, 1f, 1f));
        }

        [Test]
        public void Difficulty_WithItsTopBeforeTheHoldEnds_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(30f, 20f, 3f, 1f, 1f, 1f));
        }

        [Test]
        public void Difficulty_WithAGapOfZero_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(0f, 10f, 0f, 1f, 1f, 1f));
        }

        [Test]
        public void SpawnSettings_WithATimingBrokenAtTheHardestDifficulty_Throws()
        {
            // An Impact of 0.02 s is above one step at full length and below it at half.
            var fragile = TestSettings.HammerDef(_arena, TestSettings.OneStrike(1f, 0.5f, 0f, 0.02f, 0.5f));

            Assert.DoesNotThrow(() => TestSettings.Spawn(_arena, randomAttacks: new[] { fragile }));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, endMultiplier: 0.5f, randomAttacks: new[] { fragile }));
        }

        [Test]
        public void SpawnSettings_WithASequenceTimingBroken_Throws()
        {
            var broken = TestSettings.HammerDef(_arena, TestSettings.OneStrike(1f, 0.5f, 0f, 0f, 0.5f));
            var sequence = new AttackSequence("broken", Intensity.Medium, 0f, new[] { new SequenceStep(0f, broken, TestSettings.Hammer(0, 0)) });

            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, sequences: new[] { sequence }));
        }

        [Test]
        public void SpawnSettings_WithAnImpactTheWarningFloorCannotHold_Throws()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Warning, 0.5f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Impact, 0.25f),
                new TimedStage(AttackStage.Recovery, 0.5f)
            };
            var twice = TestSettings.HammerDef(_arena, stages);

            Assert.DoesNotThrow(() => TestSettings.Spawn(_arena, randomAttacks: new[] { twice }));
            var error = Assert.Throws<ArgumentException>(() =>
                TestSettings.Spawn(_arena, randomAttacks: new[] { twice }, minWarningTime: 0.2f));
            StringAssert.Contains("hammer", error.Message);
        }

        [Test]
        public void SpawnSettings_WithNoRandomAttacks_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, randomAttacks: new AttackDefinition[0]));
        }

        private Attack Row(int row, SpearDirection direction = SpearDirection.LeftToRight) =>
            TestSettings.Spear(direction, row, TestSettings.Stages(), _arena);

        [Test]
        public void PlacementRule_Fits_WhenEnoughOfTheArenaStaysFree()
        {
            var taken = new[] { Row(0), Row(1) };

            // Rows 0 to 2 cover 9 of 12 tiles, so 3 stay free.
            Assert.IsTrue(new PlacementRule(taken, _arena, 0.25f, false).Fits(Row(2)));
            Assert.IsFalse(new PlacementRule(taken, _arena, 0.26f, false).Fits(Row(2)));
        }

        [Test]
        public void PlacementRule_IgnoresAttacksThatCanNoLongerHurt()
        {
            var spent = new Attack[]
            {
                TestSettings.SpentSpear(SpearDirection.LeftToRight, 0, _arena),
                TestSettings.SpentSpear(SpearDirection.LeftToRight, 1, _arena),
                TestSettings.SpentSpear(SpearDirection.LeftToRight, 2, _arena)
            };

            Assert.IsTrue(new PlacementRule(spent, _arena, 0.25f, true).Fits(Row(3)));
            Assert.IsTrue(new PlacementRule(spent, _arena, 0.25f, true).Fits(Row(0)), "a spent attack is no duplicate");
        }

        [Test]
        public void PlacementRule_BlocksAnAttackOnExactlyTheTilesOfAnActiveOne()
        {
            var taken = new[] { Row(0) };

            Assert.IsFalse(new PlacementRule(taken, _arena, 0f, true).Fits(Row(0, SpearDirection.RightToLeft)));
            Assert.IsTrue(new PlacementRule(taken, _arena, 0f, false).Fits(Row(0, SpearDirection.RightToLeft)));
        }

        [Test]
        public void PlacementRule_AllowsAttacksToCross()
        {
            var column = TestSettings.Spear(SpearDirection.TopToBottom, 0, TestSettings.Stages(), _arena);

            Assert.IsTrue(new PlacementRule(new[] { column }, _arena, 0.25f, true).Fits(Row(0)));
        }

        [Test]
        public void PlacementRule_CountsOnlyFloorTiles()
        {
            var missingTopRow = new ArenaWithMissingTiles(3, 4,
                new GridPosition(0, 3), new GridPosition(1, 3), new GridPosition(2, 3));
            Attack row = TestSettings.Spear(SpearDirection.LeftToRight, 0, TestSettings.Stages(), missingTopRow);

            // A full arena keeps 9 of 12 free and needs 9. Without the top row it keeps 6 of 9 and needs 7.
            Assert.IsTrue(new PlacementRule(new Attack[0], _arena, 0.67f, false).Fits(Row(0)));
            Assert.IsFalse(new PlacementRule(new Attack[0], missingTopRow, 0.67f, false).Fits(row));
        }

        [Test]
        public void Difficulty_WithAGapShorterThanAStep_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(0f, 10f, 3f, 0.001f, 1f, 1f));
        }

        [Test]
        public void SpawnSettings_WithANaNSetting_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, minOffset: float.NaN));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, minFreeShare: float.NaN));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, sequenceChance: float.NaN));
            Assert.Throws<ArgumentException>(() => new CoinSettings(1f, float.NaN, 1));
        }

        [Test]
        public void Placements_AreCopied_SoTheAssetCannotChangeThemLater()
        {
            var placement = new HammerPlacement(new GridPosition(0, 0), HorizontalDirection.LeftToRight);
            var step = new SequenceStep(0f, TestSettings.HammerDef(_arena), placement);

            placement.Middle = new GridPosition(2, 2);

            Assert.AreEqual(new GridPosition(0, 0), ((HammerPlacement)step.Placement).Middle);
        }

        [Test]
        public void Sequence_StepWithAnotherKindsPlacement_Throws()
        {
            var step = new SequenceStep(0f, TestSettings.HammerDef(_arena), new SpearPlacement(SpearDirection.LeftToRight, 0));

            var error = Assert.Throws<ArgumentException>(() => new AttackSequence("mixed", Intensity.Medium, 0f, new[] { step }));

            StringAssert.Contains("step 0", error.Message);
        }

        [Test]
        public void Sequence_StepWithNoAttack_Throws()
        {
            var step = new SequenceStep(0f, null, TestSettings.Hammer(0, 0));

            Assert.Throws<ArgumentException>(() => new AttackSequence("empty", Intensity.Medium, 0f, new[] { step }));
        }

        [Test]
        public void Sequence_Error_NamesTheStepAsAuthored()
        {
            var error = Assert.Throws<ArgumentException>(() =>
                TestSettings.Sequence(_arena, (2f, TestSettings.Hammer(5, 0)), (1f, TestSettings.Hammer(0, 0))));

            StringAssert.Contains("step 0", error.Message);
        }
    }
}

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
            Assert.AreEqual(0.5f, fairness.MinReadTime);
            Assert.AreEqual(0.2f, fairness.MinWarningTime);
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
        public void Sequence_OrdersItsStepsByDelay()
        {
            var sequence = TestSettings.Sequence(_arena, (2f, TestSettings.Hammer(0, 0)), (1f, TestSettings.Hammer(1, 1)));

            CollectionAssert.AreEqual(new[] { 1f, 2f }, sequence.Steps.Select(step => step.Delay));
        }

        [Test]
        public void Difficulty_RisesOverTheRampThenStays()
        {
            var curve = new DifficultyCurve(10f, 3f, 1f, 1f, 0.5f);

            Assert.AreEqual(0f, curve.LevelAt(0f));
            Assert.AreEqual(0.5f, curve.LevelAt(5f));
            Assert.AreEqual(1f, curve.LevelAt(20f));
            Assert.AreEqual(2f, curve.GapAt(0.5f), 1e-5f);
            Assert.AreEqual(0.75f, curve.MultiplierAt(0.5f), 1e-5f);
        }

        [Test]
        public void Difficulty_WithNoRamp_IsAtItsHardest()
        {
            Assert.AreEqual(1f, new DifficultyCurve(0f, 3f, 1f, 1f, 0.5f).LevelAt(0f));
        }

        [Test]
        public void Difficulty_WithAGapOfZero_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(10f, 0f, 1f, 1f, 1f));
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
            var sequence = new AttackSequence("broken", new[] { new SequenceStep(0f, broken, TestSettings.Hammer(0, 0)) });

            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, sequences: new[] { sequence }));
        }

        [Test]
        public void SpawnSettings_WithNoRandomAttacks_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, randomAttacks: new AttackDefinition[0]));
        }

        [Test]
        public void PlacementRule_TileOfAnyActiveAttack_IsTaken()
        {
            var first = TestSettings.Spear(SpearDirection.LeftToRight, 0, TestSettings.Stages(), _arena);
            var second = TestSettings.Spear(SpearDirection.RightToLeft, 0, TestSettings.Stages(), _arena);

            var rule = new PlacementRule(new Attack[] { first, second }, 0.5f);

            Assert.IsFalse(rule.IsFree(new GridPosition(1, 0)));
            Assert.IsTrue(rule.IsFree(new GridPosition(1, 1)));
        }

        [Test]
        public void PlacementRule_Fits_WhenEnoughOfItsAreaIsFree()
        {
            var column = TestSettings.Spear(SpearDirection.TopToBottom, 0, TestSettings.Stages(), _arena);
            var row = TestSettings.Spear(SpearDirection.LeftToRight, 0, TestSettings.Stages(), _arena);

            // The row shares one of its three tiles with the column: two thirds are free.
            Assert.IsTrue(new PlacementRule(new Attack[] { column }, 0.6f).Fits(row));
            Assert.IsFalse(new PlacementRule(new Attack[] { column }, 0.7f).Fits(row));
        }

        [Test]
        public void Difficulty_WithAGapShorterThanAStep_Throws()
        {
            Assert.Throws<ArgumentException>(() => new DifficultyCurve(10f, 3f, 0.001f, 1f, 1f));
        }

        [Test]
        public void SpawnSettings_WithANaNSetting_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, minOffset: float.NaN));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, minFreeShare: float.NaN));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, randomAttackWeight: float.NaN));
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

            var error = Assert.Throws<ArgumentException>(() => new AttackSequence("mixed", new[] { step }));

            StringAssert.Contains("step 0", error.Message);
        }

        [Test]
        public void Sequence_StepWithNoAttack_Throws()
        {
            var step = new SequenceStep(0f, null, TestSettings.Hammer(0, 0));

            Assert.Throws<ArgumentException>(() => new AttackSequence("empty", new[] { step }));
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

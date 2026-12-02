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
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (0f, new SpearRowSpec(4, HorizontalDirection.LeftToRight))));
            Assert.Throws<ArgumentException>(() => TestSettings.Sequence(_arena, (0f, new SpearColumnSpec(3, VerticalDirection.TopToBottom))));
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
            var fragile = new RandomAttackOption(typeof(HammerAttack), new AttackTiming(1f, 0.5f, 0f, 0.02f, 0.5f));

            Assert.DoesNotThrow(() => TestSettings.Spawn(_arena, randomAttacks: new[] { fragile }));
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, endMultiplier: 0.5f, randomAttacks: new[] { fragile }));
        }

        [Test]
        public void SpawnSettings_WithASequenceTimingBroken_Throws()
        {
            var broken = new AttackSequence("broken",
                new[] { new SequenceStep(0f, TestSettings.Hammer(0, 0), new AttackTiming(1f, 0.5f, 0f, 0f, 0.5f)) }, _arena);

            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, sequences: new[] { broken }));
        }

        [Test]
        public void SpawnSettings_WithNoRandomAttacks_Throws()
        {
            Assert.Throws<ArgumentException>(() => TestSettings.Spawn(_arena, randomAttacks: new RandomAttackOption[0]));
        }

        [Test]
        public void PlacementRule_TileOfAnyActiveAttack_IsTaken()
        {
            var first = TestSettings.SpearRow(0, HorizontalDirection.LeftToRight, TestSettings.Timing, _arena);
            var second = TestSettings.SpearRow(0, HorizontalDirection.RightToLeft, TestSettings.Timing, _arena);

            var rule = new PlacementRule(new Attack[] { first, second }, 0.5f);

            Assert.IsFalse(rule.IsFree(new GridPosition(1, 0)));
            Assert.IsTrue(rule.IsFree(new GridPosition(1, 1)));
        }

        [Test]
        public void PlacementRule_Fits_WhenEnoughOfItsAreaIsFree()
        {
            var column = TestSettings.SpearColumn(0, VerticalDirection.TopToBottom, TestSettings.Timing, _arena);
            var row = TestSettings.SpearRow(0, HorizontalDirection.LeftToRight, TestSettings.Timing, _arena);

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
        public void Timings_AreCopied_SoTheAssetCannotChangeThemLater()
        {
            var timing = TestSettings.Timing;
            var option = new RandomAttackOption(typeof(HammerAttack), timing);
            var step = new SequenceStep(0f, TestSettings.Hammer(0, 0), timing);

            timing.ImpactDuration = 0f;

            Assert.AreEqual(0.25f, option.Timing.ImpactDuration);
            Assert.AreEqual(0.25f, step.Timing.ImpactDuration);
        }

        [Test]
        public void Sequence_Error_NamesTheStepAsAuthored()
        {
            var error = Assert.Throws<ArgumentException>(() =>
                TestSettings.Sequence(_arena, (2f, TestSettings.Hammer(5, 0)), (1f, TestSettings.Hammer(0, 0))));

            StringAssert.Contains("step 0", error.Message);
        }

        [Test]
        public void SpearAttackOption_WithABrokenOrMissingFlight_Throws()
        {
            var broken = TestSettings.Flight;
            broken.Length = 0f;

            Assert.Throws<ArgumentException>(() => new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, broken));
            Assert.Throws<ArgumentNullException>(() => new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, null));
        }

        [Test]
        public void SpearAttackOption_KeepsItsFlight_WhenTheAssetChanges()
        {
            var flight = TestSettings.Flight;
            var option = new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, flight);

            flight.Length = 5f;

            Assert.AreEqual(1f, option.Flight.Length);
        }
    }
}

using Domain.Models;
using NUnit.Framework;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class TimingFloorsTests
    {
        private const float Step = 1f / 60f;

        private readonly RectangleArena _arena = new RectangleArena(3, 4);

        // At timing 0.5: read time 0.7 s, warning time 0.2 s.
        private HammerDefinition Hammer() =>
            TestSettings.HammerDef(_arena, TestSettings.OneStrike(1f, 0.3f, 0.1f, 0.25f, 0.5f));

        private static FairnessSettings Floors(float read, float warning) => new FairnessSettings(0f, false, read, warning);

        [Test]
        public void AnAttackAtItsFloors_Passes()
        {
            CollectionAssert.IsEmpty(TimingFloors.Breaks(Hammer(), 0.5f, Floors(0.7f, 0.2f)));
        }

        [Test]
        public void AReadTimeOneStepShort_Breaks()
        {
            var breaks = TimingFloors.Breaks(Hammer(), 0.5f, Floors(0.7f + Step, 0.2f)).ToList();

            Assert.AreEqual(1, breaks.Count);
            StringAssert.Contains("hammer", breaks[0]);
            StringAssert.Contains("read time", breaks[0]);
        }

        [Test]
        public void AWarningTimeOneStepShort_Breaks()
        {
            var breaks = TimingFloors.Breaks(Hammer(), 0.5f, Floors(0.7f, 0.2f + Step)).ToList();

            Assert.AreEqual(1, breaks.Count);
            StringAssert.Contains("warning time before Impact 1", breaks[0]);
        }

        [Test]
        public void EveryImpact_IsChecked()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Warning, 0.5f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Commit, 0.1f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Recovery, 0.5f)
            };

            var breaks = TimingFloors.Breaks(TestSettings.HammerDef(_arena, stages), 1f, Floors(0f, 0.2f)).ToList();

            Assert.AreEqual(1, breaks.Count);
            StringAssert.Contains("warning time before Impact 2", breaks[0]);
        }

        [Test]
        public void ARun_IsCheckedAtItsFastestTiming_IncludingSequenceAttacks()
        {
            // Warning time 0.2 s at timing 1, 0.1 s at timing 0.5.
            var quickSpear = new SpearDefinition("quick spear", TestSettings.OneStrike(1f, 0.2f, 0f, 0.25f, 0.5f),
                TestSettings.Flight, TestSettings.HitWidth, _arena);
            var sequence = new AttackSequence("test",
                new[] { new SequenceStep(0f, quickSpear, new SpearPlacement(SpearDirection.LeftToRight, 0)) });
            SpawnSettings settings = TestSettings.Spawn(_arena, startMultiplier: 1f, endMultiplier: 0.5f,
                sequences: new[] { sequence }, minReadTime: 0.5f, minWarningTime: 0.2f);

            var breaks = TimingFloors.Breaks(settings);

            Assert.AreEqual(1, breaks.Count, string.Join("\n", breaks));
            StringAssert.Contains("quick spear", breaks[0]);
        }

        [Test]
        public void ARandomAttack_IsCheckedAtTheFastestTiming_WhenTimingSlowsOverTheRun()
        {
            var quickSpear = new SpearDefinition("quick spear", TestSettings.OneStrike(1f, 0.2f, 0f, 0.25f, 0.5f),
                TestSettings.Flight, TestSettings.HitWidth, _arena);
            SpawnSettings settings = TestSettings.Spawn(_arena, startMultiplier: 0.5f, endMultiplier: 1f,
                randomAttacks: new AttackDefinition[] { quickSpear }, minReadTime: 0.5f, minWarningTime: 0.2f);

            var breaks = TimingFloors.Breaks(settings);

            Assert.AreEqual(1, breaks.Count, string.Join("\n", breaks));
            StringAssert.Contains("at timing 0.5", breaks[0]);
        }
    }
}

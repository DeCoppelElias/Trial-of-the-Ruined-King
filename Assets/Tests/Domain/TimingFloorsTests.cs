using Domain.Models;
using NUnit.Framework;
using System;

namespace Domain.Tests
{
    [TestFixture]
    public class TimingFloorsTests
    {
        private const float Tolerance = 1e-5f;

        // Read time 0.7 s, warning time 0.2 s.
        private static TimedStage[] Hammer() => TestSettings.OneStrike(0.5f, 0.15f, 0.05f, 0.125f, 0.25f);

        private static float Length(TimedStage[] stages, int index) => stages[index].Duration;

        [Test]
        public void AnAttackAtItsFloors_IsUnchanged()
        {
            TimedStage[] held = new TimingFloors(0.7f, 0.2f).Hold(Hammer());

            CollectionAssert.AreEqual(Hammer(), held);
        }

        [Test]
        public void AShortWarningTime_IsLengthenedInTheWarning()
        {
            TimedStage[] held = new TimingFloors(0f, 0.3f).Hold(Hammer());

            Assert.AreEqual(0.25f, Length(held, 1), Tolerance, "the Warning takes the missing 0.1 s");
            Assert.AreEqual(0.05f, Length(held, 2), Tolerance, "the Commit is unchanged");
        }

        [Test]
        public void AShortReadTime_IsLengthenedInTheTelegraph()
        {
            TimedStage[] held = new TimingFloors(1f, 0.2f).Hold(Hammer());

            Assert.AreEqual(0.8f, Length(held, 0), Tolerance);
        }

        [Test]
        public void TheReadTime_CountsTheWarningTheFloorAlreadyAdded()
        {
            TimedStage[] held = new TimingFloors(1f, 0.3f).Hold(Hammer());

            Assert.AreEqual(0.25f, Length(held, 1), Tolerance);
            Assert.AreEqual(0.7f, Length(held, 0), Tolerance, "0.8 s before the Impact after the Warning grew, so 0.2 s more");
        }

        [Test]
        public void EveryImpact_IsHeld_AndAnImpactWithNoWarningUsesItsCommit()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Warning, 0.5f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Commit, 0.1f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Recovery, 0.5f)
            };

            TimedStage[] held = new TimingFloors(0f, 0.2f).Hold(stages);

            Assert.AreEqual(0.5f, Length(held, 1), Tolerance, "the first Impact already had 0.5 s");
            Assert.AreEqual(0.2f, Length(held, 3), Tolerance, "the second Impact's Commit takes the missing 0.1 s");
        }

        [Test]
        public void AWarningAfterARecovery_CountsAlone()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Warning, 0.15f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Recovery, 0.5f),
                new TimedStage(AttackStage.Warning, 0.1f), new TimedStage(AttackStage.Impact, 0.25f),
                new TimedStage(AttackStage.Recovery, 0.5f)
            };

            TimedStage[] held = new TimingFloors(0f, 0.2f).Hold(stages);

            Assert.AreEqual(0.2f, Length(held, 1), Tolerance);
            Assert.AreEqual(0.2f, Length(held, 4), Tolerance);
        }

        [Test]
        public void AnImpactUnderTheWarningFloor_WithNothingToLengthen_Throws()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Warning, 0.5f),
                new TimedStage(AttackStage.Impact, 0.25f), new TimedStage(AttackStage.Impact, 0.25f),
                new TimedStage(AttackStage.Recovery, 0.5f)
            };

            Assert.DoesNotThrow(() => TimingFloors.None.Hold(stages));
            var error = Assert.Throws<ArgumentException>(() => new TimingFloors(0f, 0.2f).Hold(stages));
            StringAssert.Contains("warning time floor", error.Message);
        }

        [Test]
        public void Hold_DoesNotChangeTheListItWasGiven()
        {
            TimedStage[] authored = Hammer();

            new TimingFloors(1f, 0.3f).Hold(authored);

            CollectionAssert.AreEqual(Hammer(), authored);
        }

        [Test]
        public void AFloorThatIsNotANumberOrNegative_Throws()
        {
            Assert.Throws<ArgumentException>(() => new TimingFloors(-1f, 0.2f));
            Assert.Throws<ArgumentException>(() => new TimingFloors(0.5f, float.NaN));
            Assert.Throws<ArgumentException>(() => new TimingFloors(float.PositiveInfinity, 0.2f));
        }
    }
}

using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackTimingTests
    {
        private readonly AttackTiming _timing = new AttackTiming(1f, 2f, 3f, 4f, 5f);

        [Test]
        public void GetTotalDuration_SumsEveryStage()
        {
            Assert.AreEqual(15f, _timing.GetTotalDuration());
        }

        [Test]
        public void ToStages_ListsOneStrikeInOrder()
        {
            var stages = _timing.ToStages();

            Assert.AreEqual(5, stages.Count);
            Assert.AreEqual(new TimedStage(AttackStage.Telegraph, 1f), stages[0]);
            Assert.AreEqual(new TimedStage(AttackStage.Warning, 2f), stages[1]);
            Assert.AreEqual(new TimedStage(AttackStage.Commit, 3f), stages[2]);
            Assert.AreEqual(new TimedStage(AttackStage.Impact, 4f), stages[3]);
            Assert.AreEqual(new TimedStage(AttackStage.Recovery, 5f), stages[4]);
        }

        [Test]
        public void Multiply_ScalesEveryStage_AndLeavesTheOriginalAlone()
        {
            var scaled = _timing.Multiply(0.5f);

            Assert.AreEqual(0.5f, scaled.TelegraphDuration);
            Assert.AreEqual(1f, scaled.WarningDuration);
            Assert.AreEqual(1.5f, scaled.CommitDuration);
            Assert.AreEqual(2f, scaled.ImpactDuration);
            Assert.AreEqual(2.5f, scaled.RecoveryDuration);
            Assert.AreEqual(15f, _timing.GetTotalDuration());
        }
    }
}

using Domain.Models;
using NUnit.Framework;
using System;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackStagesTests
    {
        private static TimedStage T(float d = 1f) => new TimedStage(AttackStage.Telegraph, d);
        private static TimedStage W(float d = 1f) => new TimedStage(AttackStage.Warning, d);
        private static TimedStage C(float d = 1f) => new TimedStage(AttackStage.Commit, d);
        private static TimedStage I(float d = 1f) => new TimedStage(AttackStage.Impact, d);
        private static TimedStage R(float d = 1f) => new TimedStage(AttackStage.Recovery, d);

        [Test]
        public void OneStrike_IsValid()
        {
            Assert.DoesNotThrow(() => new AttackStages(new[] { T(), W(), C(), I(), R() }));
        }

        [Test]
        public void StrikeWithoutCommit_IsValid()
        {
            Assert.DoesNotThrow(() => new AttackStages(new[] { T(), W(), I(3f), R() }));
        }

        [Test]
        public void RepeatedStrikes_UnderOneWarning_AreValid()
        {
            Assert.DoesNotThrow(() => new AttackStages(new[] { T(), W(), C(), I(), C(), I(), R() }));
        }

        [Test]
        public void ZeroLengthStagesOtherThanImpact_AreValid()
        {
            Assert.DoesNotThrow(() => new AttackStages(new[] { T(0f), W(0f), C(0f), I(), R(0f) }));
        }

        [Test]
        public void EmptyList_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new TimedStage[0]));
        }

        [Test]
        public void ListNotStartingWithTelegraph_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { W(), I(), R() }));
        }

        [Test]
        public void SecondTelegraph_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { T(), W(), I(), R(), T(), R() }));
        }

        [Test]
        public void ListNotEndingWithRecovery_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { T(), W(), I() }));
        }

        [Test]
        public void ImpactWithoutWarning_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { T(), C(), I(), R() }));
        }

        [Test]
        public void ImpactAfterRecovery_WithoutNewWarning_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { T(), W(), I(), R(), I(), R() }));
        }

        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void InvalidLength_IsRejected(float length)
        {
            Assert.Throws<ArgumentException>(() => new AttackStages(new[] { T(), W(length), I(), R() }));
        }

        [TestCase(AttackStage.None)]
        [TestCase(AttackStage.Complete)]
        public void StageThatIsNotAnAttackStage_IsRejected(AttackStage stage)
        {
            Assert.Throws<ArgumentException>(() =>
                new AttackStages(new[] { T(), W(), new TimedStage(stage, 1f), I(), R() }));
        }

        [Test]
        public void EachStage_BelongsToAnImpact()
        {
            // Telegraph, Warning and Commit belong to the Impact after them, Recovery to the one before.
            var stages = new AttackStages(new[] { T(), W(), C(), I(), R(), W(), C(), I(), C(), I(), R() });

            var expected = new[] { 0, 0, 0, 0, 0, 1, 1, 1, 2, 2, 2 };
            for (int i = 0; i < expected.Length; i++)
                Assert.AreEqual(expected[i], stages.ImpactIndexAt(i), $"stage {i} ({stages[i].Stage})");
        }

        [Test]
        public void StagesAfterTheLastImpact_BelongToIt()
        {
            var stages = new AttackStages(new[] { T(), W(), I(), R(), W(), C(), R() });

            for (int i = 0; i < stages.Count; i++)
                Assert.AreEqual(0, stages.ImpactIndexAt(i), $"stage {i} ({stages[i].Stage})");
        }

        [Test]
        public void LastImpact_IsTheLastImpactStageAndWhenItEnds()
        {
            var stages = new AttackStages(new[] { T(), W(), I(), R(), W(), I(), R() });

            Assert.AreEqual(5, stages.LastImpactIndex);
            Assert.AreEqual(6f, stages.EndOfLastImpact, 1e-6f);
        }

        [Test]
        public void WarningTimes_SumTheWarningAndCommitBeforeEachImpact()
        {
            var stages = new AttackStages(new[] { T(), W(0.25f), C(0.5f), I(), C(0.25f), I(), R(), W(0.5f), I(), R() });

            CollectionAssert.AreEqual(new[] { 0.75f, 0.25f, 0.5f }, stages.WarningTimes);
        }

        [Test]
        public void WarningTimes_DropAWarningARecoveryEnds()
        {
            var stages = new AttackStages(new[] { T(), W(0.3f), R(0.2f), W(0.05f), I(), R() });

            CollectionAssert.AreEqual(new[] { 0.05f }, stages.WarningTimes);
        }

        [Test]
        public void AStageListWithNoImpact_HasNoLastImpactOrWarningTimes()
        {
            var stages = new AttackStages(new[] { T(), W(), R() });

            Assert.AreEqual(-1, stages.LastImpactIndex);
            Assert.AreEqual(0f, stages.EndOfLastImpact);
            CollectionAssert.IsEmpty(stages.WarningTimes);
        }

        [Test]
        public void TimeUntilFirst_OfAnAbsentKind_IsTheWholeAttack()
        {
            var stages = new AttackStages(new[] { T(), W(), I(), R() });

            Assert.AreEqual(4f, stages.TimeUntilFirst(AttackStage.Commit), 1e-6f);
            Assert.AreEqual(stages.TotalDuration, stages.TimeUntilFirst(AttackStage.Commit), 1e-6f);
        }

        [Test]
        public void TimeUntilFirst_SumsTheStagesBeforeIt()
        {
            var stages = new AttackStages(new[] { T(0.75f), W(0.25f), C(0.5f), I(), R() });

            Assert.AreEqual(1f, stages.TimeUntilFirst(AttackStage.Commit), 1e-6f);
            Assert.AreEqual(1.5f, stages.TimeUntilFirst(AttackStage.Impact), 1e-6f);
            Assert.AreEqual(3.5f, stages.TotalDuration, 1e-6f);
        }
    }
}

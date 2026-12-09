using Domain.Models;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackTests
    {
        private IArena _arena;

        [SetUp]
        public void SetUp()
        {
            _arena = new RectangleArena(3, 4);
        }

        private sealed class EverywherePattern : IAttackPattern
        {
            private static readonly GridPosition[] Tiles = { new GridPosition(0, 0), new GridPosition(1, 0) };
            public IEnumerable<GridPosition> GetAffectedArea() => Tiles;
            public IEnumerable<GridPosition> GetImpactTiles(int impactIndex) => Tiles;
            public IEnumerable<GridPosition> GetDangerTiles(int impactIndex, float progress) => Tiles;
        }

        private sealed class RecordingPattern : IAttackPattern
        {
            private static readonly GridPosition[] Tiles = { new GridPosition(0, 0), new GridPosition(1, 0) };
            public int LastImpactIndex { get; private set; } = -1;
            public float LastProgress { get; private set; } = -1f;
            public IEnumerable<GridPosition> GetAffectedArea() => Tiles;
            public IEnumerable<GridPosition> GetImpactTiles(int impactIndex) => Tiles;

            public IEnumerable<GridPosition> GetDangerTiles(int impactIndex, float progress)
            {
                LastImpactIndex = impactIndex;
                LastProgress = progress;
                return Tiles;
            }
        }

        private sealed class PerImpactPattern : IAttackPattern
        {
            public IEnumerable<GridPosition> GetAffectedArea() => new[] { new GridPosition(0, 0), new GridPosition(1, 0) };
            public IEnumerable<GridPosition> GetImpactTiles(int impactIndex) => new[] { new GridPosition(impactIndex, 0) };
            public IEnumerable<GridPosition> GetDangerTiles(int impactIndex, float progress) => new[] { new GridPosition(impactIndex, 0) };
        }

        private sealed class ListedAttack : Attack
        {
            public ListedAttack(params TimedStage[] stages) : base(new AttackStages(stages), new EverywherePattern()) { }
            public ListedAttack(IAttackPattern pattern, params TimedStage[] stages) : base(new AttackStages(stages), pattern) { }
        }

        private static TimedStage S(AttackStage stage, float duration) => new TimedStage(stage, duration);

        // Telegraph, Warning, then three one-second strikes with a one-second Commit before each.
        private static ListedAttack TripleStrike(IAttackPattern pattern = null)
        {
            return new ListedAttack(pattern ?? new EverywherePattern(),
                S(AttackStage.Telegraph, 1f), S(AttackStage.Warning, 1f),
                S(AttackStage.Commit, 1f), S(AttackStage.Impact, 1f),
                S(AttackStage.Commit, 1f), S(AttackStage.Impact, 1f),
                S(AttackStage.Commit, 1f), S(AttackStage.Impact, 1f),
                S(AttackStage.Recovery, 1f));
        }

        // Each stage lasts one second, so one tick of one second moves to the next stage.
        private HammerAttack OneSecondStages(GridPosition? middle = null)
        {
            return new HammerAttack(middle ?? new GridPosition(1, 1), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _arena);
        }

        [Test]
        public void CanStillHurt_UntilItsLastImpactEnds()
        {
            ListedAttack attack = TripleStrike();
            attack.Start();

            attack.OnTick(2.5f);
            Assert.IsTrue(attack.CanStillHurt);
            Assert.AreEqual(5.5f, attack.TimeUntilHarmless, 1e-5f);

            attack.OnTick(6f);
            Assert.AreEqual(AttackStage.Recovery, attack.CurrentStage);
            Assert.IsFalse(attack.CanStillHurt);
            Assert.AreEqual(0f, attack.TimeUntilHarmless);
        }

        [Test]
        public void CanStillHurt_InARecoveryBetweenStrikes()
        {
            var attack = new ListedAttack(
                S(AttackStage.Telegraph, 1f), S(AttackStage.Warning, 1f), S(AttackStage.Impact, 1f),
                S(AttackStage.Recovery, 1f), S(AttackStage.Warning, 1f), S(AttackStage.Impact, 1f),
                S(AttackStage.Recovery, 1f));
            attack.Start();

            attack.OnTick(3.5f);

            Assert.AreEqual(AttackStage.Recovery, attack.CurrentStage);
            Assert.IsTrue(attack.CanStillHurt);
            Assert.AreEqual(2.5f, attack.TimeUntilHarmless, 1e-5f);
        }

        [Test]
        public void AnAttackWithNoImpact_CanNeverHurt()
        {
            var attack = new ListedAttack(S(AttackStage.Telegraph, 1f), S(AttackStage.Recovery, 1f));

            Assert.IsFalse(attack.CanStillHurt);
            attack.Start();
            Assert.IsFalse(attack.CanStillHurt);
            Assert.AreEqual(0f, attack.TimeUntilHarmless);
        }

        [Test]
        public void CanStillHurt_BeforeItStarts()
        {
            Assert.IsTrue(TripleStrike().CanStillHurt);
        }

        [Test]
        public void NewAttack_HasNotStarted()
        {
            var attack = OneSecondStages();

            Assert.AreEqual(AttackStage.None, attack.CurrentStage);
            Assert.IsFalse(attack.IsComplete());
        }

        [Test]
        public void Tick_BeforeStart_DoesNothing()
        {
            var attack = OneSecondStages();

            attack.OnTick(5f);

            Assert.AreEqual(AttackStage.None, attack.CurrentStage);
        }

        [Test]
        public void Start_EntersTelegraph_AndReportsIt()
        {
            var attack = OneSecondStages();
            var stages = new List<AttackStage>();
            attack.OnStageChanged += (a, stage) => stages.Add(stage);

            attack.Start();

            Assert.AreEqual(AttackStage.Telegraph, attack.CurrentStage);
            CollectionAssert.AreEqual(new[] { AttackStage.Telegraph }, stages);
        }

        [Test]
        public void Start_Twice_DoesNotRestart()
        {
            var attack = OneSecondStages();
            attack.Start();
            attack.OnTick(1f);

            attack.Start();

            Assert.AreEqual(AttackStage.Commit, attack.CurrentStage);
        }

        [Test]
        public void Ticking_MovesThroughEveryStageInOrder()
        {
            var attack = OneSecondStages();
            var stages = new List<AttackStage>();
            attack.OnStageChanged += (a, stage) => stages.Add(stage);
            int completions = 0;
            attack.OnAttackComplete += () => completions++;

            attack.Start();
            for (int i = 0; i < 4; i++) attack.OnTick(1f);

            CollectionAssert.AreEqual(
                new[] { AttackStage.Telegraph, AttackStage.Warning, AttackStage.Commit, AttackStage.Impact, AttackStage.Recovery },
                stages);
            Assert.IsTrue(attack.IsComplete());
            Assert.AreEqual(1, completions);
        }

        [Test]
        public void Tick_AfterComplete_DoesNothing()
        {
            var attack = OneSecondStages();
            int completions = 0;
            attack.OnAttackComplete += () => completions++;
            attack.Start();
            for (int i = 0; i < 4; i++) attack.OnTick(1f);

            attack.OnTick(1f);

            Assert.AreEqual(AttackStage.Complete, attack.CurrentStage);
            Assert.AreEqual(1, completions);
        }

        [Test]
        public void StageProgress_IsTheShareOfTheStageElapsed()
        {
            var attack = OneSecondStages();
            attack.Start();

            attack.OnTick(0.25f);

            Assert.AreEqual(0.25f, attack.GetStageProgress(), 1e-5f);
        }

        [Test]
        public void StageProgress_OfAZeroLengthStage_IsFull()
        {
            var attack = new HammerAttack(new GridPosition(1, 1), HorizontalDirection.LeftToRight,
                TestSettings.Stages(0f, 0f, 1f, 1f, 1f), _arena);
            attack.Start();

            Assert.AreEqual(1f, attack.GetStageProgress());
        }

        [Test]
        public void HammerEndangersItsTiles_OnlyDuringImpact()
        {
            var attack = OneSecondStages();
            var middle = new GridPosition(1, 1);
            attack.Start();

            Assert.IsFalse(attack.IsPositionUnderAttack(middle), "telegraph");
            attack.OnTick(1f);
            Assert.IsFalse(attack.IsPositionUnderAttack(middle), "commit");
            attack.OnTick(1f);
            Assert.IsTrue(attack.IsPositionUnderAttack(middle), "impact");
            attack.OnTick(1f);
            Assert.IsFalse(attack.IsPositionUnderAttack(middle), "recovery");
        }

        [Test]
        public void LeftoverTime_CarriesIntoTheNextStage()
        {
            var attack = OneSecondStages();
            attack.Start();

            attack.OnTick(1.5f);

            Assert.AreEqual(AttackStage.Commit, attack.CurrentStage);
            Assert.AreEqual(0.5f, attack.ElapsedTimeInStage, 1e-5f);
        }

        [Test]
        public void OneTick_CrossesSeveralStages_ReportingEach()
        {
            var attack = OneSecondStages();
            var stages = new List<AttackStage>();
            attack.OnStageChanged += (a, stage) => stages.Add(stage);
            attack.Start();

            attack.OnTick(2.5f);

            CollectionAssert.AreEqual(
                new[] { AttackStage.Telegraph, AttackStage.Warning, AttackStage.Commit, AttackStage.Impact }, stages);
            Assert.AreEqual(0.5f, attack.ElapsedTimeInStage, 1e-5f);
        }

        // Stage lengths that are not whole ticks still add up to the authored total.
        [Test]
        public void Attack_LastsExactlyTheSumOfItsStages()
        {
            var attack = new ListedAttack(
                S(AttackStage.Telegraph, 0.375f), S(AttackStage.Warning, 0f), S(AttackStage.Commit, 0.375f),
                S(AttackStage.Impact, 0.125f), S(AttackStage.Recovery, 0.125f));
            attack.Start();

            for (int i = 0; i < 3; i++) attack.OnTick(0.25f);
            Assert.AreEqual(AttackStage.Impact, attack.CurrentStage, "Impact starts at 0.75");
            Assert.IsFalse(attack.IsComplete());

            attack.OnTick(0.25f);
            Assert.IsTrue(attack.IsComplete(), "done at exactly 1.0");
        }

        [Test]
        public void OnlyAnImpact_Hurts_WhateverThePatternSays()
        {
            var attack = TripleStrike();
            var tile = new GridPosition(0, 0);
            attack.Start();

            var hurtingStages = new List<AttackStage>();
            for (int i = 0; i < 9; i++)
            {
                if (attack.IsPositionUnderAttack(tile)) hurtingStages.Add(attack.CurrentStage);
                attack.OnTick(1f);
            }

            CollectionAssert.AreEqual(new[] { AttackStage.Impact, AttackStage.Impact, AttackStage.Impact }, hurtingStages);
        }

        [Test]
        public void CurrentImpactIndex_FollowsTheStrikes()
        {
            var attack = TripleStrike();
            attack.Start();

            var indices = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                indices.Add(attack.CurrentImpactIndex);
                attack.OnTick(1f);
            }

            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 1, 1, 2, 2, 2 }, indices);
        }

        [Test]
        public void AnImpact_HitsOnce_WhileThePlayerStays()
        {
            var attack = TripleStrike();
            var tile = new GridPosition(0, 0);
            attack.Start();
            attack.OnTick(3f);
            Assume.That(attack.CurrentStage, Is.EqualTo(AttackStage.Impact));

            Assert.IsTrue(attack.TryHit(tile));
            attack.OnTick(0.5f);
            Assert.IsFalse(attack.TryHit(tile));
        }

        [Test]
        public void Rearm_LetsTheSameImpactHitAgain()
        {
            var attack = TripleStrike();
            var tile = new GridPosition(0, 0);
            attack.Start();
            attack.OnTick(3f);
            attack.TryHit(tile);

            attack.Rearm();

            Assert.IsTrue(attack.TryHit(tile));
        }

        [Test]
        public void EachStrike_HitsAPlayerWhoNeverMoved()
        {
            var attack = TripleStrike();
            var tile = new GridPosition(0, 0);
            attack.Start();

            int hits = 0;
            for (int i = 0; i < 9; i++)
            {
                if (attack.TryHit(tile)) hits++;
                attack.OnTick(1f);
            }

            Assert.AreEqual(3, hits);
        }

        [Test]
        public void Hammer_LeftToRight_HitsMiddleAboveBelowAndRight()
        {
            var attack = OneSecondStages(new GridPosition(1, 1));

            CollectionAssert.AreEquivalent(
                new[] { new GridPosition(1, 1), new GridPosition(1, 2), new GridPosition(1, 0), new GridPosition(2, 1) },
                attack.Pattern.GetAffectedArea().ToList());
        }

        [Test]
        public void Hammer_RightToLeft_HitsMiddleAboveBelowAndLeft()
        {
            var attack = new HammerAttack(new GridPosition(1, 1), HorizontalDirection.RightToLeft,
                TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _arena);

            CollectionAssert.AreEquivalent(
                new[] { new GridPosition(1, 1), new GridPosition(1, 2), new GridPosition(1, 0), new GridPosition(0, 1) },
                attack.Pattern.GetAffectedArea().ToList());
        }

        [Test]
        public void Hammer_InACorner_LeavesOutTilesOffTheArena()
        {
            var attack = OneSecondStages(new GridPosition(2, 0));

            CollectionAssert.AreEquivalent(
                new[] { new GridPosition(2, 0), new GridPosition(2, 1) },
                attack.Pattern.GetAffectedArea().ToList());
        }

        [Test]
        public void StagesSplitDifferently_EndOnTheSameStep_AtSixtySteps()
        {
            var whole = new ListedAttack(S(AttackStage.Telegraph, 1f), S(AttackStage.Warning, 0f),
                S(AttackStage.Impact, 0.5f), S(AttackStage.Recovery, 0.5f));
            var split = new ListedAttack(S(AttackStage.Telegraph, 0.5f), S(AttackStage.Warning, 0.5f),
                S(AttackStage.Impact, 0.5f), S(AttackStage.Recovery, 0.5f));
            whole.Start();
            split.Start();

            int wholeSteps = 0, splitSteps = 0;
            for (int step = 1; step <= 200; step++)
            {
                whole.OnTick(1f / 60f);
                split.OnTick(1f / 60f);
                if (wholeSteps == 0 && whole.IsComplete()) wholeSteps = step;
                if (splitSteps == 0 && split.IsComplete()) splitSteps = step;
            }

            Assert.AreEqual(120, wholeSteps);
            Assert.AreEqual(120, splitSteps);
        }

        [Test]
        public void ThePattern_IsAskedWithTheCurrentImpactAndItsProgress()
        {
            var pattern = new RecordingPattern();
            var attack = TripleStrike(pattern);
            attack.Start();

            attack.OnTick(5.5f);
            attack.IsPositionUnderAttack(new GridPosition(0, 0));

            Assert.AreEqual(1, pattern.LastImpactIndex);
            Assert.AreEqual(0.5f, pattern.LastProgress, 1e-5f);
        }

        [Test]
        public void WarnedTiles_ShowTheComingOrCurrentImpact_OnlyInWarningCommitAndImpact()
        {
            var attack = new ListedAttack(new PerImpactPattern(),
                S(AttackStage.Telegraph, 1f), S(AttackStage.Warning, 1f), S(AttackStage.Commit, 1f),
                S(AttackStage.Impact, 1f), S(AttackStage.Recovery, 1f), S(AttackStage.Warning, 1f),
                S(AttackStage.Impact, 1f), S(AttackStage.Recovery, 1f));
            attack.Start();

            var warned = new List<List<GridPosition>>();
            for (int i = 0; i < 8; i++)
            {
                warned.Add(attack.WarnedTiles.ToList());
                attack.OnTick(1f);
            }

            var none = new GridPosition[0];
            var first = new[] { new GridPosition(0, 0) };
            var second = new[] { new GridPosition(1, 0) };
            var expected = new[] { none, first, first, first, none, second, second, none };
            Assert.AreEqual(expected.Length, warned.Count);
            for (int i = 0; i < expected.Length; i++)
                CollectionAssert.AreEqual(expected[i], warned[i], $"before tick {i}");
        }

        [Test]
        public void Spear_CrossesItsRow_DuringTheImpact()
        {
            var spear = TestSettings.Spear(SpearDirection.LeftToRight, 0, TestSettings.Stages(1f, 0f, 0f, 1f, 1f), _arena);
            spear.Start();

            spear.OnTick(1f);
            Assert.IsFalse(spear.IsPositionUnderAttack(new GridPosition(0, 0)), "the Impact starts with the spear outside the arena");

            spear.OnTick(0.3f);
            Assert.IsTrue(spear.IsPositionUnderAttack(new GridPosition(0, 0)), "tip at 0.3");

            spear.OnTick(0.4f);
            Assert.IsTrue(spear.IsPositionUnderAttack(new GridPosition(2, 0)), "tip at 2.7");
            Assert.IsFalse(spear.IsPositionUnderAttack(new GridPosition(0, 0)), "tail at 1.7");

            spear.OnTick(0.2f);
            Assert.IsFalse(spear.IsPositionUnderAttack(new GridPosition(2, 0)), "tail at 2.9, past the last tile");
        }

        [Test]
        public void Spear_AlongARow_CoversItsWholeRow()
        {
            var spear = TestSettings.Spear(SpearDirection.LeftToRight, 2, TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _arena);

            CollectionAssert.AreEquivalent(
                new[] { new GridPosition(0, 2), new GridPosition(1, 2), new GridPosition(2, 2) },
                spear.Pattern.GetAffectedArea().ToList());
        }

        [Test]
        public void Spear_AlongAColumn_CoversItsWholeColumn()
        {
            var spear = TestSettings.Spear(SpearDirection.BottomToTop, 0, TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _arena);

            CollectionAssert.AreEquivalent(
                new[] { new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(0, 2), new GridPosition(0, 3) },
                spear.Pattern.GetAffectedArea().ToList());
        }
    }
}

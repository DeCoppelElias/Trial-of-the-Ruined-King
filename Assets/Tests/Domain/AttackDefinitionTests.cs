using Domain.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Tests
{
    // Definitions make gameplay rolls, so the same seed must build the same attacks.
    // See docs/adr/randomness.md and docs/adr/attacks.md.
    [TestFixture]
    public class AttackDefinitionTests
    {
        private static readonly RectangleArena Arena = new RectangleArena(3, 4);

        private static List<string> Roll(AttackDefinition definition, int seed, int count = 20)
        {
            var random = new RandomSource(seed);
            var built = new List<string>();
            for (int i = 0; i < count; i++)
                built.Add(AttackDescriptions.Describe(definition.CreateRandomAttack(1f, TimingFloors.None, PlacementRule.Anywhere, random)));
            return built;
        }

        private static List<Attack> SpearsOnRows(int rows)
        {
            var taken = new List<Attack>();
            for (int row = 0; row < rows; row++)
                taken.Add(TestSettings.Spear(SpearDirection.LeftToRight, row, TestSettings.Stages(), Arena));
            return taken;
        }

        private static IEnumerable<TestCaseData> Definitions()
        {
            yield return new TestCaseData(TestSettings.SpearDef(Arena)).SetName("Spear_SameSeed_BuildsTheSameAttacks");
            yield return new TestCaseData(TestSettings.HammerDef(Arena)).SetName("Hammer_SameSeed_BuildsTheSameAttacks");
        }

        [TestCaseSource(nameof(Definitions))]
        public void SameSeed_BuildsTheSameAttacks(AttackDefinition definition)
        {
            var first = Roll(definition, 9);

            CollectionAssert.DoesNotContain(first, "none", "every roll should build an attack on an empty arena");
            CollectionAssert.AreEqual(first, Roll(definition, 9));
        }

        [Test]
        public void Hammer_RandomAttack_LandsOnAnEdgeFacingInward()
        {
            var definition = TestSettings.HammerDef(Arena);
            var random = new RandomSource(3);

            for (int i = 0; i < 50; i++)
            {
                var hammer = (HammerAttack)definition.CreateRandomAttack(1f, TimingFloors.None, PlacementRule.Anywhere, random);
                bool onLeft = hammer.Middle.GridX == 0;

                Assert.IsTrue(onLeft || hammer.Middle.GridX == 2, $"{hammer.Middle} is on an edge");
                Assert.AreEqual(onLeft ? HorizontalDirection.LeftToRight : HorizontalDirection.RightToLeft, hammer.Direction);
            }
        }

        [Test]
        public void Spear_RandomAttack_CanCrossEveryRowAndColumnBothWays()
        {
            var seen = Roll(TestSettings.SpearDef(Arena), 5, 400).Distinct().ToList();

            Assert.AreEqual(4 * 2 + 3 * 2, seen.Count);
        }

        [Test]
        public void Spear_SkipsOnlyLinesThatRepeatAnActiveAttack()
        {
            var rule = new PlacementRule(SpearsOnRows(3), Arena, 0f, true);
            var definition = TestSettings.SpearDef(Arena);
            var random = new RandomSource(1);
            bool crossed = false;

            for (int i = 0; i < 50; i++)
            {
                var spear = (SpearAttack)definition.CreateRandomAttack(1f, TimingFloors.None, rule, random);

                Assert.IsFalse(spear.Placement.AlongRow && spear.Placement.Line < 3, "rows 0 to 2 are taken");
                crossed |= !spear.Placement.AlongRow;
            }
            Assert.IsTrue(crossed, "a column may cross the taken rows");
        }

        [Test]
        public void Hammer_WithNoRoomLeft_BuildsNothing()
        {
            var rule = new PlacementRule(SpearsOnRows(4), Arena, 0.25f, true);

            Assert.IsNull(TestSettings.HammerDef(Arena).CreateRandomAttack(1f, TimingFloors.None, rule, new RandomSource(1)));
        }

        [Test]
        public void StagesAt_ScalesEveryStage()
        {
            AttackStages stages = TestSettings.HammerDef(Arena).StagesAt(0.5f, TimingFloors.None);

            Assert.AreEqual(1.25f, stages.TotalDuration, 1e-5f);
            Assert.AreEqual(new TimedStage(AttackStage.Telegraph, 0.5f), stages[0]);
            Assert.AreEqual(new TimedStage(AttackStage.Recovery, 0.25f), stages[4]);
        }

        [Test]
        public void StagesAt_HoldsTheFloors_AfterScaling()
        {
            // At timing 0.5 the Warning and Commit give 0.375 s, under a 0.5 s floor.
            AttackStages stages = TestSettings.HammerDef(Arena).StagesAt(0.5f, new TimingFloors(0f, 0.5f));

            Assert.AreEqual(0.5f, stages.WarningTimes[0], 1e-5f);
        }

        [Test]
        public void StagesAt_NamesABrokenListByItsOwnFault_BeforeTheFloors()
        {
            var stages = new[]
            {
                new TimedStage(AttackStage.Telegraph, 1f), new TimedStage(AttackStage.Impact, 0.25f),
                new TimedStage(AttackStage.Recovery, 0.5f)
            };

            var error = Assert.Throws<ArgumentException>(() =>
                TestSettings.HammerDef(Arena, stages).StagesAt(1f, new TimingFloors(0f, 0.2f)));
            StringAssert.Contains("no Warning before it", error.Message);
        }

        [Test]
        public void Stages_AreCopied_SoTheAssetCannotChangeThemLater()
        {
            TimedStage[] authored = TestSettings.StageList;
            var definition = new HammerDefinition("hammer", authored, Arena);

            authored[3] = new TimedStage(AttackStage.Impact, 0f);

            Assert.AreEqual(0.25f, definition.Stages[3].Duration);
        }

        [Test]
        public void BuiltAttacks_RecordTheDefinitionThatBuiltThem()
        {
            var definition = TestSettings.HammerDef(Arena);
            var placement = new HammerPlacement(new GridPosition(0, 0), HorizontalDirection.LeftToRight);

            Assert.AreSame(definition, definition.Build(placement, 1f, TimingFloors.None).Definition);
            Assert.AreSame(definition, definition.CreateRandomAttack(1f, TimingFloors.None, PlacementRule.Anywhere, new RandomSource(1)).Definition);
        }

        [Test]
        public void Build_ScalesTheStages()
        {
            var placement = new HammerPlacement(new GridPosition(0, 0), HorizontalDirection.LeftToRight);

            Assert.AreEqual(1.25f, TestSettings.HammerDef(Arena).Build(placement, 0.5f, TimingFloors.None).Stages.TotalDuration, 1e-5f);
        }

        [Test]
        public void Build_WithAnotherKindsPlacement_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                TestSettings.HammerDef(Arena).Build(new SpearPlacement(SpearDirection.LeftToRight, 0), 1f, TimingFloors.None));
        }

        [Test]
        public void Build_OutsideTheArena_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                TestSettings.SpearDef(Arena).Build(new SpearPlacement(SpearDirection.TopToBottom, 3), 1f, TimingFloors.None));
        }

        [Test]
        public void Spear_FliesAlongItsPlacement()
        {
            var spear = (SpearAttack)TestSettings.SpearDef(Arena).Build(new SpearPlacement(SpearDirection.TopToBottom, 1), 1f, TimingFloors.None);
            var pattern = (SpearPattern)spear.Pattern;

            Assert.AreEqual(new GridPosition(1, 3), pattern.FirstTile);
            Assert.AreEqual((0, -1), (pattern.DirectionX, pattern.DirectionY));
        }

        [Test]
        public void Spear_GetsItsFlightAndTheHitWidth()
        {
            var definition = TestSettings.SpearDef(Arena, new SpearFlight(1f, 2f, 1f), hitWidth: 0f);

            var pattern = (SpearPattern)definition.Build(new SpearPlacement(SpearDirection.LeftToRight, 0), 1f, TimingFloors.None).Pattern;

            Assert.AreEqual(-2.5f, pattern.TipAt(0f), 1e-4f);
            // The tip goes from -2.5 to 4.5. At 0.35 it is at -0.05, short of a hit width of 0.
            CollectionAssert.IsEmpty(pattern.GetDangerTiles(0, 0.35f));
            CollectionAssert.IsNotEmpty(pattern.GetDangerTiles(0, 0.36f));
        }

        [Test]
        public void Spear_WithABrokenOrMissingFlight_Throws()
        {
            var broken = TestSettings.Flight;
            broken.Length = 0f;

            Assert.Throws<ArgumentException>(() => TestSettings.SpearDef(Arena, broken));
            Assert.Throws<ArgumentException>(() =>
                new SpearDefinition("spear", TestSettings.StageList, null, TestSettings.HitWidth, Arena));
        }

        [Test]
        public void Spear_KeepsItsFlight_WhenTheAssetChanges()
        {
            var flight = TestSettings.Flight;
            var definition = TestSettings.SpearDef(Arena, flight);

            flight.Length = 5f;

            Assert.AreEqual(1f, definition.Flight.Length);
        }
    }
}

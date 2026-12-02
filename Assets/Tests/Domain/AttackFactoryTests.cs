using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Domain.Tests
{
    // The factories make gameplay rolls, so the same seed must build the same
    // attacks. See docs/adr/randomness.md.
    [TestFixture]
    public class AttackFactoryTests
    {
        private static readonly RectangleArena Arena = new RectangleArena(3, 4);

        private static List<string> Build(Func<IArena, RandomSource, IAttackFactory> make, int seed)
        {
            var factory = make(Arena, new RandomSource(seed));
            var built = new List<string>();
            for (int i = 0; i < 20; i++)
                built.Add(AttackDescriptions.Describe(factory.CreateRandomAttack(TestSettings.Timing, PlacementRule.Anywhere)));
            return built;
        }

        private static IEnumerable<TestCaseData> Factories()
        {
            yield return new TestCaseData((Func<IArena, RandomSource, IAttackFactory>)((a, r) => new SpearRowAttackFactory(a, r, TestSettings.Flight, TestSettings.HitWidth))).SetName("SpearRow_SameSeed_BuildsTheSameAttacks");
            yield return new TestCaseData((Func<IArena, RandomSource, IAttackFactory>)((a, r) => new SpearColumnAttackFactory(a, r, TestSettings.Flight, TestSettings.HitWidth))).SetName("SpearColumn_SameSeed_BuildsTheSameAttacks");
            yield return new TestCaseData((Func<IArena, RandomSource, IAttackFactory>)((a, r) => new HammerAttackFactory(a, r))).SetName("Hammer_SameSeed_BuildsTheSameAttacks");
        }

        [TestCaseSource(nameof(Factories))]
        public void SameSeed_BuildsTheSameAttacks(Func<IArena, RandomSource, IAttackFactory> make)
        {
            var first = Build(make, 9);

            CollectionAssert.DoesNotContain(first, "none", "every roll should build an attack on an empty arena");
            CollectionAssert.AreEqual(first, Build(make, 9));
        }

        [Test]
        public void SpearRow_SkipsEveryTakenRow()
        {
            var taken = new List<Attack>();
            for (int row = 0; row < 3; row++)
                taken.Add(TestSettings.SpearRow(row, HorizontalDirection.LeftToRight, TestSettings.Timing, Arena));
            var factory = new SpearRowAttackFactory(Arena, new RandomSource(1), TestSettings.Flight, TestSettings.HitWidth);

            for (int i = 0; i < 10; i++)
            {
                var attack = (SpearRowAttack)factory.CreateRandomAttack(TestSettings.Timing, new PlacementRule(taken, 0.5f));
                Assert.AreEqual(3, attack.TargetRow);
            }
        }

        [Test]
        public void Hammer_WithNoRoomLeft_BuildsNothing()
        {
            var taken = new List<Attack>();
            for (int row = 0; row < 4; row++)
                taken.Add(TestSettings.SpearRow(row, HorizontalDirection.LeftToRight, TestSettings.Timing, Arena));
            var factory = new HammerAttackFactory(Arena, new RandomSource(1));

            Assert.IsNull(factory.CreateRandomAttack(TestSettings.Timing, new PlacementRule(taken, 0.5f)));
        }

        [Test]
        public void Registry_BuildsASpecificAttackFromItsSpec()
        {
            var settings = TestSettings.Spawn(Arena, randomAttacks: new[] { TestSettings.Option<SpearColumnAttack>() });
            var registry = AttackFactoryRegistry.Standard(Arena, new RandomSource(1), settings, TestSettings.HitWidth);

            var attack = registry.CreateSpecificAttack(new SpearColumnSpec(2, VerticalDirection.TopToBottom), TestSettings.Timing);

            Assert.AreEqual("column 2 TopToBottom lasting 2.5000", AttackDescriptions.Describe(attack));
        }

        [Test]
        public void Registry_TwoFlightsForOneSpear_Throws()
        {
            var settings = TestSettings.Spawn(Arena, randomAttacks: new RandomAttackOption[]
            {
                new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, new SpearFlight(1f, 1f, 1f)),
                new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, new SpearFlight(2f, 1f, 1f))
            });

            Assert.Throws<ArgumentException>(() =>
                AttackFactoryRegistry.Standard(Arena, new RandomSource(1), settings, TestSettings.HitWidth));
        }

        [Test]
        public void Registry_TheSameFlightListedTwice_IsAllowed()
        {
            var settings = TestSettings.Spawn(Arena, randomAttacks: new[]
            {
                TestSettings.Option<SpearRowAttack>(), TestSettings.Option<SpearRowAttack>()
            });

            Assert.DoesNotThrow(() =>
                AttackFactoryRegistry.Standard(Arena, new RandomSource(1), settings, TestSettings.HitWidth));
        }

        [Test]
        public void Registry_GivesASpear_ItsDefinitionsFlightAndTheHitWidth()
        {
            var option = new SpearAttackOption(typeof(SpearRowAttack), TestSettings.Timing, new SpearFlight(1f, 2f, 1f));
            var settings = TestSettings.Spawn(Arena, randomAttacks: new RandomAttackOption[] { option });
            var registry = AttackFactoryRegistry.Standard(Arena, new RandomSource(1), settings, 0f);

            var attack = registry.CreateSpecificAttack(new SpearRowSpec(0, HorizontalDirection.LeftToRight), TestSettings.Timing);

            var pattern = (SpearPattern)attack.Pattern;
            Assert.AreEqual(-2.5f, pattern.TipAt(0f), 1e-4f);
            // The tip goes from -2.5 to 4.5. At 0.35 it is at -0.05, short of a hit width of 0.
            CollectionAssert.IsEmpty(pattern.GetDangerTiles(0, 0.35f));
            CollectionAssert.IsNotEmpty(pattern.GetDangerTiles(0, 0.36f));
        }

        [Test]
        public void Factory_GivenAnotherKindsSpec_Throws()
        {
            var factory = new HammerAttackFactory(Arena, new RandomSource(1));

            Assert.Throws<ArgumentException>(() =>
                factory.CreateSpecificAttack(new SpearRowSpec(0, HorizontalDirection.LeftToRight), TestSettings.Timing));
        }
    }
}

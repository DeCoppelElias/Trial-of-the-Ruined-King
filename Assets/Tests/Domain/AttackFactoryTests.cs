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
            yield return new TestCaseData((Func<IArena, RandomSource, IAttackFactory>)((a, r) => new SpearRowAttackFactory(a, r))).SetName("SpearRow_SameSeed_BuildsTheSameAttacks");
            yield return new TestCaseData((Func<IArena, RandomSource, IAttackFactory>)((a, r) => new SpearColumnAttackFactory(a, r))).SetName("SpearColumn_SameSeed_BuildsTheSameAttacks");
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
                taken.Add(new SpearRowAttack(row, HorizontalDirection.LeftToRight, TestSettings.Timing, Arena));
            var factory = new SpearRowAttackFactory(Arena, new RandomSource(1));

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
                taken.Add(new SpearRowAttack(row, HorizontalDirection.LeftToRight, TestSettings.Timing, Arena));
            var factory = new HammerAttackFactory(Arena, new RandomSource(1));

            Assert.IsNull(factory.CreateRandomAttack(TestSettings.Timing, new PlacementRule(taken, 0.5f)));
        }

        [Test]
        public void Registry_BuildsASpecificAttackFromItsSpec()
        {
            var registry = AttackFactoryRegistry.Standard(Arena, new RandomSource(1));

            var attack = registry.CreateSpecificAttack(new SpearColumnSpec(2, VerticalDirection.TopToBottom), TestSettings.Timing);

            Assert.AreEqual("column 2 TopToBottom lasting 2.5000", AttackDescriptions.Describe(attack));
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

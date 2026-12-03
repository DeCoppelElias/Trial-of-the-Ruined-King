using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackServiceTests
    {
        private RectangleArena _arena;
        private AttackService _attacks;

        [SetUp]
        public void SetUp()
        {
            _arena = new RectangleArena(3, 4);
            _attacks = new AttackService();
        }

        // Each stage lasts one second.
        private HammerAttack Hammer(int x = 1, int y = 1)
        {
            return new HammerAttack(new GridPosition(x, y), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _arena);
        }

        [Test]
        public void SpawnAttack_AddsAndStartsTheAttack_AndReportsIt()
        {
            var hammer = Hammer();
            var added = new List<Attack>();
            _attacks.OnAttackAdded += added.Add;

            _attacks.SpawnAttack(hammer);

            CollectionAssert.AreEqual(new[] { hammer }, _attacks.GetActiveAttacks().ToList());
            CollectionAssert.AreEqual(new[] { hammer }, added);
            Assert.AreEqual(AttackStage.Telegraph, hammer.CurrentStage);
        }

        [Test]
        public void Ticking_AdvancesActiveAttacks()
        {
            var hammer = Hammer();
            _attacks.SpawnAttack(hammer);

            _attacks.Advance(1f);

            Assert.AreEqual(AttackStage.Commit, hammer.CurrentStage);
        }

        [Test]
        public void FinishedAttack_IsCompleted_AndRemoved()
        {
            var hammer = Hammer();
            var completed = new List<Attack>();
            var removed = new List<Attack>();
            _attacks.OnAttackCompleted += completed.Add;
            _attacks.OnAttackRemoved += removed.Add;
            _attacks.SpawnAttack(hammer);

            for (int i = 0; i < 4; i++) _attacks.Advance(1f);

            CollectionAssert.AreEqual(new[] { hammer }, completed);
            CollectionAssert.AreEqual(new[] { hammer }, removed);
        }

        [Test]
        public void ClearedAttack_IsRemoved_ButNotCompleted()
        {
            var hammer = Hammer();
            var completed = new List<Attack>();
            var removed = new List<Attack>();
            _attacks.OnAttackCompleted += completed.Add;
            _attacks.OnAttackRemoved += removed.Add;
            _attacks.SpawnAttack(hammer);

            _attacks.ClearAllAttacks();

            CollectionAssert.IsEmpty(completed);
            CollectionAssert.AreEqual(new[] { hammer }, removed);
        }

        [Test]
        public void CheckPlayerHit_IsFalse_WhenNoAttackEndangersThePlayer()
        {
            _attacks.SpawnAttack(Hammer());

            Assert.IsFalse(_attacks.CheckPlayerHit(new GridPosition(1, 1)), "telegraph does not hit");
        }

        [Test]
        public void CheckPlayerHit_HitsOnce_WhileThePlayerStays()
        {
            _attacks.SpawnAttack(Hammer());
            _attacks.Advance(1f);
            _attacks.Advance(1f);

            Assert.IsTrue(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
            Assert.IsFalse(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
        }

        [Test]
        public void Rearm_LetsEveryAttackHitAgain()
        {
            _attacks.SpawnAttack(Hammer());
            _attacks.Advance(1f);
            _attacks.Advance(1f);
            _attacks.CheckPlayerHit(new GridPosition(1, 1));

            _attacks.Rearm();

            Assert.IsTrue(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
        }

        [Test]
        public void CheckPlayerHit_EachAttackHitsSeparately()
        {
            _attacks.SpawnAttack(Hammer());
            _attacks.SpawnAttack(Hammer());
            _attacks.Advance(1f);
            _attacks.Advance(1f);

            Assert.IsTrue(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
            Assert.IsTrue(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
            Assert.IsFalse(_attacks.CheckPlayerHit(new GridPosition(1, 1)));
        }

        [Test]
        public void ClearAllAttacks_EmptiesTheField()
        {
            _attacks.SpawnAttack(Hammer());
            _attacks.SpawnAttack(Hammer(0, 0));

            _attacks.ClearAllAttacks();

            CollectionAssert.IsEmpty(_attacks.GetActiveAttacks());
        }

        [Test]
        public void SpawnAttack_WithElapsedTime_StartsPartwayIn()
        {
            var service = new AttackService();
            var attack = new HammerAttack(new GridPosition(0, 0), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0.5f, 0f, 0.25f, 0.5f), new RectangleArena(3, 4));

            service.SpawnAttack(attack, 1.2f);

            Assert.AreEqual(1.2f, attack.ElapsedTime, 1e-5f);
            Assert.AreEqual(AttackStage.Warning, attack.CurrentStage);
        }

        [Test]
        public void SpawnAttack_PastItsEnd_CompletesAndIsRemoved()
        {
            var service = new AttackService();
            var removed = new List<Attack>();
            service.OnAttackRemoved += removed.Add;
            var attack = new HammerAttack(new GridPosition(0, 0), HorizontalDirection.LeftToRight,
                TestSettings.Stages(0f, 0f, 0f, 0.02f, 0f), new RectangleArena(3, 4));

            service.SpawnAttack(attack, 0.05f);

            Assert.IsTrue(attack.IsComplete());
            CollectionAssert.IsEmpty(service.GetActiveAttacks());
            CollectionAssert.AreEqual(new[] { attack }, removed);
        }
    }
}

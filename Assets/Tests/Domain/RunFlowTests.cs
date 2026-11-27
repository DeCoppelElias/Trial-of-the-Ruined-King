using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class RunFlowTests
    {
        private TestRun _run;

        [SetUp]
        public void SetUp()
        {
            _run = new TestRun();
        }

        [Test]
        public void Start_EntersGameplay_AndEnd_ReturnsToTheMenu()
        {
            _run.Flow.Start();
            Assert.AreEqual(GameState.Gameplay, _run.State.CurrentState);

            _run.Flow.End();
            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
        }

        [Test]
        public void Start_ReseedsTheRun()
        {
            _run.RunRandom.Range(0, 100);

            _run.Flow.Start();

            Assert.AreEqual(42, _run.RunRandom.Seed);
        }

        [Test]
        public void Start_ResetsThePlayer()
        {
            _run.Flow.Start();
            _run.Flow.AllowMovement();
            _run.Flow.Move(GridDirection.Up);
            _run.Players.DamagePlayer(1);
            _run.Flow.End();

            _run.Flow.Start();

            Assert.IsTrue(_run.Players.IsPlayerAlive());
            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void End_ClearsTheField()
        {
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            _run.Flow.End();

            CollectionAssert.IsEmpty(_run.Attacks.GetActiveAttacks());
        }

        [Test]
        public void EndingARun_GivesNoScore_ForAttacksStillOnTheField()
        {
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));
            _run.Attacks.SpawnAttack(_run.Hammer(2, 3));

            _run.Flow.End();

            Assert.AreEqual(0, _run.Players.Score);
            Assert.AreEqual(0, _run.Players.HighScore);
        }

        [Test]
        public void AttackFinishingAfterDeath_GivesNoScore()
        {
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));
            _run.Players.DamagePlayer(1);

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(0, _run.Players.Score);
        }

        [Test]
        public void End_DropsTheCoin_AndSavesTheStats()
        {
            _run.Flow.Start();
            _run.Coins.CreateCoinAtRandomPosition(0);
            _run.Players.GivePlayerGold(3);

            _run.Flow.End();

            Assert.AreEqual(0, _run.Coins.CoinCount);
            Assert.AreEqual(3, _run.Storage.Load<int>(StorageKeys.Gold.ToString()));
        }

        [Test]
        public void SteppingOntoACoin_CollectsIt_EvenWhenTheStepKills()
        {
            _run.Flow.Start();
            _run.Flow.AllowMovement();
            _run.Coins.CreateCoinAtRandomPosition(0);
            GridPosition coinTile = _run.Coins.Coin.Position;
            bool fromLeft = coinTile.GridX > 0;
            var direction = fromLeft ? HorizontalDirection.LeftToRight : HorizontalDirection.RightToLeft;
            _run.Players.MovePlayer(new GridPosition(coinTile.GridX + (fromLeft ? -1 : 1), coinTile.GridY));
            _run.Attacks.SpawnAttack(new HammerAttack(coinTile, direction, new AttackTiming(1f, 1f, 1f, 1f), _run.Arena));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);
            Assume.That(_run.Players.IsPlayerAlive(), "the player waits beside the hammer, on its safe side");

            _run.Flow.Move(fromLeft ? GridDirection.Right : GridDirection.Left);

            Assert.IsFalse(_run.Players.IsPlayerAlive());
            Assert.AreEqual(0, _run.Coins.CoinCount);
            Assert.AreEqual(1, _run.Players.Gold);
        }

        [Test]
        public void TheClock_RunsOnlyDuringARun()
        {
            _run.Clock.Advance(1f);
            Assert.AreEqual(0f, _run.Clock.TotalElapsedTime);

            _run.Flow.Start();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);

            _run.Flow.End();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);
        }

        [Test]
        public void StandingInAnImpact_HitsAndKills()
        {
            int hits = 0, deaths = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.Players.OnPlayerDied += () => deaths++;
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(1, 1));

            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);

            Assert.AreEqual(1, hits);
            Assert.AreEqual(1, deaths);
            Assert.IsFalse(_run.Players.IsPlayerAlive());
        }

        [Test]
        public void StandingClearOfAnImpact_IsNotHit()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(0, hits);
            Assert.IsTrue(_run.Players.IsPlayerAlive());
        }

        [Test]
        public void AttackFinishingWhileAlive_GivesOnePoint()
        {
            _run.Flow.Start();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(1, _run.Players.Score);
        }

        [Test]
        public void SteppingIntoAnImpact_Hits()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.Flow.Start();
            _run.Flow.AllowMovement();
            _run.Attacks.SpawnAttack(_run.Hammer(1, 3));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);
            Assume.That(hits, Is.EqualTo(0));

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(1, hits);
        }

        [Test]
        public void Move_OutsideARun_DoesNothing()
        {
            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_WhenDead_DoesNothing()
        {
            _run.Flow.Start();
            _run.Flow.AllowMovement();
            _run.Players.DamagePlayer(1);

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_DuringARun_MovesThePlayer()
        {
            _run.Flow.Start();
            _run.Flow.AllowMovement();

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(new GridPosition(1, 2), _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_BeforeMovementIsAllowed_DoesNothing()
        {
            _run.Flow.Start();

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_InANewRun_WaitsUntilMovementIsAllowed()
        {
            _run.Flow.Start();
            _run.Flow.AllowMovement();
            _run.Flow.End();
            _run.Flow.Start();

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void AllowMovement_OutsideARun_DoesNotLetTheNextRunMoveEarly()
        {
            _run.Flow.AllowMovement();
            _run.Flow.Start();

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }
    }
}

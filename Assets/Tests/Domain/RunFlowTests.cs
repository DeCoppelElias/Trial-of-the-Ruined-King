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

        // The hammer at (1,1) facing right covers (1,0), (1,1), (1,2) and (2,1). Its Impact lasts 3 s.
        private HammerAttack LingeringHammer(TestRun run)
        {
            return new HammerAttack(new GridPosition(1, 1), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 1f, 3f, 1f), run.Arena);
        }

        [Test]
        public void EveryMove_RearmsTheImpact()
        {
            var run = new TestRun(health: 5);
            int hits = 0;
            run.Players.OnPlayerAttackHit += () => hits++;
            run.StartPlaying();
            run.Attacks.SpawnAttack(LingeringHammer(run));
            run.Clock.Advance(1f);
            run.Clock.Advance(1f);
            run.Clock.Advance(0.25f);
            Assume.That(hits, Is.EqualTo(1), "standing on (1,1) when the Impact starts");

            run.Clock.Advance(0.5f);
            Assert.AreEqual(1, hits, "staying put is not hit again");

            run.Flow.Move(GridDirection.Right);
            run.Step();
            Assert.AreEqual(2, hits, "moving onto another danger tile is a new hit");

            run.Flow.Move(GridDirection.Left);
            run.Step();
            Assert.AreEqual(3, hits, "moving back is a new hit");
        }

        [Test]
        public void SteppingOffAndBack_IsHitAgain()
        {
            var run = new TestRun(health: 5);
            int hits = 0;
            run.Players.OnPlayerAttackHit += () => hits++;
            run.StartPlaying();
            run.Attacks.SpawnAttack(LingeringHammer(run));
            run.Clock.Advance(1f);
            run.Clock.Advance(1f);
            run.Clock.Advance(0.25f);

            run.Flow.Move(GridDirection.Left);
            run.Step();
            Assert.AreEqual(1, hits, "(0,1) is safe");

            run.Flow.Move(GridDirection.Right);
            run.Step();
            Assert.AreEqual(2, hits);
        }

        [Test]
        public void AttackFinishingAfterDeath_GivesNoScore()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));
            _run.Players.DamagePlayer(1);

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(0, _run.Players.Score);
        }

        [Test]
        public void SteppingOntoACoin_CollectsIt_EvenWhenTheStepKills()
        {
            _run.StartPlaying();
            _run.Coins.CreateCoinAtRandomPosition(0);
            GridPosition coinTile = _run.Coins.Coin.Position;
            bool fromLeft = coinTile.GridX > 0;
            var direction = fromLeft ? HorizontalDirection.LeftToRight : HorizontalDirection.RightToLeft;
            _run.Players.MovePlayer(new GridPosition(coinTile.GridX + (fromLeft ? -1 : 1), coinTile.GridY));
            _run.Attacks.SpawnAttack(new HammerAttack(coinTile, direction, TestSettings.Stages(1f, 0f, 1f, 1f, 1f), _run.Arena));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);
            Assume.That(_run.Players.IsPlayerAlive(), "the player waits beside the hammer, on its safe side");

            _run.Flow.Move(fromLeft ? GridDirection.Right : GridDirection.Left);
            _run.Step();

            Assert.IsFalse(_run.Players.IsPlayerAlive());
            Assert.AreEqual(0, _run.Coins.CoinCount);
            Assert.AreEqual(1, _run.Players.Gold);
        }

        [Test]
        public void StandingInAnImpact_HitsAndKills()
        {
            int hits = 0, deaths = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.Players.OnPlayerDied += () => deaths++;
            _run.StartPlaying();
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
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(0, hits);
            Assert.IsTrue(_run.Players.IsPlayerAlive());
        }

        [Test]
        public void AttackFinishingWhileAlive_GivesOnePoint()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(1, _run.Players.Score);
        }

        [Test]
        public void SteppingIntoAnImpact_Hits()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(1, 3));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);
            Assume.That(hits, Is.EqualTo(0));

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(1, hits);
        }

        [Test]
        public void Move_InTheMenu_DoesNothing()
        {
            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_DuringTheIntro_DoesNothing()
        {
            _run.State.StartRun();

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_InANewRun_WaitsForItsIntro()
        {
            _run.StartPlaying();
            _run.State.EndRun();
            _run.State.StartRun();

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_AfterAPauseEnds_MovesThePlayer()
        {
            _run.StartPlaying();
            _run.Clock.Pause().Release();

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(new GridPosition(1, 2), _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_InDeath_DoesNothing()
        {
            _run.PlayUntilDeath();

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_WhilePlaying_MovesThePlayer()
        {
            _run.StartPlaying();

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(new GridPosition(1, 2), _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void SteppingIntoAnImpact_ThatKills_EntersDeath()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(1, 3));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.1f);
            Assume.That(_run.State.CurrentState, Is.EqualTo(GameState.Playing));

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(GameState.Death, _run.State.CurrentState);
        }

        [Test]
        public void InDeath_ASecondAttack_NeverHits()
        {
            int hits = 0, deaths = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.Players.OnPlayerDied += () => deaths++;
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(1, 1));
            _run.Attacks.SpawnAttack(_run.Hammer(1, 1));

            for (int i = 0; i < 4; i++) _run.Clock.Advance(1f);

            Assert.AreEqual(1, hits);
            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void InDeath_TheKillingAttackStaysInView()
        {
            _run.PlayUntilDeath();
            Assume.That(_run.Attacks.GetActiveAttacks(), Is.Not.Empty);

            for (int i = 0; i < 3; i++) _run.Clock.Advance(1f);

            CollectionAssert.IsNotEmpty(_run.Attacks.GetActiveAttacks());
        }

        [Test]
        public void ANewAttack_IsNotAdvancedTwiceInItsFirstStep()
        {
            var run = new TestRun(health: 5, spawn: arena => TestSettings.Spawn(arena, initialDelay: 0.1f));
            var spawned = new System.Collections.Generic.List<Attack>();
            run.Attacks.OnAttackAdded += spawned.Add;
            run.StartPlaying();

            run.Clock.Advance(0.125f);

            Assert.AreEqual(1, spawned.Count);
            Assert.AreEqual(0.025f, spawned[0].ElapsedTime, 1e-5f, "only the time since its scheduled moment");
        }

        [Test]
        public void ACoin_IsPlacedDuringPlay()
        {
            var run = new TestRun(coins: TestSettings.Coins(cooldown: 1f));
            run.StartPlaying();

            run.Clock.Advance(1f);

            Assert.AreEqual(1, run.Coins.CoinCount);
        }

        [Test]
        public void TheCoinTimer_StartsFromZeroEachRun()
        {
            var run = new TestRun(coins: TestSettings.Coins(cooldown: 1f));
            run.StartPlaying();
            run.Clock.Advance(0.5f);
            run.State.EndRun();
            run.StartPlaying();

            run.Clock.Advance(0.5f);
            Assert.AreEqual(0, run.Coins.CoinCount);

            run.Clock.Advance(0.5f);
            Assert.AreEqual(1, run.Coins.CoinCount);
        }

        // A cooldown of 2 steps and a press that lives 3 steps.
        private static MoveSettings TwoStepCooldown => new MoveSettings(0.125f, 0.1875f);

        [Test]
        public void AMove_WaitsForTheNextStep()
        {
            _run.StartPlaying();

            _run.Flow.Move(GridDirection.Up);
            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition(), "nothing moves between steps");

            _run.Step();
            Assert.AreEqual(new GridPosition(1, 2), _run.Players.GetPlayerGridPosition());
        }

        // The hammer at (1,1) covers (1,0), (1,1), (1,2) and (2,1). Its Impact starts at
        // 1.97 s, inside the step that ends at 2 s.
        private HammerAttack HammerStrikingAt197(TestRun run)
        {
            return new HammerAttack(new GridPosition(1, 1), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 0.97f, 1f, 1f), run.Arena);
        }

        [Test]
        public void StandingStill_TheStepThatStartsTheImpact_Hits()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(HammerStrikingAt197(_run));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.9375f);

            _run.Step();

            Assert.AreEqual(1, hits);
        }

        [Test]
        public void AMovePressedBeforeTheStep_LeavesBeforeTheImpactStarts()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(HammerStrikingAt197(_run));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.9375f);

            _run.Flow.Move(GridDirection.Left);
            _run.Step();

            Assert.AreEqual(new GridPosition(0, 1), _run.Players.GetPlayerGridPosition());
            Assert.AreEqual(0, hits, "the move applies before the attack advances");
        }

        [Test]
        public void AMoveDuringTheCooldown_LandsWhenItEnds()
        {
            var run = new TestRun(moves: TwoStepCooldown);
            run.StartPlaying();
            run.Flow.Move(GridDirection.Up);
            run.Step();

            run.Flow.Move(GridDirection.Up);
            run.Step();
            Assert.AreEqual(new GridPosition(1, 2), run.Players.GetPlayerGridPosition(), "still cooling down");

            run.Step();
            Assert.AreEqual(new GridPosition(1, 3), run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void ABlockedMove_StartsNoCooldown()
        {
            var run = new TestRun(moves: TwoStepCooldown);
            int blocked = 0;
            run.Players.OnPlayerMoveBlocked += direction => blocked++;
            run.StartPlaying();
            run.Players.MovePlayer(new GridPosition(0, 1));

            run.Flow.Move(GridDirection.Left);
            run.Step();
            run.Flow.Move(GridDirection.Up);
            run.Step();

            Assert.AreEqual(1, blocked);
            Assert.AreEqual(new GridPosition(0, 2), run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void AMoveDuringAPause_LandsOnTheFirstStepAfterIt()
        {
            var run = new TestRun(moves: TwoStepCooldown);
            run.StartPlaying();
            var pause = run.Clock.Pause();

            run.Flow.Move(GridDirection.Up);
            run.Step();
            Assert.AreEqual(run.Start, run.Players.GetPlayerGridPosition(), "nothing moves in a pause");

            pause.Release();
            run.Step();
            Assert.AreEqual(new GridPosition(1, 2), run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void AMoveMadeLongBeforeAPauseEnds_IsDropped()
        {
            var run = new TestRun(moves: TwoStepCooldown);
            run.StartPlaying();
            var pause = run.Clock.Pause();

            run.Flow.Move(GridDirection.Up);
            for (int i = 0; i < 4; i++) run.Step();
            pause.Release();
            run.Step();

            Assert.AreEqual(run.Start, run.Players.GetPlayerGridPosition(), "5 steps old, past the 3 allowed");
        }

        [Test]
        public void AMoveLeftInTheBuffer_DoesNotReachTheNextRun()
        {
            var run = new TestRun(moves: TwoStepCooldown);
            run.StartPlaying();
            run.Flow.Move(GridDirection.Up);
            run.Step();
            run.Flow.Move(GridDirection.Right);
            run.State.EndRun();

            run.StartPlaying();
            for (int i = 0; i < 3; i++) run.Step();

            Assert.AreEqual(run.Start, run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void SteppingIntoAnImpact_ThatEndsInTheSameStep_Hits()
        {
            int hits = 0;
            _run.Players.OnPlayerAttackHit += () => hits++;
            _run.StartPlaying();
            // The hammer at (1,3) covers (1,2). Its Impact runs from 2 s to 2.97 s.
            _run.Attacks.SpawnAttack(new HammerAttack(new GridPosition(1, 3), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 1f, 0.97f, 1f), _run.Arena));
            _run.Clock.Advance(1f);
            _run.Clock.Advance(1f);
            _run.Clock.Advance(0.9375f);
            Assume.That(hits, Is.EqualTo(0));

            _run.Flow.Move(GridDirection.Up);
            _run.Step();

            Assert.AreEqual(1, hits, "the Impact was live when the player stepped in");
        }

        [Test]
        public void AHitThatDoesNotKill_PausesForTheHitStop()
        {
            var run = new TestRun(health: 2, holds: new TimeHoldSettings(0.25f, 0.25f));
            run.StartPlaying();
            run.Attacks.SpawnAttack(run.Hammer(1, 1));

            run.Clock.Advance(1f);
            run.Clock.Advance(1f);
            run.Clock.Advance(0.0625f);

            Assume.That(run.Players.GetPlayerHealth(), Is.EqualTo(1));
            Assert.IsTrue(run.Clock.IsPaused, "paused right after the hit");

            run.Clock.Advance(0.5f);

            Assert.IsFalse(run.Clock.IsPaused, "the hit stop has ended");
        }

        [Test]
        public void AHitThenAKillInOneStep_GetsTheRampNotAHitStop()
        {
            // Two hammers that cover the tile above but not the start, the second one step
            // behind. The move into the first one's Impact hits, then the second enters
            // its Impact and kills.
            var run = new TestRun(health: 2, holds: new TimeHoldSettings(0.25f, 0.25f));
            run.StartPlaying();
            HammerAttack first = run.Hammer(0, 2);
            run.Attacks.SpawnAttack(first);
            run.Clock.Advance(0.0625f);
            run.Attacks.SpawnAttack(run.Hammer(0, 2));
            var above = new GridPosition(1, 2);
            for (int i = 0; i < 200 && !first.IsPositionUnderAttack(above); i++) run.Clock.Advance(0.0625f);
            Assume.That(first.IsPositionUnderAttack(above), Is.True);

            run.Flow.Move(GridDirection.Up);
            run.Clock.Advance(0.0625f);

            Assume.That(run.Players.IsPlayerAlive(), Is.False);
            Assert.IsFalse(run.Clock.IsPaused, "no hit stop holds the death's ramp");
            Assert.Greater(run.Clock.Speed, 0f, "the ramp has only just begun");
        }

        [Test]
        public void TheKillingHit_GetsNoHitStop()
        {
            var run = new TestRun(holds: new TimeHoldSettings(0.25f, 0.25f));

            run.PlayUntilDeath();

            Assume.That(run.Players.IsPlayerAlive(), Is.False);
            Assert.IsFalse(run.Clock.IsPaused);
        }
    }
}

using Domain.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestFixture]
    public class GameStateServiceTests
    {
        private TestRun _run;
        private List<(GameState from, GameState to)> _changes;

        [SetUp]
        public void SetUp()
        {
            _run = new TestRun();
            _changes = new List<(GameState, GameState)>();
            _run.State.OnStateChanged += (from, to) => _changes.Add((from, to));
        }

        [Test]
        public void StartsInTheMainMenu()
        {
            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
        }

        [Test]
        public void StartRun_EntersTheIntro()
        {
            _run.State.StartRun();

            Assert.AreEqual(GameState.Intro, _run.State.CurrentState);
            CollectionAssert.AreEqual(new[] { (GameState.MainMenu, GameState.Intro) }, _changes);
        }

        [Test]
        public void FinishIntro_EntersPlaying()
        {
            _run.State.StartRun();

            _run.State.FinishIntro();

            Assert.AreEqual(GameState.Playing, _run.State.CurrentState);
            Assert.AreEqual((GameState.Intro, GameState.Playing), _changes[1]);
        }

        [Test]
        public void EndRun_DuringTheIntro_ReturnsToTheMenu()
        {
            _run.State.StartRun();

            _run.State.EndRun();

            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
            Assert.AreEqual((GameState.Intro, GameState.MainMenu), _changes[1]);
        }

        [Test]
        public void EndRun_WhilePlaying_ReturnsToTheMenu()
        {
            _run.StartPlaying();

            _run.State.EndRun();

            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
            Assert.AreEqual((GameState.Playing, GameState.MainMenu), _changes[2]);
        }

        [Test]
        public void StartRun_DuringARun_IsIgnored()
        {
            _run.State.StartRun();
            _run.State.StartRun();
            _run.State.FinishIntro();
            _run.State.StartRun();

            Assert.AreEqual(GameState.Playing, _run.State.CurrentState);
            Assert.AreEqual(2, _changes.Count);
        }

        [Test]
        public void FinishIntro_OutsideTheIntro_IsIgnored()
        {
            _run.State.FinishIntro();
            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);

            _run.StartPlaying();
            _run.State.FinishIntro();

            Assert.AreEqual(GameState.Playing, _run.State.CurrentState);
            Assert.AreEqual(2, _changes.Count);
        }

        [Test]
        public void EndRun_InTheMenu_IsIgnored()
        {
            _run.State.EndRun();

            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
            CollectionAssert.IsEmpty(_changes);
        }

        [Test]
        public void EndRun_EnteredAgainDuringItsOwnSteps_FailsLoudly()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));
            _run.Attacks.OnAttackRemoved += attack => _run.State.EndRun();

            Assert.Throws<InvalidOperationException>(() => _run.State.EndRun());
        }

        [Test]
        public void TheClock_RunsOnlyFromTheEndOfTheIntro_UntilTheRunEnds()
        {
            _run.Clock.Advance(1f);
            Assert.AreEqual(0f, _run.Clock.TotalElapsedTime, "no run");

            _run.State.StartRun();
            _run.Clock.Advance(1f);
            Assert.AreEqual(0f, _run.Clock.TotalElapsedTime, "no game time passes in the intro");

            _run.State.FinishIntro();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);

            _run.State.EndRun();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);
        }

        [Test]
        public void StartRun_ReseedsTheRun()
        {
            _run.RunRandom.Range(0, 100);

            _run.State.StartRun();

            Assert.AreEqual(42, _run.RunRandom.Seed);
        }

        [Test]
        public void StartRun_ResetsThePlayer()
        {
            _run.StartPlaying();
            _run.Flow.Move(GridDirection.Up);
            _run.Step();
            _run.Players.DamagePlayer(1);
            _run.State.EndRun();

            _run.State.StartRun();

            Assert.IsTrue(_run.Players.IsPlayerAlive());
            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void EndRun_ClearsTheField()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));

            _run.State.EndRun();

            CollectionAssert.IsEmpty(_run.Attacks.GetActiveAttacks());
        }

        [Test]
        public void EndRun_GivesNoScore_ForAttacksStillOnTheField()
        {
            _run.StartPlaying();
            _run.Attacks.SpawnAttack(_run.Hammer(0, 3));
            _run.Attacks.SpawnAttack(_run.Hammer(2, 3));

            _run.State.EndRun();

            Assert.AreEqual(0, _run.Players.Score);
            Assert.AreEqual(0, _run.Players.HighScore);
        }

        [Test]
        public void EndRun_DropsTheCoin_AndSavesTheStats()
        {
            _run.StartPlaying();
            _run.Coins.CreateCoinAtRandomPosition(0);
            _run.Players.GivePlayerGold(3);

            _run.State.EndRun();

            Assert.AreEqual(0, _run.Coins.CoinCount);
            Assert.AreEqual(3, _run.Storage.Load<int>(StorageKeys.Gold.ToString()));
        }

        [Test]
        public void ADeath_EntersDeath()
        {
            _run.PlayUntilDeath();

            Assert.AreEqual(GameState.Death, _run.State.CurrentState);
            Assert.AreEqual((GameState.Playing, GameState.Death), _changes[2]);
        }

        [Test]
        public void PlayerDied_OutsidePlaying_IsIgnored()
        {
            _run.State.PlayerDied();
            _run.State.StartRun();
            _run.State.PlayerDied();

            Assert.AreEqual(GameState.Intro, _run.State.CurrentState);
            Assert.AreEqual(1, _changes.Count);
        }

        [Test]
        public void ADeath_SavesTheStats()
        {
            _run.StartPlaying();
            _run.Players.GivePlayerGold(3);
            _run.Players.GivePlayerScore(5);

            _run.Players.DamagePlayer(1);
            _run.State.PlayerDied();

            Assert.AreEqual(3, _run.Storage.Load<int>(StorageKeys.Gold.ToString()));
            Assert.AreEqual(5, _run.Storage.Load<int>(StorageKeys.Highscore.ToString()));
        }

        [Test]
        public void FinishDeath_EntersGameOver()
        {
            _run.PlayUntilDeath();

            _run.State.FinishDeath();

            Assert.AreEqual(GameState.GameOver, _run.State.CurrentState);
            Assert.AreEqual((GameState.Death, GameState.GameOver), _changes[3]);
        }

        [Test]
        public void FinishDeath_OutsideDeath_IsIgnored()
        {
            _run.State.FinishDeath();
            _run.StartPlaying();
            _run.State.FinishDeath();

            Assert.AreEqual(GameState.Playing, _run.State.CurrentState);
            Assert.AreEqual(2, _changes.Count);
        }

        [Test]
        public void GameTime_RampsToAStopInDeath()
        {
            _run.PlayUntilDeath();
            float atDeath = _run.Clock.TotalElapsedTime;

            _run.Clock.Advance(0.5f);
            float afterRamp = _run.Clock.TotalElapsedTime;
            Assert.Greater(afterRamp, atDeath, "the killing attack moves on during the ramp");

            _run.Clock.Advance(1f);
            Assert.AreEqual(afterRamp, _run.Clock.TotalElapsedTime, "game time has stopped");
        }

        [Test]
        public void GameTime_StaysStoppedInGameOver()
        {
            _run.PlayUntilDeath();
            _run.Clock.Advance(0.5f);
            _run.State.FinishDeath();
            float atGameOver = _run.Clock.TotalElapsedTime;

            _run.Clock.Advance(1f);

            Assert.AreEqual(atGameOver, _run.Clock.TotalElapsedTime);
            Assert.IsTrue(_run.Clock.IsPaused);
        }

        [Test]
        public void EndRun_DuringDeath_IsIgnored()
        {
            _run.PlayUntilDeath();

            _run.State.EndRun();

            Assert.AreEqual(GameState.Death, _run.State.CurrentState);
        }

        [Test]
        public void EndRun_FromGameOver_ReturnsToTheMenu()
        {
            PlayUntilGameOver();

            _run.State.EndRun();

            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
            Assert.AreEqual((GameState.GameOver, GameState.MainMenu), _changes[4]);
        }

        [Test]
        public void TheRunAfterAGameOver_HasGameTimeAgain()
        {
            PlayUntilGameOver();
            _run.State.EndRun();

            _run.StartPlaying();
            _run.Clock.Advance(1f);

            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);
        }

        private void PlayUntilGameOver()
        {
            _run.PlayUntilDeath();
            _run.Clock.Advance(0.5f);
            _run.State.FinishDeath();
        }

        [Test]
        public void RetryRun_FromGameOver_EntersTheIntro()
        {
            PlayUntilGameOver();

            _run.State.RetryRun();

            Assert.AreEqual(GameState.Intro, _run.State.CurrentState);
            Assert.AreEqual((GameState.GameOver, GameState.Intro), _changes[4]);
        }

        [Test]
        public void RetryRun_OutsideGameOver_IsIgnored()
        {
            _run.State.RetryRun();
            _run.StartPlaying();
            _run.State.RetryRun();
            _run.PlayUntilDeath();
            _run.State.RetryRun();

            Assert.AreEqual(GameState.Death, _run.State.CurrentState);
        }

        [Test]
        public void RetryRun_ClearsTheField_AndSavesTheStats()
        {
            _run.PlayUntilDeath();
            _run.Coins.CreateCoinAtRandomPosition(0);
            _run.Players.GivePlayerGold(3);
            _run.Clock.Advance(0.5f);
            _run.State.FinishDeath();
            Assume.That(_run.Attacks.GetActiveAttacks(), Is.Not.Empty);

            _run.State.RetryRun();

            CollectionAssert.IsEmpty(_run.Attacks.GetActiveAttacks());
            Assert.AreEqual(0, _run.Coins.CoinCount);
            Assert.AreEqual(3, _run.Storage.Load<int>(StorageKeys.Gold.ToString()));
        }

        [Test]
        public void RetryRun_ReseedsAndResetsThePlayer()
        {
            PlayUntilGameOver();
            _run.RunRandom.Range(0, 100);

            _run.State.RetryRun();

            Assert.AreEqual(42, _run.RunRandom.Seed);
            Assert.IsTrue(_run.Players.IsPlayerAlive());
            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void TheRunAfterARetry_HasGameTimeAgain()
        {
            PlayUntilGameOver();
            _run.State.RetryRun();

            _run.State.FinishIntro();
            _run.Clock.Advance(1f);

            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);
            Assert.IsTrue(_run.Spawner.IsRunning);
        }

        [Test]
        public void FinishIntro_StartsSpawningAndCoins()
        {
            _run.StartPlaying();

            Assert.IsTrue(_run.Spawner.IsRunning);
            Assert.IsTrue(_run.Coins.IsPlacing);
        }

        [Test]
        public void PlayerDied_StopsSpawningAndCoins()
        {
            _run.PlayUntilDeath();
            Assume.That(_run.State.CurrentState, Is.EqualTo(GameState.Death));

            Assert.IsFalse(_run.Spawner.IsRunning);
            Assert.IsFalse(_run.Coins.IsPlacing);
        }

        [Test]
        public void EndRun_FromPlaying_StopsSpawningAndCoins()
        {
            _run.StartPlaying();

            _run.State.EndRun();

            Assert.IsFalse(_run.Spawner.IsRunning);
            Assert.IsFalse(_run.Coins.IsPlacing);
        }
    }
}

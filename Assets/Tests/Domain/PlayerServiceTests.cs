using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestFixture]
    public class PlayerServiceTests
    {
        private readonly GridPosition _start = new GridPosition(1, 1);
        private RectangleArena _arena;
        private AttackService _attacks;
        private PlayerService _player;

        [SetUp]
        public void SetUp()
        {
            // Same wiring order as GameBootstrap.Awake, same arena size as the scene.
            _arena = new RectangleArena(3, 4);
            _attacks = new AttackService();
            _player = new PlayerService(new Player(1, _start), _arena, _attacks);
        }

        [Test]
        public void MovePlayer_InsideTheArena_MovesAndReportsTheMove()
        {
            var moves = new List<(GridPosition from, GridPosition to)>();
            _player.OnPlayerMove += (from, to) => moves.Add((from, to));

            _player.MovePlayer(GridDirection.Up);

            Assert.AreEqual(new GridPosition(1, 2), _player.GetPlayerGridPosition());
            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(_start, moves[0].from);
            Assert.AreEqual(new GridPosition(1, 2), moves[0].to);
        }

        [Test]
        public void MovePlayer_OntoAMissingTile_StaysPut()
        {
            var arena = new ArenaWithMissingTiles(3, 4, new GridPosition(1, 2));
            var player = new PlayerService(new Player(1, _start), arena, new AttackService());
            int moves = 0;
            player.OnPlayerMove += (from, to) => moves++;

            bool moved = player.MovePlayer(GridDirection.Up);

            Assert.IsFalse(moved);
            Assert.AreEqual(_start, player.GetPlayerGridPosition());
            Assert.AreEqual(0, moves);
        }

        [Test]
        public void MovePlayer_OffTheArena_StaysPut()
        {
            int moves = 0;
            _player.OnPlayerMove += (from, to) => moves++;
            _player.MovePlayer(new GridPosition(0, 1));

            _player.MovePlayer(GridDirection.Left);

            Assert.AreEqual(new GridPosition(0, 1), _player.GetPlayerGridPosition());
            Assert.AreEqual(1, moves);
        }

        [Test]
        public void HighScore_FollowsScore_WhenScorePassesIt()
        {
            var highScores = new List<int>();
            _player.OnPlayerHighScoreChange += highScores.Add;
            _player.HighScore = 2;

            _player.GivePlayerScore(3);

            Assert.AreEqual(3, _player.Score);
            Assert.AreEqual(3, _player.HighScore);
            CollectionAssert.AreEqual(new[] { 2, 3 }, highScores);
        }

        [Test]
        public void HighScore_StaysPut_WhileScoreIsBelowIt()
        {
            _player.HighScore = 5;

            _player.GivePlayerScore(3);

            Assert.AreEqual(5, _player.HighScore);
        }

        [Test]
        public void GivePlayerGold_AddsGold_AndReportsIt()
        {
            var golds = new List<int>();
            _player.OnPlayerGoldChange += golds.Add;

            _player.GivePlayerGold(2);
            _player.GivePlayerGold(3);

            Assert.AreEqual(5, _player.Gold);
            CollectionAssert.AreEqual(new[] { 2, 5 }, golds);
        }

        [Test]
        public void NegativeScoreOrGold_IsIgnored()
        {
            _player.GivePlayerScore(2);
            _player.GivePlayerGold(2);

            _player.GivePlayerScore(-1);
            _player.GivePlayerGold(-1);

            Assert.AreEqual(2, _player.Score);
            Assert.AreEqual(2, _player.Gold);
        }

        [Test]
        public void ResetPlayer_StartsANewRun_AndKeepsHighScoreAndGold()
        {
            int moves = 0;
            _player.MovePlayer(GridDirection.Up);
            _player.GivePlayerScore(4);
            _player.GivePlayerGold(2);
            _player.DamagePlayer(1);
            _player.OnPlayerMove += (from, to) => moves++;

            _player.ResetPlayer();

            Assert.IsTrue(_player.IsPlayerAlive());
            Assert.AreEqual(_start, _player.GetPlayerGridPosition());
            Assert.AreEqual(0, moves, "a reset places the player, it is not a move");
            Assert.AreEqual(0, _player.Score);
            Assert.AreEqual(4, _player.HighScore);
            Assert.AreEqual(2, _player.Gold);
        }

        [Test]
        public void GoldThisRun_CountsOnlySinceTheReset()
        {
            _player.GivePlayerGold(4);

            _player.ResetPlayer();
            _player.GivePlayerGold(2);

            Assert.AreEqual(2, _player.GoldThisRun);
            Assert.AreEqual(6, _player.Gold);
        }

        [Test]
        public void IsNewHighScore_OnlyWhenTheRunBeatsTheOldOne()
        {
            _player.HighScore = 5;
            _player.ResetPlayer();
            Assert.IsFalse(_player.IsNewHighScore, "no score yet");

            _player.GivePlayerScore(5);
            Assert.IsFalse(_player.IsNewHighScore, "a tie");

            _player.GivePlayerScore(1);
            Assert.IsTrue(_player.IsNewHighScore);
        }

        [Test]
        public void IsNewHighScore_InTheFirstRun_NeedsAScore()
        {
            _player.ResetPlayer();
            Assert.IsFalse(_player.IsNewHighScore);

            _player.GivePlayerScore(1);
            Assert.IsTrue(_player.IsNewHighScore);
        }

        [Test]
        public void StartOnAMissingTile_Throws()
        {
            var arena = new ArenaWithMissingTiles(3, 4, new GridPosition(1, 1));

            Assert.Throws<ArgumentException>(() => new PlayerService(new Player(1, new GridPosition(1, 1)), arena, new AttackService()));
        }

        [Test]
        public void StartOutsideTheArena_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new PlayerService(new Player(1, new GridPosition(5, 0)), new RectangleArena(3, 4), new AttackService()));
        }

        [Test]
        public void MovePlayer_OffTheArena_ReportsTheBlockedDirection()
        {
            var blocked = new List<GridDirection>();
            _player.OnPlayerMoveBlocked += blocked.Add;
            _player.MovePlayer(new GridPosition(0, 1));

            _player.MovePlayer(GridDirection.Left);

            Assert.AreEqual(1, blocked.Count);
            Assert.AreEqual(GridDirection.Left.DeltaX, blocked[0].DeltaX);
        }

        [Test]
        public void MovePlayer_OntoAFloorTile_ReportsNoBlock()
        {
            int blocked = 0;
            _player.OnPlayerMoveBlocked += direction => blocked++;

            _player.MovePlayer(GridDirection.Up);

            Assert.AreEqual(0, blocked);
        }
    }
}

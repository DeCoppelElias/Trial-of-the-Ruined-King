using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestFixture]
    public class CoinServiceTests
    {
        private readonly GridPosition _start = new GridPosition(1, 1);
        private RectangleArena _arena;
        private PlayerService _player;
        private RecordingLogger _logger;
        private CoinService _coins;
        private List<Coin> _created;

        [SetUp]
        public void SetUp()
        {
            _arena = new RectangleArena(3, 4);
            _player = new PlayerService(new Player(1, _start), _arena, new AttackService());
            _logger = new RecordingLogger();
            _coins = new CoinService(_logger, _arena, _player, new RandomSource(0), TestSettings.QuietCoins);
            _created = new List<Coin>();
            _coins.OnCoinCreated += _created.Add;
        }

        private static int ManhattanDistance(GridPosition a, GridPosition b)
        {
            return Math.Abs(a.GridX - b.GridX) + Math.Abs(a.GridY - b.GridY);
        }

        [Test]
        public void CreateCoin_PlacesOneCoinOnTheArena()
        {
            _coins.CreateCoinAtRandomPosition(0);

            Assert.AreEqual(1, _coins.CoinCount);
            Assert.AreEqual(1, _created.Count);
            Assert.IsTrue(_arena.IsInBounds(_created[0].Position));
        }

        [Test]
        public void CreateCoin_KeepsTheMinimumDistanceFromThePlayer()
        {
            for (int i = 0; i < 50; i++) _coins.CreateCoinAtRandomPosition(3);

            foreach (var coin in _created)
                Assert.GreaterOrEqual(ManhattanDistance(coin.Position, _start), 3, $"coin at {coin.Position}");
        }

        [Test]
        public void CreateCoin_WithNoTileFarEnough_WarnsAndPlacesNothing()
        {
            _coins.CreateCoinAtRandomPosition(100);

            Assert.AreEqual(0, _coins.CoinCount);
            CollectionAssert.IsEmpty(_created);
            Assert.AreEqual(1, _logger.Warnings.Count);
        }

        [Test]
        public void SteppingOnTheCoin_CollectsItForOneGold()
        {
            _coins.CreateCoinAtRandomPosition(0);
            var coin = _created[0];
            var removed = new List<Coin>();
            _coins.OnCoinRemoved += removed.Add;

            _player.MovePlayer(coin.Position);

            Assert.AreEqual(0, _coins.CoinCount);
            Assert.AreEqual(1, _player.Gold);
            CollectionAssert.AreEqual(new[] { coin }, removed);
        }

        [Test]
        public void SteppingElsewhere_LeavesTheCoin()
        {
            // Two steps away at least, so the tile one step up never holds the coin.
            _coins.CreateCoinAtRandomPosition(2);

            _player.MovePlayer(GridDirection.Up);

            Assert.AreEqual(1, _coins.CoinCount);
            Assert.AreEqual(0, _player.Gold);
        }

        [Test]
        public void ClearCoin_RemovesTheCoin()
        {
            _coins.CreateCoinAtRandomPosition(0);
            var coin = _created[0];
            var removed = new List<Coin>();
            _coins.OnCoinRemoved += removed.Add;

            _coins.ClearCoin();

            Assert.AreEqual(0, _coins.CoinCount);
            CollectionAssert.AreEqual(new[] { coin }, removed, "the removed coin is reported, so its visual can go");
        }

        [Test]
        public void SteppingOnTheCoin_ReportsItCollected()
        {
            _coins.CreateCoinAtRandomPosition(0);
            var coin = _created[0];
            var collected = new List<Coin>();
            _coins.OnCoinCollected += collected.Add;

            _player.MovePlayer(coin.Position);

            CollectionAssert.AreEqual(new[] { coin }, collected);
        }

        [Test]
        public void ClearCoin_DoesNotReportItCollected()
        {
            _coins.CreateCoinAtRandomPosition(0);
            var collected = new List<Coin>();
            _coins.OnCoinCollected += collected.Add;

            _coins.ClearCoin();

            CollectionAssert.IsEmpty(collected);
        }

        [Test]
        public void CreateCoin_NeverLandsOnAMissingTile()
        {
            var missing = new[] { new GridPosition(0, 0), new GridPosition(2, 3), new GridPosition(0, 3) };
            var arena = new ArenaWithMissingTiles(3, 4, missing);
            var player = new PlayerService(new Player(1, _start), arena, new AttackService());
            var coins = new CoinService(new RecordingLogger(), arena, player, new RandomSource(0), TestSettings.QuietCoins);
            var created = new List<Coin>();
            coins.OnCoinCreated += created.Add;

            for (int i = 0; i < 50; i++) coins.CreateCoinAtRandomPosition(0);

            Assert.IsNotEmpty(created);
            foreach (var coin in created)
                CollectionAssert.DoesNotContain(missing, coin.Position, $"coin at {coin.Position}");
        }

        [Test]
        public void CreateCoin_WithTheSameSeed_PicksTheSameTiles()
        {
            List<GridPosition> Positions(int seed)
            {
                var arena = new RectangleArena(3, 4);
                var player = new PlayerService(new Player(1, _start), arena, new AttackService());
                var coins = new CoinService(new RecordingLogger(), arena, player, new RandomSource(seed), TestSettings.QuietCoins);
                var created = new List<GridPosition>();
                coins.OnCoinCreated += coin => created.Add(coin.Position);
                for (int i = 0; i < 20; i++) coins.CreateCoinAtRandomPosition(0);
                return created;
            }

            var first = Positions(5);
            Assert.AreEqual(20, first.Count);
            CollectionAssert.AreEqual(first, Positions(5));
        }

        private CoinService Coins(CoinSettings settings)
        {
            return new CoinService(new RecordingLogger(), _arena, _player, new RandomSource(0), settings);
        }

        [Test]
        public void Step_PlacesACoinOnceTheCooldownPasses()
        {
            var coins = Coins(TestSettings.Coins(cooldown: 1f));
            coins.StartPlacing();

            coins.Step(0.9375f);
            Assert.AreEqual(0, coins.CoinCount);

            coins.Step(0.0625f);
            Assert.AreEqual(1, coins.CoinCount);
        }

        [Test]
        public void Step_CountsNothingWhileACoinIsOnTheArena()
        {
            var coins = Coins(TestSettings.Coins(cooldown: 1f, minDistance: 0f));
            coins.StartPlacing();
            coins.CreateCoinAtRandomPosition(0f);

            coins.Step(5f);
            coins.ClearCoin();
            coins.Step(0.5f);

            Assert.AreEqual(0, coins.CoinCount);
        }

        [Test]
        public void StartPlacing_ResetsTheTimer()
        {
            var coins = Coins(TestSettings.Coins(cooldown: 1f));
            coins.StartPlacing();
            coins.Step(0.5f);
            coins.StopPlacing();

            coins.StartPlacing();
            coins.Step(0.5f);

            Assert.AreEqual(0, coins.CoinCount);
        }

        [Test]
        public void Step_WhenNotPlacing_DoesNothing()
        {
            var coins = Coins(TestSettings.Coins(cooldown: 1f));

            coins.Step(5f);

            Assert.AreEqual(0, coins.CoinCount);
        }

        [Test]
        public void CollectingACoin_GivesItsGoldValue()
        {
            var coins = Coins(TestSettings.Coins(gold: 3));
            coins.CreateCoinAtRandomPosition(1f);

            _player.MovePlayer(coins.Coin.Position);

            Assert.AreEqual(3, _player.Gold);
        }
    }
}

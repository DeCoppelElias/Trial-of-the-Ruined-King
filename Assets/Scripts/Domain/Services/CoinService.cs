using Domain.Models;
using Domain.Ports.Driving;
using Domain.Ports.Driven;
using System;
using System.Linq;

namespace Domain.Services
{
    public class CoinService : ICoinService
    {
        private readonly IArena _arena;
        private readonly IPlayerService _playerService;
        private readonly ILogger _logger;
        private readonly RandomSource _random;
        private Coin _coin;

        public int CoinCount => _coin != null ? 1 : 0;
        public Coin Coin => _coin;

        public event Action<Coin> OnCoinCreated;
        public event Action<Coin> OnCoinRemoved;

        public CoinService(ILogger logger, IArena arena, IPlayerService playerService, RandomSource random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _arena = arena;
            _playerService = playerService;
            _logger = logger;

            _playerService.OnPlayerMove += HandlePlayerMoved;
        }

        public void CreateCoinAtRandomPosition(float minManhattanDistanceFromPlayer)
        {
            var playerPosition = _playerService.GetPlayerGridPosition();
            var allTiles = _arena.GetAllTiles();

            var validPositions = allTiles
                .Where(tile => tile.tileType == TileType.Floor)
                .Where(tile => CalculateManhattanDistance(playerPosition, tile.position) >= minManhattanDistanceFromPlayer)
                .Select(tile => tile.position)
                .ToList();

            if (validPositions.Count == 0)
            {
                _logger.LogWarning("No valid positions available to spawn a coin.");
                return;
            }

            _coin = new Coin(_random.Pick(validPositions));
            OnCoinCreated?.Invoke(_coin);
        }

        private float CalculateManhattanDistance(GridPosition pos1, GridPosition pos2)
        {
            var dx = Math.Abs(pos1.GridX - pos2.GridX);
            var dy = Math.Abs(pos1.GridY - pos2.GridY);
            return dx + dy;
        }

        private void HandlePlayerMoved(GridPosition _, GridPosition gridPosition)
        {
            if (_coin == null) return;

            if (gridPosition.Equals(_coin.Position))
            {
                var collectedCoin = _coin;
                _coin = null;

                _playerService.GivePlayerGold(1);

                OnCoinRemoved?.Invoke(collectedCoin);
            }
        }

        public void ClearCoin()
        {
            if (_coin == null) return;

            var removedCoin = _coin;
            _coin = null;
            OnCoinRemoved?.Invoke(removedCoin);
        }
    }
}

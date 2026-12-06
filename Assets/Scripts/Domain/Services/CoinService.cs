using Domain.Models;
using Domain.Ports.Driving;
using Domain.Ports.Driven;
using System;
using System.Linq;

namespace Domain.Services
{
    public class CoinService : ICoinService
    {
        // Absorbs float error so a cooldown that is a whole number of steps ends on time.
        private const float Tolerance = 1e-5f;

        private readonly IArena _arena;
        private readonly IPlayerService _playerService;
        private readonly ILogger _logger;
        private readonly RandomSource _random;
        private readonly CoinSettings _settings;
        private Coin _coin;
        private float _sinceLastCoin;

        public int CoinCount => _coin != null ? 1 : 0;
        public Coin Coin => _coin;
        public bool IsPlacing { get; private set; }

        public event Action<Coin> OnCoinCreated;
        public event Action<Coin> OnCoinCollected;
        public event Action<Coin> OnCoinRemoved;

        public CoinService(ILogger logger, IArena arena, IPlayerService playerService, RandomSource random, CoinSettings settings)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _arena = arena;
            _playerService = playerService;
            _logger = logger;

            _playerService.OnPlayerMove += HandlePlayerMoved;
        }

        public void StartPlacing()
        {
            IsPlacing = true;
            _sinceLastCoin = 0f;
        }

        public void StopPlacing()
        {
            IsPlacing = false;
        }

        // A step after attacks spawn, so its rolls always follow theirs. A coin has no
        // timeline, so it is placed on the step its timer crosses. See docs/adr/domain-spawning.md.
        public void Step(float gameDelta)
        {
            if (!IsPlacing || _coin != null) return;

            _sinceLastCoin += gameDelta;
            if (_sinceLastCoin < _settings.Cooldown - Tolerance) return;

            _sinceLastCoin = 0f;
            CreateCoinAtRandomPosition(_settings.MinDistanceFromPlayer);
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

                _playerService.GivePlayerGold(_settings.GoldValue);

                OnCoinCollected?.Invoke(collectedCoin);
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

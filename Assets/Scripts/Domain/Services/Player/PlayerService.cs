using Domain.Models;
using Domain.Ports.Driving;
using Domain.Ports.Driven;
using System;

namespace Domain.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly Player _player;
        private readonly IArena _arena;
        private readonly IAttackService _attackService;
        private readonly ILogger _logger;

        private int _highScore;
        private int _score;
        private int _gold;
        private int _goldThisRun;
        private int _highScoreAtRunStart;

        public event Action OnPlayerAttackHit;
        public event Action<GridPosition, GridPosition> OnPlayerMove;
        public event Action<GridDirection> OnPlayerMoveBlocked;
        public event Action OnPlayerDied;
        public event Action<int> OnPlayerScoreChange;
        public event Action<int> OnPlayerHighScoreChange;
        public event Action<int> OnPlayerGoldChange;

        public PlayerService(Player player, IArena arena, IAttackService attackService, ILogger logger = null)
        {
            GridPosition start = player.GridPosition;
            if (!arena.IsInBounds(start) || arena.GetTileType(start) != TileType.Floor)
                throw new ArgumentException($"The player starts on {start}, which is not a floor tile of the arena");

            _player = player;
            _arena = arena;
            _attackService = attackService;
            _logger = logger;

            _attackService.OnAttackCompleted += HandleAttackCompleted;

            Score = 0;
            Gold = 0;
        }

        private void HandleAttackCompleted(Attack attack)
        {
            if (IsPlayerAlive()) GivePlayerScore(1);
        }

        public void DamagePlayer(int damage)
        {
            _player.TakeDamage(damage);
            if (_player.State == PlayerState.Dead) OnPlayerDied?.Invoke();
        }

        public int GetPlayerHealth()
        {
            return _player.Health;
        }

        public bool IsPlayerAlive()
        {
            return _player.State == PlayerState.Alive;
        }

        public GridPosition GetPlayerGridPosition()
        {
            return _player.GridPosition;
        }
        
        public bool MovePlayer(GridDirection direction)
        {
            if (MovePlayer(direction.ApplyTo(_player.GridPosition))) return true;

            OnPlayerMoveBlocked?.Invoke(direction);
            return false;
        }

        public bool MovePlayer(GridPosition newPosition)
        {
            if (!_arena.IsInBounds(newPosition) || _arena.GetTileType(newPosition) != TileType.Floor) return false;

            GridPosition oldPosition = _player.GridPosition;
            _player.Move(newPosition);
            OnPlayerMove?.Invoke(oldPosition, newPosition);
            return true;
        }

        // Returns whether an attack hit the player, so the run can pause for it.
        public bool CheckForHits()
        {
            if (!_attackService.CheckPlayerHit(_player.GridPosition)) return false;

            DamagePlayer(1);
            OnPlayerAttackHit?.Invoke();
            return true;
        }

        public void GivePlayerScore(int amount)
        {
            if (amount < 0)
                return;

            Score += amount;

            if (Score > HighScore)
            {
                HighScore = Score;
            }
        }

        public void GivePlayerGold(int amount)
        {
            if (amount < 0)
                return;

            _goldThisRun += amount;
            Gold += amount;
        }

        public void ResetPlayer()
        {
            _player.Reset();

            _goldThisRun = 0;
            _highScoreAtRunStart = HighScore;
            Score = 0;
        }

        #region "Properties"
        public int HighScore 
        {
            get { return _highScore; }
            set 
            { 
                _highScore = value;
                OnPlayerHighScoreChange?.Invoke(_highScore);
            } 
        }
        public int Score
        {
            get { return _score; }
            set
            {
                _score = value;
                OnPlayerScoreChange?.Invoke(_score);
            }
        }
        public int Gold
        {
            get { return _gold; }
            set
            {
                _gold = value;
                OnPlayerGoldChange?.Invoke(_gold);
            }
        }
        public int GoldThisRun => _goldThisRun;
        public bool IsNewHighScore => Score > _highScoreAtRunStart;
        #endregion
    }
}
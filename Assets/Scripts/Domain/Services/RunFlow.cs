using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly RunSeeder _seeder;
        private readonly TimeService _clock;
        private readonly AttackService _attacks;
        private readonly PlayerService _players;
        private readonly CoinService _coins;
        private readonly PlayerStatsPersistence _stats;
        private bool _movementAllowed;

        public RunFlow(GameStateService state, RunSeeder seeder, TimeService clock, AttackService attacks, PlayerService players,
            CoinService coins, PlayerStatsPersistence stats)
        {
            _state = state;
            _seeder = seeder;
            _clock = clock;
            _attacks = attacks;
            _players = players;
            _coins = coins;
            _stats = stats;
            clock.SetStep(Step);
        }

        private bool InRun => _state.CurrentState == GameState.Gameplay;

        public void Start()
        {
            if (InRun) return;

            _seeder.Reseed();
            _players.ResetPlayer();
            _attacks.ClearAllAttacks();
            _clock.BeginRun();
            _movementAllowed = false;
            _state.TransitionTo(GameState.Gameplay);
        }

        public void End()
        {
            if (!InRun) return;

            _clock.EndRun();
            _attacks.ClearAllAttacks();
            _coins.ClearCoin();
            _stats.HandleExitGameplay();
            _movementAllowed = false;
            _state.TransitionTo(GameState.MainMenu);
        }

        public void AllowMovement()
        {
            if (!InRun) return;

            _movementAllowed = true;
        }

        // Attacks move first, so a hit is checked against the stages they just reached.
        public void Step(float gameDelta)
        {
            _attacks.Advance(gameDelta);
            _players.CheckForHits();
        }

        // The move is reported before the hit is checked, so a coin on the tile is
        // collected even when the same move kills the player.
        public void Move(GridDirection direction)
        {
            if (!InRun || !_movementAllowed || !_players.IsPlayerAlive()) return;

            if (_players.MovePlayer(direction)) _players.CheckForHits();
        }
    }
}

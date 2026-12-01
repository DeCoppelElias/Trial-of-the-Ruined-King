using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly TimeService _clock;
        private readonly AttackService _attacks;
        private readonly AttackSpawner _spawner;
        private readonly CoinService _coins;
        private readonly PlayerService _players;

        public RunFlow(GameStateService state, TimeService clock, AttackService attacks, AttackSpawner spawner,
            CoinService coins, PlayerService players)
        {
            _state = state;
            _clock = clock;
            _attacks = attacks;
            _spawner = spawner;
            _coins = coins;
            _players = players;
            clock.SetStep(Step);
        }

        // Existing attacks move first. New attacks spawn after, each advanced only by the time
        // since its scheduled moment. A coin follows, so its rolls come after the attacks'.
        // Hits come last, so a new attack is checked in the step it spawns.
        // See docs/adr/domain-spawning.md.
        public void Step(float gameDelta)
        {
            _attacks.Advance(gameDelta);
            _spawner.Step(gameDelta);
            _coins.Step(gameDelta);
            if (_state.CurrentState == GameState.Playing) CheckForHits();
        }

        // The move is reported before the hit is checked, so a coin on the tile is
        // collected even when the same move kills the player.
        public void Move(GridDirection direction)
        {
            if (_state.CurrentState != GameState.Playing || _clock.IsPaused) return;

            if (!_players.MovePlayer(direction)) return;

            _attacks.Rearm();
            CheckForHits();
        }

        private void CheckForHits()
        {
            _players.CheckForHits();
            if (!_players.IsPlayerAlive()) _state.PlayerDied();
        }
    }
}

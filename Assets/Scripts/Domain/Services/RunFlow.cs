using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly TimeService _clock;
        private readonly AttackService _attacks;
        private readonly PlayerService _players;

        public RunFlow(GameStateService state, TimeService clock, AttackService attacks, PlayerService players)
        {
            _state = state;
            _clock = clock;
            _attacks = attacks;
            _players = players;
            clock.SetStep(Step);
        }

        // Attacks move first, so a hit is checked against the stages they just reached.
        public void Step(float gameDelta)
        {
            _attacks.Advance(gameDelta);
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

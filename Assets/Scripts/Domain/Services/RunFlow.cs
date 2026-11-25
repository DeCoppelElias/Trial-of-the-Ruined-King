using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly TimeService _clock;
        private readonly PlayerService _players;

        public RunFlow(GameStateService state, TimeService clock, PlayerService players)
        {
            _state = state;
            _clock = clock;
            _players = players;
        }

        private bool InRun => _state.CurrentState == GameState.Gameplay;

        public void Start()
        {
            if (InRun) return;

            _clock.BeginRun();
            _state.TransitionTo(GameState.Gameplay);
        }

        public void End()
        {
            if (!InRun) return;

            _clock.EndRun();
            _state.TransitionTo(GameState.MainMenu);
        }

        public void Move(GridDirection direction)
        {
            if (!InRun || !_players.IsPlayerAlive()) return;

            _players.MovePlayer(direction);
        }
    }
}

using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly PlayerService _players;

        public RunFlow(GameStateService state, PlayerService players)
        {
            _state = state;
            _players = players;
        }

        private bool InRun => _state.CurrentState == GameState.Gameplay;

        public void Start()
        {
            if (InRun) return;

            _state.TransitionTo(GameState.Gameplay);
        }

        public void End()
        {
            if (!InRun) return;

            _state.TransitionTo(GameState.MainMenu);
        }

        public void Move(GridDirection direction)
        {
            if (!InRun || !_players.IsPlayerAlive()) return;

            _players.MovePlayer(direction);
        }
    }
}

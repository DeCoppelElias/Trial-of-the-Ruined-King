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

        public RunFlow(GameStateService state, RunSeeder seeder, TimeService clock, AttackService attacks, PlayerService players)
        {
            _state = state;
            _seeder = seeder;
            _clock = clock;
            _attacks = attacks;
            _players = players;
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
            _state.TransitionTo(GameState.Gameplay);
        }

        public void End()
        {
            if (!InRun) return;

            _clock.EndRun();
            _attacks.ClearAllAttacks();
            _state.TransitionTo(GameState.MainMenu);
        }

        // Attacks move first, so a hit is checked against the stages they just reached.
        public void Step(float gameDelta)
        {
            _attacks.Advance(gameDelta);
            _players.CheckForHits();
        }

        public void Move(GridDirection direction)
        {
            if (!InRun || !_players.IsPlayerAlive()) return;

            _players.MovePlayer(direction);
        }
    }
}

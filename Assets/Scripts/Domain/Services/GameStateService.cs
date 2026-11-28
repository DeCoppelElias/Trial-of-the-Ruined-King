using Domain.Models;
using Domain.Ports.Driving;
using System;

namespace Domain.Services
{
    public class GameStateService : IGameStateService, IGameState
    {
        private readonly RunSeeder _seeder;
        private readonly TimeService _clock;
        private readonly AttackService _attacks;
        private readonly PlayerService _players;
        private readonly CoinService _coins;
        private readonly PlayerStatsPersistence _stats;

        public GameState CurrentState { get; private set; } = GameState.MainMenu;

        public event Action<GameState, GameState> OnStateChanged;

        public GameStateService(RunSeeder seeder, TimeService clock, AttackService attacks, PlayerService players,
            CoinService coins, PlayerStatsPersistence stats)
        {
            _seeder = seeder;
            _clock = clock;
            _attacks = attacks;
            _players = players;
            _coins = coins;
            _stats = stats;
        }

        public void StartRun()
        {
            if (CurrentState != GameState.MainMenu) return;

            _seeder.Reseed();
            _players.ResetPlayer();
            _attacks.ClearAllAttacks();
            Change(GameState.MainMenu, GameState.Intro);
        }

        public void FinishIntro()
        {
            if (CurrentState != GameState.Intro) return;

            _clock.BeginRun();
            Change(GameState.Intro, GameState.Playing);
        }

        public void EndRun()
        {
            if (CurrentState != GameState.Intro && CurrentState != GameState.Playing) return;

            GameState from = CurrentState;
            _clock.EndRun();
            _attacks.ClearAllAttacks();
            _coins.ClearCoin();
            _stats.HandleExitGameplay();
            Change(from, GameState.MainMenu);
        }

        private void Change(GameState from, GameState to)
        {
            if (CurrentState != from)
                throw new InvalidOperationException($"The state changed from {from} to {CurrentState} during its own transition to {to}");

            CurrentState = to;
            OnStateChanged?.Invoke(from, to);
        }
    }
}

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
        private readonly AttackSpawner _spawner;
        private readonly PlayerService _players;
        private readonly CoinService _coins;
        private readonly PlayerStatsPersistence _stats;
        private readonly TimeHoldSettings _holds;

        public GameState CurrentState { get; private set; } = GameState.MainMenu;

        public event Action<GameState, GameState> OnStateChanged;

        public GameStateService(RunSeeder seeder, TimeService clock, AttackService attacks, AttackSpawner spawner,
            PlayerService players, CoinService coins, PlayerStatsPersistence stats, TimeHoldSettings holds)
        {
            _holds = holds;
            _seeder = seeder;
            _clock = clock;
            _attacks = attacks;
            _spawner = spawner;
            _players = players;
            _coins = coins;
            _stats = stats;
        }

        public void StartRun()
        {
            if (CurrentState != GameState.MainMenu) return;

            BeginRun();
            Change(GameState.MainMenu, GameState.Intro);
        }

        public void RetryRun()
        {
            if (CurrentState != GameState.GameOver) return;

            ClearRun();
            BeginRun();
            Change(GameState.GameOver, GameState.Intro);
        }

        public void FinishIntro()
        {
            if (CurrentState != GameState.Intro) return;

            _clock.BeginRun();
            _spawner.Start();
            _coins.StartPlacing();
            Change(GameState.Intro, GameState.Playing);
        }

        // Not on IGameStateService: only RunFlow, which sees the killing hit, calls it.
        // Game time ramps to a stop, so the killing attack finishes its movement and stays in view.
        public void PlayerDied()
        {
            if (CurrentState != GameState.Playing) return;

            _spawner.Stop();
            _coins.StopPlacing();
            _stats.Save();
            // EndRun and RetryRun drop this hold along with every other.
            _clock.SlowTo(0f, _holds.DeathRamp);
            Change(GameState.Playing, GameState.Death);
        }

        public void FinishDeath()
        {
            if (CurrentState != GameState.Death) return;

            // EndRun and RetryRun drop this hold along with every other.
            _clock.Pause();
            Change(GameState.Death, GameState.GameOver);
        }

        // A quit from the intro or from play never passes through PlayerDied, so ClearRun stops spawning too.
        public void EndRun()
        {
            if (CurrentState != GameState.Intro && CurrentState != GameState.Playing
                && CurrentState != GameState.GameOver) return;

            GameState from = CurrentState;
            ClearRun();
            Change(from, GameState.MainMenu);
        }

        // Every way out of a run leaves nothing behind for the next one.
        private void ClearRun()
        {
            _clock.EndRun();
            _spawner.Stop();
            _coins.StopPlacing();
            _attacks.ClearAllAttacks();
            _coins.ClearCoin();
            _stats.Save();
        }

        private void BeginRun()
        {
            _seeder.Reseed();
            _players.ResetPlayer();
            _attacks.ClearAllAttacks();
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

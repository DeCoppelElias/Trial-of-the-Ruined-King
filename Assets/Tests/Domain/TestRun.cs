using Domain.Models;
using Domain.Services;
using System;

namespace Domain.Tests
{
    internal sealed class TestRun
    {
        public readonly GridPosition Start = new GridPosition(1, 1);
        public readonly RectangleArena Arena;
        public readonly GameStateService State;
        public readonly TimeService Clock;
        public readonly AttackService Attacks;
        public readonly AttackSpawner Spawner;
        public readonly PlayerService Players;
        public readonly CoinService Coins;
        public readonly MemoryStorage Storage = new MemoryStorage();
        public readonly RunFlow Flow;
        public readonly RandomSource RunRandom = new RandomSource(1);
        public readonly RecordingLogger Logger = new RecordingLogger();

        // Spawning and coins stay quiet unless a test hands in its own settings. Coins roll
        // runRandom, as GameBootstrap wires them.
        public TestRun(int health = 1, int seed = 42, Func<IArena, SpawnSettings> spawn = null, CoinSettings coins = null, MoveSettings moves = null,
            TimeHoldSettings holds = null)
        {
            Arena = new RectangleArena(3, 4);
            Clock = TestClock.Create();
            Attacks = new AttackService();
            var player = new Player(health, Start);
            Players = new PlayerService(player, Arena, Attacks);
            Coins = new CoinService(Logger, Arena, Players, RunRandom, coins ?? TestSettings.QuietCoins);
            SpawnSettings spawnSettings = (spawn ?? new Func<IArena, SpawnSettings>(TestSettings.QuietSpawn))(Arena);
            Spawner = new AttackSpawner(spawnSettings, Attacks, Arena, RunRandom);
            var stats = new PlayerStatsPersistence(Players, Storage);
            TimeHoldSettings holdSettings = holds ?? TestSettings.Holds;
            State = new GameStateService(new RunSeeder(RunRandom, Logger, seed), Clock, Attacks, Spawner, Players, Coins, stats,
                holdSettings);
            Flow = new RunFlow(State, Clock, Attacks, Spawner, Coins, Players, moves ?? TestSettings.InstantMoves, holdSettings);
        }

        // Starts a run and finishes its intro, as the intro presenter does in the scene.
        public void StartPlaying()
        {
            State.StartRun();
            State.FinishIntro();
        }

        // Advances the clock by one step, which applies a queued move.
        public void Step()
        {
            Clock.Advance(Clock.StepLength);
        }

        // Kills the player with a hammer on their tile, the way a run ends in the scene.
        public void PlayUntilDeath()
        {
            StartPlaying();
            Attacks.SpawnAttack(Hammer(Start.GridX, Start.GridY));
            Clock.Advance(1f);
            Clock.Advance(1f);
            Clock.Advance(0.1f);
        }

        public HammerAttack Hammer(int x, int y)
        {
            return new HammerAttack(new GridPosition(x, y), HorizontalDirection.LeftToRight,
                TestSettings.Stages(1f, 0f, 1f, 1f, 1f), Arena);
        }
    }
}

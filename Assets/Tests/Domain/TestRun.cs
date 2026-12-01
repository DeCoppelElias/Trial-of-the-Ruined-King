using Domain.Models;
using Domain.Services;

namespace Domain.Tests
{
    internal sealed class TestRun
    {
        public readonly GridPosition Start = new GridPosition(1, 1);
        public readonly RectangleArena Arena;
        public readonly GameStateService State;
        public readonly TimeService Clock;
        public readonly AttackService Attacks;
        public readonly PlayerService Players;
        public readonly CoinService Coins;
        public readonly MemoryStorage Storage = new MemoryStorage();
        public readonly RunFlow Flow;
        public readonly RandomSource RunRandom = new RandomSource(1);
        public readonly RecordingLogger Logger = new RecordingLogger();

        public TestRun(int health = 1)
        {
            Arena = new RectangleArena(3, 4);
            Clock = TestClock.Create();
            Attacks = new AttackService();
            Players = new PlayerService(new Player(health, Start), Arena, Attacks);
            Coins = new CoinService(Logger, Arena, Players, new RandomSource(0), TestSettings.QuietCoins);
            var stats = new PlayerStatsPersistence(Players, Storage);
            State = new GameStateService(new RunSeeder(RunRandom, Logger, 42), Clock, Attacks, Players, Coins, stats);
            Flow = new RunFlow(State, Clock, Attacks, Players);
        }

        // Starts a run and finishes its intro, as the intro presenter does in the scene.
        public void StartPlaying()
        {
            State.StartRun();
            State.FinishIntro();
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
                new AttackTiming(1f, 0f, 1f, 1f, 1f), Arena);
        }
    }
}

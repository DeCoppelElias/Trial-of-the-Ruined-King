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
        public readonly RunFlow Flow;
        public readonly RandomSource RunRandom = new RandomSource(1);
        public readonly RecordingLogger Logger = new RecordingLogger();

        public TestRun()
        {
            Arena = new RectangleArena(3, 4, new RandomSource(0));
            State = new GameStateService();
            Clock = TestClock.Create();
            Attacks = new AttackService(State);
            Players = new PlayerService(new Player(1, Start), Arena, Attacks);
            Flow = new RunFlow(State, new RunSeeder(RunRandom, Logger, 42), Clock, Attacks, Players);
        }

        public HammerAttack Hammer(int x, int y)
        {
            return new HammerAttack(new GridPosition(x, y), HorizontalDirection.LeftToRight,
                new AttackTiming(1f, 1f, 1f, 1f), Arena);
        }
    }
}

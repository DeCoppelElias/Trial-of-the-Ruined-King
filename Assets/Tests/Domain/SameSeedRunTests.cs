using Domain.Models;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Tests
{
    // Two runs with the same seed and the same moves spawn the same attacks and coins on
    // the same steps. See docs/adr/randomness.md and docs/adr/domain-spawning.md.
    [TestFixture]
    public class SameSeedRunTests
    {
        private const float StepLength = 1f / 16f;
        private const int Steps = 16 * 60;

        private static readonly GridDirection[] Moves =
            { GridDirection.Up, GridDirection.Right, GridDirection.Down, GridDirection.Left };

        private static SpawnSettings Settings(IArena arena)
        {
            var sequence = TestSettings.Sequence(arena,
                (0f, new SpearRowSpec(0, HorizontalDirection.LeftToRight)),
                (0.5f, TestSettings.Hammer(1, 1)),
                (1f, new SpearColumnSpec(2, VerticalDirection.TopToBottom)));

            return TestSettings.Spawn(arena, initialDelay: 1f, startGap: 2f, endGap: 0.5f,
                startMultiplier: 1f, endMultiplier: 0.5f, ramp: 20f, minBurst: 1, maxBurst: 3,
                minOffset: 0.1f, maxOffset: 0.4f, minFreeShare: 0.5f, randomAttackWeight: 0.7f,
                randomAttacks: new[]
                {
                    TestSettings.Option<SpearRowAttack>(),
                    TestSettings.Option<SpearColumnAttack>(),
                    TestSettings.Option<HammerAttack>()
                },
                sequences: new[] { sequence });
        }

        // One minute of play, a move every 30 steps, recording what the domain decided.
        private static List<string> Play(int seed)
        {
            var run = new TestRun(health: 100000, seed: seed, spawn: Settings, coins: TestSettings.Coins(cooldown: 2f, minDistance: 2f));
            var log = new List<string>();
            int step = 0;
            run.Attacks.OnAttackAdded += attack => log.Add($"{step}: {AttackDescriptions.Describe(attack)}");
            run.Coins.OnCoinCreated += coin => log.Add($"{step}: coin {coin.Position}");
            run.StartPlaying();

            for (step = 1; step <= Steps; step++)
            {
                if (step % 30 == 0) run.Flow.Move(Moves[step / 30 % Moves.Length]);
                run.Clock.Advance(StepLength);
            }

            Assume.That(run.Players.IsPlayerAlive(), "the run lasted the whole minute");
            return log;
        }

        [Test]
        public void SameSeedAndMoves_SpawnTheSameAttacksAndCoins()
        {
            var first = Play(7);

            Assert.Greater(first.Count(entry => !entry.Contains("coin")), 20, "enough attacks to prove something");
            Assert.IsTrue(first.Any(entry => entry.Contains("coin")), "at least one coin");
            CollectionAssert.AreEqual(first, Play(7));
        }

        [Test]
        public void ADifferentSeed_PlaysDifferently()
        {
            CollectionAssert.AreNotEqual(Play(7), Play(8));
        }
    }
}

using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackSpawnerTests
    {
        // 1/16 s, which floats hold exactly, as TestClock steps.
        private const float StepLength = 1f / 16f;

        private readonly RectangleArena _arena = new RectangleArena(3, 4);
        private AttackService _attacks;
        private AttackSpawner _spawner;
        private List<Attack> _spawned;

        private void Build(SpawnSettings settings, int seed = 1)
        {
            _attacks = new AttackService();
            _spawned = new List<Attack>();
            var random = new RandomSource(seed);
            _spawner = new AttackSpawner(settings, _attacks,
                AttackFactoryRegistry.Standard(_arena, random, settings, TestSettings.HitWidth), random);
            _attacks.OnAttackAdded += _spawned.Add;
        }

        // Steps the way RunFlow.Step does: existing attacks advance, then the spawner runs.
        private void RunFor(float seconds)
        {
            int steps = (int)Math.Round(seconds / StepLength);
            for (int i = 0; i < steps; i++)
            {
                _attacks.Advance(StepLength);
                _spawner.Step(StepLength);
            }
        }

        [Test]
        public void FirstWave_WaitsForTheInitialDelay()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 1f));
            _spawner.Start();

            RunFor(0.9375f);
            Assert.AreEqual(0, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(1, _spawned.Count);
        }

        [Test]
        public void ASpawnBetweenSteps_IsAdvancedOnlyByItsOvershoot()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0.1f));
            _spawner.Start();

            RunFor(0.125f);

            Assert.AreEqual(1, _spawned.Count);
            Assert.AreEqual(0.025f, _spawned[0].ElapsedTime, 1e-5f);
        }

        [Test]
        public void SequenceAttacks_KeepTheirAuthoredSpacing_InsideOneStep()
        {
            var sequence = TestSettings.Sequence(_arena, (0.03f, TestSettings.Hammer(0, 0)), (0.05f, TestSettings.Hammer(2, 3)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, randomAttackWeight: 0f, sequences: new[] { sequence }));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(2, _spawned.Count);
            Assert.AreEqual(0.0325f, _spawned[0].ElapsedTime, 1e-5f);
            Assert.AreEqual(0.0125f, _spawned[1].ElapsedTime, 1e-5f);
        }

        [Test]
        public void AWave_IsNeverCancelled_AndTheGapCountsFromItsLastAttack()
        {
            var sequence = TestSettings.Sequence(_arena,
                (0f, TestSettings.Hammer(0, 0)), (2f, TestSettings.Hammer(2, 0)), (4f, TestSettings.Hammer(0, 3)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 0.5f, endGap: 0.5f,
                randomAttackWeight: 0f, sequences: new[] { sequence }));
            _spawner.Start();

            RunFor(4.4375f);
            Assert.AreEqual(3, _spawned.Count, "the whole sequence, and no new wave before the gap");

            RunFor(StepLength);
            Assert.AreEqual(4, _spawned.Count, "the next wave 0.5 s after the last attack");
        }

        [Test]
        public void AWave_KeepsTheDifficultyItStartedWith()
        {
            var sequence = TestSettings.Sequence(_arena, (0f, TestSettings.Hammer(0, 0)), (4f, TestSettings.Hammer(2, 3)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f,
                startMultiplier: 1f, endMultiplier: 0.5f, ramp: 2f, randomAttackWeight: 0f, sequences: new[] { sequence }));
            _spawner.Start();

            RunFor(3.9375f);
            Assert.AreEqual(1, _spawned.Count, "the second step is not pulled forward as difficulty rises");

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count);
            Assert.AreEqual(2.5f, _spawned[1].Stages.TotalDuration, 1e-4f, "stages scaled by the wave's own multiplier");
        }

        [Test]
        public void BurstOffsets_ScaleWithTheWaveDifficulty()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f,
                startMultiplier: 1f, endMultiplier: 0.5f, ramp: 0f, minBurst: 2, maxBurst: 2, minOffset: 1f, maxOffset: 1f));
            _spawner.Start();

            RunFor(0.4375f);
            Assert.AreEqual(1, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count, "a 1 s offset at half timing is 0.5 s");
            Assert.AreEqual(1.25f, _spawned[0].Stages.TotalDuration, 1e-4f);
        }

        [Test]
        public void RandomAttacks_AvoidTheAreaOfActiveAttacks()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, minFreeShare: 1f,
                randomAttacks: new[] { TestSettings.Option<SpearRowAttack>() }));
            var longTiming = new AttackTiming(10f, 1f, 1f, 1f, 1f);
            for (int row = 0; row < 3; row++)
                _attacks.SpawnAttack(TestSettings.SpearRow(row, HorizontalDirection.LeftToRight, longTiming, _arena));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(4, _spawned.Count);
            Assert.AreEqual(3, ((SpearRowAttack)_spawned[3]).TargetRow);
        }

        [Test]
        public void RandomAttack_WithNoRoom_IsSkipped()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, minFreeShare: 1f,
                randomAttacks: new[] { TestSettings.Option<SpearRowAttack>() }));
            var longTiming = new AttackTiming(10f, 1f, 1f, 1f, 1f);
            for (int row = 0; row < 4; row++)
                _attacks.SpawnAttack(TestSettings.SpearRow(row, HorizontalDirection.LeftToRight, longTiming, _arena));
            _spawner.Start();

            Assert.DoesNotThrow(() => RunFor(StepLength));
            Assert.AreEqual(4, _spawned.Count);
        }

        [Test]
        public void Stop_SpawnsNothingMore()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 0.5f, endGap: 0.5f));
            _spawner.Start();
            RunFor(StepLength);
            Assume.That(_spawned.Count, Is.EqualTo(1));

            _spawner.Stop();
            RunFor(2f);

            Assert.AreEqual(1, _spawned.Count);
        }

        [Test]
        public void Start_BeginsAFreshSchedule()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 1f));
            _spawner.Start();
            RunFor(0.5f);
            _spawner.Stop();

            _spawner.Start();
            RunFor(0.9375f);

            Assert.AreEqual(0, _spawned.Count, "the initial delay counts again from the new start");
        }

        [Test]
        public void ARandomAttackNoFactoryBuilds_Throws()
        {
            var settings = TestSettings.Spawn(_arena, randomAttacks: new[] { new RandomAttackOption(typeof(string), TestSettings.Timing) });

            Assert.Throws<ArgumentException>(() => Build(settings));
        }

        [Test]
        public void ASequenceWithASpearThatHasNoDefinition_Throws()
        {
            var settings = TestSettings.Spawn(_arena, sequences: new[]
            {
                TestSettings.Sequence(_arena, (0f, new SpearRowSpec(0, HorizontalDirection.LeftToRight)))
            });

            Assert.Throws<ArgumentException>(() => Build(settings));
        }
    }
}

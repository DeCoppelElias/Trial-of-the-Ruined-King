using Domain.Models;
using Domain.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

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
        private List<float> _spawnTimes;
        private float _time;

        private void Build(SpawnSettings settings, int seed = 1)
        {
            _attacks = new AttackService();
            _spawned = new List<Attack>();
            _spawnTimes = new List<float>();
            _time = 0f;
            var random = new RandomSource(seed);
            _spawner = new AttackSpawner(settings, _attacks, _arena, random);
            _attacks.OnAttackAdded += _spawned.Add;
            _attacks.OnAttackAdded += _ => _spawnTimes.Add(_time);
        }

        // Steps the way RunFlow.Step does: existing attacks advance, then the spawner runs.
        private void RunFor(float seconds)
        {
            int steps = (int)Math.Round(seconds / StepLength);
            for (int i = 0; i < steps; i++)
            {
                _time += StepLength;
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
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, sequenceChance: 1f, sequences: new[] { sequence }));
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
            // Longer than the 2 s each hammer can still hurt, so the next sequence never waits.
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 2.5f, endGap: 2.5f,
                sequenceChance: 1f, sequences: new[] { sequence }));
            _spawner.Start();

            RunFor(6.4375f);
            Assert.AreEqual(3, _spawned.Count, "the whole sequence, and no new wave before the gap");

            RunFor(StepLength);
            Assert.AreEqual(4, _spawned.Count, "the next wave 2.5 s after the last attack");
        }

        [Test]
        public void AWave_KeepsTheDifficultyItStartedWith()
        {
            var sequence = TestSettings.Sequence(_arena, (0f, TestSettings.Hammer(0, 0)), (4f, TestSettings.Hammer(2, 3)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f,
                startMultiplier: 1f, endMultiplier: 0.5f, ramp: 2f, sequenceChance: 1f, sequences: new[] { sequence }));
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
                startMultiplier: 1f, endMultiplier: 0.5f, ramp: 0f, burstTop: 2, minOffset: 1f, maxOffset: 1f));
            _spawner.Start();

            RunFor(0.4375f);
            Assert.AreEqual(1, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count, "a 1 s offset at half timing is 0.5 s");
            Assert.AreEqual(1.25f, _spawned[0].Stages.TotalDuration, 1e-4f);
        }

        [Test]
        public void RandomAttacks_KeepTheFreeShareOfTheArena()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, minFreeShare: 0.25f,
                randomAttacks: new[] { TestSettings.SpearDef(_arena) }));
            AttackStages longStages = TestSettings.Stages(10f, 1f, 1f, 1f, 1f);
            for (int row = 0; row < 3; row++)
                _attacks.SpawnAttack(TestSettings.Spear(SpearDirection.LeftToRight, row, longStages, _arena));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(4, _spawned.Count);
            SpearPlacement placed = ((SpearAttack)_spawned[3]).Placement;
            Assert.IsTrue(placed.AlongRow && placed.Line < 3, "row 3 or a column would leave fewer than 3 tiles free");
        }

        [Test]
        public void RandomAttack_WithNoRoom_IsSkipped()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, minFreeShare: 0.25f,
                blockDuplicates: true, randomAttacks: new[] { TestSettings.SpearDef(_arena) }));
            AttackStages longStages = TestSettings.Stages(10f, 1f, 1f, 1f, 1f);
            for (int row = 0; row < 3; row++)
                _attacks.SpawnAttack(TestSettings.Spear(SpearDirection.LeftToRight, row, longStages, _arena));
            _spawner.Start();

            Assert.DoesNotThrow(() => RunFor(StepLength));
            Assert.AreEqual(3, _spawned.Count);
        }

        [Test]
        public void ARandomAttack_IsHeldAtTheTimingFloors()
        {
            // Warning time 0.1 s at timing 0.5.
            var quick = TestSettings.HammerDef(_arena, TestSettings.OneStrike(1f, 0.2f, 0f, 0.25f, 0.5f));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startMultiplier: 0.5f, endMultiplier: 0.5f,
                randomAttacks: new[] { quick }, minWarningTime: 0.2f));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(0.2f, _spawned[0].Stages.WarningTimes[0], 1e-5f);
        }

        private int SpawnedAt(float time) => _spawnTimes.Count(at => Math.Abs(at - time) < StepLength / 2f);

        [Test]
        public void Waves_FollowTheIntensityCycle_UpToItsHeavyIntensityPeak()
        {
            // A burst top of 4 all run. Offsets are 0, so waves are due every second: at 0
            // (light), 1 (first half), 2 and 3 (second half), 4 (the Intensity peak), 5 (a new
            // cycle). A wave due at 0 is recorded at the end of the first step, the others on time.
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 1f, endGap: 1f, burstTop: 4,
                cycleLength: 4f, topChance: 0.6f));
            _spawner.Start();

            RunFor(5f + StepLength);

            Assert.AreEqual(1, SpawnedAt(StepLength), "a cycle starts light");
            Assert.That(SpawnedAt(2f), Is.InRange(2, 4), "the second half is never light");
            Assert.That(SpawnedAt(3f), Is.InRange(2, 4), "the second half is never light");
            Assert.AreEqual(4, SpawnedAt(4f), "the Intensity peak takes the top");
            Assert.That(SpawnedAt(5f), Is.InRange(1, 3), "a new cycle's first half is never heavy");
        }

        [Test]
        public void ASequenceWave_PicksASequenceOfItsIntensity_UnlockedAtTheLevel()
        {
            var light = TestSettings.RatedSequence(_arena, Intensity.Light, 0f, (0f, TestSettings.Hammer(0, 3)));
            var locked = TestSettings.RatedSequence(_arena, Intensity.Heavy, 0.5f, (0f, TestSettings.Hammer(2, 3)));
            var open = TestSettings.RatedSequence(_arena, Intensity.Heavy, 0f, (0f, TestSettings.Hammer(0, 0)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, sequenceChance: 1f,
                sequences: new[] { light, locked, open }));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(new GridPosition(0, 0), ((HammerAttack)_spawned[0]).Middle);
        }

        [Test]
        public void ASequenceWave_WithNoSequenceThatFits_PlaysABurst()
        {
            var light = TestSettings.RatedSequence(_arena, Intensity.Light, 0f, (0f, TestSettings.Hammer(0, 3)));
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f, sequenceChance: 1f,
                randomAttacks: new[] { TestSettings.SpearDef(_arena) }, sequences: new[] { light }));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(1, _spawned.Count);
            Assert.IsInstanceOf<SpearAttack>(_spawned[0], "a random spear, since the only sequence is light");
        }

        private HammerAttack Leftover(AttackStages stages) =>
            new HammerAttack(new GridPosition(0, 0), HorizontalDirection.LeftToRight, stages, _arena);

        private SpawnSettings OneSequenceAt(float initialDelay) =>
            TestSettings.Spawn(_arena, initialDelay: initialDelay, startGap: 100f, endGap: 100f, sequenceChance: 1f,
                sequences: new[] { TestSettings.Sequence(_arena, (0f, TestSettings.Hammer(2, 3))) });

        [Test]
        public void ASequence_WaitsUntilNoActiveAttackCanHurt()
        {
            Build(OneSequenceAt(0f));
            // Its Impact ends 2 s in.
            _attacks.SpawnAttack(Leftover(TestSettings.Stages()));
            _spawner.Start();

            RunFor(1.9375f);
            Assert.AreEqual(1, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count);
            Assert.AreEqual(0f, _spawned[1].ElapsedTime, 1e-5f, "it spawns exactly as the Impact ends");
        }

        [Test]
        public void ASequence_WaitingForAnImpactThatEndsMidStep_SpawnsExactlyThen()
        {
            Build(OneSequenceAt(0f));
            // Its Impact ends 2.03 s in, inside the step from 2 to 2.0625.
            _attacks.SpawnAttack(Leftover(TestSettings.Stages(1f, 0.5f, 0.25f, 0.28f, 0.5f)));
            _spawner.Start();

            RunFor(2f);
            Assert.AreEqual(1, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count);
            Assert.AreEqual(0.0325f, _spawned[1].ElapsedTime, 1e-4f, "as old as the time since the Impact ended");
        }

        [Test]
        public void ASequence_DoesNotWaitForAnAttackInItsLastRecovery()
        {
            Build(OneSequenceAt(1.5f));
            // Its Impact ends 1 s in, then it recovers for 10 s.
            _attacks.SpawnAttack(Leftover(TestSettings.Stages(0.5f, 0.25f, 0f, 0.25f, 10f)));
            _spawner.Start();

            RunFor(1.4375f);
            Assert.AreEqual(1, _spawned.Count);

            RunFor(StepLength);
            Assert.AreEqual(2, _spawned.Count);
        }

        [Test]
        public void ARandomWave_DoesNotWait()
        {
            Build(TestSettings.Spawn(_arena, initialDelay: 0f, startGap: 100f, endGap: 100f));
            _attacks.SpawnAttack(Leftover(TestSettings.Stages()));
            _spawner.Start();

            RunFor(StepLength);

            Assert.AreEqual(2, _spawned.Count);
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
    }
}

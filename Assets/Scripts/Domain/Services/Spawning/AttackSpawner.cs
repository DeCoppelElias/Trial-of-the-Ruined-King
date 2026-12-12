using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Services
{
    // Spawns waves in game time. A wave is never cancelled, reads the difficulty and its
    // Intensity once when it is due, and every attack spawns at its exact scheduled moment.
    // Its step runs after the attacks advance. A sequence waits until no active attack can
    // hurt. See docs/adr/domain-spawning.md, docs/adr/difficulty-and-intensity.md and
    // docs/adr/fairness.md.
    public class AttackSpawner
    {
        // Absorbs float error so a spawn scheduled on a step boundary lands on that step, and
        // a sequence unlocks at exactly its unlock difficulty.
        private const float Tolerance = 1e-5f;

        private readonly SpawnSettings _settings;
        private readonly AttackService _attacks;
        private readonly IArena _arena;
        private readonly RandomSource _random;
        private readonly List<ScheduledSpawn> _wave = new List<ScheduledSpawn>();

        private int _next;
        private float _now;
        private float _nextWaveAt;
        private float _waveGap;
        private float _cycleStart;

        public bool IsRunning { get; private set; }

        public AttackSpawner(SpawnSettings settings, AttackService attacks, IArena arena, RandomSource random)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _attacks = attacks;
            _arena = arena ?? throw new ArgumentNullException(nameof(arena));
            _random = random;
        }

        public void Start()
        {
            IsRunning = true;
            _now = 0f;
            _nextWaveAt = _settings.InitialDelay;
            _cycleStart = 0f;
            _wave.Clear();
            _next = 0;
        }

        public void Stop()
        {
            IsRunning = false;
            _wave.Clear();
            _next = 0;
        }

        public void Step(float gameDelta)
        {
            if (!IsRunning) return;

            _now += gameDelta;
            while (true)
            {
                if (_next < _wave.Count)
                {
                    ScheduledSpawn due = _wave[_next];
                    if (due.At > _now + Tolerance) return;

                    _next++;
                    Spawn(due);
                    // The gap counts from the moment the wave's last attack was due.
                    if (_next == _wave.Count) _nextWaveAt = due.At + _waveGap;
                }
                else if (_nextWaveAt <= _now + Tolerance)
                {
                    StartWave(_nextWaveAt);
                }
                else
                {
                    return;
                }
            }
        }

        private void StartWave(float at)
        {
            float level = _settings.Difficulty.LevelAt(at);
            float multiplier = _settings.Difficulty.MultiplierAt(level);
            _waveGap = _settings.Difficulty.GapAt(level);
            _wave.Clear();
            _next = 0;

            float inCycle = at - _cycleStart;
            Intensity intensity = _settings.IntensityCycle.At(inCycle, _random);
            if (_settings.IntensityCycle.IsPeak(inCycle)) _cycleStart = at;

            AttackSequence sequence = PickSequence(intensity, level);
            if (sequence != null)
            {
                float quiet = TimeUntilQuiet();
                float start = quiet > 0f ? Math.Max(at, _now + quiet) : at;
                foreach (SequenceStep step in sequence.Steps)
                    _wave.Add(ScheduledSpawn.Authored(start + step.Delay * multiplier, step.Definition, step.Placement, multiplier));
            }
            else
            {
                int count = _settings.Bursts.SizeFor(intensity, level, _random);
                float time = at;
                for (int i = 0; i < count; i++)
                {
                    if (i > 0) time += _settings.Bursts.OffsetFor(intensity, _random) * multiplier;
                    _wave.Add(ScheduledSpawn.Random(time, multiplier));
                }
            }
        }

        private float TimeUntilQuiet()
        {
            float longest = 0f;
            foreach (Attack attack in _attacks.GetActiveAttacks())
                longest = Math.Max(longest, attack.TimeUntilHarmless);
            return longest;
        }

        // Null when the wave rolls a burst, or no sequence of its Intensity is unlocked yet.
        private AttackSequence PickSequence(Intensity intensity, float level)
        {
            if (_settings.Sequences.Count == 0 || !(_random.Value() < _settings.SequenceChance)) return null;

            var fitting = _settings.Sequences
                .Where(sequence => sequence.Intensity == intensity && sequence.UnlockDifficulty <= level + Tolerance)
                .ToList();
            return fitting.Count > 0 ? _random.Pick(fitting) : null;
        }

        private void Spawn(ScheduledSpawn due)
        {
            Attack attack = due.Definition != null
                ? due.Definition.Build(due.Placement, due.Multiplier, _settings.Fairness.Floors)
                : CreateRandomAttack(due.Multiplier);

            // No room left: the burst comes out smaller.
            if (attack == null) return;

            _attacks.SpawnAttack(attack, Math.Max(0f, _now - due.At));
        }

        private Attack CreateRandomAttack(float multiplier)
        {
            AttackDefinition definition = _random.Pick(_settings.RandomAttacks);
            FairnessSettings fairness = _settings.Fairness;
            var rule = new PlacementRule(_attacks.GetActiveAttacks(), _arena, fairness.MinFreeShare, fairness.BlockDuplicates);
            return definition.CreateRandomAttack(multiplier, fairness.Floors, rule, _random);
        }

        private readonly struct ScheduledSpawn
        {
            public readonly float At;
            public readonly AttackDefinition Definition;
            public readonly Placement Placement;
            public readonly float Multiplier;

            private ScheduledSpawn(float at, AttackDefinition definition, Placement placement, float multiplier)
            {
                At = at;
                Definition = definition;
                Placement = placement;
                Multiplier = multiplier;
            }

            public static ScheduledSpawn Authored(float at, AttackDefinition definition, Placement placement, float multiplier) =>
                new ScheduledSpawn(at, definition, placement, multiplier);

            // The attack and its place are rolled when it is due, against the attacks active then.
            public static ScheduledSpawn Random(float at, float multiplier) =>
                new ScheduledSpawn(at, null, null, multiplier);
        }
    }
}

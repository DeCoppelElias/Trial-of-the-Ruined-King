using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    // Spawns waves in game time. A wave is never cancelled, reads the difficulty once when
    // it starts, and every attack spawns at its exact scheduled moment. Its step runs after
    // the attacks advance. See docs/adr/domain-spawning.md.
    public class AttackSpawner
    {
        // Absorbs float error so a spawn scheduled on a step boundary lands on that step.
        private const float Tolerance = 1e-5f;

        private readonly SpawnSettings _settings;
        private readonly AttackService _attacks;
        private readonly AttackFactoryRegistry _factories;
        private readonly RandomSource _random;
        private readonly List<ScheduledSpawn> _wave = new List<ScheduledSpawn>();

        private int _next;
        private float _now;
        private float _nextWaveAt;
        private float _waveGap;

        public bool IsRunning { get; private set; }

        public AttackSpawner(SpawnSettings settings, AttackService attacks, AttackFactoryRegistry factories, RandomSource random)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _attacks = attacks;
            _factories = factories;
            _random = random;

            foreach (RandomAttackOption option in settings.RandomAttacks)
            {
                if (!factories.Knows(option.AttackType))
                    throw new ArgumentException($"No factory builds the random attack {option.AttackType.Name}");
            }

            foreach (AttackSequence sequence in settings.Sequences)
            {
                foreach (SequenceStep step in sequence.Steps)
                {
                    if (!factories.Knows(step.Spec))
                        throw new ArgumentException($"Sequence '{sequence.Name}' has a {step.Spec}, which no listed definition covers");
                }
            }
        }

        public void Start()
        {
            IsRunning = true;
            _now = 0f;
            _nextWaveAt = _settings.InitialDelay;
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

            if (ShouldPlaySequence())
            {
                AttackSequence sequence = _random.Pick(_settings.Sequences);
                foreach (SequenceStep step in sequence.Steps)
                    _wave.Add(ScheduledSpawn.Authored(at + step.Delay * multiplier, step.Spec, step.Timing.Multiply(multiplier)));
            }
            else
            {
                int count = _random.Range(_settings.MinBurst, _settings.MaxBurst + 1);
                float time = at;
                for (int i = 0; i < count; i++)
                {
                    if (i > 0) time += _random.Range(_settings.MinOffset, _settings.MaxOffset) * multiplier;
                    _wave.Add(ScheduledSpawn.Random(time, multiplier));
                }
            }
        }

        private bool ShouldPlaySequence()
        {
            return _settings.Sequences.Count > 0 && _random.Value() > _settings.RandomAttackWeight;
        }

        private void Spawn(ScheduledSpawn due)
        {
            Attack attack = due.Spec != null
                ? _factories.CreateSpecificAttack(due.Spec, due.Timing)
                : CreateRandomAttack(due.Multiplier);

            // No room left: the burst comes out smaller.
            if (attack == null) return;

            _attacks.SpawnAttack(attack, Math.Max(0f, _now - due.At));
        }

        private Attack CreateRandomAttack(float multiplier)
        {
            RandomAttackOption option = _random.Pick(_settings.RandomAttacks);
            var placement = new PlacementRule(_attacks.GetActiveAttacks(), _settings.MinFreeShare);
            return _factories.CreateRandomAttack(option, multiplier, placement);
        }

        private readonly struct ScheduledSpawn
        {
            public readonly float At;
            public readonly AttackSpec Spec;
            public readonly AttackTiming Timing;
            public readonly float Multiplier;

            private ScheduledSpawn(float at, AttackSpec spec, AttackTiming timing, float multiplier)
            {
                At = at;
                Spec = spec;
                Timing = timing;
                Multiplier = multiplier;
            }

            public static ScheduledSpawn Authored(float at, AttackSpec spec, AttackTiming timing) =>
                new ScheduledSpawn(at, spec, timing, 1f);

            // The attack and its place are rolled when it is due, against the attacks active then.
            public static ScheduledSpawn Random(float at, float multiplier) =>
                new ScheduledSpawn(at, null, null, multiplier);
        }
    }
}

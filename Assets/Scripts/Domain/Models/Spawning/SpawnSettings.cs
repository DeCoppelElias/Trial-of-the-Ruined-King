using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // Every wave setting of a run. Building it checks every timing at both ends of the
    // difficulty curve and throws on a broken one. See docs/adr/domain-spawning.md.
    public sealed class SpawnSettings
    {
        public float InitialDelay { get; }
        public DifficultyCurve Difficulty { get; }
        public int MinBurst { get; }
        public int MaxBurst { get; }
        public float MinOffset { get; }
        public float MaxOffset { get; }
        public float MinFreeShare { get; }
        // A wave is a sequence when a roll lands above this, and sequences exist.
        public float RandomAttackWeight { get; }
        public IReadOnlyList<RandomAttackOption> RandomAttacks { get; }
        public IReadOnlyList<AttackSequence> Sequences { get; }

        public SpawnSettings(float initialDelay, DifficultyCurve difficulty, int minBurst, int maxBurst,
            float minOffset, float maxOffset, float minFreeShare, float randomAttackWeight,
            IEnumerable<RandomAttackOption> randomAttacks, IEnumerable<AttackSequence> sequences)
        {
            Difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
            if (float.IsNaN(initialDelay) || initialDelay < 0f)
                throw new ArgumentException("The initial delay cannot be negative");
            if (minBurst < 1 || maxBurst < minBurst)
                throw new ArgumentException($"A burst needs 1 or more attacks and a maximum of at least {minBurst}");
            if (!(minOffset >= 0f) || !(maxOffset >= minOffset))
                throw new ArgumentException("Burst offsets cannot be negative, and the maximum is at least the minimum");
            if (!(minFreeShare >= 0f && minFreeShare <= 1f))
                throw new ArgumentException("The free share is between 0 and 1");
            if (!(randomAttackWeight >= 0f && randomAttackWeight <= 1f))
                throw new ArgumentException("The random attack weight is between 0 and 1");

            RandomAttacks = randomAttacks?.ToList() ?? new List<RandomAttackOption>();
            Sequences = sequences?.ToList() ?? new List<AttackSequence>();
            if (RandomAttacks.Count == 0) throw new ArgumentException("A run needs at least one random attack");
            if (RandomAttacks.Any(option => option == null)) throw new ArgumentException("A random attack slot is empty");
            if (Sequences.Any(sequence => sequence == null)) throw new ArgumentException("A sequence slot is empty");

            InitialDelay = initialDelay;
            MinBurst = minBurst;
            MaxBurst = maxBurst;
            MinOffset = minOffset;
            MaxOffset = maxOffset;
            MinFreeShare = minFreeShare;
            RandomAttackWeight = randomAttackWeight;

            CheckTimings();
        }

        private void CheckTimings()
        {
            foreach (float multiplier in new[] { Difficulty.StartMultiplier, Difficulty.EndMultiplier })
            {
                foreach (RandomAttackOption option in RandomAttacks)
                    Check(option.Timing, multiplier, $"Random attack {option.AttackType.Name}");

                foreach (AttackSequence sequence in Sequences)
                    for (int i = 0; i < sequence.Steps.Count; i++)
                        Check(sequence.Steps[i].Timing, multiplier, $"Sequence '{sequence.Name}' step {i}");
            }
        }

        private static void Check(AttackTiming timing, float multiplier, string what)
        {
            try
            {
                timing.Multiply(multiplier).ToStages();
            }
            catch (ArgumentException e)
            {
                throw new ArgumentException($"{what} at timing multiplier {multiplier}: {e.Message}", e);
            }
        }
    }
}

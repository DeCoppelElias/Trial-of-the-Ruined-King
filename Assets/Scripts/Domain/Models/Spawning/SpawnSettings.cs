using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // Every wave setting of a run. Building it checks every timing at both ends of the
    // difficulty curve and throws on a broken one. See docs/adr/attacks.md.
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
        public IReadOnlyList<AttackDefinition> RandomAttacks { get; }
        public IReadOnlyList<AttackSequence> Sequences { get; }

        public SpawnSettings(float initialDelay, DifficultyCurve difficulty, int minBurst, int maxBurst,
            float minOffset, float maxOffset, float minFreeShare, float randomAttackWeight,
            IEnumerable<AttackDefinition> randomAttacks, IEnumerable<AttackSequence> sequences)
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

            RandomAttacks = randomAttacks?.ToList() ?? new List<AttackDefinition>();
            Sequences = sequences?.ToList() ?? new List<AttackSequence>();
            if (RandomAttacks.Count == 0) throw new ArgumentException("A run needs at least one random attack");
            if (RandomAttacks.Any(definition => definition == null)) throw new ArgumentException("A random attack slot is empty");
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

        // Every random attack's stages, and every sequence step built as it will be, at both
        // ends of the curve. See docs/adr/attacks.md.
        private void CheckTimings()
        {
            foreach (float multiplier in new[] { Difficulty.StartMultiplier, Difficulty.EndMultiplier })
            {
                foreach (AttackDefinition definition in RandomAttacks)
                {
                    try
                    {
                        definition.StagesAt(multiplier);
                    }
                    catch (ArgumentException e)
                    {
                        throw new ArgumentException($"{definition.Name} at timing multiplier {multiplier}: {e.Message}", e);
                    }
                }

                foreach (AttackSequence sequence in Sequences)
                {
                    foreach (SequenceStep step in sequence.Steps)
                    {
                        try
                        {
                            step.Definition.Build(step.Placement, multiplier);
                        }
                        catch (ArgumentException e)
                        {
                            throw new ArgumentException(
                                $"Sequence '{sequence.Name}' step at {step.Delay} s ({step.Placement}) at timing multiplier {multiplier}: {e.Message}", e);
                        }
                    }
                }
            }
        }
    }
}

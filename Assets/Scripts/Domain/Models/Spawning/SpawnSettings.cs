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
        public IntensityCycle IntensityCycle { get; }
        public BurstSettings Bursts { get; }
        public FairnessSettings Fairness { get; }
        // The chance that a wave looks for a sequence before it plays a burst.
        public float SequenceChance { get; }
        public IReadOnlyList<AttackDefinition> RandomAttacks { get; }
        public IReadOnlyList<AttackSequence> Sequences { get; }

        public SpawnSettings(float initialDelay, DifficultyCurve difficulty, IntensityCycle intensityCycle, BurstSettings bursts,
            FairnessSettings fairness, float sequenceChance,
            IEnumerable<AttackDefinition> randomAttacks, IEnumerable<AttackSequence> sequences)
        {
            Difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
            IntensityCycle = intensityCycle ?? throw new ArgumentNullException(nameof(intensityCycle));
            Bursts = bursts ?? throw new ArgumentNullException(nameof(bursts));
            Fairness = fairness ?? throw new ArgumentNullException(nameof(fairness));
            if (float.IsNaN(initialDelay) || initialDelay < 0f)
                throw new ArgumentException("The initial delay cannot be negative");
            if (!(sequenceChance >= 0f && sequenceChance <= 1f))
                throw new ArgumentException("The sequence chance is between 0 and 1");

            RandomAttacks = randomAttacks?.ToList() ?? new List<AttackDefinition>();
            Sequences = sequences?.ToList() ?? new List<AttackSequence>();
            if (RandomAttacks.Count == 0) throw new ArgumentException("A run needs at least one random attack");
            if (RandomAttacks.Any(definition => definition == null)) throw new ArgumentException("A random attack slot is empty");
            if (Sequences.Any(sequence => sequence == null)) throw new ArgumentException("A sequence slot is empty");

            InitialDelay = initialDelay;
            SequenceChance = sequenceChance;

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
                        definition.StagesAt(multiplier, Fairness.Floors);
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
                            step.Definition.Build(step.Placement, multiplier, Fairness.Floors);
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

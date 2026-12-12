using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public sealed class SequenceStep
    {
        public float Delay { get; }
        public AttackDefinition Definition { get; }
        public Placement Placement { get; }

        public SequenceStep(float delay, AttackDefinition definition, Placement placement)
        {
            Delay = delay;
            Definition = definition;
            // A copy, so the asset it came from cannot change it after it was checked.
            Placement = placement?.Copy();
        }
    }

    // A hand-authored wave. A broken one throws when built, so a bad asset fails
    // loudly. See docs/adr/attacks.md.
    public sealed class AttackSequence
    {
        public string Name { get; }
        public Intensity Intensity { get; }

        // The difficulty from which the sequence can appear.
        public float UnlockDifficulty { get; }

        public IReadOnlyList<SequenceStep> Steps { get; }

        public AttackSequence(string name, Intensity intensity, float unlockDifficulty, IEnumerable<SequenceStep> steps)
        {
            Name = name;
            if (!(unlockDifficulty >= 0f && unlockDifficulty <= 1f))
                throw new ArgumentException($"Sequence '{name}' has an unlock difficulty outside 0 to 1");
            Intensity = intensity;
            UnlockDifficulty = unlockDifficulty;
            if (steps == null) throw new ArgumentException($"Sequence '{name}' has no steps");

            var authored = steps.ToList();
            if (authored.Count == 0) throw new ArgumentException($"Sequence '{name}' has no steps");

            // Checked in authored order, so an error names the step as the author numbered it.
            for (int i = 0; i < authored.Count; i++)
            {
                SequenceStep step = authored[i];
                if (step == null)
                    throw new ArgumentException($"Sequence '{name}' step {i} is empty");
                if (float.IsNaN(step.Delay) || step.Delay < 0f)
                    throw new ArgumentException($"Sequence '{name}' step {i} has a negative delay");
                if (step.Definition == null)
                    throw new ArgumentException($"Sequence '{name}' step {i} has no attack");

                try
                {
                    step.Definition.CheckPlacement(step.Placement);
                }
                catch (ArgumentException e)
                {
                    throw new ArgumentException($"Sequence '{name}' step {i}: {e.Message}", e);
                }
            }

            // OrderBy is stable, so steps with the same delay keep their authored order.
            Steps = authored.OrderBy(step => step.Delay).ToList();
        }
    }
}

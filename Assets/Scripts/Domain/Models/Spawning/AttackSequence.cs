using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public sealed class SequenceStep
    {
        public float Delay { get; }
        public AttackSpec Spec { get; }
        public AttackTiming Timing { get; }

        public SequenceStep(float delay, AttackSpec spec, AttackTiming timing)
        {
            Delay = delay;
            Spec = spec ?? throw new ArgumentNullException(nameof(spec));
            // A copy, so the asset it came from cannot change it after it was checked.
            Timing = RandomAttackOption.Copy(timing ?? throw new ArgumentNullException(nameof(timing)));
        }
    }

    // A hand-authored wave. A broken one throws when built, so a bad asset fails
    // loudly. See docs/adr/domain-spawning.md.
    public sealed class AttackSequence
    {
        public string Name { get; }
        public IReadOnlyList<SequenceStep> Steps { get; }

        public AttackSequence(string name, IEnumerable<SequenceStep> steps, IArena arena)
        {
            Name = name;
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
                if (!step.Spec.FitsIn(arena))
                    throw new ArgumentException($"Sequence '{name}' step {i} ({step.Spec}) is outside the arena");
            }

            // OrderBy is stable, so steps with the same delay keep their authored order.
            Steps = authored.OrderBy(step => step.Delay).ToList();
        }
    }
}

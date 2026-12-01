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
            Timing = timing ?? throw new ArgumentNullException(nameof(timing));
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

            // OrderBy is stable, so steps with the same delay keep their authored order.
            var ordered = steps.OrderBy(step => step?.Delay ?? 0f).ToList();
            if (ordered.Count == 0) throw new ArgumentException($"Sequence '{name}' has no steps");

            for (int i = 0; i < ordered.Count; i++)
            {
                SequenceStep step = ordered[i];
                if (step == null)
                    throw new ArgumentException($"Sequence '{name}' step {i} is empty");
                if (float.IsNaN(step.Delay) || step.Delay < 0f)
                    throw new ArgumentException($"Sequence '{name}' step {i} has a negative delay");
                if (!step.Spec.FitsIn(arena))
                    throw new ArgumentException($"Sequence '{name}' step {i} ({step.Spec}) is outside the arena");
            }

            Steps = ordered;
        }
    }
}

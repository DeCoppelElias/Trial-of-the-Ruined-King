using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // Every read time and warning time under its floor, measured from stage lengths at
    // the fastest timing a run reaches. See docs/adr/fairness.md.
    public static class TimingFloors
    {
        private const float Tolerance = 1e-5f;

        public static IReadOnlyList<string> Breaks(SpawnSettings settings)
        {
            float multiplier = Math.Min(settings.Difficulty.StartMultiplier, settings.Difficulty.EndMultiplier);
            IEnumerable<AttackDefinition> definitions = settings.RandomAttacks
                .Concat(settings.Sequences.SelectMany(sequence => sequence.Steps).Select(step => step.Definition))
                .Distinct();

            return definitions.SelectMany(definition => Breaks(definition, multiplier, settings.Fairness)).ToList();
        }

        public static IEnumerable<string> Breaks(AttackDefinition definition, float multiplier, FairnessSettings fairness)
        {
            AttackStages stages = definition.StagesAt(multiplier);

            float read = stages.TimeUntilFirst(AttackStage.Impact);
            if (read < fairness.MinReadTime - Tolerance)
                yield return FormattableString.Invariant($"{definition.Name}: read time {read:0.###} s at timing {multiplier} is under {fairness.MinReadTime} s");

            for (int i = 0; i < stages.WarningTimes.Count; i++)
            {
                float warning = stages.WarningTimes[i];
                if (warning < fairness.MinWarningTime - Tolerance)
                    yield return FormattableString.Invariant($"{definition.Name}: warning time before Impact {i + 1} is {warning:0.###} s at timing {multiplier}, under {fairness.MinWarningTime} s");
            }
        }
    }
}

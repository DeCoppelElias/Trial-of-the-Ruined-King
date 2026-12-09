using System;
using System.Collections.Generic;

namespace Domain.Models
{
    // An attack's own list of attack stages, checked against the rules in
    // docs/adr/attacks.md when it is built.
    public sealed class AttackStages
    {
        private const float Tolerance = 1e-5f;

        private readonly TimedStage[] _stages;
        private readonly int[] _impactIndices;

        public static float StepLength => 1f / ClockSettings.Default.StepsPerSecond;

        public int Count => _stages.Length;
        public TimedStage this[int index] => _stages[index];
        public float TotalDuration { get; }

        // The stage index of the last Impact, or -1 when there is none.
        public int LastImpactIndex { get; } = -1;

        // The time from the start of the attack to the end of its last Impact.
        public float EndOfLastImpact { get; }

        // The Warning and Commit time since the last Impact or Recovery, before each Impact, in Impact order. See docs/adr/fairness.md.
        public IReadOnlyList<float> WarningTimes { get; }

        public AttackStages(IReadOnlyList<TimedStage> stages)
            : this(stages, StepLength)
        {
        }

        public AttackStages(IReadOnlyList<TimedStage> stages, float stepLength)
        {
            if (stages == null || stages.Count == 0)
                throw new ArgumentException("An attack needs at least one stage");

            _stages = new TimedStage[stages.Count];
            bool warned = false;
            int impacts = 0;
            var warningTimes = new List<float>();
            float warningTime = 0f;

            for (int i = 0; i < stages.Count; i++)
            {
                TimedStage stage = stages[i];
                _stages[i] = stage;

                if (stage.Stage == AttackStage.None || stage.Stage == AttackStage.Complete)
                    throw new ArgumentException($"Stage {i} is {stage.Stage}, which is not an attack stage");
                if (float.IsNaN(stage.Duration) || float.IsInfinity(stage.Duration) || stage.Duration < 0f)
                    throw new ArgumentException($"Stage {i} ({stage.Stage}) has a length that is negative or not a number");
                if (i == 0 && stage.Stage != AttackStage.Telegraph)
                    throw new ArgumentException("The first stage must be a Telegraph");
                if (i > 0 && stage.Stage == AttackStage.Telegraph)
                    throw new ArgumentException($"Stage {i} is a second Telegraph");

                if (stage.Stage == AttackStage.Warning) warned = true;
                if (stage.Stage == AttackStage.Recovery)
                {
                    warned = false;
                    warningTime = 0f;
                }
                if (stage.Stage == AttackStage.Warning || stage.Stage == AttackStage.Commit)
                    warningTime += stage.Duration;
                if (stage.Stage == AttackStage.Impact)
                {
                    if (!warned)
                        throw new ArgumentException($"The Impact at stage {i} has no Warning before it");
                    if (stage.Duration < stepLength - Tolerance)
                        throw new ArgumentException($"The Impact at stage {i} is shorter than one step");
                    impacts++;
                    warningTimes.Add(warningTime);
                    warningTime = 0f;
                    LastImpactIndex = i;
                    EndOfLastImpact = TotalDuration + stage.Duration;
                }

                TotalDuration += stage.Duration;
            }

            if (_stages[_stages.Length - 1].Stage != AttackStage.Recovery)
                throw new ArgumentException("The last stage must be a Recovery");

            _impactIndices = BuildImpactIndices(impacts);
            WarningTimes = warningTimes.AsReadOnly();
        }

        // Telegraph, Warning and Commit belong to the Impact after them, Recovery to the one before.
        private int[] BuildImpactIndices(int impacts)
        {
            var indices = new int[_stages.Length];
            int last = Math.Max(impacts - 1, 0);
            int seen = 0;

            for (int i = 0; i < _stages.Length; i++)
            {
                switch (_stages[i].Stage)
                {
                    case AttackStage.Impact:
                        indices[i] = seen++;
                        break;
                    case AttackStage.Recovery:
                        indices[i] = Math.Max(seen - 1, 0);
                        break;
                    default:
                        indices[i] = Math.Min(seen, last);
                        break;
                }
            }

            return indices;
        }

        public int ImpactIndexAt(int stageIndex)
        {
            return _impactIndices[stageIndex];
        }

        // The time from the start of the attack to the first stage of this kind,
        // or the whole attack when it has none.
        public float TimeUntilFirst(AttackStage stage)
        {
            float time = 0f;
            foreach (TimedStage timed in _stages)
            {
                if (timed.Stage == stage) return time;
                time += timed.Duration;
            }
            return time;
        }
    }
}

using System;
using System.Collections.Generic;

namespace Domain.Models
{
    // The read time and warning time every attack keeps, held by lengthening its stages
    // after the timing multiplier scaled them. See docs/adr/fairness.md.
    public sealed class TimingFloors
    {
        // Absorbs float error so a time that adds up to its floor is not lengthened.
        private const float Tolerance = 1e-5f;

        public static TimingFloors None { get; } = new TimingFloors(0f, 0f);

        // Game time from an attack spawning to its first Impact.
        public float ReadTime { get; }

        // Game time of Warning and Commit since the last Impact or Recovery, before each Impact.
        public float WarningTime { get; }

        public TimingFloors(float readTime, float warningTime)
        {
            if (!(readTime >= 0f) || float.IsInfinity(readTime))
                throw new ArgumentException("The read time floor must be a number of at least 0");
            if (!(warningTime >= 0f) || float.IsInfinity(warningTime))
                throw new ArgumentException("The warning time floor must be a number of at least 0");

            ReadTime = readTime;
            WarningTime = warningTime;
        }

        // A copy of the stages with every warning time, then the read time, raised to its
        // floor. A warning time grows in the last Warning before its Impact, or the last
        // Commit when there is none, and the read time in the Telegraph. Throws when an
        // Impact under the warning floor has neither.
        public TimedStage[] Hold(IReadOnlyList<TimedStage> stages)
        {
            var held = new TimedStage[stages.Count];
            for (int i = 0; i < held.Length; i++) held[i] = stages[i];

            float warning = 0f;
            int lastWarning = -1;
            int lastCommit = -1;
            int firstImpact = -1;
            for (int i = 0; i < held.Length; i++)
            {
                switch (held[i].Stage)
                {
                    case AttackStage.Warning:
                        warning += held[i].Duration;
                        lastWarning = i;
                        break;
                    case AttackStage.Commit:
                        warning += held[i].Duration;
                        lastCommit = i;
                        break;
                    case AttackStage.Recovery:
                        warning = 0f;
                        lastWarning = lastCommit = -1;
                        break;
                    case AttackStage.Impact:
                        if (firstImpact < 0) firstImpact = i;
                        if (warning < WarningTime - Tolerance)
                        {
                            int grow = lastWarning >= 0 ? lastWarning : lastCommit;
                            if (grow < 0)
                                throw new ArgumentException(
                                    $"The Impact at stage {i} has no Warning or Commit to hold at the warning time floor");
                            held[grow].Duration += WarningTime - warning;
                        }
                        warning = 0f;
                        lastWarning = lastCommit = -1;
                        break;
                }
            }

            if (firstImpact < 0 || held[0].Stage != AttackStage.Telegraph) return held;

            float read = 0f;
            for (int i = 0; i < firstImpact; i++) read += held[i].Duration;
            if (read < ReadTime - Tolerance) held[0].Duration += ReadTime - read;
            return held;
        }
    }
}

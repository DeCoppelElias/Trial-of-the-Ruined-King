using System;

namespace Domain.Models
{
    // The fairness rules a run enforces. See docs/adr/fairness.md.
    public sealed class FairnessSettings
    {
        // The share of the arena's floor tiles a random attack leaves outside every attack that can still hurt.
        public float MinFreeShare { get; }

        // Whether a random attack may cover exactly the tiles of an attack that can still hurt.
        public bool BlockDuplicates { get; }

        // Game time from an attack spawning to its first Impact, at the fastest timing.
        public float MinReadTime { get; }

        // Game time of Warning and Commit before each Impact, at the fastest timing.
        public float MinWarningTime { get; }

        public static FairnessSettings None => new FairnessSettings(0f, false, 0f, 0f);

        public FairnessSettings(float minFreeShare, bool blockDuplicates, float minReadTime, float minWarningTime)
        {
            if (!(minFreeShare >= 0f && minFreeShare <= 1f))
                throw new ArgumentException("The free share is between 0 and 1");
            if (!(minReadTime >= 0f) || float.IsInfinity(minReadTime))
                throw new ArgumentException("The read time floor must be a number of at least 0");
            if (!(minWarningTime >= 0f) || float.IsInfinity(minWarningTime))
                throw new ArgumentException("The warning time floor must be a number of at least 0");

            MinFreeShare = minFreeShare;
            BlockDuplicates = blockDuplicates;
            MinReadTime = minReadTime;
            MinWarningTime = minWarningTime;
        }
    }
}

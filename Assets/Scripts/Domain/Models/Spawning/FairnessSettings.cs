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

        // The read time and warning time every attack is held at.
        public TimingFloors Floors { get; }

        public FairnessSettings(float minFreeShare, bool blockDuplicates, float minReadTime, float minWarningTime)
        {
            if (!(minFreeShare >= 0f && minFreeShare <= 1f))
                throw new ArgumentException("The free share is between 0 and 1");

            MinFreeShare = minFreeShare;
            BlockDuplicates = blockDuplicates;
            Floors = new TimingFloors(minReadTime, minWarningTime);
        }
    }
}

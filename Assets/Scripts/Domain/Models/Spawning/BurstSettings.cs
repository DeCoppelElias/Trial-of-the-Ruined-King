using System;

namespace Domain.Models
{
    // How many random attacks a burst has, and how far apart, from its Intensity and the
    // difficulty. See docs/adr/difficulty-and-intensity.md.
    public sealed class BurstSettings
    {
        // The largest burst at difficulty 0 and at difficulty 1.
        public int StartTop { get; }
        public int EndTop { get; }

        // Game seconds between two attacks of a burst, before the timing multiplier.
        public float MinOffset { get; }
        public float MaxOffset { get; }

        // The share of the offset range, from its short end, that a heavy burst uses.
        public float HeavyOffsetShare { get; }

        public BurstSettings(int startTop, int endTop, float minOffset, float maxOffset, float heavyOffsetShare)
        {
            if (startTop < 1 || endTop < 1)
                throw new ArgumentException("The largest burst has at least 1 attack");
            if (!(minOffset >= 0f) || !(maxOffset >= minOffset) || float.IsInfinity(maxOffset))
                throw new ArgumentException("Burst offsets cannot be negative, and the maximum is at least the minimum");
            if (!(heavyOffsetShare >= 0f && heavyOffsetShare <= 1f))
                throw new ArgumentException("The heavy offset share is between 0 and 1");

            StartTop = startTop;
            EndTop = endTop;
            MinOffset = minOffset;
            MaxOffset = maxOffset;
            HeavyOffsetShare = heavyOffsetShare;
        }

        public int TopAt(float level) =>
            (int)Math.Round(StartTop + (EndTop - StartTop) * level, MidpointRounding.AwayFromZero);

        public int SizeFor(Intensity intensity, float level, RandomSource random)
        {
            int top = TopAt(level);
            switch (intensity)
            {
                case Intensity.Light:
                    return 1;
                case Intensity.Heavy:
                    return top;
                default:
                    int middle = (1 + top) / 2;
                    return (1 + top) % 2 == 0 ? middle : random.Range(middle, middle + 2);
            }
        }

        public float OffsetFor(Intensity intensity, RandomSource random)
        {
            float max = intensity == Intensity.Heavy ? MinOffset + (MaxOffset - MinOffset) * HeavyOffsetShare : MaxOffset;
            return random.Range(MinOffset, max);
        }
    }
}

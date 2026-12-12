using System;

namespace Domain.Models
{
    // Which Intensity a wave rolls, from the game time since its Intensity cycle started.
    // See docs/adr/difficulty-and-intensity.md.
    public sealed class IntensityCycle
    {
        // Game seconds from a cycle's start to its Intensity peak.
        public float Length { get; }

        // The chance of the heavier Intensity at the end of each half.
        public float TopChance { get; }

        public IntensityCycle(float length, float topChance)
        {
            if (!(length >= 0f) || float.IsInfinity(length))
                throw new ArgumentException("The Intensity cycle's length must be a number of at least 0");
            if (!(topChance >= 0f && topChance <= 1f))
                throw new ArgumentException("The Intensity cycle's top chance is between 0 and 1");

            Length = length;
            TopChance = topChance;
        }

        public bool IsPeak(float timeInCycle) => timeInCycle >= Length;

        // Rolls once whatever the result, so a run's rolls keep their order.
        public Intensity At(float timeInCycle, RandomSource random)
        {
            float roll = random.Value();
            if (IsPeak(timeInCycle)) return Intensity.Heavy;

            float half = Length / 2f;
            if (timeInCycle < half)
                return roll < TopChance * (timeInCycle / half) ? Intensity.Medium : Intensity.Light;
            return roll < TopChance * ((timeInCycle - half) / half) ? Intensity.Heavy : Intensity.Medium;
        }
    }
}

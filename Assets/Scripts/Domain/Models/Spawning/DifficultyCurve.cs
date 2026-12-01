using System;

namespace Domain.Models
{
    // How hard the run is: a level from 0 to 1 over the game time since the intro ended,
    // and the wave gap and attack timing multiplier at a level. See docs/adr/domain-spawning.md.
    public sealed class DifficultyCurve
    {
        public float RampDuration { get; }
        public float StartGap { get; }
        public float EndGap { get; }
        public float StartMultiplier { get; }
        public float EndMultiplier { get; }

        public DifficultyCurve(float rampDuration, float startGap, float endGap, float startMultiplier, float endMultiplier)
        {
            // A gap shorter than a step could round away against the run's elapsed time and
            // start waves forever within one step.
            float step = 1f / ClockSettings.Default.StepsPerSecond;
            if (!(startGap >= step) || !(endGap >= step))
                throw new ArgumentException($"The time between waves must be at least one step ({step} s)");
            if (!(startMultiplier > 0f) || !(endMultiplier > 0f))
                throw new ArgumentException("The attack timing multiplier must be above 0");
            if (float.IsNaN(rampDuration) || rampDuration < 0f)
                throw new ArgumentException("The difficulty ramp cannot be negative");

            RampDuration = rampDuration;
            StartGap = startGap;
            EndGap = endGap;
            StartMultiplier = startMultiplier;
            EndMultiplier = endMultiplier;
        }

        public float LevelAt(float elapsed)
        {
            if (RampDuration <= 0f) return 1f;
            return Math.Clamp(elapsed / RampDuration, 0f, 1f);
        }

        public float GapAt(float level) => StartGap + (EndGap - StartGap) * level;
        public float MultiplierAt(float level) => StartMultiplier + (EndMultiplier - StartMultiplier) * level;
    }
}

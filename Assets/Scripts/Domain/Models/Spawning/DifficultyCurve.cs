using System;

namespace Domain.Models
{
    // How hard the run is: a level from 0 to 1 over the game time since the intro ended,
    // held at 0, then eased out to its top, and the wave gap and attack timing multiplier
    // at a level. See docs/adr/difficulty-and-intensity.md.
    public sealed class DifficultyCurve
    {
        public float HoldDuration { get; }
        public float TopAt { get; }
        public float StartGap { get; }
        public float EndGap { get; }
        public float StartMultiplier { get; }
        public float EndMultiplier { get; }

        public DifficultyCurve(float holdDuration, float topAt, float startGap, float endGap, float startMultiplier, float endMultiplier)
        {
            // A gap shorter than a step could round away against the run's elapsed time and
            // start waves forever within one step.
            float step = 1f / ClockSettings.Default.StepsPerSecond;
            if (!(startGap >= step) || !(endGap >= step))
                throw new ArgumentException($"The time between waves must be at least one step ({step} s)");
            if (!(startMultiplier > 0f) || !(endMultiplier > 0f))
                throw new ArgumentException("The attack timing multiplier must be above 0");
            if (!(holdDuration >= 0f) || float.IsInfinity(holdDuration))
                throw new ArgumentException("The difficulty hold must be a number of at least 0");
            if (!(topAt >= holdDuration) || float.IsInfinity(topAt))
                throw new ArgumentException("The difficulty reaches its top no earlier than its hold ends");

            HoldDuration = holdDuration;
            TopAt = topAt;
            StartGap = startGap;
            EndGap = endGap;
            StartMultiplier = startMultiplier;
            EndMultiplier = endMultiplier;
        }

        public float LevelAt(float elapsed)
        {
            if (TopAt <= HoldDuration) return elapsed >= TopAt ? 1f : 0f;

            float progress = Math.Clamp((elapsed - HoldDuration) / (TopAt - HoldDuration), 0f, 1f);
            float left = 1f - progress;
            return 1f - left * left;
        }

        public float GapAt(float level) => StartGap + (EndGap - StartGap) * level;
        public float MultiplierAt(float level) => StartMultiplier + (EndMultiplier - StartMultiplier) * level;
    }
}

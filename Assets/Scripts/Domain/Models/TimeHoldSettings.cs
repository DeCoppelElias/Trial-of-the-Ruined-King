using System;

namespace Domain.Models
{
    // The lengths of the holds the domain asks the clock for, in real seconds.
    // See docs/adr/game-clock.md.
    public sealed class TimeHoldSettings
    {
        // How long the run pauses on a hit that does not kill.
        public float HitStop { get; }

        // How long game time takes to slow to a stop after the killing hit.
        public float DeathRamp { get; }

        public TimeHoldSettings(float hitStop, float deathRamp)
        {
            if (!(hitStop >= 0f)) throw new ArgumentException("The hit stop cannot be negative");
            if (!(deathRamp >= 0f)) throw new ArgumentException("The death ramp cannot be negative");

            HitStop = hitStop;
            DeathRamp = deathRamp;
        }
    }
}

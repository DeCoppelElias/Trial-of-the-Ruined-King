using System;

namespace Domain.Models
{
    // How moves are timed. See docs/adr/movement.md.
    public sealed class MoveSettings
    {
        // Game time after a move before the next one.
        public float Cooldown { get; }

        // Real time a buffered press waits at most before it is dropped.
        public float BufferMaxAge { get; }

        public MoveSettings(float cooldown, float bufferMaxAge)
        {
            if (!(cooldown >= 0f)) throw new ArgumentException("The move cooldown cannot be negative");
            if (!(bufferMaxAge >= 0f)) throw new ArgumentException("The move buffer age cannot be negative");

            Cooldown = cooldown;
            BufferMaxAge = bufferMaxAge;
        }
    }
}

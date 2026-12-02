using System;

namespace Domain.Models
{
    // A spear a burst can pick, with the flight its definition holds.
    public sealed class SpearAttackOption : RandomAttackOption
    {
        public SpearFlight Flight { get; }

        public SpearAttackOption(Type attackType, AttackTiming timing, SpearFlight flight) : base(attackType, timing)
        {
            if (flight == null) throw new ArgumentNullException(nameof(flight));

            // A copy, so the asset it came from cannot change it. Building it checks it.
            Flight = new SpearFlight(flight.Length, flight.DistanceBeforeArena, flight.DistanceAfterArena);
        }
    }
}

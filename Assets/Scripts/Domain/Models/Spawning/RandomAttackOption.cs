using System;

namespace Domain.Models
{
    // An attack a burst can pick: the attack's type, which picks the factory, and its timing.
    public sealed class RandomAttackOption
    {
        public Type AttackType { get; }
        public AttackTiming Timing { get; }

        public RandomAttackOption(Type attackType, AttackTiming timing)
        {
            AttackType = attackType ?? throw new ArgumentNullException(nameof(attackType));
            Timing = timing ?? throw new ArgumentNullException(nameof(timing));
        }
    }
}

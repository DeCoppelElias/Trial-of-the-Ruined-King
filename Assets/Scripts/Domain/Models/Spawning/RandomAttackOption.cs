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
            // A copy, so the asset it came from cannot change it after it was checked.
            Timing = Copy(timing ?? throw new ArgumentNullException(nameof(timing)));
        }

        internal static AttackTiming Copy(AttackTiming timing)
        {
            return new AttackTiming(timing.TelegraphDuration, timing.WarningDuration, timing.CommitDuration,
                timing.ImpactDuration, timing.RecoveryDuration);
        }
    }
}

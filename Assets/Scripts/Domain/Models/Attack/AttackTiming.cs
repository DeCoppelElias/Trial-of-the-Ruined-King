namespace Domain.Models
{
    // The named stage lengths an attack asset holds. Every attack built from them
    // strikes once. See docs/adr/attack-lifecycle.md.
    [System.Serializable]
    public class AttackTiming
    {
        public float TelegraphDuration;
        public float WarningDuration;
        public float CommitDuration;
        public float ImpactDuration;
        public float RecoveryDuration;

        public AttackTiming(float telegraphDuration, float warningDuration, float commitDuration, float impactDuration, float recoveryDuration)
        {
            TelegraphDuration = telegraphDuration;
            WarningDuration = warningDuration;
            CommitDuration = commitDuration;
            ImpactDuration = impactDuration;
            RecoveryDuration = recoveryDuration;
        }

        public float GetTotalDuration()
        {
            return TelegraphDuration + WarningDuration + CommitDuration + ImpactDuration + RecoveryDuration;
        }

        public AttackTiming Multiply(float amount)
        {
            return new AttackTiming(
                TelegraphDuration * amount,
                WarningDuration * amount,
                CommitDuration * amount,
                ImpactDuration * amount,
                RecoveryDuration * amount
            );
        }

        public AttackStages ToStages()
        {
            return new AttackStages(new[]
            {
                new TimedStage(AttackStage.Telegraph, TelegraphDuration),
                new TimedStage(AttackStage.Warning, WarningDuration),
                new TimedStage(AttackStage.Commit, CommitDuration),
                new TimedStage(AttackStage.Impact, ImpactDuration),
                new TimedStage(AttackStage.Recovery, RecoveryDuration)
            });
        }
    }
}

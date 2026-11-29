namespace Domain.Models
{
    public readonly struct TimedStage
    {
        public AttackStage Stage { get; }
        public float Duration { get; }

        public TimedStage(AttackStage stage, float duration)
        {
            Stage = stage;
            Duration = duration;
        }
    }
}

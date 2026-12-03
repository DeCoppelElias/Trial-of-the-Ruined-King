using System;

namespace Domain.Models
{
    [Serializable]
    public struct TimedStage
    {
        public AttackStage Stage;
        public float Duration;

        public TimedStage(AttackStage stage, float duration)
        {
            Stage = stage;
            Duration = duration;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // An attack moves through its own list of attack stages. See docs/adr/attacks.md.
    public abstract class Attack
    {
        private const float Tolerance = 1e-5f;

        private int _stageIndex = -1;
        private bool _complete;
        private bool _spent;

        public AttackStages Stages { get; }
        public IAttackPattern Pattern { get; }

        // The definition that built it, through which presentation finds its asset. Null
        // for an attack built directly, as tests do.
        public AttackDefinition Definition { get; internal set; }
        public float ElapsedTimeInStage { get; private set; }
        public float ElapsedTime { get; private set; }

        public AttackStage CurrentStage =>
            _complete ? AttackStage.Complete
            : _stageIndex < 0 ? AttackStage.None
            : Stages[_stageIndex].Stage;

        public float CurrentStageDuration => InAStage ? Stages[_stageIndex].Duration : 0f;

        // The Impact the current stage belongs to, counted from 0.
        public int CurrentImpactIndex => InAStage ? Stages.ImpactIndexAt(_stageIndex) : 0;

        // The tiles the tile warning shows right now. See docs/adr/attacks.md.
        public IEnumerable<GridPosition> WarnedTiles =>
            CurrentStage == AttackStage.Warning || CurrentStage == AttackStage.Commit || CurrentStage == AttackStage.Impact
                ? Pattern.GetImpactTiles(CurrentImpactIndex)
                : Enumerable.Empty<GridPosition>();

        // Whether an Impact is under way or still to come. See docs/adr/fairness.md.
        public bool CanStillHurt => !_complete && Stages.LastImpactIndex >= 0 && _stageIndex <= Stages.LastImpactIndex;

        // Game time until the end of its last Impact, or 0 once it cannot hurt.
        public float TimeUntilHarmless => CanStillHurt ? Math.Max(0f, Stages.EndOfLastImpact - ElapsedTime) : 0f;

        private bool InAStage => _stageIndex >= 0 && !_complete;

        public event Action<Attack, AttackStage> OnStageChanged;
        public event Action OnAttackComplete;

        protected Attack(AttackStages stages, IAttackPattern pattern)
        {
            Stages = stages;
            Pattern = pattern;
        }

        public void Start()
        {
            if (_stageIndex >= 0) return;

            _stageIndex = 0;
            ElapsedTimeInStage = 0f;
            ElapsedTime = 0f;
            OnStageChanged?.Invoke(this, CurrentStage);
        }

        // Leftover time carries into the next stage, so one tick can cross several.
        public void OnTick(float deltaTime)
        {
            if (!InAStage) return;

            ElapsedTime += deltaTime;
            ElapsedTimeInStage += deltaTime;

            while (InAStage && ElapsedTimeInStage >= CurrentStageDuration - Tolerance)
            {
                ElapsedTimeInStage = Math.Max(0f, ElapsedTimeInStage - CurrentStageDuration);
                AdvanceToNextStage();
            }
        }

        private void AdvanceToNextStage()
        {
            if (_stageIndex == Stages.Count - 1)
            {
                _complete = true;
                ElapsedTimeInStage = 0f;
                OnAttackComplete?.Invoke();
                return;
            }

            _stageIndex++;
            if (CurrentStage == AttackStage.Impact) _spent = false;
            OnStageChanged?.Invoke(this, CurrentStage);
        }

        public bool IsComplete()
        {
            return _complete;
        }

        public float GetStageProgress()
        {
            float duration = CurrentStageDuration;
            if (duration <= 0f) return 1f;
            return Math.Min(1f, ElapsedTimeInStage / duration);
        }

        // Only an Impact hurts, whatever the pattern says.
        public bool IsPositionUnderAttack(GridPosition position)
        {
            if (CurrentStage != AttackStage.Impact) return false;
            return Pattern.GetDangerTiles(CurrentImpactIndex, GetStageProgress()).Contains(position);
        }

        // Hits once, then stays spent until the player moves or the next Impact starts.
        public bool TryHit(GridPosition playerPosition)
        {
            if (_spent || !IsPositionUnderAttack(playerPosition)) return false;

            _spent = true;
            return true;
        }

        public void Rearm()
        {
            _spent = false;
        }
    }
}

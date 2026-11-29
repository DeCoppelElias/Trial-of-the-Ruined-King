namespace Domain.Models
{
    public class SpearRowAttack : Attack
    {
        public int TargetRow { get; private set; }
        public HorizontalDirection Direction { get; private set; }

        public SpearRowAttack(int targetRow, HorizontalDirection direction, AttackTiming timing, IArena arena) 
            : base(timing.ToStages(), new LinearProgressivePattern(targetRow, direction, arena))
        {
            TargetRow = targetRow;
            Direction = direction;
        }
    }
}

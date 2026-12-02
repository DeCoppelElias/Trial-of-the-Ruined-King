namespace Domain.Models
{
    public class SpearRowAttack : Attack
    {
        public int TargetRow { get; private set; }
        public HorizontalDirection Direction { get; private set; }

        public SpearRowAttack(int targetRow, HorizontalDirection direction, AttackTiming timing, SpearFlight flight,
            float hitWidth, IArena arena)
            : base(timing.ToStages(), new SpearPattern(targetRow, direction, flight, hitWidth, arena))
        {
            TargetRow = targetRow;
            Direction = direction;
        }
    }
}

namespace Domain.Models
{
    public sealed class SpearAttack : Attack
    {
        public SpearPlacement Placement { get; }

        public SpearAttack(SpearPlacement placement, AttackStages stages, SpearFlight flight, float hitWidth, IArena arena)
            : base(stages, new SpearPattern(placement, flight, hitWidth, arena))
        {
            Placement = placement;
        }
    }
}

using System.Collections.Generic;

namespace Domain.Models
{
    public sealed class HammerDefinition : AttackDefinition
    {
        public HammerDefinition(string name, IEnumerable<TimedStage> stages, IArena arena)
            : base(name, stages, arena)
        {
        }

        public override bool Accepts(Placement placement) => placement is HammerPlacement;

        // A random hammer lands on the left or right edge, facing inward.
        protected override IEnumerable<Placement> RandomPlacements()
        {
            for (int y = 0; y < Arena.Height; y++)
            {
                yield return new HammerPlacement(new GridPosition(0, y), HorizontalDirection.LeftToRight);
                yield return new HammerPlacement(new GridPosition(Arena.Width - 1, y), HorizontalDirection.RightToLeft);
            }
        }

        protected override Attack Create(Placement placement, AttackStages stages)
        {
            var hammer = (HammerPlacement)placement;
            return new HammerAttack(hammer.Middle, hammer.Direction, stages, Arena);
        }
    }
}

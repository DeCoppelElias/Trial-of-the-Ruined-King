using System;

namespace Domain.Models
{
    [Serializable]
    public sealed class HammerPlacement : Placement
    {
        public GridPosition Middle;
        public HorizontalDirection Direction;

        // For the inspector's placement dropdown, which creates an empty one.
        public HammerPlacement()
        {
        }

        public HammerPlacement(GridPosition middle, HorizontalDirection direction)
        {
            Middle = middle;
            Direction = direction;
        }

        public override bool FitsIn(IArena arena) => arena.IsInBounds(Middle);
        public override Placement Copy() => new HammerPlacement(Middle, Direction);
        public override string ToString() => $"hammer {Middle} {Direction}";
    }
}

using System;

namespace Domain.Models
{
    [Serializable]
    public sealed class SpearPlacement : Placement
    {
        public SpearDirection Direction;

        // The row for a spear flying left or right, the column for one flying up or down.
        public int Line;

        // For the inspector's placement dropdown, which creates an empty one.
        public SpearPlacement()
        {
        }

        public SpearPlacement(SpearDirection direction, int line)
        {
            Direction = direction;
            Line = line;
        }

        public bool AlongRow => Direction == SpearDirection.LeftToRight || Direction == SpearDirection.RightToLeft;

        public override bool FitsIn(IArena arena) =>
            Enum.IsDefined(typeof(SpearDirection), Direction) && Line >= 0 && Line < (AlongRow ? arena.Height : arena.Width);
        public override Placement Copy() => new SpearPlacement(Direction, Line);
        public override string ToString() => $"spear {Direction} on {(AlongRow ? "row" : "column")} {Line}";
    }
}

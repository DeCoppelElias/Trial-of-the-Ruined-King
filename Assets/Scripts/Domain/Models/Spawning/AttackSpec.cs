namespace Domain.Models
{
    // Where one authored attack goes. Its kind picks the factory. See docs/adr/domain-spawning.md.
    public abstract class AttackSpec
    {
        public abstract bool FitsIn(IArena arena);
    }

    public sealed class SpearRowSpec : AttackSpec
    {
        public int Row { get; }
        public HorizontalDirection Direction { get; }

        public SpearRowSpec(int row, HorizontalDirection direction)
        {
            Row = row;
            Direction = direction;
        }

        public override bool FitsIn(IArena arena) => Row >= 0 && Row < arena.Height;
        public override string ToString() => $"spear row {Row} {Direction}";
    }

    public sealed class SpearColumnSpec : AttackSpec
    {
        public int Column { get; }
        public VerticalDirection Direction { get; }

        public SpearColumnSpec(int column, VerticalDirection direction)
        {
            Column = column;
            Direction = direction;
        }

        public override bool FitsIn(IArena arena) => Column >= 0 && Column < arena.Width;
        public override string ToString() => $"spear column {Column} {Direction}";
    }

    public sealed class HammerSpec : AttackSpec
    {
        public GridPosition Middle { get; }
        public HorizontalDirection Direction { get; }

        public HammerSpec(GridPosition middle, HorizontalDirection direction)
        {
            Middle = middle;
            Direction = direction;
        }

        public override bool FitsIn(IArena arena) => arena.IsInBounds(Middle);
        public override string ToString() => $"hammer {Middle} {Direction}";
    }
}

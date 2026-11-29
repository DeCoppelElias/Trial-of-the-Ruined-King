using System;

namespace Domain.Models
{
    // Public fields, so Unity serializes positions inside sequence assets by name.
    [Serializable]
    public struct GridPosition : IEquatable<GridPosition>
    {
        public int GridX;
        public int GridY;

        public GridPosition(int gridX, int gridY)
        {
            GridX = gridX;
            GridY = gridY;
        }

        public bool Equals(GridPosition other)
        {
            return GridX == other.GridX && GridY == other.GridY;
        }

        public override bool Equals(object obj)
        {
            return obj is GridPosition other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GridX, GridY);
        }

        public static bool operator ==(GridPosition a, GridPosition b) => a.Equals(b);
        public static bool operator !=(GridPosition a, GridPosition b) => !a.Equals(b);

        public override string ToString()
        {
            return $"({GridX}, {GridY})";
        }
    }
}

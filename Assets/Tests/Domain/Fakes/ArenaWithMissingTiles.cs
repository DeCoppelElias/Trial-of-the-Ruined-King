using Domain.Models;
using System.Collections.Generic;

namespace Domain.Tests
{
    // A rectangle of floor with the given tiles missing.
    internal sealed class ArenaWithMissingTiles : IArena
    {
        private readonly HashSet<GridPosition> _missing;

        public ArenaWithMissingTiles(int width, int height, params GridPosition[] missing)
        {
            Width = width;
            Height = height;
            _missing = new HashSet<GridPosition>(missing);
        }

        public int Width { get; }
        public int Height { get; }

        public bool IsInBounds(GridPosition position)
        {
            return position.GridX >= 0 && position.GridX < Width &&
                   position.GridY >= 0 && position.GridY < Height;
        }

        public TileType GetTileType(GridPosition position)
        {
            return IsInBounds(position) && !_missing.Contains(position) ? TileType.Floor : TileType.None;
        }

        public IEnumerable<(GridPosition position, TileType tileType)> GetAllTiles()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    var position = new GridPosition(x, y);
                    yield return (position, GetTileType(position));
                }
        }
    }
}

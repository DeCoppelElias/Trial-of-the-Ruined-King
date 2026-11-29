using System.Collections.Generic;

namespace Domain.Models
{
    public interface IArena
    {
        // The rectangle around the tiles. A tile inside it can still be missing.
        int Width { get; }
        int Height { get; }

        TileType GetTileType(GridPosition position);
        IEnumerable<(GridPosition position, TileType tileType)> GetAllTiles();
        bool IsInBounds(GridPosition position);
    }
}

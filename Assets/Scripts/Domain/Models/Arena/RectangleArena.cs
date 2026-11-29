using System.Collections.Generic;

namespace Domain.Models
{
    public class RectangleArena : IArena
    {
        public int Width { get; }
        public int Height { get; }

        private readonly TileType[,] _tiles;

        public RectangleArena(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new TileType[Width, Height];

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    _tiles[x, y] = TileType.Floor;
                }
            }
        }

        public TileType GetTileType(GridPosition position)
        {
            if (!IsInBounds(position))
            {
                return TileType.None;
            }

            return _tiles[position.GridX, position.GridY];
        }

        public IEnumerable<(GridPosition position, TileType tileType)> GetAllTiles()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    yield return (new GridPosition(x, y), _tiles[x, y]);
                }
            }
        }

        public bool IsInBounds(GridPosition position)
        {
            return position.GridX >= 0 && position.GridX < Width &&
                   position.GridY >= 0 && position.GridY < Height;
        }
    }
}

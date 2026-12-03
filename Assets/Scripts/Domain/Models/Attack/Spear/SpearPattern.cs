using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // A spear crossing one row or column in a straight line at constant speed. Positions
    // along the flight count in tiles from the first tile's centre. See docs/adr/grid-arena.md.
    public sealed class SpearPattern : IAttackPattern
    {
        // Half a tile, from a tile's centre to its edge.
        private const float HalfTile = 0.5f;

        private readonly GridPosition[] _line;
        private readonly List<GridPosition> _tiles;
        private readonly float _length;
        private readonly float _halfHitWidth;
        private readonly float _startTip;
        private readonly float _endTip;

        public GridPosition FirstTile => _line[0];
        public int DirectionX { get; }
        public int DirectionY { get; }

        // The progress at which the tail passes the arena's far edge.
        public float ClearOfArenaProgress { get; }

        public SpearPattern(int row, HorizontalDirection direction, SpearFlight flight, float hitWidth, IArena arena)
            : this(RowLine(row, direction, arena), direction == HorizontalDirection.LeftToRight ? 1 : -1, 0,
                flight, hitWidth, arena)
        {
        }

        public SpearPattern(int column, VerticalDirection direction, SpearFlight flight, float hitWidth, IArena arena)
            : this(ColumnLine(column, direction, arena), 0, direction == VerticalDirection.BottomToTop ? 1 : -1,
                flight, hitWidth, arena)
        {
        }

        public SpearPattern(SpearPlacement placement, SpearFlight flight, float hitWidth, IArena arena)
            : this(Line(placement, arena), DeltaX(placement.Direction), DeltaY(placement.Direction), flight, hitWidth, arena)
        {
        }

        private SpearPattern(GridPosition[] line, int directionX, int directionY, SpearFlight flight, float hitWidth,
            IArena arena)
        {
            _line = line;
            _tiles = line.Where(arena.IsInBounds).ToList();
            _length = flight.Length;
            _halfHitWidth = hitWidth / 2f;
            DirectionX = directionX;
            DirectionY = directionY;

            float farEdge = line.Length - 1 + HalfTile;
            _startTip = -HalfTile - flight.DistanceBeforeArena;
            _endTip = farEdge + flight.DistanceAfterArena + flight.Length;
            ClearOfArenaProgress = (farEdge + flight.Length - _startTip) / (_endTip - _startTip);
        }

        public float TipAt(float progress)
        {
            return _startTip + (_endTip - _startTip) * progress;
        }

        public IEnumerable<GridPosition> GetAffectedArea()
        {
            return _tiles;
        }

        public IEnumerable<GridPosition> GetImpactTiles(int impactIndex)
        {
            return _tiles;
        }

        public IEnumerable<GridPosition> GetDangerTiles(int impactIndex, float progress)
        {
            float tip = TipAt(progress);
            float tail = tip - _length;

            var danger = new List<GridPosition>();
            for (int i = 0; i < _line.Length; i++)
            {
                if (tip >= i - _halfHitWidth && tail <= i + _halfHitWidth) danger.Add(_line[i]);
            }
            return danger;
        }

        private static int DeltaX(SpearDirection direction) =>
            direction == SpearDirection.LeftToRight ? 1 : direction == SpearDirection.RightToLeft ? -1 : 0;

        private static int DeltaY(SpearDirection direction) =>
            direction == SpearDirection.BottomToTop ? 1 : direction == SpearDirection.TopToBottom ? -1 : 0;

        // The tiles in flight order, from the first the spear reaches.
        private static GridPosition[] Line(SpearPlacement placement, IArena arena)
        {
            int line = placement.Line;
            switch (placement.Direction)
            {
                case SpearDirection.LeftToRight:
                    return Enumerable.Range(0, arena.Width).Select(i => new GridPosition(i, line)).ToArray();
                case SpearDirection.RightToLeft:
                    return Enumerable.Range(0, arena.Width).Select(i => new GridPosition(arena.Width - 1 - i, line)).ToArray();
                case SpearDirection.BottomToTop:
                    return Enumerable.Range(0, arena.Height).Select(i => new GridPosition(line, i)).ToArray();
                case SpearDirection.TopToBottom:
                    return Enumerable.Range(0, arena.Height).Select(i => new GridPosition(line, arena.Height - 1 - i)).ToArray();
                default:
                    throw new ArgumentException($"No spear flies {placement.Direction}");
            }
        }

        private static GridPosition[] RowLine(int row, HorizontalDirection direction, IArena arena)
        {
            bool forward = direction == HorizontalDirection.LeftToRight;
            return Enumerable.Range(0, arena.Width)
                .Select(i => new GridPosition(forward ? i : arena.Width - 1 - i, row))
                .ToArray();
        }

        private static GridPosition[] ColumnLine(int column, VerticalDirection direction, IArena arena)
        {
            bool forward = direction == VerticalDirection.BottomToTop;
            return Enumerable.Range(0, arena.Height)
                .Select(i => new GridPosition(column, forward ? i : arena.Height - 1 - i))
                .ToArray();
        }
    }
}

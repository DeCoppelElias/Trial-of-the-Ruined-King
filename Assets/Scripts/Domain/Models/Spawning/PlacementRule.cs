using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // Where a random attack may go, judged against the active attacks that can still hurt.
    // Built fresh at each placement. See docs/adr/fairness.md.
    public sealed class PlacementRule
    {
        // Absorbs float error so a share that lands on a whole tile count is not rounded up past it.
        private const float Tolerance = 1e-4f;

        private readonly List<HashSet<GridPosition>> _areas;
        private readonly HashSet<GridPosition> _occupied;
        private readonly List<GridPosition> _floor;
        private readonly float _minFreeShare;
        private readonly bool _blockDuplicates;

        public static PlacementRule Anywhere => new PlacementRule(Enumerable.Empty<Attack>(), null, 0f, false);

        public PlacementRule(IEnumerable<Attack> activeAttacks, IArena arena, float minFreeShare, bool blockDuplicates)
        {
            if (minFreeShare > 0f && arena == null) throw new ArgumentNullException(nameof(arena));

            _areas = activeAttacks
                .Where(attack => attack.CanStillHurt)
                .Select(attack => new HashSet<GridPosition>(attack.Pattern.GetAffectedArea()))
                .ToList();
            _occupied = new HashSet<GridPosition>(_areas.SelectMany(area => area));
            _floor = arena == null
                ? new List<GridPosition>()
                : arena.GetAllTiles().Where(tile => tile.tileType == TileType.Floor).Select(tile => tile.position).ToList();
            _minFreeShare = minFreeShare;
            _blockDuplicates = blockDuplicates;
        }

        public bool Fits(Attack attack)
        {
            var area = new HashSet<GridPosition>(attack.Pattern.GetAffectedArea());
            if (area.Count == 0) return false;
            if (_blockDuplicates && _areas.Any(taken => taken.SetEquals(area))) return false;
            if (_minFreeShare <= 0f) return true;

            int required = (int)Math.Ceiling(_minFreeShare * _floor.Count - Tolerance);
            int free = _floor.Count(tile => !_occupied.Contains(tile) && !area.Contains(tile));
            return free >= required;
        }
    }
}

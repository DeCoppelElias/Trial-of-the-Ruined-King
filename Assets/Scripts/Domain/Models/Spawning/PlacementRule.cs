using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // Where a random attack may go: at least a share of its own area outside the lifetime
    // area of every active attack. Built fresh at each placement from the active attacks,
    // so a tile two attacks share stays taken until both end. See docs/adr/domain-spawning.md.
    public sealed class PlacementRule
    {
        private readonly HashSet<GridPosition> _occupied;
        private readonly float _minFreeShare;

        public static PlacementRule Anywhere => new PlacementRule(Enumerable.Empty<Attack>(), 0f);

        public PlacementRule(IEnumerable<Attack> activeAttacks, float minFreeShare)
        {
            _occupied = new HashSet<GridPosition>(activeAttacks.SelectMany(attack => attack.Pattern.GetAffectedArea()));
            _minFreeShare = minFreeShare;
        }

        public bool IsFree(GridPosition position) => !_occupied.Contains(position);

        public bool Fits(Attack attack)
        {
            var area = attack.Pattern.GetAffectedArea().ToList();
            if (area.Count == 0) return false;

            int free = area.Count(IsFree);
            return (float)free / area.Count >= _minFreeShare;
        }
    }
}

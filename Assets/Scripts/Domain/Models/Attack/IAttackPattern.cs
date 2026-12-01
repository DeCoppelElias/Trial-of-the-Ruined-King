using System.Collections.Generic;

namespace Domain.Models
{
    // Where an attack hurts. The attack stage says when. See docs/adr/attack-lifecycle.md.
    public interface IAttackPattern
    {
        // Every tile any of its Impacts can hurt.
        IEnumerable<GridPosition> GetAffectedArea();

        // The tiles one Impact can hurt, which the tile warning shows.
        IEnumerable<GridPosition> GetImpactTiles(int impactIndex);

        // The tiles one Impact hurts at a point in it, progress from 0 to 1.
        IEnumerable<GridPosition> GetDangerTiles(int impactIndex, float progress);
    }
}

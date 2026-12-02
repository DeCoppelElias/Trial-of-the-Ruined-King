using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public class SpearColumnAttack : Attack
    {
        public int TargetColumn { get; private set; }
        public VerticalDirection Direction { get; private set; }

        public SpearColumnAttack(int targetColumn, VerticalDirection direction, AttackTiming timing, SpearFlight flight,
            float hitWidth, IArena arena)
            : base(timing.ToStages(), new SpearPattern(targetColumn, direction, flight, hitWidth, arena))
        {
            TargetColumn = targetColumn;
            Direction = direction;
        }
    }
}

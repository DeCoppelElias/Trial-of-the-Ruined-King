using System;
using System.Collections.Generic;

namespace Domain.Models
{
    public sealed class SpearDefinition : AttackDefinition
    {
        private static readonly SpearDirection[] Directions =
            { SpearDirection.LeftToRight, SpearDirection.RightToLeft, SpearDirection.BottomToTop, SpearDirection.TopToBottom };

        public SpearFlight Flight { get; }
        public float HitWidth { get; }

        public SpearDefinition(string name, IEnumerable<TimedStage> stages, SpearFlight flight, float hitWidth, IArena arena)
            : base(name, stages, arena)
        {
            if (flight == null) throw new ArgumentException($"{name} has no flight");

            // A copy, so the asset it came from cannot change it. Building it checks it.
            Flight = new SpearFlight(flight.Length, flight.DistanceBeforeArena, flight.DistanceAfterArena);
            HitWidth = hitWidth;
        }

        public override bool Accepts(Placement placement) => placement is SpearPlacement;

        // Every row both ways, then every column both ways.
        protected override IEnumerable<Placement> RandomPlacements()
        {
            foreach (SpearDirection direction in Directions)
            {
                int lines = new SpearPlacement(direction, 0).AlongRow ? Arena.Height : Arena.Width;
                for (int line = 0; line < lines; line++)
                    yield return new SpearPlacement(direction, line);
            }
        }

        protected override Attack Create(Placement placement, AttackStages stages)
        {
            return new SpearAttack((SpearPlacement)placement, stages, Flight, HitWidth, Arena);
        }
    }
}

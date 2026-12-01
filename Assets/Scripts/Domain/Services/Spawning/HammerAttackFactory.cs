using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    public sealed class HammerAttackFactory : IAttackFactory
    {
        private static readonly HorizontalDirection[] Directions =
            { HorizontalDirection.LeftToRight, HorizontalDirection.RightToLeft };

        private readonly IArena _arena;
        private readonly RandomSource _random;

        public HammerAttackFactory(IArena arena, RandomSource random)
        {
            _arena = arena;
            _random = random;
        }

        // A hammer lands on the left or right edge, facing inward, wherever the rule allows.
        public Attack CreateRandomAttack(AttackTiming timing, PlacementRule placement)
        {
            var positions = new List<GridPosition>();
            for (int y = 0; y < _arena.Height; y++)
            {
                foreach (HorizontalDirection direction in Directions)
                {
                    int x = direction == HorizontalDirection.LeftToRight ? 0 : _arena.Width - 1;
                    var position = new GridPosition(x, y);
                    if (placement.Fits(new HammerAttack(position, direction, timing, _arena)))
                        positions.Add(position);
                }
            }
            if (positions.Count == 0) return null;

            GridPosition picked = _random.Pick(positions);
            HorizontalDirection facing = picked.GridX == 0
                ? HorizontalDirection.LeftToRight
                : HorizontalDirection.RightToLeft;
            return new HammerAttack(picked, facing, timing, _arena);
        }

        public Attack CreateSpecificAttack(AttackSpec spec, AttackTiming timing)
        {
            if (spec is not HammerSpec hammer)
                throw new ArgumentException($"The hammer factory cannot build {spec}");

            return new HammerAttack(hammer.Middle, hammer.Direction, timing, _arena);
        }
    }
}

using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    public sealed class SpearRowAttackFactory : IAttackFactory
    {
        private readonly IArena _arena;
        private readonly RandomSource _random;
        private readonly SpearFlight _flight;
        private readonly float _hitWidth;

        public SpearRowAttackFactory(IArena arena, RandomSource random, SpearFlight flight, float hitWidth)
        {
            _arena = arena;
            _random = random;
            _flight = flight;
            _hitWidth = hitWidth;
        }

        // Only rows with no taken tile at all are picked.
        public Attack CreateRandomAttack(AttackTiming timing, PlacementRule placement)
        {
            var rows = new List<int>();
            for (int row = 0; row < _arena.Height; row++)
            {
                if (RowIsFree(row, placement)) rows.Add(row);
            }
            if (rows.Count == 0) return null;

            int pickedRow = _random.Pick(rows);
            HorizontalDirection direction = _random.CoinFlip()
                ? HorizontalDirection.LeftToRight
                : HorizontalDirection.RightToLeft;

            var attack = new SpearRowAttack(pickedRow, direction, timing, _flight, _hitWidth, _arena);
            return placement.Fits(attack) ? attack : null;
        }

        public Attack CreateSpecificAttack(AttackSpec spec, AttackTiming timing)
        {
            if (spec is not SpearRowSpec row)
                throw new ArgumentException($"The spear row factory cannot build {spec}");

            return new SpearRowAttack(row.Row, row.Direction, timing, _flight, _hitWidth, _arena);
        }

        private bool RowIsFree(int row, PlacementRule placement)
        {
            for (int x = 0; x < _arena.Width; x++)
            {
                if (!placement.IsFree(new GridPosition(x, row))) return false;
            }
            return true;
        }
    }
}

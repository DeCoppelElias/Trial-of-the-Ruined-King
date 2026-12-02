using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    public sealed class SpearColumnAttackFactory : IAttackFactory
    {
        private readonly IArena _arena;
        private readonly RandomSource _random;
        private readonly SpearFlight _flight;
        private readonly float _hitWidth;

        public SpearColumnAttackFactory(IArena arena, RandomSource random, SpearFlight flight, float hitWidth)
        {
            _arena = arena;
            _random = random;
            _flight = flight;
            _hitWidth = hitWidth;
        }

        // Only columns with no taken tile at all are picked.
        public Attack CreateRandomAttack(AttackTiming timing, PlacementRule placement)
        {
            var columns = new List<int>();
            for (int column = 0; column < _arena.Width; column++)
            {
                if (ColumnIsFree(column, placement)) columns.Add(column);
            }
            if (columns.Count == 0) return null;

            int pickedColumn = _random.Pick(columns);
            VerticalDirection direction = _random.CoinFlip()
                ? VerticalDirection.BottomToTop
                : VerticalDirection.TopToBottom;

            var attack = new SpearColumnAttack(pickedColumn, direction, timing, _flight, _hitWidth, _arena);
            return placement.Fits(attack) ? attack : null;
        }

        public Attack CreateSpecificAttack(AttackSpec spec, AttackTiming timing)
        {
            if (spec is not SpearColumnSpec column)
                throw new ArgumentException($"The spear column factory cannot build {spec}");

            return new SpearColumnAttack(column.Column, column.Direction, timing, _flight, _hitWidth, _arena);
        }

        private bool ColumnIsFree(int column, PlacementRule placement)
        {
            for (int y = 0; y < _arena.Height; y++)
            {
                if (!placement.IsFree(new GridPosition(column, y))) return false;
            }
            return true;
        }
    }
}

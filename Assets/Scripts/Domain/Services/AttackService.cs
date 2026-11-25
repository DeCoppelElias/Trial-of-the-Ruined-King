using Domain.Models;
using Domain.Ports.Driving;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    public class AttackService : IAttackService
    {
        private readonly List<Attack> _activeAttacks;

        public event Action<Attack> OnAttackAdded;
        public event Action<Attack> OnAttackCompleted;
        public event Action<Attack> OnAttackRemoved;

        public AttackService()
        {
            _activeAttacks = new List<Attack>();
        }

        public void Advance(float deltaTime)
        {
            for (int i = _activeAttacks.Count - 1; i >= 0; i--)
            {
                Attack attack = _activeAttacks[i];
                attack.OnTick(deltaTime);

                if (attack.IsComplete())
                {
                    _activeAttacks.RemoveAt(i);
                    OnAttackCompleted?.Invoke(attack);
                    OnAttackRemoved?.Invoke(attack);
                }
            }
        }

        public void SpawnAttack(Attack attack)
        {
            _activeAttacks.Add(attack);
            OnAttackAdded?.Invoke(attack);
            attack.Start();
        }

        public IEnumerable<Attack> GetActiveAttacks()
        {
            return _activeAttacks;
        }

        public void ClearAllAttacks()
        {
            for (int i = _activeAttacks.Count - 1; i >= 0; i--)
            {
                Attack attack = _activeAttacks[i];
                _activeAttacks.RemoveAt(i);
                OnAttackRemoved?.Invoke(attack);
            }
        }

        /// <summary>
        /// Checks if player position is currently being attacked.
        /// Returns true if damage was dealt (once per attack).
        /// </summary>
        public bool CheckPlayerHit(GridPosition playerPosition)
        {
            foreach (var attack in _activeAttacks)
            {
                // Skip if already dealt damage
                if (attack.HasDealtDamage)
                    continue;

                // Let each attack determine its own hit logic
                if (attack.IsPositionUnderAttack(playerPosition))
                {
                    attack.MarkDamageDealt();
                    return true;
                }
            }

            return false;
        }
    }
}

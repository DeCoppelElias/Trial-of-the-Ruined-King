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

        public bool CheckPlayerHit(GridPosition playerPosition)
        {
            foreach (var attack in _activeAttacks)
            {
                if (attack.TryHit(playerPosition)) return true;
            }

            return false;
        }

        // A move ends every spend, so stepping back onto a danger tile hits again.
        public void Rearm()
        {
            foreach (var attack in _activeAttacks) attack.Rearm();
        }
    }
}

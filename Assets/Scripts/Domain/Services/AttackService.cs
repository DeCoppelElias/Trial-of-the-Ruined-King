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

        // An attack spawned partway into a step starts already advanced by the time since its
        // scheduled moment, so it is exactly as old as its schedule says. See docs/adr/domain-spawning.md.
        public void SpawnAttack(Attack attack, float elapsed = 0f)
        {
            _activeAttacks.Add(attack);
            OnAttackAdded?.Invoke(attack);
            attack.Start();
            if (elapsed > 0f) attack.OnTick(elapsed);

            if (attack.IsComplete())
            {
                _activeAttacks.Remove(attack);
                OnAttackCompleted?.Invoke(attack);
                OnAttackRemoved?.Invoke(attack);
            }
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

        // Any move re-arms every attack. See docs/adr/attack-lifecycle.md.
        public void Rearm()
        {
            foreach (var attack in _activeAttacks) attack.Rearm();
        }
    }
}

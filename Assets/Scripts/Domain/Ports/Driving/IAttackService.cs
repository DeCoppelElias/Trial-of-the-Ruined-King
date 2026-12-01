using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Ports.Driving
{
    public interface IAttackService
    {
        event Action<Attack> OnAttackAdded;
        event Action<Attack> OnAttackCompleted;
        event Action<Attack> OnAttackRemoved;
        void SpawnAttack(Attack attack, float elapsed = 0f);
        IEnumerable<Attack> GetActiveAttacks();
        bool CheckPlayerHit(GridPosition playerPosition);
    }
}

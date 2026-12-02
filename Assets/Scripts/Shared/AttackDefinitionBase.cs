using Domain.Models;
using System;
using UnityEngine;

public abstract class AttackDefinitionBase : ScriptableObject, IAttackDefinition
{
    public AttackTiming attackTiming;
    public abstract Type AttackType { get; }

    // Throws when the definition is broken.
    public virtual RandomAttackOption BuildOption()
    {
        return new RandomAttackOption(AttackType, attackTiming);
    }
}

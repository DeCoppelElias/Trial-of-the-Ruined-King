using Domain.Models;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Spear/SpearRowAttackDefinition")]
public class SpearRowAttackDefinition : AttackDefinitionBase
{
    [Tooltip("In tiles. The length is from tail to tip and must match the model.")]
    public SpearFlight flight;
    public SpearVisualConfig visualConfig;
    public SpearAudioConfig audioConfig;

    public override Type AttackType => typeof(SpearRowAttack);

    public override RandomAttackOption BuildOption()
    {
        return new SpearAttackOption(AttackType, attackTiming, flight);
    }
}
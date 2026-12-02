using Domain.Models;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Spear/SpearColumnAttackDefinition")]
public class SpearColumnAttackDefinition : AttackDefinitionBase
{
    [Tooltip("In tiles. The length is from tail to tip and must match the model.")]
    public SpearFlight flight;
    public SpearVisualConfig visualConfig;
    public SpearAudioConfig audioConfig;

    public override Type AttackType => typeof(SpearColumnAttack);

    public override RandomAttackOption BuildOption()
    {
        return new SpearAttackOption(AttackType, attackTiming, flight);
    }
}
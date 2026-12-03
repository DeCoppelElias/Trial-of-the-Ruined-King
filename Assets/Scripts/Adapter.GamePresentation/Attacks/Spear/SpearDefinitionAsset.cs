using Domain.Models;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Spear Definition")]
public class SpearDefinitionAsset : AttackDefinitionAsset
{
    [Tooltip("In tiles. The length is from tail to tip and must match the model.")]
    public SpearFlight flight;
    public SpearVisualConfig visualConfig;
    public SpearAudioConfig audioConfig;

    protected override AttackDefinition CreateDefinition(IArena arena, float hitWidth)
    {
        return new SpearDefinition(name, stages, flight, hitWidth, arena);
    }

    public override IAttackPresentation CreatePresentation(Attack attack, AttackPresentationContext context)
    {
        return new SpearPresentation(attack, context, visualConfig, audioConfig);
    }

    public override void CheckPresentation()
    {
        if (visualConfig == null || visualConfig.SpearPrefab == null)
            throw new ArgumentException($"{name} has no spear model");
    }
}

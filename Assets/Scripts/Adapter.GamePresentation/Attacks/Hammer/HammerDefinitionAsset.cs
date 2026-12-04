using Domain.Models;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Hammer Definition")]
public class HammerDefinitionAsset : AttackDefinitionAsset
{
    public HammerVisualConfig visualConfig;
    public HammerAudioConfig audioConfig;

    protected override AttackDefinition CreateDefinition(IArena arena, float hitWidth)
    {
        return new HammerDefinition(name, stages, arena);
    }

    public override IAttackPresentation CreatePresentation(Attack attack, AttackPresentationContext context)
    {
        return new HammerPresentation((HammerAttack)attack, context, visualConfig, audioConfig);
    }

    public override void CheckPresentation()
    {
        if (visualConfig == null || visualConfig.HammerPrefab == null)
            throw new ArgumentException($"{name} has no hammer model");
        if (visualConfig.TelegraphClip == null || visualConfig.CommitClip == null || visualConfig.ImpactClip == null)
            throw new ArgumentException($"{name} is missing a hammer animation clip");
        if (string.IsNullOrEmpty(visualConfig.AttackTrigger))
            throw new ArgumentException($"{name} has no hammer attack trigger");
    }
}

using Domain.Models;
using System;
using System.Collections.Generic;
using UnityEngine;

// One attack as content: its gameplay settings, which build the domain's definition at
// startup, and in a subclass its look. See docs/adr/attacks.md.
public abstract class AttackDefinitionAssetBase : ScriptableObject
{
    [Tooltip("The attack's stages in order, in seconds.")]
    public List<TimedStage> stages = new List<TimedStage>();

    // Throws when the asset is broken, naming it.
    public AttackDefinition BuildDefinition(IArena arena, float hitWidth)
    {
        try
        {
            return CreateDefinition(arena, hitWidth);
        }
        catch (ArgumentException e)
        {
            throw new ArgumentException($"{name}: {e.Message}", e);
        }
    }

    protected abstract AttackDefinition CreateDefinition(IArena arena, float hitWidth);
}

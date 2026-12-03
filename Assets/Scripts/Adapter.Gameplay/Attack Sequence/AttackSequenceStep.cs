using Domain.Models;
using System;
using UnityEngine;

[Serializable]
public class AttackSequenceStep
{
    [Tooltip("The attack to spawn")]
    public AttackDefinitionAssetBase definition;

    [Tooltip("Delay in seconds from the start of the sequence")]
    public float delayFromStart;

    [Tooltip("Where the attack goes and which way it faces. Must be the kind its attack places.")]
    [SerializeReference]
    public Placement placement;
}

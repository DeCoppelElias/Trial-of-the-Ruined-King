using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Attack Sequence", fileName = "NewAttackSequence")]
public class AttackSequenceDefinition : ScriptableObject
{
    [Tooltip("Name of this attack sequence")]
    public string sequenceName;

    [Tooltip("How heavy this sequence is as a wave. See docs/adr/difficulty-and-intensity.md.")]
    public Intensity intensity = Intensity.Medium;

    [Range(0f, 1f), Tooltip("The difficulty from which it can appear.")]
    public float unlockDifficulty;

    [Tooltip("The attacks in this sequence")]
    public List<AttackSequenceStep> steps = new List<AttackSequenceStep>();

    // Every attack asset its steps use.
    public IEnumerable<AttackDefinitionAssetBase> Attacks =>
        steps == null
            ? Enumerable.Empty<AttackDefinitionAssetBase>()
            : steps.Where(step => step != null && step.definition != null).Select(step => step.definition);

    // Builds the domain sequence, which throws when the asset is broken. See docs/adr/attacks.md.
    public AttackSequence ToAttackSequence(IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> definitions)
    {
        if (steps == null) throw new ArgumentException($"Sequence '{sequenceName}' has no steps");
        return new AttackSequence(sequenceName, intensity, unlockDifficulty, steps.Select(step => ToSequenceStep(step, definitions)));
    }

    private static SequenceStep ToSequenceStep(AttackSequenceStep step,
        IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> definitions)
    {
        if (step == null) return null;

        AttackDefinition definition = null;
        if (step.definition != null && !definitions.TryGetValue(step.definition, out definition))
            throw new ArgumentException($"{step.definition.name} was never built");

        return new SequenceStep(step.delayFromStart, definition, step.placement);
    }

    private void OnValidate()
    {
        if (steps != null)
        {
            steps = steps.OrderBy(s => s.delayFromStart).ToList();
        }
    }
}

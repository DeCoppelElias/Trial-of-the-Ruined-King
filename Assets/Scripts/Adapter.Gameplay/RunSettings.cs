using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A run's tuning in one asset, which the root builds the run from. See docs/adr/composition-root.md.
[CreateAssetMenu(menuName = "Run Settings", fileName = "Run Settings")]
public class RunSettings : ScriptableObject
{
    [Header("Arena")]
    public int arenaWidth = 3;
    public int arenaHeight = 4;

    [Header("Player")]
    [Tooltip("Must be a floor tile of the arena, or the game refuses to start.")]
    public GridPosition playerStart = new GridPosition(1, 1);
    [Min(1)] public int playerHealth = 1;
    [Range(0f, 1f), Tooltip("How wide the player counts when an attack moves across their tile. 1 is the whole tile, 0 its centre.")]
    public float playerHitWidth = 0.5f;

    [Header("Randomness")]
    [Tooltip("Replay a run: copy its seed from the console, tick this and paste the seed below.")]
    public bool useFixedSeed;
    public int fixedSeed;

    [Header("Waves")]
    public float initialDelay = 1f;
    [Tooltip("Game time from a wave's last attack to the next wave, at the start of the ramp.")]
    public float timeBetweenAttacks = 3f;
    [Tooltip("The same, at the end of the ramp.")]
    public float minTimeBetweenAttacks = 0.7f;
    public float attackTimingMultiplier = 1f;
    public float minAttackTimingMultiplier = 0.5f;
    public float difficultyRampDuration = 300f;
    public int minSimultaneousAttacks = 1;
    public int maxSimultaneousAttacks = 4;
    public float minAttackOffset = 0.1f;
    public float maxAttackOffset = 0.5f;
    [Range(0.5f, 1f)] public float minFreePercentage = 0.5f;
    [Range(0f, 1f), Tooltip("Probability of a burst of random attacks rather than a sequence.")]
    public float randomAttackWeight = 0.8f;
    public List<AttackDefinitionBase> attackDefinitions = new List<AttackDefinitionBase>();
    public List<AttackSequenceDefinition> attackSequences = new List<AttackSequenceDefinition>();

    [Header("Coins")]
    public float coinCooldown = 5f;
    public float coinMinDistanceFromPlayer = 3f;
    public int coinGoldValue = 1;

    // Throws when an attack or sequence is broken, so the game refuses to start.
    public SpawnSettings BuildSpawnSettings(IArena arena)
    {
        var difficulty = new DifficultyCurve(difficultyRampDuration, timeBetweenAttacks, minTimeBetweenAttacks,
            attackTimingMultiplier, minAttackTimingMultiplier);

        var randomAttacks = attackDefinitions.Select(definition => definition != null
            ? BuildOption(definition)
            : throw new ArgumentException($"{name} has an empty attack definition slot"));

        var sequences = attackSequences.Select(sequence => sequence != null
            ? sequence.ToAttackSequence(arena)
            : throw new ArgumentException($"{name} has an empty attack sequence slot"));

        return new SpawnSettings(initialDelay, difficulty, minSimultaneousAttacks, maxSimultaneousAttacks,
            minAttackOffset, maxAttackOffset, minFreePercentage, randomAttackWeight, randomAttacks, sequences);
    }

    // Names the definition, so a broken one can be found.
    private static RandomAttackOption BuildOption(AttackDefinitionBase definition)
    {
        try
        {
            return definition.BuildOption();
        }
        catch (ArgumentException e)
        {
            throw new ArgumentException($"{definition.name}: {e.Message}", e);
        }
    }

    public CoinSettings BuildCoinSettings()
    {
        return new CoinSettings(coinCooldown, coinMinDistanceFromPlayer, coinGoldValue);
    }
}

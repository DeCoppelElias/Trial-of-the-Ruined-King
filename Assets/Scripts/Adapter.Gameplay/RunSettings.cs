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
    [Min(0f), Tooltip("Game seconds after a move before the next one.")]
    public float moveCooldown = 0.1f;
    [Min(0f), Tooltip("Real seconds a press made during the cooldown or a pause waits at most before it is dropped.")]
    public float moveBufferMaxAge = 0.1f;

    [Header("Time holds")]
    [Min(0f), Tooltip("Real seconds the run pauses on a hit that does not kill.")]
    public float hitStop = 0.2f;
    [Min(0f), Tooltip("Real seconds game time takes to slow to a stop after the killing hit.")]
    public float deathRamp = 0.3f;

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
    [Min(0f), Tooltip("Game seconds after the intro during which difficulty stays at 0.")]
    public float difficultyHold = 30f;
    [Min(0f), Tooltip("Game seconds after the intro at which difficulty reaches its top and stays.")]
    public float difficultyTopAt = 180f;
    [Range(0f, 1f), Tooltip("Chance that a wave plays a sequence of its Intensity, when one is unlocked.")]
    public float sequenceChance = 0.2f;
    public List<AttackDefinitionAssetBase> attackDefinitions = new List<AttackDefinitionAssetBase>();
    public List<AttackSequenceDefinition> attackSequences = new List<AttackSequenceDefinition>();

    [Header("Intensity")]
    [Min(0f), Tooltip("Game seconds from an Intensity cycle's start to its Intensity peak.")]
    public float intensityCycleLength = 25f;
    [Range(0f, 1f), Tooltip("Chance of the heavier Intensity at the end of each half of a cycle.")]
    public float intensityTopChance = 0.6f;
    [Min(1), Tooltip("The largest burst at difficulty 0.")]
    public int burstTopAtStart = 2;
    [Min(1), Tooltip("The largest burst at difficulty 1.")]
    public int burstTopAtEnd = 4;
    public float minAttackOffset = 0.1f;
    public float maxAttackOffset = 0.5f;
    [Range(0f, 1f), Tooltip("Share of the offset range, from its short end, a heavy burst uses.")]
    public float heavyOffsetShare = 0.375f;

    [Header("Fairness")]
    [Range(0f, 1f), Tooltip("Share of the arena's tiles a random attack leaves outside every attack that can still hurt.")]
    public float minFreeArenaShare = 0.25f;
    [Tooltip("A random attack never covers exactly the tiles of an attack that can still hurt.")]
    public bool blockDuplicateAttacks = true;
    [Min(0f), Tooltip("Game seconds from an attack spawning to its first Impact. Every attack is held at least this long.")]
    public float minReadTime = 0.5f;
    [Min(0f), Tooltip("Game seconds of Warning and Commit before each Impact. Every attack is held at least this long.")]
    public float minWarningTime = 0.2f;

    [Header("Coins")]
    public float coinCooldown = 5f;
    public float coinMinDistanceFromPlayer = 3f;
    public int coinGoldValue = 1;

    // Builds every attack the run uses once, from the random list and from every
    // sequence, so one asset always gives one definition. Throws on a broken asset.
    public IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> BuildAttackDefinitions(IArena arena, float hitWidth)
    {
        var built = new Dictionary<AttackDefinitionAssetBase, AttackDefinition>();

        foreach (AttackDefinitionAssetBase asset in attackDefinitions)
        {
            if (asset == null) throw new ArgumentException($"{name} has an empty attack definition slot");
            Add(asset);
        }

        foreach (AttackSequenceDefinition sequence in attackSequences)
        {
            if (sequence == null) throw new ArgumentException($"{name} has an empty attack sequence slot");
            foreach (AttackDefinitionAssetBase asset in sequence.Attacks)
            {
                try
                {
                    Add(asset);
                }
                catch (ArgumentException e)
                {
                    throw new ArgumentException($"Sequence '{sequence.sequenceName}': {e.Message}", e);
                }
            }
        }

        return built;

        void Add(AttackDefinitionAssetBase asset)
        {
            if (!built.ContainsKey(asset)) built[asset] = asset.BuildDefinition(arena, hitWidth);
        }
    }

    // Throws when a sequence is broken, so the game refuses to start.
    public SpawnSettings BuildSpawnSettings(IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> definitions)
    {
        var difficulty = new DifficultyCurve(difficultyHold, difficultyTopAt, timeBetweenAttacks, minTimeBetweenAttacks,
            attackTimingMultiplier, minAttackTimingMultiplier);

        var randomAttacks = attackDefinitions.Select(asset => DefinitionOf(asset, definitions));
        var sequences = attackSequences.Select(sequence => sequence != null
            ? sequence.ToAttackSequence(definitions)
            : throw new ArgumentException($"{name} has an empty attack sequence slot"));

        return new SpawnSettings(initialDelay, difficulty,
            new IntensityCycle(intensityCycleLength, intensityTopChance),
            new BurstSettings(burstTopAtStart, burstTopAtEnd, minAttackOffset, maxAttackOffset, heavyOffsetShare),
            new FairnessSettings(minFreeArenaShare, blockDuplicateAttacks, minReadTime, minWarningTime), sequenceChance,
            randomAttacks, sequences);
    }

    private AttackDefinition DefinitionOf(AttackDefinitionAssetBase asset,
        IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> definitions)
    {
        if (asset == null) throw new ArgumentException($"{name} has an empty attack definition slot");
        if (!definitions.TryGetValue(asset, out AttackDefinition definition))
            throw new ArgumentException($"{asset.name} was never built");
        return definition;
    }

    public CoinSettings BuildCoinSettings()
    {
        return new CoinSettings(coinCooldown, coinMinDistanceFromPlayer, coinGoldValue);
    }

    public MoveSettings BuildMoveSettings()
    {
        return new MoveSettings(moveCooldown, moveBufferMaxAge);
    }

    public TimeHoldSettings BuildTimeHoldSettings()
    {
        return new TimeHoldSettings(hitStop, deathRamp);
    }
}

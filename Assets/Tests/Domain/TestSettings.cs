using Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Tests
{
    // Spawn and coin settings for tests. The quiet ones never fire within a test, so tests
    // that place their own attacks and coins are not disturbed.
    internal static class TestSettings
    {
        // Lasts 2.5 s. Its Impact stays above one step at half speed.
        public static TimedStage[] StageList => OneStrike(1f, 0.5f, 0.25f, 0.25f, 0.5f);

        // A spear one tile long that starts and ends one tile off the arena.
        public static SpearFlight Flight => new SpearFlight(1f, 1f, 1f);

        public const float HitWidth = 0.5f;

        public static TimedStage[] OneStrike(float telegraph, float warning, float commit, float impact, float recovery)
        {
            return new[]
            {
                new TimedStage(AttackStage.Telegraph, telegraph),
                new TimedStage(AttackStage.Warning, warning),
                new TimedStage(AttackStage.Commit, commit),
                new TimedStage(AttackStage.Impact, impact),
                new TimedStage(AttackStage.Recovery, recovery)
            };
        }

        public static AttackStages Stages() => new AttackStages(StageList);

        public static AttackStages Stages(float telegraph, float warning, float commit, float impact, float recovery)
        {
            return new AttackStages(OneStrike(telegraph, warning, commit, impact, recovery));
        }

        public static HammerDefinition HammerDef(IArena arena, IEnumerable<TimedStage> stages = null)
        {
            return new HammerDefinition("hammer", stages ?? StageList, arena);
        }

        public static SpearDefinition SpearDef(IArena arena, SpearFlight flight = null, float hitWidth = HitWidth)
        {
            return new SpearDefinition("spear", StageList, flight ?? Flight, hitWidth, arena);
        }

        public static SpearAttack Spear(SpearDirection direction, int line, AttackStages stages, IArena arena)
        {
            return new SpearAttack(new SpearPlacement(direction, line), stages, Flight, HitWidth, arena);
        }

        // Started and ticked past its Impact, into a Recovery that outlasts any test.
        public static SpearAttack SpentSpear(SpearDirection direction, int line, IArena arena)
        {
            SpearAttack spear = Spear(direction, line, Stages(1f, 0.5f, 0.25f, 0.25f, 100f), arena);
            spear.Start();
            spear.OnTick(2.5f);
            return spear;
        }

        public static HammerPlacement Hammer(int x, int y)
        {
            return new HammerPlacement(new GridPosition(x, y), HorizontalDirection.LeftToRight);
        }

        public static CoinSettings QuietCoins => new CoinSettings(1e6f, 3f, 1);

        // No cooldown and a buffer that never ages, so a move lands on the next step.
        public static MoveSettings InstantMoves => new MoveSettings(0f, 1e6f);

        // No hit stop, so hit tests are not paused, and a death ramp of 4 test steps.
        public static TimeHoldSettings Holds => new TimeHoldSettings(0f, 0.25f);

        public static CoinSettings Coins(float cooldown = 5f, float minDistance = 3f, int gold = 1)
        {
            return new CoinSettings(cooldown, minDistance, gold);
        }

        public static SpawnSettings QuietSpawn(IArena arena) => Spawn(arena, initialDelay: 1e6f);

        public static SpawnSettings Spawn(IArena arena, float initialDelay = 1f, float startGap = 3f, float endGap = 3f,
            float startMultiplier = 1f, float endMultiplier = 1f, float ramp = 100f, int burstTop = 1, int endBurstTop = -1,
            float minOffset = 0f, float maxOffset = 0f, float heavyOffsetShare = 1f, float cycleLength = 0f,
            float topChance = 0.6f, float minFreeShare = 0f, float sequenceChance = 0f,
            IEnumerable<AttackDefinition> randomAttacks = null, IEnumerable<AttackSequence> sequences = null,
            bool blockDuplicates = false, float minReadTime = 0f, float minWarningTime = 0f)
        {
            return new SpawnSettings(initialDelay,
                new DifficultyCurve(0f, ramp, startGap, endGap, startMultiplier, endMultiplier),
                new IntensityCycle(cycleLength, topChance),
                new BurstSettings(burstTop, endBurstTop < 0 ? burstTop : endBurstTop, minOffset, maxOffset, heavyOffsetShare),
                new FairnessSettings(minFreeShare, blockDuplicates, minReadTime, minWarningTime), sequenceChance,
                randomAttacks ?? new AttackDefinition[] { HammerDef(arena) },
                sequences ?? Enumerable.Empty<AttackSequence>());
        }

        // Each step gets the hammer or the spear definition, whichever places it.
        public static AttackSequence Sequence(IArena arena, params (float delay, Placement placement)[] steps)
        {
            return RatedSequence(arena, Intensity.Heavy, 0f, steps);
        }

        public static AttackSequence RatedSequence(IArena arena, Intensity intensity, float unlockDifficulty,
            params (float delay, Placement placement)[] steps)
        {
            AttackDefinition hammer = HammerDef(arena);
            AttackDefinition spear = SpearDef(arena);
            return new AttackSequence("test", intensity, unlockDifficulty, steps.Select(step =>
                new SequenceStep(step.delay, step.placement is SpearPlacement ? spear : hammer, step.placement)));
        }
    }
}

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
        public static AttackTiming Timing => new AttackTiming(1f, 0.5f, 0.25f, 0.25f, 0.5f);

        // A spear one tile long that starts and ends one tile off the arena.
        public static SpearFlight Flight => new SpearFlight(1f, 1f, 1f);

        public const float HitWidth = 0.5f;

        public static TimedStage[] StageList => OneStrike(1f, 0.5f, 0.25f, 0.25f, 0.5f);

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

        public static CoinSettings QuietCoins => new CoinSettings(1e6f, 3f, 1);

        public static CoinSettings Coins(float cooldown = 5f, float minDistance = 3f, int gold = 1)
        {
            return new CoinSettings(cooldown, minDistance, gold);
        }

        public static SpawnSettings QuietSpawn(IArena arena) => Spawn(arena, initialDelay: 1e6f);

        public static SpawnSettings Spawn(IArena arena, float initialDelay = 1f, float startGap = 3f, float endGap = 3f,
            float startMultiplier = 1f, float endMultiplier = 1f, float ramp = 100f, int minBurst = 1, int maxBurst = 1,
            float minOffset = 0f, float maxOffset = 0f, float minFreeShare = 0f, float randomAttackWeight = 1f,
            IEnumerable<RandomAttackOption> randomAttacks = null, IEnumerable<AttackSequence> sequences = null)
        {
            return new SpawnSettings(initialDelay,
                new DifficultyCurve(ramp, startGap, endGap, startMultiplier, endMultiplier),
                minBurst, maxBurst, minOffset, maxOffset, minFreeShare, randomAttackWeight,
                randomAttacks ?? new[] { Option<HammerAttack>() },
                sequences ?? Enumerable.Empty<AttackSequence>());
        }

        public static RandomAttackOption Option<T>() where T : Attack
        {
            bool isSpear = typeof(T) == typeof(SpearRowAttack) || typeof(T) == typeof(SpearColumnAttack);
            return isSpear
                ? new SpearAttackOption(typeof(T), Timing, Flight)
                : new RandomAttackOption(typeof(T), Timing);
        }

        public static SpearRowAttack SpearRow(int row, HorizontalDirection direction, AttackTiming timing, IArena arena)
        {
            return new SpearRowAttack(row, direction, timing, Flight, HitWidth, arena);
        }

        public static SpearColumnAttack SpearColumn(int column, VerticalDirection direction, AttackTiming timing, IArena arena)
        {
            return new SpearColumnAttack(column, direction, timing, Flight, HitWidth, arena);
        }

        public static AttackSequence Sequence(IArena arena, params (float delay, AttackSpec spec)[] steps)
        {
            return new AttackSequence("test", steps.Select(step => new SequenceStep(step.delay, step.spec, Timing)), arena);
        }

        public static HammerSpec Hammer(int x, int y)
        {
            return new HammerSpec(new GridPosition(x, y), HorizontalDirection.LeftToRight);
        }
    }
}

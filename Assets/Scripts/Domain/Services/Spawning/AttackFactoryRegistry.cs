using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Services
{
    // Finds the factory for an attack type. Fewer places to touch when adding an attack
    // is the attack extensibility idea, not this class's job yet.
    public sealed class AttackFactoryRegistry
    {
        private readonly Dictionary<Type, IAttackFactory> _factories = new Dictionary<Type, IAttackFactory>();

        // A spear without a definition in the settings gets no factory.
        public static AttackFactoryRegistry Standard(IArena arena, RandomSource random, SpawnSettings settings, float hitWidth)
        {
            var registry = new AttackFactoryRegistry();

            SpearFlight rowFlight = FlightOf(settings, typeof(SpearRowAttack));
            if (rowFlight != null)
                registry.Register(typeof(SpearRowAttack), new SpearRowAttackFactory(arena, random, rowFlight, hitWidth));

            SpearFlight columnFlight = FlightOf(settings, typeof(SpearColumnAttack));
            if (columnFlight != null)
                registry.Register(typeof(SpearColumnAttack), new SpearColumnAttackFactory(arena, random, columnFlight, hitWidth));

            registry.Register(typeof(HammerAttack), new HammerAttackFactory(arena, random));
            return registry;
        }

        private static SpearFlight FlightOf(SpawnSettings settings, Type attackType)
        {
            SpearFlight found = null;
            foreach (SpearAttackOption option in settings.RandomAttacks.OfType<SpearAttackOption>())
            {
                if (option.AttackType != attackType) continue;
                if (found != null && !found.Matches(option.Flight))
                    throw new ArgumentException($"Two definitions give {attackType.Name} different flights");
                found = option.Flight;
            }
            return found;
        }

        public void Register(Type attackType, IAttackFactory factory)
        {
            _factories[attackType] = factory;
        }

        public bool Knows(Type attackType) => _factories.ContainsKey(attackType);
        public bool Knows(AttackSpec spec) => Knows(AttackTypeOf(spec));

        public Attack CreateRandomAttack(RandomAttackOption option, float multiplier, PlacementRule placement)
        {
            return Get(option.AttackType).CreateRandomAttack(option.Timing.Multiply(multiplier), placement);
        }

        public Attack CreateSpecificAttack(AttackSpec spec, AttackTiming timing)
        {
            return Get(AttackTypeOf(spec)).CreateSpecificAttack(spec, timing);
        }

        private static Type AttackTypeOf(AttackSpec spec)
        {
            return spec switch
            {
                SpearRowSpec => typeof(SpearRowAttack),
                SpearColumnSpec => typeof(SpearColumnAttack),
                HammerSpec => typeof(HammerAttack),
                _ => throw new ArgumentException($"No attack type for {spec}")
            };
        }

        private IAttackFactory Get(Type attackType)
        {
            if (_factories.TryGetValue(attackType, out IAttackFactory factory)) return factory;
            throw new InvalidOperationException($"No factory builds {attackType.Name}");
        }
    }
}

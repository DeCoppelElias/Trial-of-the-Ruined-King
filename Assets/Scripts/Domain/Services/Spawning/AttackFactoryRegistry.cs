using Domain.Models;
using System;
using System.Collections.Generic;

namespace Domain.Services
{
    // Finds the factory for an attack type. Fewer places to touch when adding an attack
    // is the attack extensibility idea, not this class's job yet.
    public sealed class AttackFactoryRegistry
    {
        private readonly Dictionary<Type, IAttackFactory> _factories = new Dictionary<Type, IAttackFactory>();

        public static AttackFactoryRegistry Standard(IArena arena, RandomSource random)
        {
            var registry = new AttackFactoryRegistry();
            registry.Register(typeof(SpearRowAttack), new SpearRowAttackFactory(arena, random));
            registry.Register(typeof(SpearColumnAttack), new SpearColumnAttackFactory(arena, random));
            registry.Register(typeof(HammerAttack), new HammerAttackFactory(arena, random));
            return registry;
        }

        public void Register(Type attackType, IAttackFactory factory)
        {
            _factories[attackType] = factory;
        }

        public bool Knows(Type attackType) => _factories.ContainsKey(attackType);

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

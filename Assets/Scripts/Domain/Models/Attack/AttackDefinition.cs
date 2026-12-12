using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    // The rules of one attack, built at startup from its asset: its stages, where it may
    // go, and how to build it there. See docs/adr/attacks.md.
    public abstract class AttackDefinition
    {
        private readonly TimedStage[] _stages;

        public string Name { get; }
        public IReadOnlyList<TimedStage> Stages { get; }
        protected IArena Arena { get; }

        protected AttackDefinition(string name, IEnumerable<TimedStage> stages, IArena arena)
        {
            Name = name;
            Arena = arena ?? throw new ArgumentNullException(nameof(arena));
            // A copy, so the asset it came from cannot change it after it was checked.
            _stages = stages?.ToArray() ?? throw new ArgumentException($"{name} has no stages");
            Stages = Array.AsReadOnly(_stages);
        }

        // Scales every stage, then holds the floors. Throws when the stages break a rule.
        public AttackStages StagesAt(float multiplier, TimingFloors floors)
        {
            if (floors == null) throw new ArgumentNullException(nameof(floors));
            var scaled = _stages.Select(stage => new TimedStage(stage.Stage, stage.Duration * multiplier)).ToList();
            // Checked before the floors, so broken content is named by its own fault.
            new AttackStages(scaled);
            return new AttackStages(floors.Hold(scaled));
        }

        // Throws when this definition cannot build an attack there.
        public void CheckPlacement(Placement placement)
        {
            if (placement == null) throw new ArgumentException($"{Name} has no placement");
            if (!Accepts(placement)) throw new ArgumentException($"{Name} cannot place a {placement}");
            if (!placement.FitsIn(Arena)) throw new ArgumentException($"{placement} is outside the arena");
        }

        public Attack Build(Placement placement, float multiplier, TimingFloors floors)
        {
            CheckPlacement(placement);
            Attack attack = Create(placement, StagesAt(multiplier, floors));
            attack.Definition = this;
            return attack;
        }

        // Rolls a place the rule allows, or returns null when it leaves none.
        public Attack CreateRandomAttack(float multiplier, TimingFloors floors, PlacementRule rule, RandomSource random)
        {
            AttackStages stages = StagesAt(multiplier, floors);
            var candidates = new List<Attack>();
            foreach (Placement placement in RandomPlacements())
            {
                Attack attack = Create(placement, stages);
                if (rule.Fits(attack)) candidates.Add(attack);
            }
            if (candidates.Count == 0) return null;

            Attack picked = random.Pick(candidates);
            picked.Definition = this;
            return picked;
        }

        public abstract bool Accepts(Placement placement);

        // Every place a random attack may go, in a fixed order so the same seed picks the same one.
        protected abstract IEnumerable<Placement> RandomPlacements();

        protected abstract Attack Create(Placement placement, AttackStages stages);

        public override string ToString() => Name;
    }
}

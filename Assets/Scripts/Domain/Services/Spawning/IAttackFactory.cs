using Domain.Models;

namespace Domain.Services
{
    public interface IAttackFactory
    {
        // Rolls a place for the attack, or returns null when the rule leaves none.
        Attack CreateRandomAttack(AttackTiming timing, PlacementRule placement);

        // Throws when the spec is for another kind of attack.
        Attack CreateSpecificAttack(AttackSpec spec, AttackTiming timing);
    }
}

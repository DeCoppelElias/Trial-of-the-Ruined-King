using Domain.Models;

// An attack asset that also draws its attack. Every attack asset derives from this.
public abstract class AttackDefinitionAsset : AttackDefinitionAssetBase
{
    public abstract IAttackPresentation CreatePresentation(Attack attack, AttackPresentationContext context);

    // Throws when the asset cannot draw its attack, such as when it has no model.
    public abstract void CheckPresentation();
}

# Attack extensibility

Status: planned, see the [roadmap entry](../roadmap/attack-extensibility.md).

## What it does

Makes adding an attack touch a few places instead of about ten across three
assemblies. Each definition asset would create its own gameplay and
presentation factories, one list of definitions would feed both spawning and
presentation, and lookups by C# type would go. It also decides the content
format: how an attack and a sequence are described as assets.

## Why it is interesting

The original vision asks for 3 to 5 distinct attack patterns in the demo, and
today an attack missing from one list is invisible but still deals damage. It is worth
doing before adding a fourth attack.

Adding an attack today touches these places:

1. A domain `Attack` subclass, plus a pattern if the existing ones do not fit.
2. An `IAttackFactory` implementation.
3. A registration line in `PlayerAttacker.InitializeAttackFactories`.
4. The `AttackType` enum and both mapping switches in `AttackFactoryRegistry`.
5. A parameters class for sequence steps.
6. A case in the `AttackSequenceDefinition.Validate` switch.
7. An `AttackDefinitionBase` ScriptableObject subclass.
8. A presentation class, its factory, and visual and audio config assets.
9. A case in the `AttackPresentationFactoryBuilder` switch.
10. The definition asset added to the lists on both `PlayerAttacker` and
    `AttackPresenter` in the scene.

Step 10 fails quietly. An attack missing from the `AttackPresenter` list is
invisible but still deals damage, and the only sign is a log warning.

Random spawns and sequences also describe `spawn this attack here` in
different ways. Random spawns go through `AttackDefinitionBase` and factory
code that picks a placement, sequences through the `AttackType` enum and the
step parameters. If each factory listed every valid placement as parameters
objects, a shared selector could filter them by the
[fairness guarantees](fairness-guarantees.md) and both paths would end in the
same build step. `MeetsFreePercentageRequirement`, copied into all three
factories, would go.

Moving the sequence step parameters to another assembly or a namespace
empties every stored step unless the assets are rewritten too, as the
[ports and adapters](../adr/ports-and-adapters.md) decision explains.

## What it would touch

The attack factories, the sequence definitions, the presentation factories,
and the scene setup.

These cuts go with it:

- The `AttackType` enum, both mapping switches in `AttackFactoryRegistry`, and
  the unused overload `CreateSpecificAttack(parameters, timing)`.
- `IAttackPresentationFactoryBuilder` and its one implementation.
- `SpearPresentationBaseFactory` and its two subclasses, three classes that
  each call one constructor.
- `IAttackDefinition`, which wraps one property of the base class.
- `difficultyRating`, unless the [difficulty curve](difficulty-curve.md) uses
  it, and `_telegraphIndicators` in `SpearPresentationBase`, created and
  cleared but never filled.

`SpearRowAttack` and `SpearColumnAttack` are mostly type tags, but the
presentations read their `Direction`. Merging them pays off only once each
definition creates its own factories.

## Open questions

- Do this before or after [spawning moves into the domain](domain-spawning.md)?
- Keep attacks and sequences as ScriptableObject assets? Keep sequence steps in `[SerializeReference]`? This grill ends in an `attack-content` decision.

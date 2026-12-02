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
2. An `IAttackFactory` implementation and its line in
   `AttackFactoryRegistry.Standard`.
3. An `AttackSpec` subclass and a case in the registry's `AttackTypeOf` switch.
4. A parameters class for sequence steps, a value in the `AttackType` enum, and
   a case in the `AttackSequenceDefinition.ToSpec` switch.
5. An `AttackDefinitionBase` ScriptableObject subclass.
6. A presentation class, its factory, and visual and audio config assets.
7. A case in the `AttackPresentationFactoryBuilder` switch.
8. The definition asset added to the lists in `Run Settings` and on
   `AttackPresenter` in the scene.

Step 8 fails quietly. An attack missing from the `AttackPresenter` list is
invisible but still deals damage, and the only sign is a log warning.

Random spawns and sequences also describe `spawn this attack here` in
different ways. Random spawns go through `AttackDefinitionBase` and factory
code that picks a placement, sequences through the `AttackType` enum and the
step parameters. If each factory listed every valid placement as parameters
objects, a shared selector could filter them by the
[fairness guarantees](fairness-guarantees.md) and both paths would end in the
same build step.

Moving the sequence step parameters to another assembly or a namespace
empties every stored step unless the assets are rewritten too, as the
[ports and adapters](../adr/ports-and-adapters.md) decision explains.

## What it would touch

The attack factories, the sequence definitions, the presentation factories,
and the scene setup.

These cuts go with it:

- The `AttackType` enum, the `AttackTypeOf` switch in `AttackFactoryRegistry`
  and the `ToSpec` switch in `AttackSequenceDefinition`.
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

- Builds on the [spawning in the domain](../adr/domain-spawning.md) decision,
  which moved the factories into the domain in their old shape.
- The [hitbox or graphic](../roadmap/hitbox-or-graphic.md) entry puts the spear's
  flight settings on its definitions. Should every definition hand over its own
  gameplay settings that way?
- Should everything about hits move out of the
  [grid arena](../adr/grid-arena.md) decision into an attack decision?
- Keep attacks and sequences as ScriptableObject assets? Keep sequence steps in `[SerializeReference]`? This grill ends in an `attack-content` decision.

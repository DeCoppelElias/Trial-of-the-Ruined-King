# Sword sweep

Status: idea.

## What it does

A new attack. A sword appears beside one edge of the arena and sweeps across
three tiles of that edge very fast. In the Warning the tile warnings light one by
one in sweep order, so the player reads the direction. In the commit the blade
winds back and glints. In the impact it crosses the three tiles in about 130 ms,
and each tile is a danger tile only while the blade is over it. In the recovery
it follows through and fades.

The [Attack Animation Lab](https://claude.ai/artifact/PVdV7Yqd2TVW1CUGrLUZf9)
prototypes it with adjustable attack stage durations.

## Why it is interesting

It is faster than any current attack and its pattern moves through a single
attack stage, which asks a different read from the player than the spear or the
hammer.

## What it would touch

A new attack, its pattern, domain definition, asset and presentation, as the
[attacks](../adr/attacks.md) decision describes. The effects come from [attack visuals](attack-visuals.md). It is a candidate
for the [new attacks](new-attacks.md) entry.

## Open questions

- At default timing each tile is dangerous for about 30 ms, under two frames at
  60 fps. At the hardest timing that is about 15 ms, less than one step, so a
  tile could never hurt. The [attacks](../adr/attacks.md)
  decision leaves this gap open. Should the hit check cover the time since the
  last step?
- Are the danger windows computed from the swing curve, authored per tile, or
  baked from a collider and an animation in the editor? Either way the
  [grid arena](../adr/grid-arena.md) decision binds them.
- Which edges and which three tiles can it hit, and can it appear in a sequence?
- Which sword model, from the LowPolyRPGWeapons pack or a new one?

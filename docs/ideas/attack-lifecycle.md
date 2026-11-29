# Attack lifecycle

Status: planned, see the [roadmap entry](../roadmap/attack-lifecycle.md).

## What it does

Decides how an attack lives: an attack stage machine through Telegraph, Commit,
Impact and Recovery, with the pattern kept separate. The attack stage says when, the
pattern says where.

## Why it is interesting

Three ideas push on it. [Fairness guarantees](fairness-guarantees.md) wants
the tile warning in the domain, perhaps as its own attack stage.
[Frame rate independence](frame-rate-independence.md) changes how an attack stage
hands leftover time to the next.
[Hitbox or graphic](hitbox-or-graphic.md) asks what leads during Impact.
Settling the lifecycle once keeps those grills small. Grill it after the
[game clock](../adr/game-clock.md), since attack stages run on it.

## What it would touch

The attack model, attack timing, the patterns, and the attack presentations.

## Open questions

- Is the tile warning an attack stage, or data on Telegraph?
- Does an attack stage carry leftover time into the next?
- Are the attack stages fixed for every attack, or can an attack skip or repeat one?
- Which attack stages can hurt? Spears hurt during Commit, hammers during Impact.

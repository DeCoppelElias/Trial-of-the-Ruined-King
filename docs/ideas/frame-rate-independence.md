# Frame rate independence

Status: planned, see the [roadmap entry](../roadmap/frame-rate-independence.md).

## What it does

Makes fast patterns hurt every tile they cross, even when they cross more than
one tile within a single step. The [game clock](../adr/game-clock.md) decision
gives the domain fixed steps, and the
[attack lifecycle](../adr/attack-lifecycle.md) decision carries leftover time
between attack stages, so attacks already last their configured time at any
frame rate.

## Why it is interesting

Mobile is the main target, and phones vary in frame rate far more than a PC
does. A step is 1/60 of a second, so a spear crossing a row faster than one
tile per step skips the tiles between two checks.

## What it would touch

The patterns and the hit check.

## Open questions

- Is this still worth an entry, or does it fold into [hitbox or graphic](hitbox-or-graphic.md), which asks the same question?

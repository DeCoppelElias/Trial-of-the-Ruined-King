# Fairness guarantees

Status: planned, see the [roadmap entry](../roadmap/fairness-guarantees.md).

## What it does

Turns the fairness goal into rules the game enforces in one place, for example
a minimum number of free tiles, a safe tile always within reach, and a minimum
tile warning time.

## Why it is interesting

Today every attack's Warning lasts 0.25 seconds, about 0.075 seconds at
maximum difficulty. Random attacks can also cover the whole arena: the free
tile check looks only at the new attack's tiles, never at the arena.

The [attacks](../adr/attacks.md) decision makes the tile
warning time the length of the Warning stage, so a minimum can be enforced in
the domain. Covered area alone says little about fairness: an attack can cover
the whole arena over ten seconds and still be fair. The guarantees should
judge when each tile is dangerous, which patterns can answer per Impact.

## What it would touch

The attack factories, attack timing, tile tracking, and the tile warning
presentation.

## Open questions

- Which guarantees, and what numbers?
- Do the guarantees hold at every difficulty, or relax at the top?
- What is the minimum Warning length, and does the difficulty multiplier scale it?
- Is there a grace window, a hit held for a few steps and forgiven when the
  player leaves the tile in that time? It would apply when danger arrives
  under a standing player, never when the player steps into a live Impact.
  It changes the hits in the [attacks](../adr/attacks.md) decision, and is
  tuned together with the hit width, which already forgives some late dodges
  against attacks that move.
- Placement checks each attack's whole lifetime area, under the
  [spawning in the domain](../adr/domain-spawning.md) decision. Should it check
  when each tile is dangerous instead, allowing attacks that share a tile at
  different times and blocking ones that strike together?

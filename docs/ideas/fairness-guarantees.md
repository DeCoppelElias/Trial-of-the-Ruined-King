# Fairness guarantees

Status: idea.

## What it does

Turns the fairness goal into rules the game enforces in one place, for example
a minimum number of free tiles, a safe tile always within reach, and a minimum
tile warning time.

## Why it is interesting

Today the tile warning is 25% of the spear telegraph and 10% of the hammer
telegraph, about 0.125 seconds for both at maximum difficulty. Random attacks
can also cover the whole arena: the free tile check looks only at the new
attack's tiles, never at the arena. Tile tracking forgets a tile shared by two
attacks once one of them ends, so later spawns treat it as free.

The [attack lifecycle](../adr/attack-lifecycle.md) decision makes the tile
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

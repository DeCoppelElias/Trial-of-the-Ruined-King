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
attacks once one of them ends, so later spawns treat it as free. When the tile
warning starts is hardcoded in the presentation, though it decides fairness.

## What it would touch

The attack factories, attack timing, tile tracking, and the tile warning
presentation.

## Open questions

- Which guarantees, and what numbers?
- Do the guarantees hold at every difficulty, or relax at the top?
- Is the tile warning its own attack stage? Settled by the [attack lifecycle](attack-lifecycle.md), grilled first.

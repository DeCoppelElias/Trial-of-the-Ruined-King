# Hitbox or graphic

Status: planned, see the [roadmap entry](../roadmap/hitbox-or-graphic.md).

## What it does

Makes the spear hurt a tile when the spear is there. The domain leads, as the
[grid arena](../adr/grid-arena.md) decision says, so it owns the spear's flight
and is the one source of truth for where the spear is.

Settings: the player's hit width, from 0 to 1 and starting at 0.5, in
`Run Settings`. On each spear definition, in tiles, the spear's length 1.18,
its distance before the arena 0.75 (edge to tip at the start of the Impact)
and its distance after the arena 1.37 (edge to tail at the end). A sequence's
spears use the definition of their type. The distances count from the arena
rectangle's edge, whatever tiles are missing. A negative distance, a length of
0 or less, a hit width outside 0 to 1 or a missing definition stops the game
from starting.

The spear fades once its tail has left the arena or at 90% of the flight,
whichever is later. The hammer, the tile warning and the player's graphic stay
as they are.

## Why it is interesting

Today the danger moves evenly over the arena while the graphic flies a longer
path. The first tile hurts before the spear reaches it. The last tile is
harmless with the spear on it, then hurts after the spear has left. Both break
the fairness goal directly.

## What it would touch

The spear pattern, the spear presentation, and hit checks.

## Open questions

- Builds on the [grid arena](../adr/grid-arena.md) decision and the [attack lifecycle](../adr/attack-lifecycle.md) decision.
- Tune the hit width by playing.

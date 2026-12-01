# Hitbox or graphic

Status: planned, see the [roadmap entry](../roadmap/hitbox-or-graphic.md).

## What it does

Decides which one leads for the spear: either the danger tile follows the
spear's real position, or the spear's path is fitted to the danger timing.
Either way there is one source of truth for where the spear is.

## Why it is interesting

Today the hitbox runs ahead of the graphic, so players get hit by a spear that
has visibly not reached them. That breaks the fairness goal directly.

## What it would touch

The spear pattern, the spear presentation, and hit checks.

## Open questions

- Should a fast attack check every tile it crossed since the last tick?
- Builds on the [grid arena](../adr/grid-arena.md) decision and the [attack lifecycle](../adr/attack-lifecycle.md) decision.

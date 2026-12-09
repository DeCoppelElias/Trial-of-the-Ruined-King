# Grace window

Status: idea.

## What it does

Holds a hit for a few steps when danger arrives under a standing player, and
forgives it when the player leaves the tile in that time. It never applies
when the player steps into a live Impact.

## Why it is interesting

It forgives a dodge that was a frame late, which makes the game feel fair
without making attacks slower.

## What it would touch

The hits in the [attacks](../adr/attacks.md) decision, and the hit check.

## Open questions

- How many steps?
- How does it tune together with the hit width, which already forgives some
  late dodges against attacks that move?

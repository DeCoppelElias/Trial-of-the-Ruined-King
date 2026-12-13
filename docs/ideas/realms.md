# Realms

Status: idea.

## What it does

A run moves through realms, each with its own environment and set of attacks,
every so many points. Higher scores unlock new or harder realms.

## Why it is interesting

It gives a run short term goals and keeps it fresh, and it gives a high score
something to unlock.

## What it would touch

The arena's look, which attacks can spawn, and what the player has unlocked.

## Open questions

- How many points between realms, and does difficulty reset on entering one?
- Do realms bring mechanical twists such as slippery floors, destructible
  tiles, hazards or obstacles?
- Is a realm chosen at the start of a run, or reached during it?
- In the [King story](king-story.md), each realm could be a place from the
  King's life with his wife, one of the memories he is losing.
- `GameBootstrap` puts the player on the middle tile without checking it is
  floor. A realm with missing tiles needs a start tile that is.
- Sequence assets place their attacks at fixed tiles, rows and columns, so a
  sequence only fits the arena size it was written for. A realm with another
  arena needs its own sequences, or placements relative to the arena such as
  the last row or the far edge. Each attack definition is also built for one
  arena, so changing arenas during a run means rebuilding them.

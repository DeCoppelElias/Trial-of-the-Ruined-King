# Small fixes

Status: idea.

## What it does

Collects fixes too small for an entry of their own, so they can be done
together in one pass. Each one goes in the list below until it is fixed.

- `DeathPresenter` subscribes to the game state's changes and never
  unsubscribes, and other presenters likely do the same. The
  [events](../adr/events.md) decision says a subscription ends with whichever
  side goes first.

## Why it is interesting

Each fix is cheap, but none is worth a grill and a branch alone. Kept in one
place, they are not lost.

## What it would touch

Whatever each fix names.

## Open questions

- When a pass is due, and whether it waits for a related entry.

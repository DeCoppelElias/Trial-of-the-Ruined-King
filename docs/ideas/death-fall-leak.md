# Death fall leak

Status: planned, see the [game over flow](../roadmap/game-over-flow.md) roadmap
entry.

## What it does

Fixes a bug in the player's death fall. The fall runs for its whole length in
real time and is never stopped, so it keeps turning whatever player body
exists until it ends.

## Why it is interesting

Quitting to the menu during the fall and starting a new run before it ends
either throws an error, when no player exists at that moment, or tips the
new run's player toward lying flat.

## What it would touch

`PlayerPresenter`, which starts the fall and destroys the player.

## Open questions

- None. The fall keeps a handle that destroying the player stops, and it
  turns only the body it started on.

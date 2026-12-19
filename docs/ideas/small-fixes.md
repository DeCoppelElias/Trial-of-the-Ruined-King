# Small fixes

Status: idea.

## What it does

Collects fixes too small for an entry of their own, so they can be done
together in one pass. Each one goes in the list below until it is fixed.

- `ArenaSpace.WorldToGrid` rounds a position down, while tile centres sit on
  whole numbers. A position just below a tile's centre maps to the
  neighbouring tile, so a sinking player or weapon can take the wrong tile's
  fall timing (`PlayerPresenter.DestroyPlayer` and
  `AttackPresenter.SinkThenDestroy`). Rounding to the nearest tile fixes it,
  with a test for a position just below a centre.

## Why it is interesting

Each fix is cheap, but none is worth a grill and a branch alone. Kept in one
place, they are not lost.

## What it would touch

Whatever each fix names.

## Open questions

- When a pass is due, and whether it waits for a related entry.

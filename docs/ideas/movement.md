# Movement

Status: planned, see the [roadmap entry](../roadmap/movement.md).

## What it does

Makes a move feel instant and land where the player meant. The graphic slides
at once, with no wind-up and no landing bounce. The cooldown and the input
buffer move into the domain, input reads only newly pressed directions, and a
blocked move shows a bump.

## Why it is interesting

Dodging is the whole game, and the fairness goal asks that every death feel
like the player's fault. Today `PlayerPresenter` waits 0.05 seconds before
sliding, so the player looks stuck on a tile the domain has already left. The
cooldown and the buffer live in `PlayerMovement` on `WaitForSeconds`, outside
what a seed and its inputs repeat. Rolling from one key to the next moves the
wrong way, a stick moves again on every wobble, and a press during hit stop is
lost.

## What it would touch

`RunFlow`, `PlayerService`, `RunSettings`, `PlayerMovement` and
`PlayerPresenter`.

## Open questions

None. The grill settled them in the [movement](../adr/movement.md) decision.

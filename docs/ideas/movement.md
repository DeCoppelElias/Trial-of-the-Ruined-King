# Movement

Status: idea.

## What it does

Decides how a move feels and how much leeway a dodge gets against attacks. A
grace window could hold a hit for a few tens of milliseconds of game time and
forgive it when the player steps off the tile in that time.

## Why it is interesting

Dodging is the whole game, and the fairness goal asks that every death feel
like the player's fault. Pressing the key just as a tile turns deadly is the
death that feels unfair. A forgiven hit could also be shown as a near miss for
[King commentary](king-commentary.md).

Today the domain moves the player at once, and `PlayerPresenter` waits 0.05
seconds before sliding for 0.15 seconds, so the player looks stuck on the old
tile. The 0.1 second cooldown between moves and the buffered input live in
`PlayerMovement` on `WaitForSeconds`, outside the domain, so they are not part
of what a seed and its inputs repeat.

## What it would touch

`PlayerService`, `RunFlow`, `PlayerMovement` and `PlayerPresenter`.

## Open questions

- How long is the grace window, if any? Tune it by playing, after
  [hitbox or graphic](hitbox-or-graphic.md), so it does not hide a spear that
  hits early.
- Should the wind-up before the slide go?
- Do the move cooldown and the input buffer move into the domain?
- Can a move reach further than the four neighbours, such as diagonals or a
  dash of two tiles?
- What does a blocked move do: nothing, a bump, or a buffered retry?
- The [grid arena](../adr/grid-arena.md) decision holds what a move cannot
  change.

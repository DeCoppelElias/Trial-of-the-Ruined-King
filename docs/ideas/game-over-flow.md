# Game over flow

Status: planned, see the [roadmap entry](../roadmap/game-over-flow.md).

## What it does

Redesigns the whole stretch from the killing hit back into a run, as its grill
settled it. The concepts it weighed are drawn and animated on a
[design canvas](https://claude.ai/artifact/SwPZEdy8Vx5F47nn7H55XJ). The one
chosen is called The Verdict.

1. On the killing hit, game time ramps to a stop over about 0.3 seconds of
   real time, so the attack visibly finishes its cut. It replaces hit stop
   for that hit.
2. The arena then drains to grey. Only the player and the killing attack keep
   their colour, so the cause of the death is plain.
3. A stone tablet rises in its own space below the arena, never over a tile.
   It shows the score, the best and the gold the run earned, with Retry and
   Menu. A new best gets a gold border, `New best` and a glowing score, with
   no delay.
4. A newly pressed direction, a swipe or the Retry button retries, from the
   moment the tablet is up. The Menu button, Escape or Back leaves. A
   direction never means Menu.
5. Every run ending crumbles the arena: the tablet sinks, and the grey arena
   falls into the dark in the reverse of the build order, taking the attack
   and the player with it. A beat of darkness follows.
6. The Intro then builds the arena in full, as it does from the menu, and the
   player appears on the start tile.

The space above the arena stays free for a line from the King, which
[King commentary](king-commentary.md) fills. The King's eyes lighting up
belongs to the [look and feel review](look-and-feel-review.md).

In the domain, a new intent retries from `GameOver` to `Intro` and shares one
cleanup step with ending the run. The holds this needs follow the
[game clock](../adr/game-clock.md) decision, which also settles the
[time holds in the domain](domain-time-holds.md) idea.

## Why it is interesting

A dodging game lives on short runs, and the stretch between a death and the
next run is where a demo loses players. It is also the moment a death has to
feel like the player's own fault, which the grey-out shows without extra
explanation.

## What it would touch

`GameStateService`, `RunFlow` and `RunSettings`, the death and hit
presenters, the arena and player presenters, `RunIntroPresenter`, the input
adapter, and the game over screen.

## Open questions

None left.

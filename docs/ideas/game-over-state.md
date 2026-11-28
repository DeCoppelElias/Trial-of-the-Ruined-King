# Game over state

Status: planned, see the [roadmap entry](../roadmap/game-over-state.md).

## What it does

Adds the `Death` and `GameOver` states that the
[game state](../adr/game-state.md) decision already names. Today death is
purely visual and the run keeps simulating. `Death` stops hits and spawning the
moment the player dies, and `GameOver` is the screen after the death sequence,
still inside the run, which the player leaves with Retry or Menu. Retry ends
the run and starts a new one at `Intro`, never passing through `MainMenu`.

## Why it is interesting

It fixes every hit after death triggering death again (B1) and most of the
spawning that ignores the game clock (B5) at the root, instead of patching each
one. The [events](../roadmap/events.md) entry already stops score after death.
See the [attack system review](../attack-system-review.md), topic 1.

A death happens inside a move or a step, so `RunFlow` calls an intent on
`GameStateService`, such as `PlayerDied`, to move from `Playing` to `Death`.
`GameStateService` listening to `OnPlayerDied` instead would be a chain the
[events](../adr/events.md) decision forbids. Once `Death` exists, the alive
check in `RunFlow.Move` goes, since `Playing` already means the player is
alive.

Until this is built, `DeathPresenter` raises an event when its death sequence
ends and `Bootstrap` routes it to `ShowGameOver`, because the
[ports and adapters](../adr/ports-and-adapters.md) decision bars presentation
from referencing `UI`. That bridge is also the one place the code breaks the
[composition root](../adr/composition-root.md) decision, which says the root
subscribes nothing. This entry replaces it: `DeathPresenter` reports the end of
the sequence to `GameStateService`, which moves from `Death` to `GameOver`, and
the UI reacts to that change.

## What it would touch

`GameStateService`, `RunFlow`, the player's death, saving the high score,
spawning, the death presentation and the game over screen.

## Open questions

- Does the death slow motion run inside `Death`, or start before it?

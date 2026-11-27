# Game over state

Status: planned, see the [roadmap entry](../roadmap/game-over-state.md).

## What it does

Adds a state for when the player has died. Today the game only knows the main
menu and gameplay, so death is purely visual and the run keeps simulating. A
game over state would stop hits and spawning the moment the player dies.

## Why it is interesting

It fixes every hit after death triggering death again (B1) and most of the
spawning that ignores the game clock (B5) at the root, instead of patching each
one. The [events](../roadmap/events.md) entry already stops score after death.
See the [attack system review](../attack-system-review.md), topic 1.

Until this is built, `DeathPresenter` raises an event when its death sequence
ends and `Bootstrap` routes it to `ShowGameOver`, because the
[ports and adapters](../adr/ports-and-adapters.md) decision bars presentation
from referencing `UI`. This entry replaces that bridge.

That bridge is also the one place the code breaks the
[composition root](../adr/composition-root.md) decision, which says the root
subscribes nothing. Removing it brings the code in line.

## What it would touch

The game states, the player's death, saving the high score, spawning,
and the death presentation.

## Open questions

- Does the death slow motion run inside the game over state or before it?
- Built on the [game state](game-state.md) model, grilled first.

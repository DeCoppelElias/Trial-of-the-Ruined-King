# Game over state

Status: done.

Builds the game over state idea. It grows the
[game state](../adr/game-state.md) decision with the `Death` and `GameOver`
states, then the code changes to follow it fully. It depends on the
[game state](game-state.md). It is bound by the decisions of every entry it
depends on. It replaces the bridge in `Bootstrap` from `DeathPresenter` to
`ShowGameOver`.

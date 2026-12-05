# Game over flow

Status: not started.

Builds the [game over flow](../ideas/game-over-flow.md) idea. Its grill settles what the idea leaves
open, then the code is built to follow it. It is bound by the [game state](../adr/game-state.md) and [game clock](../adr/game-clock.md) decisions, and its grill also weighs the [time holds in the domain](../ideas/domain-time-holds.md) idea. It also fixes the
[death fall leak](../ideas/death-fall-leak.md), since a retry makes it easier to hit. It depends on the
[movement](movement.md). It is bound by the decisions of every entry it depends on.

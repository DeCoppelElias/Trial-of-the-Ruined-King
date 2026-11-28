# Player port setters

Status: idea.

## What it does

Narrows `IPlayerService` so adapters can read the player's score, high score,
gold and health but no longer set them or deal damage.

## Why it is interesting

Today the port gives every adapter a setter for `Score`, `HighScore` and
`Gold`, and `DamagePlayer`. Any presenter could change the score or hurt the
player, and nothing in the code would show it. The
[ports and adapters](../adr/ports-and-adapters.md) decision keeps the rules in
the domain, and these setters let them leak out.

## What it would touch

`IPlayerService`, `PlayerService`, the adapters that use the port, and the
domain tests.

## Open questions

- Does any adapter set these today, and where would that call move?
- Does the read side split into its own port, as the game state did?

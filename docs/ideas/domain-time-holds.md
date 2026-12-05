# Time holds in the domain

Status: planned, see the [game over flow](../roadmap/game-over-flow.md) roadmap
entry. The [game clock](../adr/game-clock.md) decision now holds the rule.

## What it does

Moves the length of hit stop and of the death's slow motion out of the
presenters and into the domain, which requests those clock holds itself on a
hit and a death. The lengths then join the root's `RunSettings` asset.

## Why it is interesting

`PlayerHitPresenter` holds the hit stop length and `DeathPresenter` the slow
motion and death lengths, because the presenters request the holds today.
These lengths change gameplay timing, since attacks and spawning run on game
time, so a presenter decides how a run plays. Same-seed runs also depend on
them, while a presenter setting can change them unseen.

## What it would touch

`PlayerHitPresenter`, `DeathPresenter`, `RunFlow`, `GameStateService`, and
`RunSettings`.

## Open questions

None left. `RunFlow` requests hit stop and `PlayerDied` the death's ramp.

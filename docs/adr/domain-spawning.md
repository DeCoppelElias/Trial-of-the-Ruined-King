# Spawning in the domain

Spawning waves and placing coins are steps in `RunFlow.Step`, counted in game
time, so they stop in every pause and slow in slow motion like the attacks
they spawn. Both start in `FinishIntro` and stop in `PlayerDied`, so attacks
already in play finish during a death but nothing new arrives. `EndRun` stops
them too, since a quit from the intro or from play never passes through
`PlayerDied`.

## Waves

A wave is never cancelled. While a wave is still spawning the spawn timer does
not count, and the gap to the next wave counts from the moment its last attack
spawned. A sequence therefore always plays whole, which it must since it is
designed to be learned, and a long sequence pushes the next wave back. A fixed
cadence with overlapping waves was rejected because two sequences on top of
each other make screens no one designed or checked for fairness.

A wave that rolls a sequence waits until no active attack can still hurt
before its first attack spawns, so the gap before a sequence can stretch. The
[fairness](fairness.md) decision says why.

How the difficulty rises and what a wave's Intensity does are in the
[difficulty and intensity](difficulty-and-intensity.md) decision. A wave reads
the difficulty and its Intensity once when it is due and keeps them to its
end, for every step delay, every attack's stages and the offsets inside a
burst. A
sequence then plays exactly as authored, scaled evenly before the floors.

## Exact spawn times

Every spawn happens at its exact scheduled game time, not at the step it
falls in. Within a step, existing attacks advance by the whole step first.
The spawner then creates every attack scheduled within the step and advances
each one by the time between its scheduled moment and the end of the step.
The whole step is in the [game state](game-state.md) decision.

```
step:        0 ms ........ 10 ms .......... 16.7 ms
                           ^ attack scheduled here
advance, then spawn:  advanced by 16.7 - 10 = 6.7 ms   exact
spawn, then advance:  advanced by the whole 16.7 ms     10 ms too old
```

Two attacks scheduled together then stay together whatever the step
boundaries, which the [attacks](attacks.md) decision's
carried leftover time is there for. Spawning before the advance was rejected:
the advance would move the new attack by the whole step, and keeping it exact
would need a start delay on every attack that nothing else uses. A new attack
is still checked for hits in the step it spawns, since the check comes last.

A coin has no timeline, so it is placed on the step its timer crosses.
Placing it after the attacks fixes the order of every roll from `runRandom`
within a step, which the [randomness](randomness.md) decision needs.

## Placement

A random attack is placed against the attacks active at that moment, which
the spawner asks `AttackService` for rather than tracking itself. The rules
it must pass are in the [fairness](fairness.md) decision.

## Settings and assets

The spawner, the attack definitions and the sequences are plain domain
models. The root builds them from one `RunSettings` asset, under the
[composition root](composition-root.md) decision. What a broken attack or
sequence asset does is in the [attacks](attacks.md) decision.

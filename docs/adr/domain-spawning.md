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

The difficulty is a level from 0 to 1 read from the game time since
`FinishIntro`, and both the gap and the attack timing multiplier come from
it. A wave reads the level once when it starts and keeps it to its end, for
every step delay, every attack's stages and the offsets inside a burst. A
sequence then plays exactly as authored, scaled evenly.

## Exact spawn times

Every spawn happens at its exact scheduled game time, not at the step it
falls in. Each step runs in this order:

1. Existing attacks advance by the whole step.
2. The spawner creates every attack scheduled within the step and advances
   each one by the time between its scheduled moment and the end of the step.
3. A coin is placed if its timer ran out.
4. Hits are checked.

```
step:        0 ms ........ 10 ms .......... 16.7 ms
                           ^ attack scheduled here
advance, then spawn:  advanced by 16.7 - 10 = 6.7 ms   exact
spawn, then advance:  advanced by the whole 16.7 ms     10 ms too old
```

Two attacks scheduled together then stay together whatever the step
boundaries, which the [attack lifecycle](attack-lifecycle.md) decision's
carried leftover time is there for. Spawning before the advance was rejected:
the advance would move the new attack by the whole step, and keeping it exact
would need a start delay on every attack that nothing else uses. A new attack
is still checked for hits in the step it spawns, since the check comes last.

A coin has no timeline, so it is placed on the step its timer crosses.
Placing it after the attacks fixes the order of every roll from `runRandom`
within a step, which the [randomness](randomness.md) decision needs.

## Placement

A random attack is placed against the area of every active attack, which the
spawner asks `AttackService` for at that moment rather than tracking itself.
At least the set share of the new attack's own area must lie outside it.
Sequence attacks skip the check, since their tiles are authored. The area is
each attack's whole lifetime, not the tiles in danger now, which is coarse
in both directions. Placing by when each tile is dangerous is the
[fairness guarantees](../ideas/fairness-guarantees.md) idea.

## Settings and assets

The spawner, the attack factories and the sequences are plain domain models.
The root builds them from one `RunSettings` asset, under the
[composition root](composition-root.md) decision. Building a sequence or
attack definition validates it at the weakest and the strongest difficulty
and throws when it is broken, so a bad asset stops the game from starting
rather than playing without it, as the attack lifecycle decision does for
stage lists.

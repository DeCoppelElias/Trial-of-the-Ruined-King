# Spawning in the domain

Status: planned, see the [roadmap entry](../roadmap/domain-spawning.md).

## What it does

Moves wave and sequence scheduling out of Unity coroutines and into a domain
service driven by the game's own clock. Attacks already run on that clock;
spawning does not.

## Why it is interesting

Waves wait on Unity time while attacks run on game time, so spawning carries
on through hit stop and the slow motion of a death, and sequence steps drift
from the attacks they should line up with. Moving it gives one clock for
everything and makes the spawner testable without PlayMode. `PlayerAttacker`
holds the difficulty curve, wave cadence, sequence playback, placement rules
and tile tracking. It would split into those parts and be left as a thin
adapter passing inspector settings in.

Under the [events](../adr/events.md) decision, spawning is a step, since its
rolls must come in a fixed order. It moves into `RunFlow.Step`, which the
[events](../roadmap/events.md) entry adds.

Starting and stopping spawning are steps as well. Today `PlayerAttacker`
starts on the change to `Playing` and stops on the change to `MainMenu`,
because the domain cannot call an adapter. Once spawning is in the domain,
`GameStateService` starts it in `FinishIntro` and stops it in `EndRun`, as the
[game state](../adr/game-state.md) decision has every transition call its
steps.

`CoinCreator` has the same problem. It places a coin from the `OnTick` event
and rolls `runRandom` to do it, so placing coins is a step too and moves with
the rest of spawning.

## What it would touch

`PlayerAttacker`, the domain services, the sequence definitions, and the tests.

## Open questions

- Does a new wave cancel the one still playing? This ties into the
  [difficulty curve](difficulty-curve.md).
- Which clock does spawning run on? Settled by the [game clock](../adr/game-clock.md), grilled first.

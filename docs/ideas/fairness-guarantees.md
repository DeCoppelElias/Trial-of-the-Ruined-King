# Fairness guarantees

Status: planned, see the [roadmap entry](../roadmap/fairness-guarantees.md).

## What it does

Turns the fairness goal into rules the game enforces in one place: random
attacks keep a share of the arena free and never repeat an active placement,
a sequence waits for a quiet arena, and every attack keeps a minimum read time
and warning time at the hardest difficulty.

## Why it is interesting

Today the warning time is 0.125 seconds for a spear at maximum difficulty,
and random attacks can cover the whole arena: the placement check looks only
at the new attack's tiles, never at the arena.

## What it would touch

The attack spawner, the run settings, the spear asset's timing, and a check
that warns at startup and runs in the tests.

## Open questions

None left. The [fairness](../adr/fairness.md) decision holds the answers.
Ideas that came out of the grill and were left for later:
[escape check](escape-check.md), [attack overlap](attack-overlap.md),
[grace window](grace-window.md), [travel time](travel-time.md) and
[sequence wait](sequence-wait.md).

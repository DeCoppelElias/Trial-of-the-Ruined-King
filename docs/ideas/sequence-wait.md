# Sequence wait

Status: idea.

## What it does

Lets a sequence start while leftover attacks can still hurt, as long as they
stop hurting before the sequence's own first danger. The wait then covers
only the leftovers that would overlap the sequence's dangerous part.

## Why it is interesting

The [fairness](../adr/fairness.md) decision makes a sequence wait until no
active attack can still hurt. A sequence usually spends its first moments
telegraphing, so leftovers that end in that time never meet it, and the wait
stretches the gap for nothing.

## What it would touch

The wave start in the spawner, which would need each sequence's time to its
first danger at the wave's multiplier.

## Open questions

- Is it enough that leftovers end before the first danger, or must they end
  before the sequence's first tile warning, so the player is never reading
  both?

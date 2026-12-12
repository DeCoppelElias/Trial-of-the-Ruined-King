# Travel time

Status: idea.

## What it does

Counts the time an attack travels inside its Impact before a tile hurts. Each
pattern would report how long into an Impact its first danger begins, and the
timing floors would add it to the warning time and read time.

## Why it is interesting

The [fairness](../adr/fairness.md) floors are sums of stage lengths, so they
ignore travel. A spear crossing a row reaches its first tile about 0.03
seconds into its Impact at the hardest difficulty, time the check does not
credit. That is small today, but an attack that travels for long before it
hurts would fail a floor it really meets.

## What it would touch

The patterns and the fairness check.

## Open questions

- Does the first tile reached decide it, or each tile on its own?

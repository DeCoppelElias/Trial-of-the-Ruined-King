# Density past the top

Status: idea.

## What it does

Keeps the gap shrinking slowly after Difficulty reaches its top, down to a
hard minimum, while the timing stays where it is.

## Why it is interesting

A practised player plays the top for as long as they survive. If they
survive too long, waves that keep coming closer add pressure without breaking
the [fairness](../adr/fairness.md) floors, and the free share stops the arena
from filling up.

## What it would touch

The difficulty curve and the run settings.

## Open questions

- Does play show strong players surviving too long?
- Is harder content enough, so this is never needed?

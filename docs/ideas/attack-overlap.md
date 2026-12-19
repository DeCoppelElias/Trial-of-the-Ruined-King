# Attack overlap

Status: idea.

## What it does

Keeps the graphics of random attacks apart. Each attack names a main tile
where its graphic sits, and a random attack is never placed so that its
graphic covers another active attack's main tile.

## Why it is interesting

A spear flying through a hammer's head may hide one attack behind the other,
and the design goal says an attack is never unreadable. Whether it does is
unknown until the [attack visuals](attack-visuals.md) settle.

## What it would touch

The attack definitions and random placement, next to the rules in the
[fairness](../adr/fairness.md) decision.

## Open questions

- Is overlap a real problem? The before captures of the
  [visual direction](../adr/visual-direction.md) should show it first.
- What is the main tile of an attack that moves? For a spear it could be the
  first tile it reaches rather than its whole line, which would block most
  hammers on a small arena.

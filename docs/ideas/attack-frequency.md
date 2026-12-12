# Attack frequency

Status: idea.

## What it does

Sets when and how often each attack appears in random waves. Each attack
gets an unlock difficulty, the Difficulty from which it can appear, and a weight
for how often it is picked.

## Why it is interesting

Random attacks are picked evenly, so with a spear and a hammer half of all
random attacks are hammers. With more attacks, a new one should appear rarely
at first and more often later, the way sequences unlock under the
[difficulty and intensity](../adr/difficulty-and-intensity.md) decision.

## What it would touch

The attack assets, the run settings and random spawning.

## Open questions

- Is it needed before the [new attacks](new-attacks.md) entry adds a third
  attack?
- Does a weight change with Difficulty or Intensity, such as more hammers in
  heavy waves?

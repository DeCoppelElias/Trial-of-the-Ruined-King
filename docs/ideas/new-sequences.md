# New sequences

Status: planned, see the [roadmap entry](../roadmap/new-sequences.md).

## What it does

Adds about six sequences, so every Intensity has at least two sequences
unlocked from the start. Some mix spears and hammers, such as a hammer on one
side while a spear sweeps the open column, so the safe tile moves.

## Why it is interesting

The [difficulty and intensity](../adr/difficulty-and-intensity.md) decision
picks a sequence by its Intensity and falls back to a burst when none fits.
With seven sequences, only two of them light, most sequence rolls early in a
run become bursts. No sequence mixes the two attacks yet.

## What it would touch

New sequence assets with their Intensity and unlock difficulty, made by an editor
tool that is deleted afterwards, and the run settings.

## Open questions

- Which designs? Each is drawn as a grid timeline for approval first.
- Does the rating guide, the fewest safe tiles and the marked area over time,
  become a test or stay a guide?
- A mixed sequence that strikes in sync must keep its attacks above the
  [fairness](../adr/fairness.md) floors at the fastest timing. Which designs
  does that rule out?

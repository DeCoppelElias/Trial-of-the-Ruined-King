# Escape check

Status: idea.

## What it does

Judges a random placement by whether the player can still get out. A search
over tiles and moves, one per move cooldown, asks whether the player can walk
from their tile to safety and stay safe until every active attack is over.
A tile is off limits from the moment its tile warning shows until its Impact
ends, and the player cannot react to a warning before a reaction allowance has
passed.

## Why it is interesting

The [fairness](../adr/fairness.md) decision counts free tiles over each
attack's whole lifetime. That rejects attacks that share a tile at different
times and accepts a free tile the player cannot reach in time. One spear on
every row, staggered, leaves free tiles at every moment, and only a search
over time tells whether a route through them exists.

## What it would touch

Random placement in the spawner, and the patterns, which already answer their
danger tiles at a point in an Impact.

## Open questions

- What reaction allowance, and does it replace the warning time floor?
- How far ahead does the search look, and does its cost stay small on a
  larger arena?
- Should it also check sequences at startup, from every tile the player could
  stand on?

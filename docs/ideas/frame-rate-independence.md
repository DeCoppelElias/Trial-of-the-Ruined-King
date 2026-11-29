# Frame rate independence

Status: planned, see the [roadmap entry](../roadmap/frame-rate-independence.md).

## What it does

Makes attacks last exactly their configured time at any frame rate, by
carrying leftover time into the next attack stage. Fast spears would also check
every tile they crossed since the last tick, since below about 15 fps a spear
can skip a tile.

## Why it is interesting

Mobile is the main target, and phones vary in frame rate far more than a PC
does. Today a 1.40 second spear lasts 1.47 seconds at 30 fps.

## What it would touch

The attack stage timing, and the spear pattern.

## Open questions

- It shifts every attack's timing slightly. Retune afterwards, or accept it?
- The [game clock](../adr/game-clock.md) decision gives the domain fixed steps. Leftover time between attack stages is an attack stage question. Grill after the [attack lifecycle](attack-lifecycle.md).

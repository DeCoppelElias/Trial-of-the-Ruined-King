# Fairness

Which fairness rules the game enforces, and which it leaves to the author.

## Scope

The game enforces fairness only where no one authors the result: random
attacks combining on the arena, and the difficulty multiplier shrinking an
attack's timing. A single attack's look and a sequence are judged by their
author. Rules for authored content would either reject designs that were
checked by hand or need a check far heavier than the problem.

## Random placement

A random attack is placed only where two rules hold against every active
attack that can still hurt. An attack past its last Impact cannot, so it is
ignored.

- It does not cover exactly the tiles of an active attack, so a second spear
  down the same row is blocked whichever way it flies. This rule can be
  turned off.
- After it is placed, at least a set share of the arena's floor tiles lies
  outside every active attack's area, rounded up to whole tiles. The share starts at
  25%.

An attack's area is its whole lifetime, which overcounts a tile that is only
dangerous for a moment. Judging when each tile is dangerous was rejected as
more than the game needs for now. Overlap between attacks is allowed, since
two attacks on the same tiles leave more of the arena free. A random attack
that fits nowhere is dropped.

## Sequences

Sequence attacks skip the placement rules, since their tiles are authored and
checked by hand. A sequence starts only when no active attack can still hurt,
so the arena it was checked on is the one it plays on. The wait is in the
[spawning in the domain](domain-spawning.md) decision.

## Timing floors

Two floors hold for every attack at every timing multiplier.

- Read time, from an attack spawning to its first Impact, is at least 0.5
  seconds: one choice reaction to see what spawned and pick a direction.
- Warning time, the Warning and Commit since the last Impact or Recovery,
  before each Impact, is at least 0.2 seconds: a reaction to the exact tiles
  and one move, with a little margin.

Both are sums of stage lengths. Travel inside an Impact before a tile hurts
is not counted, which is conservative and small for every current attack.

The game holds the floors itself. After the multiplier scales an attack's
stages, a warning time under its floor is lengthened in the Warning before
that Impact, or in the last Commit when no Warning came since the last Impact,
and a read time still under its floor is lengthened in the
Telegraph. An attack is authored at its natural length, so it plays as written
early in a run and only gains back what a floor would lose late. Floors that
only warned were rejected because each attack had to be slow early to stay
fair at the top. Scaling only the stages outside the warning time was
rejected because the warning would then never get shorter.

An Impact under the warning floor with neither a Warning nor a Commit since
the last Impact or Recovery has nothing to lengthen. It is broken content and
stops the game at startup.

Inside a sequence, lengthening one attack moves its strike against the
others. A sequence may mix attacks the floors hold differently as long as
the drift never makes it harder, so it only ever gives the player more time.

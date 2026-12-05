# Movement

A move is one tile up, down, left or right, and ends only on a `Floor` tile,
under the [grid arena](grid-arena.md) decision. Diagonals were rejected
because they are unreliable to press on a keyboard or swipe on a phone, and
because they change how many tiles every attack must leave free. A dash would
be a mechanic with its own cost, not a way to move.

## Timing in the domain

The domain decides when a move happens, so a seed and its inputs replay the
same run under the [randomness](randomness.md) decision, and every timing rule
is tested in EditMode. `RunFlow.Move` queues a direction, and the next step of
the [game clock](game-clock.md) applies it first, before attacks advance, and
checks the new tile for hits at once. The move then acts on the world the
player saw when pressing: it leaves before an Impact that starts in the step,
and is hit by one that was live when it stepped in. Waiting for the step
costs at most one step of latency and never a dodge made in time.

After a move, the next one waits for a cooldown of 100 ms of game time. A
press during the cooldown or a pause is buffered: the domain keeps only the
newest direction and applies it on the first step it may. A buffered press
older than 100 ms of real time is dropped, so a stale press never fires after
a pause or a long cooldown in slow motion. Its age is counted in clock steps,
which keep counting real time through a pause. A state change empties the
buffer, so no press carries into a death or the next run. Both lengths are
`RunSettings` fields, starting values to tune by playing.

A blocked move changes nothing but raises an event with its direction, which
presentation shows as a bump. It starts no cooldown, since a press into a wall
is a mistake the next press should correct at once. It is never retried,
since the arena does not change during a run.

## Input

A move comes from a direction newly pressed. The newest key pressed decides
the direction whatever else is held, releasing a key never moves the player,
and a stick moves along its larger axis and must return toward the centre
before it moves the same way again, so a diagonal push is one move. Holding a direction
moves once. Reading the combined direction of every held key was
rejected because rolling from one key to the next moves the wrong way. Repeat
while held was rejected because a dodge lands on an exact tile, and repeat
makes overshooting into an attack easy.

## The graphic

The graphic starts moving on the step the domain moves the player and slides
from wherever it is to the new tile, so it never jumps. A wind-up before the
slide was rejected because it shows the player on a tile the domain has
already left, which breaks the rule that the picture matches the hit.

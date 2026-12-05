# Game state

A game state is a phase of the game with its own rules, such as whether game
time passes, whether attacks spawn and whether the player can move. Two phases
with the same rules are one state, whatever they show. The states form one
flat list: `MainMenu`, `Intro`, `Playing`, `Death` and `GameOver`.

`Death` runs from the killing hit to the game over screen. Game time slows to a
stop over a short ramp, so the killing attack finishes its movement and stays
in view, and then it stays stopped. Nothing else happens: no hits, spawning,
coins, moves or score. `GameOver` is the screen after it, still inside the run.
It has two ways out: retrying, which starts a new run at `Intro`, and ending the
run, back to `MainMenu`. Both share one cleanup step, so a run left either way
leaves nothing behind, and presenters reset when a run starts rather than when
the menu shows.

`GameStateService` holds the state and every flow that changes it, each with
all of its steps in order, as the [events](events.md) decision sets out. It
offers only intents, such as starting a run, finishing the intro or ending a
run, and never a way to set a state, so only transitions that exist can
happen. Each intent first checks the state it starts from and ignores the call
when that does not match, since a double click or a quit as the intro ends is
the player's timing, not a bug. The change itself names both states and fails
loudly when the first is wrong, since then the flow is broken. Listeners read
the state and its change through a port of their own, which cannot change it.

`RunFlow` holds what happens between changes: each step of the game clock and
each move, in order. It reads the state, drops a move outside `Playing`, and
calls an intent on `GameStateService` when a step ends the run, such as
`PlayerDied` when a hit kills the player. A step runs in this order: a queued
move applies and its new tile is checked for hits, attacks advance, new attacks
spawn, a coin is placed, and hits are checked again. The [movement](movement.md) and
[spawning in the domain](domain-spawning.md) decisions say why. The run's high
score and gold are saved in that change, so closing the game on the game over
screen loses nothing. The dependencies point one way, from `RunFlow` to
`GameStateService` to the services, so the player's rules stay in
`PlayerService` with no knowledge of states.

The intro is a state in the domain, so whatever reacts to the start of a run
reacts to it rather than to a presenter. Presentation reports when the intro is
done, since only it knows when the arena is built, and when the death sequence
is done. When a second thing must also finish first, such as a line from the
King, the domain waits for every report or sets a length of its own. The
domain requests the death's ramp in `PlayerDied` and pauses the clock on
entering `GameOver`, so no presenter decides how far an attack moves after the
killing hit. The [game clock](game-clock.md) starts when
the intro ends, so game time is time spent playing, and nothing that runs on
its ticks needs to know the intro exists.

Nested states, with a run holding substates of its own, are rejected for now
and can come back. The whole game is one scene, and a top level would only say
whether a run exists, which the flat list already shows. They are worth it
once a group of states gets transitions the rest of the game does not care
about, such as realms inside `Playing`. Then each level gets a manager that
offers only intents. A transition that needs many steps is no reason to nest,
since its steps can be grouped into a collaborator.

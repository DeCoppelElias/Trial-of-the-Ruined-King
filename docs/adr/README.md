# Decisions

One file per decision topic, named by the topic, such as `storage.md`. When a
choice on a decision topic changes or grows, rewrite that topic's file so it
states the current decision. Write a new file only for a new decision topic.
Never number a file, whatever another skill's format says. Git keeps the
history.

A decision belongs here when it is hard to reverse, would surprise someone
reading the code, and came from a real trade-off. Anything else lives in the
code and its tests.

A file holds a title, then in a few sentences the decision as it stands now
and why. It never tells how the project used to be or how the choice was
reached, whatever another skill's format says. Add the rejected options only when the reason they lost is worth
remembering, and the consequences only when they are not obvious.

The list below groups the decision topics by decision area, one line each. It
is the map: read it to find which decisions bear on a piece of work.

Architecture:

- [Ports and adapters](ports-and-adapters.md): a Unity-free domain, driving and driven ports, adapters that never reference each other.
- [Game clock](game-clock.md): the domain owns game time, holds for pauses and speed, the domain requesting the holds that change a run, fixed steps, game time or real time stated for every timer.
- [Grid arena](grid-arena.md): a rectangle of tiles where any can be missing, the player on one floor tile, hits and pickups per tile with no physics.
- [Randomness](randomness.md): one `RandomSource` class, a seeded instance for gameplay reseeded each run, a separate one for cosmetics, no `UnityEngine.Random`.
- [Events](events.md): side effects fan out as plain C# events one level deep, ordered steps are calls in the flow that owns them, presenters react only to the domain, a subscription ends with whichever side goes first.
- [Game state](game-state.md): one flat list of states, changed only through intents on `GameStateService`, steps and moves in `RunFlow`, the clock starting after the intro and ramping to a stop on a death, retry or menu out of game over.
- [Movement](movement.md): one tile to a neighbour, timed in the domain on the next step with a cooldown and a short buffer, moves from newly pressed directions, a graphic that never waits.
- [Attacks](attacks.md): a stage list per attack from five kinds, only Impact hurts, the graphic drawn to match the hit, one asset per attack, broken content failing at startup.
- [Composition root](composition-root.md): hand wiring in one ordered `Awake`, a loud check for any component never initialized, settings on the component that uses them, the root's own in one `RunSettings` asset, listeners subscribing themselves.
- [Spawning in the domain](domain-spawning.md): waves and coins as steps in game time, waves never cancelled, difficulty read once per wave, each spawn exact to its schedule, broken assets failing at startup.
- [Difficulty and intensity](difficulty-and-intensity.md): difficulty held, then eased to a top it keeps, waves rolled in timed Intensity cycles that end in a heavy Intensity peak, bursts and sequences chosen by Intensity.
- [Fairness](fairness.md): random placement keeps a share of the arena free and never repeats an active attack's tiles, sequences wait for a quiet arena, read time and warning time held at their floors by lengthening Warning and Telegraph.
- [Testing](testing.md): EditMode tests for every domain rule, one PlayMode smoke test, test assemblies that mirror the code.

Presentation:

- [Visual direction](visual-direction.md): a cosmic ruin in cool muted colours, red and gold kept for meaning, one presenter for scene light, four shared effects, a portrait frame with a thumb zone.

Tooling:

- [Version control](version-control.md): Git with GitHub only, Plastic removed.
- [Editor connection](editor-connection.md): CoplayDev's `unity-mcp` pinned and over stdio, three tool groups on, tests through it or batchmode, captures by eye.

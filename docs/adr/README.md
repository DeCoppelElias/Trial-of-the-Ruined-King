# Decisions

One file per topic, named by the topic, such as `storage.md`. When a choice on
a topic changes or grows, rewrite that topic's file so it states the current
decision. Write a new file only for a new topic. Never number a file, whatever
another skill's format says. Git keeps the history.

A decision belongs here when it is hard to reverse, would surprise someone
reading the code, and came from a real trade-off. Anything else lives in the
code and its tests.

A file holds a title, then in a few sentences the decision and why. It states
the project as it is now, never how it used to be or how the choice was
reached. Git keeps that. Add the rejected options only when the reason they
lost is worth remembering, and the consequences only when they are not
obvious.

The list below groups the topics by area, one line each. It is the map: read
it to find which decisions bear on a piece of work.

Architecture:

- [Ports and adapters](ports-and-adapters.md): a Unity-free domain, driving and driven ports, adapters that never reference each other.
- [Game clock](game-clock.md): the domain owns game time, holds for pauses and speed, fixed steps, game time or real time stated for every timer.
- [Randomness](randomness.md): one `RandomSource` class, a seeded instance for gameplay reseeded each run, a separate one for cosmetics, no `UnityEngine.Random`.
- [Events](events.md): side effects fan out as plain C# events one level deep, ordered steps are calls in the flow that owns them, presenters react only to the domain, a subscription ends with whichever side goes first.
- [Game state](game-state.md): one flat list of states, changed only through intents on `GameStateService`, steps and moves in `RunFlow`, the clock starting after the intro.
- [Composition root](composition-root.md): hand wiring in one ordered `Awake`, a loud check for any component never initialized, settings on the component that uses them, listeners subscribing themselves.
- [Testing](testing.md): EditMode tests for every domain rule, one PlayMode smoke test, test assemblies that mirror the code.

Tooling:

- [Version control](version-control.md): Git with GitHub only, Plastic removed.

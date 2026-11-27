# Composition root

`GameBootstrap` in `Bootstrap` wires the game by hand, in one class. Its
`Awake` is the whole startup, in order: build every domain service, load the
saved stats, wire the adapters, check that every component was initialized,
show the main menu. There is no `Start`. Startup is a main flow under the
[events](events.md) decision, so its steps are calls in one place.

A dependency injection container was rejected. VContainer and Zenject both put
an `[Inject]` attribute, and so a package reference, into every adapter, and
the container picks the build order, so it can no longer be read. Zenject is
also mostly unmaintained, and its signals are the event bus the events decision
rejected. At this size, an order you can read is worth more than automatic
resolution.

A MonoBehaviour gets its dependencies through an `Initialize` method, since it
cannot have a constructor. It inherits a base class in `Shared` that holds an
initialized flag, which `Initialize` sets. After wiring, the root finds every
object of that base type in the scene, inactive ones included, and logs an
error naming each one that was never initialized. A component wired by no one
fails the smoke test instead of doing nothing. Running the check from the root
avoids a `Start` in the base class, which any subclass declaring its own
`Start` would silently hide.

The root holds a serialized field for each object the scene holds once, and
finds by type a kind that comes in any number. A field left empty logs an error
naming it. The root wires only what exists when the scene loads. An object made
at runtime gets its dependencies from whatever makes it.

A setting lives on the component that uses it. The root holds settings only for
what it builds itself, such as the arena size and the fixed seed.

A listener subscribes to an event inside its own `Initialize`, so a component
shows what it reacts to, and unsubscribes from the same reference it was given.
The root subscribes nothing. Until the
[game over state](../roadmap/game-over-state.md) entry is built, the root still
routes the end of the death sequence to the game over screen, the one place the
code breaks this rule.

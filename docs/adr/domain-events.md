# Domain events

Every event in the game, in the domain and in the adapters, follows two rules.

**Fan-out: side effects are events.** A side effect is a reaction nothing else
depends on: it works no matter when it runs, who else listens, or whether it
runs at all. Whatever it reacts to raises an event and does not know who
listens. A side effect may change the game state and raise events of its own,
but only listeners that end the story, such as presentation, UI and sound, may
listen to those. Fan-out is one level deep. When the player moves, the coin is
collected, gold changes and the gold UI updates.

**Main flow: steps are calls.** A step is something that must happen before or
after something else. The class that owns the flow calls each step in order,
so the flow reads top to bottom in one place. A listener reacting to an event
that another side effect raised is a chain: the main flow is hiding in events,
and it becomes steps. Starting a run reseeds, then resets the player, then
clears the attacks, called in that order.

Events spread a flow across classes where no program text shows it, and C#
runs listeners in subscription order with no way to state or enforce one. A
rule that only reactions nobody waits on may be events keeps every order
visible in code. It follows the common split of orchestrating the main path
and using events for fan-out.

Events are plain C# events, declared by whatever raises them, so a listener's
dependencies show in its constructor. Every subscription has a defined point
where it unsubscribes: a MonoBehaviour in `OnDestroy` or earlier, a per-attack
handler when the attack is removed, and a domain listener in `Dispose`, called
by whoever built it.

An event bus was rejected because it hides who raises what, which is the
problem these rules exist to avoid. Registering steps with an order number, so
a new step never edits the flow, was rejected because the order scatters into
numbers across files.

## In the code

`RunFlow` in `Domain/Services` owns the run's main flows: `Start`, `End`,
`Step` and `Move`. Services do not subscribe to each other for steps, and
adapters start, end and move a run only through `IRunFlow`. The service ports
keep queries, events and the calls that are no flow's step. The game clock
calls `RunFlow.Step` directly on each step and then raises `OnTick` for side
effects. Spawning is a step, and moves into `RunFlow.Step` with the
[spawning in the domain](../roadmap/domain-spawning.md) entry.

An attack raises `OnAttackCompleted` only when it runs its full course, and
`OnAttackRemoved` whenever it leaves the field, completed or cleared. Score
comes from completed attacks while the player is alive, so clearing the field
at the end of a run gives none. A move onto a coin collects it even if the same
move kills the player, so coin collection is a side effect of the move.

# Events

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


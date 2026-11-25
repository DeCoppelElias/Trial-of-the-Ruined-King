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
dependencies show in its constructor. A presenter reacts to the domain and
never to another presenter. A subscription ends when the listener or what it
listens to goes away, whichever comes first. A handler on an attack
unsubscribes when the attack leaves the field, and anything made during a run
unsubscribes when it is destroyed. When both live as long as the scene,
nothing unsubscribes.

An event bus was rejected because it hides who raises what, which is the
problem these rules exist to avoid. Registering steps with an order number, so
a new step never edits the flow, was rejected because the order scatters into
numbers across files. Presenters polling domain state each frame was rejected
because each one would have to compare the state with the last frame to learn
what happened.


# Events

Status: planned, see the [roadmap entry](../roadmap/events.md).

## What it does

Decides how the game reports what happened, in the domain and the adapters.
Today it raises plain C# events, and presentation only listens.

## Why it is interesting

It seemed sensible and easy to extend, but it was not thought through. Plain
events leave open who unsubscribes, in what order listeners run, and what
happens when a listener changes the domain mid-event. New effects, sounds and
King commentary will all hang off these events. Grill it after
[ports and adapters](../adr/ports-and-adapters.md).

## What it would touch

Every domain service and model that raises events, and every presenter.

## Open questions

Settled by the [events](../adr/events.md) decision.

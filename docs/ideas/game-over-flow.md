# Game over flow

Status: planned, see the [roadmap entry](../roadmap/game-over-flow.md).

## What it does

Redesigns the whole stretch from the killing hit back into a run: how the
Death sequence looks, with its slow motion and everything around it, what
the Game over screen shows, and how the player gets into the next run. The
version today is a proof of concept that was never thought through, and this
idea asks what a better one looks like. Getting the player to want another
run is the goal.

Today the way back is the Game over screen, then the main menu, then start.
A Retry button that starts a new run at the Intro is one form of a quicker
way back. A flow with no click at all is another.

## Why it is interesting

A dodging game lives on short runs, and the stretch between a death and the
next run is where a demo loses players. It is also the moment a death has to
feel like the player's own fault. The Death sequence already shows the attack
that killed the player, so nothing extra has to explain the death.

## What it would touch

The Death sequence's presentation and slow motion, the game state and its
transitions out of `GameOver`, the presenters that clean up when a run ends,
and the Game over screen.

## Open questions

- What does a cooler Death sequence and Game over screen look like?
- A Retry button, an automatic restart, or something smoother?
- Starting a run from `GameOver` skips `MainMenu`, so every presenter must
  clean up on a new run as well. Is that a new transition or a shared step?
- Should the slow motion lengths move into the domain, as the
  [time holds in the domain](domain-time-holds.md) idea asks?

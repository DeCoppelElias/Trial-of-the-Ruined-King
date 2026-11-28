# Quick restart

Status: idea.

## What it does

Lets the player go again after a death in fewer steps than leaving the game
over screen for the main menu and pressing start. One form is a Retry button
that starts a new run at the intro without passing through the main menu.
Another is a flow with no click at all.

## Why it is interesting

A dodging game lives on short runs, and every step between a death and the
next run is friction. Today the menu is one click away, so a Retry button alone
saves little, which is why the shape of the flow is still open.

## What it would touch

The game state and its transitions out of `GameOver`, the presenters that
clean up when a run ends, and the game over screen.

## Open questions

- A Retry button, an automatic restart, or something smoother?
- Starting a run from `GameOver` skips `MainMenu`, so every presenter must
  clean up on a new run as well. Is that a new transition or a shared step?

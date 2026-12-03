# Pause menu

Status: planned, see the [roadmap entry](../roadmap/pause-menu.md).

## What it does

Lets the player pause a run with Escape or an on-screen button. A menu
appears over the arena with resume, retry and quit, and the run stays frozen
until the player picks one.

## Why it is interesting

Mobile is the main target, and a phone run gets interrupted. Without a pause
the only way out of a call or a notification is losing the run.

The pause itself is a hold on the [game clock](../adr/game-clock.md), the same
as hit stop, and the [game state](../adr/game-state.md) decision already drops
moves during any pause. The grill of that decision chose for now not to make
the pause menu a state, since opening it from several states would mean
remembering which one to return to. The menu reads the state and leaves it
unchanged. Its own grill can revisit that.

## What it would touch

Player input, the clock, the UI, and returning from the background on mobile.

## Open questions

- Which states can be paused: the intro, playing, death, or only playing?
- Does returning from the background open the menu by itself?
- Does a resume count down before the run moves again, so the player can
  read the arena first?
- Does the pause hide the arena, so a pause cannot be used to study an attack?

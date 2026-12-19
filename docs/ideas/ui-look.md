# UI look

Status: planned, see the [roadmap entry](../roadmap/ui-look.md).

## What it does

Redraws every screen and label in the
[visual direction](../adr/visual-direction.md): the score and gold during a run, the
Intro countdown, the game over tablet and the main menu. It places them for
portrait, so nothing covers the arena or the King, and settles the font.

The main menu's content, its tutorial beat and end card, is the
[main menu, tutorial and end card](main-menu-tutorial-and-end-card.md) idea,
built on this look.

## Why it is interesting

The UI is what a player reads between waves and after a death. It is drawn
in a different style from the world today, and the score floats beside the
King where it competes with him.

## What it would touch

The UI canvases and their layout, the font asset, the Intro's presenter, the
game over tablet and the main menu.

## Open questions

- Does the UI stay uGUI with TextMeshPro, or move to UI Toolkit?
- Does the current font fit the direction? Settling it is the moment to fix
  the [dynamic font churn](dynamic-font-churn.md).
- The owner likes how the score is shown today, so the redraw starts from
  it. The UI keeps to the portrait column and the room the
  [visual direction](../adr/visual-direction.md) leaves above the King.
  Where exactly does the score sit, away from the thumb zone?
- The game over tablet is wider than the portrait column, so its Menu
  button is cut off at the right edge on a 1080 by 2160 screen. The redraw
  fits it in the column.
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as `ui` if the
  UI moves to UI Toolkit?

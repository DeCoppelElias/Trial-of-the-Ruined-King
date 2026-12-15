# Look and feel review

Status: planned, see the [roadmap entry](../roadmap/look-and-feel-review.md).

## What it does

Sets one visual direction for the whole game and applies it to every part of
the loop apart from the attacks: the main menu, the Intro, the player, the
Ruined King's look, and the arena with its atmosphere. For each part it shows
how it looks now and how it could look, in artifacts, and rates how much a
redesign would add to the game's feel. The parts worth it get redesigned.

The game is played in portrait. On PC the play area sits centred on a
landscape screen, and the sides stay cheap for now, such as the background
art stretched to fill them.

Attacks get their own entry, [attack visuals](attack-visuals.md), which
follows this direction. Sound is the [audio](audio.md) idea.

## Why it is interesting

Every part today is a proof of concept. Some may already be fine, so the
review decides where effort pays off. One direction keeps the menu, the King
and the arena looking like one game, which is hard when each is designed
alone.

## What it would touch

The main menu, the Intro, the player model and its presentation, the arena,
the camera, lighting and post-processing, and the screen layout on PC.

## Open questions

- What is the direction: its colours, lighting and mood?
- Which parts gain most from a redesign?
- The King's eyes lighting up during a death and at other moments, such as
  when he speaks.
- A death darkens every tile but the player's and the killing attack's, since
  a material tint cannot take colour out of a textured, warmly lit tile. The
  game over flow's
  [design canvas](https://claude.ai/artifact/SwPZEdy8Vx5F47nn7H55XJ) shows the
  grey it aimed for. Does the real grey come from lighting, such as dimming the
  hall around a light on the player and the attack, or from post-processing?
- Do mood effects such as darkening, highlights and light changes go through
  one presenter with tunable settings, so a later change of technique leaves
  the game's flow alone?
- How big is it? Its plan may split it into smaller entries.
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as
  `generate_image`, `blender_bridge` and Sketchfab import from
  `asset_gen`, or `ui` if the UI moves to UI Toolkit?

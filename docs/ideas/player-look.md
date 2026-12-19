# Player look

Status: planned, see the [roadmap entry](../roadmap/player-look.md).

## What it does

Replaces the placeholder cat knight with a player character that fits the
[visual direction](../adr/visual-direction.md). The player is the brightest neutral
on the board, with a rim light and a contact shadow, so the eye finds them
first in any wave. The player faces the way they last moved.

Richer motion, such as stances and dodge rolls, is the
[player animation](player-animation.md) idea.

## Why it is interesting

The player is the one thing the eye tracks all run. The cat knight reads well
but its cute style clashes with the King and the arena.

## What it would touch

The player model and material, `PlayerPresenter`, and the player's light and
shadow.

## Open questions

- Who is the player? The [King story](king-story.md) leans towards his wife,
  hidden behind a helmet.
- Where does the model come from: an asset pack, a Sketchfab import, or a
  model built for the game?
- How does the death animation carry over to the new model?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as
  `import_model`, `generate_model` or `blender_bridge` from `asset_gen`, or
  the `animation` group?

# Audio

Status: planned, see the [roadmap entry](../roadmap/audio.md).

## What it does

Gives the game music, ambience and a full set of sound effects in one sound
direction, next to the visual one the
[look and feel review](look-and-feel-review.md) sets. Today there are a
handful of sound effects, such as the coin pickup, the hammer and the player
hit, and no music or ambience.

## Why it is interesting

The original vision asks for audio that creates a mysterious environment
around the Ruined King, and atmosphere comes as much from sound as from
image. Sound also tells the player when an attack commits or lands.

## What it would touch

The audio assets, the presentations that play sounds, and a music and
ambience player across the menu, the run and the Game over screen.

## Open questions

- What is the sound direction, and where do the sounds come from?
- Does music change with difficulty or the King's lines?
- Do sounds follow game time, so they slow with slow motion? See the
  [game clock](../adr/game-clock.md).
- A volume setting, or mute only?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as
  `generate_audio` from `asset_gen`?

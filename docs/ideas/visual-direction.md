# Visual direction

Status: planned, see the [roadmap entry](../roadmap/visual-direction.md).

## What it does

Sets one visual direction for the whole game and lays the rendering it
needs. The direction is a style guide: mood, palette, lighting, and which
colour means what, with rules that keep attacks readable. It is written as a
decision, with its mood board and palette values in an artifact the decision
links. Before captures of every part of the game show where it stands today.

The rendering is the base every later visual entry draws on: the render
pipeline settings for PC and mobile, the portrait camera, post-processing such
as bloom, colour grading and vignette, the scene's lighting, and one presenter
for mood effects such as darkening and highlights.

The game is played in portrait. In a PC browser the play area sits centred
on a landscape screen, and the sides stay cheap for now, such as the background
art stretched to fill them.

Each part of the game then gets its own entry that follows this direction:
[arena and atmosphere](arena-and-atmosphere.md),
[Ruined King look](ruined-king-look.md), [player look](player-look.md),
[UI look](ui-look.md) and [attack visuals](attack-visuals.md). Sound is the
[audio](audio.md) idea.

## Why it is interesting

Every part today is a proof of concept, drawn in its own style: a painted
King, a photo-textured floor, a cute placeholder player and flat low-poly
weapons. One direction keeps them looking like one game, which is hard when
each is designed alone. Grading and bloom change how every material reads,
so they come before any part is redesigned.

## What it would touch

The render pipeline assets, the camera, lighting, the post-processing volume,
the screen layout in a PC browser, and a new presenter for mood effects.

## Open questions

- What is the direction? The leading candidate is a cosmic ruin: the King's
  throne hall broken and drifting in a painterly void of teal, violet and blue
  nebulae, with colour reserved for meaning, red for danger and gold for
  reward. The owner's reference is an illustration of a figure on a throne
  floating among clouds and nebulae above a planet's curve, lit by melted
  candles.
- Does the candlelight of the reference fit, when warm light sits close to the
  red of danger and the gold of reward?
- A death darkens every tile but the player's and the killing attack's, since
  a material tint cannot take colour out of a textured, warmly lit tile. The
  game over flow's
  [design canvas](https://claude.ai/artifact/SwPZEdy8Vx5F47nn7H55XJ) shows the
  grey it aimed for. Does the real grey come from lighting, such as dimming the
  hall around a light on the player and the attack, or from post-processing?
- Do mood effects such as darkening, highlights and light changes go through
  one presenter with tunable settings, so a later change of technique leaves
  the game's flow alone?
- Which post-processing effects can the mobile target afford?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as the `vfx`
  group for shaders and textures, or `generate_image` for concept art?

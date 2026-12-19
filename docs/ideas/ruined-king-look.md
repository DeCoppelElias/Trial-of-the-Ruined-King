# Ruined King look

Status: planned, see the [roadmap entry](../roadmap/ruined-king-look.md).

## What it does

Redraws the Ruined King in the [visual direction](../adr/visual-direction.md). He
is a painted image today, a stone king on a throne with a galaxy in his chest.
The leading idea keeps him 2D but splits him into layers, so he breathes and
shifts slightly, with a shader that moves the galaxy and eyes that light up.

His eyes are the light that changes with his mood: brighter during a death,
when he speaks, and as he warms up across runs.

Today the scene lighting presenter dims his whole image when a death darkens
the hall. Once he is split into layers, a King presenter of his own takes that
dimming over, and his eyes and the galaxy in his chest stay out of it, so he
watches the player fall.

## Why it is interesting

He sends every attack and watches the whole run, so he is what makes the game
feel like a trial before a king. A still image reads as a backdrop rather than
someone watching.

## What it would touch

The King's art and its layers, a shader for his chest and eyes, and the
presenter that drives his eyes from the mood effects.

## Open questions

- Is he a stone colossus, as today, or a figure like the owner's reference,
  a man on a throne in the void?
- 2D layers or a 3D model? A model costs far more and the camera barely turns.
- Where does his art come from: the owner, a commission, or image generation,
  and what licence does each allow?
- Which moments light his eyes, and how does that tie into the
  [King commentary](king-commentary.md)?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as
  `generate_image` from `asset_gen`, or the `vfx` group for his shader?

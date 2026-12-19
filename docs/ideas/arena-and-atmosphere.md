# Arena and atmosphere

Status: planned, see the [roadmap entry](../roadmap/arena-and-atmosphere.md).

## What it does

Redraws the arena and the world around it in the
[visual direction](../adr/visual-direction.md). The tiles get a material that fits
it, with edges and cracks, and missing tiles get a look of their own. The
arena sits on a plinth or broken slab, so it has weight instead of floating as
a flat plane. Behind it, layers of sky, distant ruins and fog give depth.
Coins get a look that fits the direction.

It also sets the base look of the tile warning: its colour, shape and
contrast against the new floor. How the warning pulses and moves through the
attack stages belongs to [attack visuals](attack-visuals.md).

## Why it is interesting

The arena fills most of the screen, and every attack is read against it. A
floor that is too busy or too close in colour to the tile warning costs
readability, which the fairness goal depends on.

## What it would touch

The tile prefabs and materials, the arena's presenter, the background and
skybox, coin models and materials, and the tile warning's material.

## Open questions

- Are the tiles textured, or flat colours shaded by light?
- Does the slab under the arena come from an asset pack or is it built?
- Does the tile warning keep its icon, or become a marked tile with no
  symbol?
- How far does the background move, if at all, to give depth on a fixed
  camera?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as the `vfx`
  group, or `blender_bridge` and Sketchfab import from `asset_gen` for the
  slab and ruins? The visual direction left `generate_image` for the
  backdrop art to be weighed here.
- On a landscape screen the camera sees past the portrait column, so the
  hall and its ruins need dressing wider than the column. How far?
- A death darkens the hall through light. If the floor still reads as too
  colourful, the [visual direction](../adr/visual-direction.md) names a
  floor shader that greys tiles one by one as the fallback. Is it needed?

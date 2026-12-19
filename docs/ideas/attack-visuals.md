# Attack visuals

Status: planned, see the [roadmap entry](../roadmap/attack-visuals.md).

## What it does

Gives every attack effects that sell its attack stages. A swoosh trail behind fast
weapons. Tile warnings that pulse and danger tiles that glow. A glint on the weapon
at the end of the telegraph. Dust and a shockwave ring when the hammer lands.
Slash marks and cracks that fade from the tiles after impact. A short screen
flash on impact, on top of the arena shake and hit stop the game has already.

Attacks are the part of the game that has to feel epic, so their look gets an
entry of its own. It follows the direction the
[visual direction](../adr/visual-direction.md) sets.

Weapons stay low-poly models, from the asset packs first and built only when no
pack model fits. The effects are code, shaders, particles and decals, not
hand-made art. A search for other 3D asset packs may find weapons for more
attacks.

A browser prototype shows the look for the spears, the hammer and a
[sword sweep](sword-sweep.md):
[Attack Animation Lab](https://claude.ai/artifact/PVdV7Yqd2TVW1CUGrLUZf9).

## Why it is interesting

How an attack feels comes mostly from motion and what lights up when it lands,
less from the model. Clear attack stages also help the fairness goal: a glint or a
tile warning that lights in sweep order tells the player when and where before the
attack can hurt.

## What it would touch

Each attack's presentation, the tile visuals, materials and shaders, particle
systems, and camera effects. The spear already has a trail renderer.

## Open questions

- Which asset packs fit the direction, and what do they cost?
- Which render pipeline features can the effects use, such as decals and bloom?
- Does each effect follow game time, so it slows and pauses with the run? See the [game clock](../adr/game-clock.md).
- Should screen flash and shake respect an [accessibility](accessibility.md) setting?
- When one attack strikes again with no Recovery between, its tile warning stays on and swaps tiles without the flash and commit sound. Should each strike get its own?
- On a wide screen the dimmed sides are in view, so a weapon is seen appearing there with a white flash. Should a weapon fade in, or arrive from out of view, so its spawn never shows?
- Does the hammer keep its Animator clips, or move to code driven curves like the prototype?
- Which Unity [MCP tools](mcp-tool-groups.md) help, such as
  the `vfx` group, or `blender_bridge` and Sketchfab import from
  `asset_gen`?

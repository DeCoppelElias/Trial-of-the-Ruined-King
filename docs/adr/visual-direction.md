# Visual direction

The game is a cosmic ruin: the Ruined King's throne hall, broken and drifting
in a painterly void above a planet's curve. The
[palette explorer](https://claude.ai/artifact/EzgME3EPsaeciBkcA12k9G) holds
the mood and the palette values. Its Nebula painterly palette is the
default, and its other five are kept for realms.

## Colour

The world is cool and low in saturation: teal, violet and blue void over
grey stone. Red for danger and gold for reward are the only warm, saturated
colours on screen, and they are the same in every realm, so a player learns
them once. A realm's palette keeps its world dark and muted enough that both
still stand out. Changing the meaning colours per realm was rejected because
each realm would have to be learned again.

A realm palette holds every value of one look, and the look is applied from
one at the start of a run. Switching palettes during a run belongs to the
[realms](../ideas/realms.md) idea.

## Light

A cold star lights the floor evenly from above, the planet lights the hall
from below, and the nebula colours the shadows. The King's glow is the one
dramatic accent. Candles burn with spectral cool flames and light nothing on
the grid. Warm light near the grid was rejected because it tints the tiles
toward the danger red and the reward gold.

One scene lighting presenter owns every light in the scene. The game asks it
for a mood by meaning, such as darkening the hall around some tiles, and its
strengths and timings are tunable settings. A change of technique then stays
inside it. Camera shake moves the camera and stays apart from it.

A death darkens the hall through lighting, keeping light on the player and
the killing attack. The sky and the King darken with it. Greying the screen
with post-processing was rejected because it also drains the meaning colours,
and masking them out is too heavy for mobile. A floor shader that greys tiles one by one is the fallback
if the darkened floor still reads as too colourful.

## Post-processing

PC and mobile share tonemapping, colour grading, vignette and bloom, so the
game looks the same on both. Mobile runs bloom at lower quality. Motion blur
is out because it smears the attacks a player must read. Depth of field,
ambient occlusion, chromatic aberration and film grain are out because they
cost more than they add to a sharp, readable arena.

## Screen layout

The game is designed for a portrait phone screen. From top to bottom the
frame holds room for the UI, the King, the arena inside its telegraph border,
and a thumb zone of about a fifth to a quarter of the screen. The telegraph
border is never covered or cropped, and the arena with its side borders is
fitted to the screen's width first. Android is locked to portrait.

On a landscape screen the camera sees wider, so the hall and the void carry
on beside the portrait column. The UI keeps its phone layout inside that
column, and the sides are dimmed and tinted cool so the column reads as the
game. Stretched background art on the sides was rejected because it needs
art of its own and shows a hard seam.

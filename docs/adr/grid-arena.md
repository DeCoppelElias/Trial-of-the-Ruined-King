# Grid arena

The arena is a grid of tiles inside a rectangle, and any tile in it can be
missing. A tile has a type, and only a `Floor` tile can be stood on. Code
outside the arena reads tiles through `IArena` and never assumes that a tile
inside the rectangle is floor, so the arena can later become any set of tiles
without changing its users. `Width` and `Height` are the rectangle around the
tiles. Mapping tiles to world positions is presentation and lives in
`ArenaSpace`, per the [ports and adapters](ports-and-adapters.md) decision.

The player stands on exactly one tile and moves from tile to tile, never
between them. A move can only end on a `Floor` tile. Today a move is one tile
up, down, left or right and happens at once in the domain, with the graphic
catching up, but its reach and timing are open in the
[movement](../ideas/movement.md) idea.

Hits and pickups are checked per tile, never with physics. An attack threatens
a set of tiles, and the player is hit when their tile is in it. Per-tile hits
are what make an attack readable from its tile warnings, let fairness rules
such as free tiles be checked exactly, and let every hit be tested in EditMode
with no scene. Colliders would put the hit in the graphic, where shape, frame
rate and animation decide it. Hit checks, coins, tile warnings and spawning
all assume tiles, so going back to physics would touch all of them.

The domain decides when and where an attack hurts, and its graphic is drawn to
match: it must be over a tile while that tile hurts. An attack that moves
across tiles hurts a tile while it overlaps the player's hit width, centred on
the tile, so a hit lands when the player sees it.

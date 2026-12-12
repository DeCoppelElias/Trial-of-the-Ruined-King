# Attacks

How an attack lives, how it hurts, and how attacks and sequences are
described as content.

## Stages

An attack lives through a list of attack stages that the attack sets itself.
Each stage has a kind and a length. There are five kinds. Telegraph shows the
attack coming, Warning marks its tiles, Commit is the wind-up, Impact is the
strike, and Recovery is the wind-down. A kind can appear more than once, so
one attack can strike several times. The attack stage says when, the pattern
says where.

The kinds are names with meanings, not behavior, except for one rule the
domain enforces: only an Impact can hurt. Outside an Impact no tile is under
attack, whatever the pattern says. Shared behavior for the other kinds waits
until two attacks want the same thing.

An Impact is one strike, the single movement of an attack that can hurt. The
author splits an attack into Impacts by asking whether a player would call it
one hit or two. A pause inside an Impact is allowed, so a spear crossing a
missing tile is still one strike. An Impact hits the player at most once per
tile while they stay on it. Any move re-arms it, and a new Impact starts
unspent. Standing in a lingering Impact therefore costs one hit, walking
through it costs one per tile, and a second strike hits a player who never
moved.

The tile warning shows during Warning, Commit and Impact and is off during
Telegraph and Recovery. It marks the tiles of the coming or current Impact, so
the stage list alone decides whether the red stays on between strikes. The
domain answers which tiles it shows, so presenters and fairness rules read the
same answer.
Warning is a stage with its own length, not a moment at the end of
Telegraph, because it starts the player's time to react to the exact tiles.
That time runs through Commit to the Impact, and the
[fairness](fairness.md) decision holds it at a floor.

A stage list is valid only when it starts with one Telegraph and has no other,
ends with Recovery, has a Warning before every Impact since the start or the
last Recovery, and gives every Impact at least one step of length after the
difficulty multiplier. Commit is optional. Other stages may last 0. The domain
rejects an invalid list when the attack is built.

Leftover time carries into the next stage, and one step can cross several
stages, each firing its stage change in order. An attack then lasts exactly
the sum of its stages, and two attacks with the same total end on the same
step however their stages are split, which sequences need.

A pattern answers three things: the tiles an Impact can hurt, which the tile
warning shows, the danger tiles of an Impact at a point in it, and the area
of all its Impacts together, a coarse check for spawning. A stage change tells
presenters the stage kind, the Impact it belongs to and its progress. A
Warning or Commit belongs to the Impact after it, a Recovery to the one
before.

A fixed chain of stages for every attack was rejected because it cannot
express a strike that repeats. A free timeline of danger windows with no
stages was rejected because presenters, the tile warning and fairness all
hang on the stage kinds.

## Hits

The domain decides when and where an attack hurts, and its graphic is drawn to
match: it must be over a tile while that tile hurts. An attack that moves
across tiles hurts a tile while it overlaps the player's hit width, centred on
the tile, so a hit lands when the player sees it. Hits are checked per tile,
under the [grid arena](grid-arena.md) decision.

Hits are checked once per step, so an Impact shorter than one step could pass
between two checks and never hurt. The one-step minimum prevents it, at the
cost of strikes faster than 17 ms, which a player could not read anyway. It is
a known limitation, revisable if an attack needs it, and the one domain rule
with no test of its own, against the [testing](testing.md) decision.

The same gap exists per tile: a tile that a pattern endangers for less than
one step can pass between two checks and never hurt. Nothing enforces a
minimum there. It is a known limitation, accepted because every current attack
endangers each tile for several steps. An attack fast enough to reach it
settles how to close it.

## Content

Each attack is one asset that holds both its gameplay settings and its look.
The run settings and the sequence steps reference that asset directly, and
nothing else lists attacks, so an attack in a run always has a look. A
separate list for presentation was rejected because an attack missing from it
would be invisible and still hurt.

At startup each asset builds the domain's definition of its attack: its
stages, where it may be placed, and how to build it. The domain knows only
definitions. Presentation finds an attack's asset through the definition the
attack was built from, never by the attack's type, so adding an attack adds
no case to any lookup.

An asset authors its timing as a stage list, and the difficulty multiplier
scales every stage in it. The [fairness](fairness.md) floors then lengthen a
Warning or the Telegraph that fell under them. An attack that needs other timing is a second asset,
never a setting inside a sequence.

An attack placement says where an attack goes on the arena and which way it faces.
A definition lists where a random attack of its kind may go on the arena, and
a random spawn picks one the spawning rules leave free. A sequence step stores
its own placement, written for one arena size. Both paths end in the same
build.

A sequence step names an attack asset, its delay from the start of the
sequence, and a placement. A sequence also holds its Intensity and unlock
difficulty, under the [difficulty and intensity](difficulty-and-intensity.md)
decision.

Broken content stops the game at startup, naming the asset, and the sequence
and step where there is one. Every attack and sequence is built at the
weakest and the strongest difficulty. Startup rejects an invalid stage list,
a step whose placement does not fit its asset, an asset that cannot present
its attack, and an asset with no model. A run never starts without an attack
it was given or with one the player cannot see.

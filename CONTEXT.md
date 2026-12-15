# Trial of the Ruined King

A survival dodging game where the player dodges endless waves of escalating attacks on a grid arena, chasing high scores and gold.

After a line on what the project is, this file is the glossary and nothing
else: each word the project uses for its own concepts, defined in a sentence
or two. Name each term specifically, with two words when the second says what
kind of thing it is, so it cannot be taken for something else. It lists no
words to avoid, whatever another skill's format says. A term that gets
confused is renamed to something more specific instead. No implementation, no
decisions, no code. A general programming term does not belong here.

## Language

### The run

**The Ruined King**:
The giant ruined figure overlooking the arena. He sends the attacks and comments on how the player plays.

**Arena**:
The grid of tiles where a run takes place.

**Tile**:
One square of the arena. The player stands on exactly one tile at a time.

**Run**:
One attempt, from its start until the player leaves it after dying, or quits.

**Intro**:
The start of a run, before the player can move. No game time passes in it.

**Death**:
The sequence from the hit that kills the player to the game over screen. Game time slows to a stop and nothing can happen to the player.

**Game over**:
The screen that ends a run, showing what it earned, before the player leaves it.

**Retry**:
Starting a new run straight from the game over screen.

**Seed**:
The number a run's rolls come from. Two runs with the same seed get the same attacks and coins, given the same inputs.

**Difficulty**:
The run's level, from easiest to hardest. It never falls over a run, and holds at its top once there.

**Intensity**:
How heavy a wave is for its point in the run: light, medium or heavy.

**Intensity cycle**:
A stretch of a run in which waves grow heavier, ending in an Intensity peak. The next one starts right after.

**Intensity peak**:
The heavy wave that ends an Intensity cycle.

**Realm**:
A phase of a run with its own environment and set of attacks, unlocked by reaching a high enough score.

**Realm palette**:
Every colour and light value of one realm's look, applied as a whole.

**Meaning colour**:
A colour that always means the same thing in every realm: red for danger, gold for reward.

**Thumb zone**:
The bottom of the portrait screen, where the player's thumb rests to swipe. Nothing the player must read is drawn there.

### Movement

**Move cooldown**:
The short wait after a move before the player can move again.

**Move buffer**:
The newest press, held until the move cooldown or a pause ends. A press held too long is dropped.

### Time

**Game time**:
Time as the run experiences it. It slows in slow motion and stops in a pause.

**Real time**:
Time as the player experiences it. It never slows or stops.

**Pause**:
A run frozen mid-play, such as hit stop or a pause menu. The main menu is never a pause, since no run exists there.

**Hit stop**:
The short pause when the player is hit.

**Slow motion**:
Game time running slower than real time, such as during a death.

### Attacks

**Attack**:
An enemy move, such as a spear or a hammer, that moves through its attack stages and strikes one or more times.

**Attack stage**:
One step of an attack's life, of one of five kinds: Telegraph, Warning, Commit, Impact or Recovery. Each attack has its own list of attack stages, and a kind can come more than once.

**Telegraph**:
The first attack stage, where the attack shows itself coming and cannot hurt yet.

**Warning**:
The attack stage where the tile warning first marks the tiles of the coming Impact. It starts the warning time.

**Commit**:
The attack stage where the attack winds up for a strike and cannot hurt yet.

**Impact**:
The attack stage of one strike, the single movement of an attack that can hurt. It is the only attack stage that hurts.

**Recovery**:
The attack stage where the attack winds down after a strike and cannot hurt.

**Telegraph border**:
The band around the arena where weapons appear and play their Telegraph. It is never covered or cropped.

**Tile warning**:
Tiles marked red to show where an attack's coming or current Impact hits. It shows during Warning, Commit and Impact.

**Read time**:
The time from an attack appearing to its first Impact, in which the player sees what spawned and picks where to go.

**Warning time**:
The time the tile warning shows before an Impact, in which the player confirms the exact tiles and steps off them.

**Danger tile**:
A tile that hurts the player right now.

**Hit width**:
How wide the player counts, at the centre of their tile, when an attack moves across it.

**Pattern**:
The set of tiles an attack threatens, and how that set moves over each of its Impacts. The attack stage says when, the pattern says where.

**Attack placement**:
Where on the arena an attack goes and which way it faces. Random attacks and sequences both place attacks this way.

**Wave**:
Whatever spawns each time the spawn timer fires: either a sequence or a burst of random attacks.

**Sequence**:
A hand-authored wave: a timed list of attacks designed to be learned.

### Rewards

**Score**:
What a run earns, shown while it runs.

**High score**:
The best score across all runs, kept between sessions.

**Coin**:
A pickup on the arena during a run, worth gold.

**Gold**:
The total collected across runs, spent outside a run. Any pickup can be worth gold, whatever it looks like.

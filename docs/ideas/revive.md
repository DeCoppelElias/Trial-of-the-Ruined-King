# Revive

Status: idea.

## What it does

Gives the player a way back from a death by beating a challenge. In one
version the player is wounded and much slower, with strong visual effects, and
must survive a few more seconds or pick something up to recover. Another
version is a different short mini game.

## Why it is interesting

A death becomes a tense last stand rather than an instant end, and a recovery
earned by play is more satisfying than one bought outright.

## What it would touch

The game state, with a path from `Death` or `GameOver` back to `Playing`, the
player's speed and visuals, and possibly [gold spending](gold-spending.md).

## Open questions

- Survive and pick up, or a separate mini game?
- How often a run may revive, and whether it costs gold.
- Is the wounded phase its own state, given that it has rules of its own?

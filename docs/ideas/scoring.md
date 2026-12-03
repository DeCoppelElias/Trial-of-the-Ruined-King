# Scoring

Status: idea.

## What it does

Decides what a run's score counts. Today it is one point per completed attack,
so a six-step sequence is worth six points. Survival time, waves cleared and
near misses are the alternatives.

## Why it is interesting

Score is what the player chases, so it decides what good play looks like.
Points per attack reward the game spawning more, never the player doing
anything. Survival time rewards staying alive, and near misses reward the
risky dodges the game is about.

## What it would touch

`PlayerService`, the score display, the high score, and the
[leaderboards](leaderboards.md) and [challenges](challenges.md) ideas, which
read it.

## Open questions

- One measure, or a mix? The demo keeps one point per completed attack.
- Should near misses score? Reconsidered in the grill of
  [King commentary](king-commentary.md), which needs near misses anyway.
- Does a cancelled attack ever count?
- Does it change once [realms](realms.md) exist?

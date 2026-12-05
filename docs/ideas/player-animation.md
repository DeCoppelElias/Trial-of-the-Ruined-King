# Player animation

Status: idea.

## What it does

Makes the player look alive instead of like a statue. A move plays one of
several transitions, such as a step, a jump or a dodge roll, and leaves the
player in a stance, such as upright or crouched. The next move picks its
transition from that stance and how soon it follows: a quick second dodge out
of a crouch rolls again, and a pause brings the player back upright. The
player keeps facing the way they last moved, and idles with some life of its
own.

## Why it is interesting

Dodging is the whole game, so the move is the animation a player sees most.
Variety in it keeps a long run feeling fresh, and a stance that follows from
recent moves makes fast dodging look and feel different from careful
stepping.

The picture still has to match the rules. Every transition leaves the old
tile and reaches the new one in the same time, under the
[movement](../adr/movement.md) and [attacks](../adr/attacks.md) decisions,
so the choice of animation never changes when a hit lands. It is presentation
only, unless a stance is ever meant to change play, which would make it a
mechanic.

## What it would touch

The player model, a rig and its animations or code-driven motion,
`PlayerPresenter`, and possibly an Animator state machine for the stances.

## Open questions

- Is it part of the [look and feel review](look-and-feel-review.md), or its
  own entry after it?
- Which transitions and stances, and what picks between them: time since the
  last move, a streak of moves, the direction, or a cosmetic random roll?
- A rigged model with animation clips, or procedural motion on the current
  model? The first looks better and costs far more work.
- What does idle look like, and does it react to danger nearby?

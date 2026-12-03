# Small fixes

Status: planned, see the [roadmap entry](../roadmap/small-fixes.md).

## What it does

Collects fixes too small for an entry of their own, so they can be done
together in one pass. Each one goes in the list below until it is fixed.

- `DeathPresenter` subscribes to the game state's changes and never
  unsubscribes, and other presenters likely do the same. The
  [events](../adr/events.md) decision says a subscription ends with whichever
  side goes first.
- `SpearPresentation` fades the spear trail from the gradient it changed
  last frame, so the fade speeds up the longer it runs. Cache the original
  gradient at spawn.
- `ArenaPresenter` lerps rising tiles from their current position and alpha
  each frame, so the intro eases differently at each frame rate. Lerp from the
  starting values instead.
- The spear, hammer and arena presentations read `Renderer.material`, which
  copies the material, and never destroy the copies.
- The spear and hammer presentations call `_audioPlayer.Play` without the null
  check their base class uses.
- `HammerPresentation` calls `_animator.SetTrigger` in Telegraph without a null
  check, and `ChangeAnimatorSpeed` uses a clip looked up by name without
  checking it exists.
- Dead code: `AttackPresenter._commitAudioEvent` and the `DebugAttackPresenter`
  `IArena` field, which Unity cannot serialize. Its toggle input is also
  enabled in builds.
- An unused `using NUnit.Framework` in `GameBootstrap`.
- `Assets/_Recovery` holds editor crash-recovery scenes tracked in Git, two of
  them still holding a `PlayerAttacker`, which no longer exists. They are
  likely safe to delete.
- `Assets/Scripts/Domain/Models/Attack/README.md` shows setup code that no
  longer compiles, such as `RectangleArena` built from a `Vector3`, and
  describes attack classes that no longer exist. AGENTS.md
  does not list it as a document, so it either gets a line there or goes.

## Why it is interesting

Each fix is cheap, but none is worth a grill and a branch alone. Kept in one
place, they are not lost.

## What it would touch

Whatever each fix names.

## Open questions

- When a pass is due, and whether it waits for a related entry.

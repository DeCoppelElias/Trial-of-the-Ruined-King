# Difficulty curve

Status: idea.

## What it does

Reshapes how difficulty rises. Today it ramps linearly over 300 seconds on the
spawn interval and attack timing. Difficulty tiers that choose which sequences
can appear are one option.

## Why it is interesting

The original vision asks for a ramp that starts forgiving and becomes intense
without feeling unfair. Today sequences ignore difficulty apart from timing,
`difficultyRating` is unused and goes with the [attack
extensibility](../roadmap/attack-extensibility.md) entry, and the [spawning in the
domain](../adr/domain-spawning.md) decision counts the gap from a wave's last
attack, so the same gap settings now give fewer waves than they did.

## What it would touch

Spawning, the sequence definitions, and attack timing.

## Open questions

- What gaps and burst offsets give the pacing wanted, now that the gap counts
  from a wave's last attack and offsets scale with difficulty?
- Linear, stepped, or tied to [realms](realms.md)?
- Should random spawning weight its attacks? Each attack is equally likely,
  so once the [attack extensibility](../roadmap/attack-extensibility.md)
  entry merges the two spears, half of all random attacks are hammers.

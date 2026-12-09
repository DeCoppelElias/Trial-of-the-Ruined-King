# Difficulty curve

Status: planned, see the [roadmap entry](../roadmap/difficulty-curve.md).

## What it does

Reshapes how difficulty rises. Today it ramps linearly over 300 seconds on the
spawn interval and attack timing. Difficulty tiers that choose which sequences
can appear are one option.

## Why it is interesting

The original vision asks for a ramp that starts forgiving and becomes intense
without feeling unfair. Today sequences ignore difficulty apart from timing
and carry no rating of their own, and the [spawning in the
domain](../adr/domain-spawning.md) decision counts the gap from a wave's last
attack, so the same gap settings now give fewer waves than they did.

## What it would touch

Spawning, the sequence definitions, and attack timing.

## Open questions

- What gaps and burst offsets give the pacing wanted, now that the gap counts
  from a wave's last attack and offsets scale with difficulty?
- Linear, stepped, or tied to [realms](realms.md)?
- How do attack timings and the curve fit together? The
  [fairness](../adr/fairness.md) floors hold at the smallest multiplier, so
  the [fairness guarantees](../roadmap/fairness-guarantees.md) entry grows the
  spear's Warning to 0.4 seconds, longer than it needs early in a run. Revise both together, including whether every attack stage
  should scale, or only Telegraph and Recovery while the warning time stays.
- Should random spawning weight its attacks? Each attack is equally likely,
  so with one spear and one hammer half of all random attacks are hammers.

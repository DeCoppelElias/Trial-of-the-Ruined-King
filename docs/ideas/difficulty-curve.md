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

None left. The [difficulty and intensity](../adr/difficulty-and-intensity.md)
and [fairness](../adr/fairness.md) decisions hold the answers. Ideas that came
out of the grill and were left for later: [attack frequency](attack-frequency.md),
[attack variants](attack-variants.md), [gaps by Intensity](intensity-gaps.md),
[density past the top](top-density.md),
[varied Intensity cycles](varied-intensity-cycles.md) and
[sequence chains](sequence-chains.md).

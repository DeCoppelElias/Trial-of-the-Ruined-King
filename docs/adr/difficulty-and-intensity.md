# Difficulty and intensity

How hard a run gets over time, and how hard each wave is around that.

## Difficulty

Difficulty is a level from 0 to 1, read from the game time since the Intro
ends. It holds at 0 for a first stretch, starting at 30 seconds, so a new
player meets every attack at full length. It then rises with an ease-out, fast
at first and slower near the top, and reaches 1 at three minutes. Players
learn fastest early, and a shrinking time feels faster the shorter it gets, so
an even rise would feel as if it sped up at the end. Stepped tiers were
rejected because each step changes speed and gaps at once, and the player has
to relearn their timing.

Difficulty sets the gap between waves, the timing multiplier and which
sequences are unlocked. At 1 it stops rising, and the run goes on at the top
until the player makes a mistake. Past the top, harder content keeps a
practised player under pressure, not more speed: attack variants, more
complex attacks and [realms](../ideas/realms.md). A curve with no top was
rejected because it would end up faster than the
[fairness](fairness.md) floors allow.

## Intensity

Intensity is how heavy a wave is for its point in the run: light, medium or
heavy. Difficulty sets how fast the attacks are and what can appear, and
Intensity sets how much of it comes now. Intensity never changes speed, so the
player never readjusts their timing between waves.

Waves run in Intensity cycles of a fixed game time, starting at 25 seconds. A
cycle counted in waves would shrink as the gaps shrink, until its Intensity
peaks came too often to stand out. In the first half of a cycle a wave rolls
light or medium, and in the second half medium or heavy. In each half the
chance of the heavier one rises evenly from none to a top chance, starting at
60%. When the cycle's time is up, the next wave is its Intensity peak, which
is always heavy, and a new cycle starts. A wave takes its half and its roll
when it is due. A fixed list of Intensities was rejected as predictable, and
a free roll as having no build-up.

The gap after a wave comes from Difficulty alone. The drop to light waves
after an Intensity peak is the breather, so no longer gap follows it.

## Bursts

A burst's size range runs from one attack up to a top that grows with
Difficulty, starting at two and reaching four. A light burst is one attack. A
medium burst takes the middle of the range, rolling between the two middle
sizes when the middle falls between them. A heavy burst takes the top of the
range, with offsets from the short end of the offset range. The fairness free
share still applies, so a heavy burst comes out smaller when an attack fits
nowhere.

Random attacks are picked evenly.

## Sequences

The author rates each sequence with an Intensity and an unlock difficulty, the
Difficulty from which it can appear. Two measures guide the rating: the
fewest moves that survive it from the start tile that needs the most, and the
fewest tiles left safe at its worst moment. A sequence takes the heavier of
the two ratings. A wave rolls for a sequence at a set chance, starting
at 20%. It then picks among the sequences of its Intensity unlocked at the
current Difficulty, and plays a burst when none fits. A sequence has no top
level, since easy sequences at top speed are the light waves of a late run.

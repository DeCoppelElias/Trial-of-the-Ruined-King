# Ideas

One file per idea that is wanted and not decided, named by the idea. A bug
found outside the work at hand, such as a review finding the branch did not
cause, is an idea too. Each has a status line, then the sections What it
does, Why it is interesting, What it would touch, and Open questions. Nothing
here is committed to.

The status is `idea`. Once an idea is adopted it reads `planned`, with a link
to its roadmap entry. Once it is built or fixed, its file and its line below
are deleted, since the code and its decision now hold it and Git keeps the
rest.

Each idea gets one line below, a link and a few words.

The game:

- [King commentary](king-commentary.md): the Ruined King comments on your play and warms up across runs.
- [Realms](realms.md): environments with their own attacks, reached and unlocked by score.
- [Gold spending](gold-spending.md): what gold buys.
- [Playable characters](playable-characters.md): characters to unlock.
- [Leaderboards](leaderboards.md): comparing scores, locally then online.
- [Challenges](challenges.md): goals within a run that pay gold.
- [Achievements](achievements.md): milestones across runs.
- [Challenge modes](challenge-modes.md): seeded runs and other rulesets.
- [Accessibility](accessibility.md): options for reading attacks.
- [Tutorial and end card](tutorial-and-end-card.md): the start and end of the demo loop.
- [Demo scope](demo-scope.md): what the PC demo must prove, with the original vision document.
- [Attack effects](attack-effects.md): trails, glows, particles and decals that sell each attack stage.
- [Sword sweep](sword-sweep.md): a fast sword that sweeps three edge tiles.
- [Pause menu](pause-menu.md): pause a run with Escape or a button, as a clock hold.
- [Movement](movement.md): how a move feels and how much leeway a dodge gets.
- [Quick restart](quick-restart.md): go again after a death in fewer steps.
- [Revive](revive.md): a wounded recovery challenge instead of the game over screen.
- [Scoring](scoring.md): what a run's score counts.
- [Invulnerability](invulnerability.md): a short window after a hit in which the player cannot be hurt.

Attack system:

- [Spawning in the domain](domain-spawning.md): one clock for waves and attacks.
- [Fairness guarantees](fairness-guarantees.md): free tiles and tile warning times the game enforces.
- [Hitbox or graphic](hitbox-or-graphic.md): which one leads for the spear.
- [Difficulty curve](difficulty-curve.md): how difficulty rises.
- [Attack extensibility](attack-extensibility.md): fewer places to touch when adding an attack.
- [Frame rate independence](frame-rate-independence.md): same timing at any frame rate.

Architecture topics, each grilled on its own to settle a decision and bring the
code in line. The [roadmap](../roadmap/README.md) holds the order.

- [Application layer](application-layer.md): use cases split from the domain model, once services orchestrate.
- [Player port setters](player-port-setters.md): adapters read the player's stats but cannot set them.
- [Time holds in the domain](domain-time-holds.md): hit stop and death slow motion lengths set by the domain, not presenters.
- [Small fixes](small-fixes.md): fixes too small for an entry, done together.

Tooling:

- [Unity MCP](unity-mcp.md): an agent drives the open editor, scenes and screenshots.
- [Documentation and comment rules](documentation-rules.md): what documents and code comments may say, never what the code does.
- [Naming rules](naming-rules.md): a method's name says what it does, not when it is called.
- [Roadmap pane](roadmap-pane.md): a pane beside the chat showing the roadmap, ideas and decisions of any groundwork project.

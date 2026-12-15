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
- [King story](king-story.md): the mad King's child or wife dodges him, hoping he sees what he does.
- [Story campaign](story-campaign.md): a hidden story mode capped at a score, then endless mode from that score up.
- [Realms](realms.md): environments with their own attacks, reached and unlocked by score.
- [Gold spending](gold-spending.md): what gold buys.
- [Playable characters](playable-characters.md): characters to unlock.
- [Leaderboards](leaderboards.md): comparing scores, locally then online.
- [Challenges](challenges.md): goals within a run that pay gold.
- [Achievements](achievements.md): milestones across runs.
- [Challenge modes](challenge-modes.md): seeded runs and other rulesets.
- [Accessibility](accessibility.md): options for reading attacks.
- [Main menu, tutorial and end card](main-menu-tutorial-and-end-card.md): the start and end of the demo loop, with a shop button that says coming soon.
- [Demo scope](demo-scope.md): what the web demo must prove, with the original vision document.
- [Visual direction](visual-direction.md): one style guide for the whole game, and the rendering it needs.
- [Arena and atmosphere](arena-and-atmosphere.md): tiles, the slab under them and the world behind.
- [Ruined King look](ruined-king-look.md): a King who breathes, with a moving galaxy and eyes that light up.
- [Player look](player-look.md): a player character that replaces the placeholder cat knight.
- [UI look](ui-look.md): the HUD, Intro countdown, game over tablet and main menu in one style.
- [Attack visuals](attack-visuals.md): effects and models that make each attack feel epic.
- [Audio](audio.md): music, ambience and sound effects in one sound direction.
- [New attacks](new-attacks.md): a brainstorm, then attacks until there are 3 to 5.
- [Sword sweep](sword-sweep.md): a fast sword that sweeps three edge tiles.
- [Pause menu](pause-menu.md): pause a run with Escape or a button, as a clock hold.
- [Player animation](player-animation.md): transitions and stances that make the player look alive.
- [Revive](revive.md): a wounded recovery challenge instead of the game over screen.
- [Scoring](scoring.md): what a run's score counts.
- [Invulnerability](invulnerability.md): a short window after a hit in which the player cannot be hurt.
- [High score moment](high-score-moment.md): mark the moment a run passes the high score.

Attack system:

- [Escape check](escape-check.md): place random attacks by whether the player can still walk to safety.
- [Attack overlap](attack-overlap.md): keep attack graphics from covering each other's main tile.
- [Grace window](grace-window.md): forgive a hit when danger arrives under a standing player who leaves in time.
- [Travel time](travel-time.md): count travel inside an Impact in the timing floors.
- [Sequence wait](sequence-wait.md): let a sequence start while leftovers stop hurting before its first danger.
- [Attack frequency](attack-frequency.md): when and how often each attack appears, by unlock difficulty and weight.
- [Attack variants](attack-variants.md): harder versions of existing attacks, such as a hammer that strikes twice.
- [Gaps by Intensity](intensity-gaps.md): a longer gap after an Intensity peak, if the top feels like one long peak.
- [Density past the top](top-density.md): the gap keeps shrinking slowly once Difficulty has reached its top.
- [Varied Intensity cycles](varied-intensity-cycles.md): cycles of different lengths, or authored set pieces.
- [Sequence chains](sequence-chains.md): sequences that hand over to each other without a gap.

Architecture topics, each grilled on its own to settle a decision and bring the
code in line. The [roadmap](../roadmap/README.md) holds the order.

- [Application layer](application-layer.md): use cases split from the domain model, once services orchestrate.
- [Player port setters](player-port-setters.md): adapters read the player's stats but cannot set them.

Tooling:

- [Unity MCP](unity-mcp.md): an agent drives the open editor, scenes and screenshots.
- [MCP tool groups](mcp-tool-groups.md): the Unity MCP tools left off, what each needs and costs.
- [Dynamic font churn](dynamic-font-churn.md): the font asset changes on disk after every play.
- [Documentation and comment rules](documentation-rules.md): what documents and code comments may say, never what the code does.
- [Naming rules](naming-rules.md): a method's name says what it does, not when it is called.
- [Web build](web-build.md): the demo played in a browser, from a page on itch.io.
- [Android APK](android-apk.md): a basic portrait build for phones, shared on a GitHub release.
- [Playtesting plan](playtesting-plan.md): where testers come from, from a web demo on itch.io to the app stores.
- [Roadmap pane](roadmap-pane.md): a pane beside the chat showing the roadmap, ideas and decisions of any groundwork project.

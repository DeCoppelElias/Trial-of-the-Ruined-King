# AGENTS.md

A survival dodging game where the player dodges endless waves of escalating attacks on a grid arena, chasing high scores and gold.

This file holds how agents work in this project and when they ask. Past its
first line, it never holds what the project is for or what it decided,
which have documents of their own.

## Documents

- `DESIGN.md` what Trial of the Ruined King is for. Read it before proposing a feature.
- `CONTEXT.md` the glossary. Use its words.
- `docs/adr/` the decisions, one file per decision topic. Its README maps them
  by decision area. Read the ones that bear on a change before making it.
- `docs/ideas/` what is wanted and not decided, and bugs found along the way.
  A new idea goes here without asking, in the format its README gives.
- `docs/roadmap/` the committed build order, listed in its README.
- `README.md` for people who will not read the code: what the project is,
  how to install and run it, and what it can do once built. Never how it is
  built. Agent information never goes there.
- `ARCHITECTURE.md` the map of the code as it is: its assemblies, what each
  one holds, and where the tests live. Read it before changing code. It never
  holds why the code is shaped this way or what the game is for.

Each document says at its top what it holds and never holds. When you are not
sure where something belongs, ask EliasDeCoppel rather than picking. Link a
decision or a roadmap entry rather than restating it.

A document EliasDeCoppel keeps beyond these gets a line in the list above, saying
what it holds and never holds, the way `README.md` has one.

A document holds what its reader cannot get from the code. It repeats the
code only for a reader who will not read it, and only at the level a user
sees: what the project does and how to run it, never how it is built.

`groundwork-docs-check` checks links, indexes and status lines. Run it after
changing any document.

To review the documents, or when EliasDeCoppel asks to check them for document
drift, use `groundwork:reviewing-the-documents`.

After the groundwork plugin updates, or when EliasDeCoppel asks whether the
documents still follow groundwork, bring them in line with
`groundwork:setting-up`.

## Asking

Ask EliasDeCoppel before promoting an idea onto the roadmap, changing an accepted
decision, adding or reordering roadmap entries, and before any push, merge,
pull request or tag. Asking means giving the options with a recommendation and
waiting, not deciding and asking for confirmation afterwards.

When a document has drifted or holds something outside its document scope,
report it with the fix you propose, and change it only after EliasDeCoppel says
go.

A grill writes nothing to the documents until it ends. Then it sends a summary
of every choice and the changes it makes, and applies them on a branch after
EliasDeCoppel says go.

## Roadmap entries

A roadmap entry is built on its own branch, `entry-<slug>`. A review covers
what the branch changed, and a finding it did not cause goes into
`docs/ideas/`. Grill the details it leaves open before planning. Its
implementation plan goes in `plans/`, whatever a planning skill's default is,
and is never committed.

Once the plan is written and before it runs, two subagents review it in
parallel: `plan-architecture-reviewer` for boundaries, ownership, naming and
testability, and, in a Unity project, `unity-expert` for steps that Unity or a
package already does and for Unity pitfalls. Each gets the plan's path and
lists its findings with a severity and a proposed change. EliasDeCoppel
approves the changes, the plan is updated, and a second round runs only when
a change reshaped the plan's design.

When a plan runs inline with `superpowers:executing-plans`, each task ends
with a self-check: reread its diff against the plan and run the tests. Fix
small things at once, and stop to ask EliasDeCoppel only about large ones.
A fix found at an editor check that is more than a tweak goes into the plan
as a task, with its flows before and after, before it is built.

After the last task, a subagent reviews the branch against `main` and the
plan, through `superpowers:requesting-code-review`. It lists every finding
with its severity (important, nit or pre-existing) and a proposed fix.
EliasDeCoppel approves the fixes or comments on them, and nothing is fixed
before that. A new review then covers the fix commits and the code they
touch, and rounds repeat until one finds nothing important. Only then does
EliasDeCoppel play the game, so a plan puts its play check after the review,
never before it.

When a roadmap entry's code is written, or EliasDeCoppel asks to wrap it up,
finish it with `groundwork:finishing-a-roadmap-entry` before any general
finishing skill. Steps this project adds go after this line.

- `ARCHITECTURE.md` describes any code the entry moved or added.

## Owner overrides

Rules of EliasDeCoppel's that change or remove a groundwork rule, one line each.
They win over groundwork's text and skills, and document alignment and the
document review read them first.

- `ARCHITECTURE.md` maps the code, although a document otherwise never repeats it.
- A plan draws every flow it changes as a text diagram, before and after.
- Finishing a roadmap entry skips its code review step, since the code is
  reviewed after implementation.

## Build and run

Unity 6000.3.9f1. Open the project in the Unity Editor to run it, or run the
tests from the Test Runner window. Unity opens a project in one editor at a
time, and that editor holds `Temp/UnityLockfile` locked. With the editor
open, an agent runs the tests through the Unity MCP server. With it closed,
it runs them from a terminal. `<Unity>` below is the path to that editor's
`Unity.exe`.

- EditMode tests: `<Unity> -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults editmode.xml`
- PlayMode tests: `<Unity> -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults playmode.xml`
- Web build: not set up yet. The [web build](docs/roadmap/web-build.md) entry adds its command here.

`tools/run-tests.ps1` runs the tests from a terminal. It finds the editor
through Unity Hub, runs one suite or both, prints the totals and every
failure, and lists compile errors when no results come out. It exits 1 unless
every suite passes, and stops at once while an editor holds the lockfile.

"The tests pass" means both suites pass in full, through either path. The
[testing](docs/adr/testing.md) decision says what an entry must test.

## The open editor

The [editor connection](docs/adr/editor-connection.md) decision sets up the
Unity MCP server. These rules say how agents use it.

- On a machine new to the project, run `tools/set-mcp-prefs.ps1` once with
  the editor closed, before Claude Code first connects.
- A scene or prefab changes only through the server, with the editor open.
  Ask EliasDeCoppel to open it when it is closed. Before changing a scene,
  check it has no unsaved changes, and ask if it has. Save it after the
  change and say what changed. Never hand-edit scene YAML.
- Before running tests through the server, check that no open scene has
  unsaved changes, and ask if one has, since a test run saves them without
  asking. After PlayMode tests, reopen `MainScene` if it is no longer the
  active scene.
- Screenshots go in `captures/`, named by entry and moment, such as
  `attack-visuals-before-telegraph.png`.

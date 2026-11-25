# Documentation and comment rules

Status: idea.

## What it does

Decides what each document and each code comment may say, so neither
describes what the code does. Today that line is not drawn.
`ARCHITECTURE.md` maps the code by design, and an entry is not done until it
describes the code the entry moved. The decisions on ports and adapters,
randomness, game clock and testing name types, folders and fields, while the
events decision names none. Several ideas name the classes they would change.
Many comments restate the line below them or say who calls a method, such as
"Called by RunFlow on each step".

The wanted direction for comments: a comment holds only a reason a reader
could not guess, and that should be rare. Once the rules are set, one sweep
brings every document and every comment in the codebase in line.

## Why it is interesting

A document or comment that describes code goes stale as soon as the code
moves, and nothing checks it. The code and its tests already say what the
code does. Rules here would also settle what an entry has to write before it
is done, which every roadmap entry is bound by.

## What it would touch

`AGENTS.md` (the documents list and what an entry needs to be finished),
`ARCHITECTURE.md`, every decision, the ideas and roadmap READMEs, the comments
in `Assets/Scripts` and `Assets/Tests`, and the `groundwork-docs-check` rules
if any become checkable.

## Open questions

- Does `ARCHITECTURE.md` stay, and if so, does it hold only the shape
  (assemblies and what may reference what) and no class names?
- May a decision name a type or a folder when the rule is about it, such as
  `noEngineReferences` on the domain assembly?
- May an idea's "What it would touch" name files, or only areas of the game?
- May a comment point to the decision it follows, such as
  `See docs/adr/game-clock.md`?
- Do XML `<summary>` comments on public members stay?
- Where does what used to be in the docs go: test names, or nowhere?
- Are the current decisions rewritten to the new rules at once, or as each one
  next changes?

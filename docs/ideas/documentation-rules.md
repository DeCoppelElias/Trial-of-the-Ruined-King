# Documentation rules

Status: idea.

## What it does

Decides what each document may say, so documentation covers concepts and
rules and never describes the code. Today that line is not drawn.
`ARCHITECTURE.md` maps the code by design, and an entry is not done until it
describes the code the entry moved. The decisions on ports and adapters,
randomness, game clock and testing name types, folders and fields, while the
events decision names none. Several ideas name the classes they would change.

## Why it is interesting

A document that describes code goes stale as soon as the code moves, and
nothing checks it. The code and its tests already say what the code does. Rules
here would also settle what an entry has to write before it is done, which
every roadmap entry is bound by.

## What it would touch

`AGENTS.md` (the documents list and what an entry needs to be finished),
`ARCHITECTURE.md`, every decision, the ideas and roadmap READMEs, and the
`groundwork-docs-check` rules if any become checkable.

## Open questions

- Does `ARCHITECTURE.md` stay, and if so, does it hold only the shape
  (assemblies and what may reference what) and no class names?
- May a decision name a type or a folder when the rule is about it, such as
  `noEngineReferences` on the domain assembly?
- May an idea's "What it would touch" name files, or only areas of the game?
- Where does what used to be in the docs go: code comments, test names, or
  nowhere?
- Are the current decisions rewritten to the new rules at once, or as each one
  next changes?

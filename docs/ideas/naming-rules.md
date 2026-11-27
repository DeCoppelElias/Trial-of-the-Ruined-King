# Naming rules

Status: idea.

## What it does

Sets how methods, events and fields are named. The wanted direction for
methods: a name says what the method does, not when or by whom it is called.
`AllowMovement` says what happens. `FinishIntro` named the moment its caller
calls it and hid what it changes. Once the rules are set, one sweep brings
the codebase in line.

## Why it is interesting

A name that describes the caller's moment forces a reader to open the method
to learn what it does, and goes wrong as soon as a second caller appears.
Names that say what they do also carry what comments would otherwise have to
explain, which fits the [documentation and comment rules](documentation-rules.md)
idea. Today the code mixes both styles: `HandleStartGame` and
`HandleExitGameplay` on `PlayerStatsPersistence` name moments, while
`ClearAllAttacks` and `ResetPlayer` name actions.

## What it would touch

`AGENTS.md` or a decision, every `Handle...` and `On...` method that is not an
event handler, and the tests that call them.

## Open questions

- Are event handlers an exception, named for the event they handle, such as
  `OnStateChanged`?
- Where does the rule live: a decision, `AGENTS.md`, or both?
- Do events follow a rule of their own, such as a past tense verb?
- Is the sweep its own entry, or done as each file is next touched?

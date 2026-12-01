# Roadmap pane

Status: idea.

## What it does

A Claude Code mod that shows a pane beside the chat with three views: the
roadmap with each entry's status, the ideas, and the decisions. Opening an
item shows its file. It reads the documents straight from disk and redraws when
they change, so the files stay the only source of truth. It works in any
project with groundwork's documents, not only this one.

## Why it is interesting

The roadmap and the ideas are only visible by opening their README files. A pane
shows where the project stands at a glance, marks the entry on the current
branch, and shows drift, such as an entry branch whose status still reads
`not started`.

## What it would touch

Nothing in this repository's code. The mod lives in its own folder or repository
and reads `docs/roadmap/`, `docs/ideas/` and `docs/adr/`. Shipping it to every
groundwork project would mean adding it to the groundwork plugin or publishing
it beside it.

## Open questions

- Shipped inside the groundwork plugin, or as a mod of its own that groundwork
  projects install?
- Does it depend on the exact README formats, and who keeps the parser in step
  when groundwork changes them?
- Should it show more of the repository later, such as the last test results?

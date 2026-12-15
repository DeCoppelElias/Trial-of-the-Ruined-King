# Unity MCP

Status: planned, see the [roadmap entry](../roadmap/unity-mcp.md).

## What it does

Connects an AI agent to the open Unity Editor through an MCP server, so the
agent can enter and exit Play Mode, read the console, find and change
GameObjects and components in a scene, open and save scenes and prefabs, run
tests, and capture the Game or Scene view as an image to compare with an
earlier one.

## Why it is interesting

Today an agent only sees code and batchmode test results. With the editor in
reach it can check a change in the running game, adjust a scene without hand
editing YAML, and compare screenshots before and after a visual change.

## What it would touch

CoplayDev's `unity-mcp` package and its Python server, an `.mcp.json` at the
repo root for Claude Code, the `.gitignore`, and the build and run section of
`AGENTS.md`.

## Open questions

None. The grill settled them in the
[editor connection](../adr/editor-connection.md) decision.

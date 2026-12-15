# Web build

Status: planned, see the [roadmap entry](../roadmap/web-build.md).

## What it does

A web build of the demo, played in a browser on PC from a page on itch.io.
The portrait play area sits centred in the page. An editor build script makes
it from a terminal, and `AGENTS.md` lists its command.

## Why it is interesting

The demo is for testing with players, and a browser build has nothing to
install. Feedback jams and Shorts viewers play browser games far more often
than downloads, as the [playtesting plan](playtesting-plan.md) says. The
game moves to mobile after the demo, so no native PC build is made.

## What it would touch

The web player settings, a build script in an editor assembly, the canvas
and page layout, and the itch.io page.

## Open questions

- Can the player switch to fullscreen in the browser, and how?
- Does the run pause when the browser tab loses focus, through the pause menu?
- How large is the download, and how long does the first load take?
- Do the high score and gold persist between visits in the browser?
- Does the web build run on a phone browser, or is that left to the Android
  APK?
- Is `manage_build`, already on in the Unity MCP server, enough to make
  the web build, or does another of the [MCP tools](mcp-tool-groups.md) help?

# MCP tool groups

Status: idea.

## What it does

Turns on more of the Unity MCP server's tool groups, each in the entry that
needs it. The [editor connection](../adr/editor-connection.md) decision keeps
only `core`, `testing` and `docs` on until then.

Free and local, with no account:

- `blender_bridge` builds models in Blender through code. It needs Blender
  and the open source BlenderMCP add-on running. It suits clean low-poly
  shapes such as weapons, less so detailed figures such as the King.
- `vfx` edits particles, trails, line renderers and shaders.
- `animation` edits Animators and clips, and slices sprite sheets.
- `ui` edits UI Toolkit documents and styles.
- `profiling` reads the profiler and the Frame Debugger.

Free with an account:

- `import_model` brings in Sketchfab models with a free API token. Each model
  has its own licence, often CC-BY, which asks for credit, and some cost money.

Paid, through outside services:

- `generate_model` makes 3D models through Tripo, Meshy or fal.ai, on
  credits with small free tiers. The meshes tend to be dense, and free tier
  licences can forbid commercial use.
- `generate_image` and `generate_audio` make images and sounds through fal.ai
  or OpenRouter, paid per generation.

`scripting_ext` runs any C# inside the editor and edits ScriptableObjects.
`core` already holds `manage_build` for player builds and platform switches.

## Why it is interesting

The visual and audio entries need models, effects and sounds, and these
tools could make or import them without leaving the agent's session.

## What it would touch

The tool groups the server shows, `AGENTS.md` where a group needs a rule,
API keys kept outside the repo, and the credits in the game for licensed
models.

## Open questions

- What do the paid services cost at the time, and do their licences allow an
  itch.io release?
- Does `scripting_ext` ever earn its reach, given it can do anything the
  editor can?

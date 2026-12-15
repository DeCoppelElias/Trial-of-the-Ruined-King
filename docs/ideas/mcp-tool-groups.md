# MCP tool groups

Status: idea.

## What it does

Turns on more of the Unity MCP server's tool groups, each in the entry that
needs it. The [editor connection](../adr/editor-connection.md) decision keeps
only `core`, `testing` and `docs` on until then.

Each tool can be switched on by itself, so an entry need not take a whole
group.

Free and local, with no account:

- `vfx` edits particles, trails, line renderers, shaders and textures.
- `animation` edits Animators, controllers and clips.
- `ui` edits UI Toolkit documents and styles. The game's UI is uGUI with
  TextMeshPro today, so it helps only if the UI moves to UI Toolkit.
- `profiling` reads the profiler and the Frame Debugger.
- `probuilder` builds and edits meshes with ProBuilder, which the project
  does not have installed.

`asset_gen` holds tools that make or bring in assets, each with its own
needs:

- `blender_bridge` builds models in Blender through code. It is free and
  local, but needs Blender and the open source BlenderMCP add-on running. It
  suits clean low-poly shapes such as weapons, less so detailed figures such
  as the King.
- `import_model_file` brings in a local FBX, OBJ or glTF file.
- `import_model` brings in Sketchfab models with a free API token. Each model
  has its own licence, often CC-BY, which asks for credit, and some cost money.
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

- The visual direction turned on no new group. Does arena and atmosphere
  need `generate_image` for backdrop art?

- What do the paid services cost at the time, and do their licences allow an
  itch.io release?
- Does `scripting_ext` ever earn its reach, given it can do anything the
  editor can?

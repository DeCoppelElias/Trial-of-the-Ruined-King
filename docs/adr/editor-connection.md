# Editor connection

Agents reach the open Unity Editor through CoplayDev's `unity-mcp`, its Unity
package and its Python server pinned to the same release and upgraded only
together. Claude Code starts the server over stdio from a committed
`.mcp.json` that holds no machine paths. The server's telemetry is off.
The package keeps its own settings as per-machine editor preferences outside
the repo, and on each editor start it rewrites any Claude Code server named
`UnityMCP`, so ours is never given that name.

Only the `core`, `testing` and `docs` tool groups are on. Another group is
turned on by the grill of the entry that needs it, so its cost and what it
sends off the machine are weighed against a real asset. Code is never edited
through the server's script tools, so every change stays a plain diff.

The tests run through the server with the editor open, or through the
batchmode script with it closed, since Unity opens a project in one editor at
a time. Either path counts. Screenshots are compared by eye, kept in a
gitignored `captures/` folder, which leaves presentation untested as the
[testing](testing.md) decision says.

The official server in `com.unity.ai.assistant` lost because it is a
pre-release inside a large assistant package the project does not use, and
that package starts a process that outlives the editor and hangs terminal
runs.

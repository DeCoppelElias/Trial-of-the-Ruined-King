# Trial of the Ruined King architecture

This file maps the code as it is today: its assemblies, what each one holds,
and where the tests live. It is written for whoever changes the code. It never
holds why the code is shaped this way, which belongs in `docs/adr/`, or what
the game is for, which belongs in `DESIGN.md`. Update it in the same change
that moves, adds or removes an assembly or a port.

## Code layout

The code follows the [ports and adapters](docs/adr/ports-and-adapters.md)
decision. `Assets/Scripts/Domain` is the game's rules in plain C# with no Unity
references. Each `Assets/Scripts/Adapter.*` folder is its own assembly that
depends on the domain and connects it to Unity. Adapters reference only the
domain, Unity packages and `Shared`, except `Bootstrap`, which references
everything.

- `Domain`: one namespace per layer.
  - `Domain/Models` (`Domain.Models`): the arena, attacks, player, coin, game
    state, the move buffer and its settings, the lengths of the time holds, the attack definitions and placements, the spawning and
    fairness settings and sequences, the difficulty curve, the Intensity cycle and the burst
    settings, `PlacementRule`, which judges a random placement, `TimingFloors`, which holds
    every attack at its read time and warning time, and `RandomSource`, which every roll in
    the game goes through.
  - `Domain/Services` (`Domain.Services`): the services behind the driving
    ports, `RunSeeder`, which reseeds the run's `RandomSource`,
    `GameStateService`, which holds the game state and starts a run, finishes
    its intro and its death, retries it and ends it, and `RunFlow`, which steps
    a run, queues and applies its moves, pauses for a hit and reports the
    player's death. `AttackSpawner` under `Spawning`
    spawns waves through the attack definitions, and `CoinService` places coins,
    both as steps of `RunFlow`.
    Adapters change the state through `IGameStateService`, read it through
    `IGameState` and move through `IRunFlow`. The game clock calls
    `RunFlow`'s step.
  - `Domain/Ports/Driving` (`Domain.Ports.Driving`): the domain's API, which
    adapters call. The services implement it.
  - `Domain/Ports/Driven` (`Domain.Ports.Driven`): `IStorage` and `ILogger`,
    which adapters implement.
- `Adapter.Bootstrap`: `GameBootstrap`, which builds and wires everything.
- `Adapter.Gameplay`: `DomainUpdater`, which feeds the game clock real time and
  copies its speed into `Time.timeScale`, `RunSettings`, the asset a run is
  built from, and the attack sequence assets.
- `Adapter.GamePresentation`: everything the player sees and hears of a run,
  including `ArenaSpace`, which maps tiles to world positions,
  `RunIntroPresenter`, which plays the start of a run, `DeathPresenter`, which
  plays its death, `ArenaPresenter`, which builds the arena and crumbles it
  when a run is left, and the attack assets,
  each of which builds its attack's domain definition and draws its attacks.
  `SceneLightingPresenter` owns the scene's lights, ambient, fog, grading
  volume and side dims, applies a `RealmPalette` asset, and darkens the hall,
  its sky and the King on a death. `CameraManager` owns the camera: it fits the arena into the
  portrait frame through `PortraitFraming` and plays shake and zoom on top.
- `Adapter.Player`: player input, one move per newly pressed direction. On the
  game over screen a direction retries and Back returns to the menu.
- `Adapter.UI`: menus, stats, the game over tablet, and `PortraitCanvas`,
  which keeps the canvas scaled to the portrait column.
- `Adapter.PlayerPrefsStorage`: implements `IStorage` with PlayerPrefs.
- `Adapter.UnityLogging`: implements `ILogger` with the Unity console.
- `Shared`: a library, not an adapter. It holds the base class of the attack
  assets, which gameplay and presentation both use, the base class of
  every scene component the root wires, and `PortraitLayout`, the portrait
  column's shape.
- `Assets/Scripts/Editor`: inspector drawers.

The assembly names drop the `Adapter.` prefix of their folders, so `Gameplay`,
`GamePresentation` and so on.

## Tests

Tests live in `Assets/Tests`, one folder and assembly per assembly under test,
as the [testing](docs/adr/testing.md) decision sets out. How to run them is in
`AGENTS.md`.

- `Domain` (`Domain.Tests`): EditMode tests of the domain models and services.
  `Fakes` holds in-memory stand-ins for the driven ports, and an arena with
  missing tiles.
- `GamePresentation` (`GamePresentation.Tests`): EditMode tests of `ArenaSpace`
  and `PortraitFraming`, and a check that every attack asset can draw its attack.
- `Gameplay` (`Gameplay.Tests`): EditMode tests that build every attack
  definition and sequence asset and the `Run Settings` asset, as the game does
  at startup.
- `Shared` (`Shared.Tests`): EditMode tests of `PortraitLayout`.
- `PlayMode` (`PlayMode.Tests`): the smoke test, which loads `MainScene` and
  starts a run.

## Tools

`tools/` holds PowerShell scripts for working on the project, run from a
terminal. How and when to run them is in `AGENTS.md`.

- `run-tests.ps1` runs one test suite or both in batchmode and prints a summary.
- `set-mcp-prefs.ps1` sets the Unity MCP package's editor preferences on this
  machine.

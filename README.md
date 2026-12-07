# Dracula for Slay the Spire 2

Dracula is a custom playable character built with C#, .NET, Godot, and BaseLib. His card pool centers on **Blood**, a combat resource generated through aggressive play and calculated HP sacrifice.

## Features

- Custom selectable character with 72 starting HP
- Ten-card starter deck and 15 upgradeable cards
- Blood resource and threshold-based card effects
- Crimson Signet starter relic
- Custom character-selection artwork, icons, and combat poses
- English localization

## Requirements

- Slay the Spire 2 public beta v0.111.1 or newer
- BaseLib v3.4.9 or newer
- .NET SDK compatible with the current game and BaseLib toolchain

## Development

The project expects a local Slay the Spire 2 installation so its build can reference the game and BaseLib assemblies. `Sts2PathDiscovery.props` handles path discovery; developers can also provide `Sts2Path` explicitly during a build.

```powershell
dotnet build .\Dracula.csproj -c Release -p:Sts2Path="C:\path\to\Slay the Spire 2"
```

Godot resources live under `Dracula/`, while the C# implementation lives under `DraculaCode/`.

## Automated builds

`build.ps1` validates the repository, compiles the C# project, exports the Godot PCK, assembles the installable folder, creates a versioned ZIP, and writes a SHA-256 checksum.

```powershell
.\build.cmd -Sts2Path "C:\path\to\Slay the Spire 2" -GodotPath "C:\path\to\godot.exe"
```

Use `-SkipPck` for a DLL-only build or `-NoRestore` when NuGet packages are already restored. Generated artifacts are written to `release/` and are intentionally excluded from Git.

GitHub Actions runs `tools/validate-project.ps1` on every push and pull request. Compilation remains local because the game assemblies required by the mod SDK are not redistributed in this repository.

## Installation

Release archives contain a `Dracula` folder with the compiled DLL, PCK, and manifest. Copy that folder into the game's `mods` directory and enable it from the Mods menu.

## Status

Version 0.1.0 is an early playable release. Card, relic, and power illustrations currently include temporary placeholders.

This is an unofficial fan-made mod and is not affiliated with Mega Crit.

# Dracula for Slay the Spire 2

Play as Dracula and trade health for Blood to power up your deck. Your Crimson Signet starts each fight with 2 Blood. At 3 Blood, Night Claw strikes twice and Mist Guard grants block twice.

[Download on Nexus Mods](https://www.nexusmods.com/slaythespire2/mods/1667?tab=files) · [Downloads](#downloads) · [Installation](#installation) · [Image gallery](https://www.nexusmods.com/slaythespire2/mods/1667?tab=images)

[![Dracula mod preview](https://staticdelivery.nexusmods.com/mods/8916/images/1667/1667-1796345182-583222486.png)](https://www.nexusmods.com/slaythespire2/mods/1667?tab=images)

<a href="https://staticdelivery.nexusmods.com/mods/8916/images/1667/1667-1796345201-1222900451.png"><img src="https://staticdelivery.nexusmods.com/mods/8916/images/1667/1667-1796345201-1222900451.png" width="48%" alt="Dracula mod gallery image 2"></a>
<a href="https://staticdelivery.nexusmods.com/mods/8916/images/1667/1667-1796345208-1894653196.png"><img src="https://staticdelivery.nexusmods.com/mods/8916/images/1667/1667-1796345208-1894653196.png" width="48%" alt="Dracula mod gallery image 3"></a>

## Downloads

<!-- nexus-downloads:start -->
**50 total downloads** · **41 unique downloads** on Nexus Mods as of 2026-12-08.
<!-- nexus-downloads:end -->

[View current download stats](https://www.nexusmods.com/slaythespire2/mods/1667?tab=stats) · [Nexus Mods listing](https://www.nexusmods.com/slaythespire2/mods/1667)

## Installation

1. Install the Slay the Spire 2 mod loader and BaseLib v3.4.9 or newer. The mod targets the public beta v0.111.1 or newer.
2. Download the main archive from the [Files tab](https://www.nexusmods.com/slaythespire2/mods/1667?tab=files).
3. Extract the included `Dracula` folder into the game's `mods` directory.
4. Enable Dracula in the Mods menu, start a Standard Run, and select Dracula.

Dracula starts with 72 HP and a ten-card deck. The mod includes 15 upgradeable cards, custom combat poses, and English localization.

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

## Status

Version 0.1.0 is an early playable release. Card, relic, and power illustrations currently include temporary placeholders.

This is an unofficial fan-made mod and is not affiliated with Mega Crit.

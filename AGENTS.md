# AGENTS.md

## Project Overview

This is a collection of Unity Mod Manager (UMM) / Harmony mods for **Pathfinder: Wrath of the Righteous** by aedenthorn. The primary focus is the **FreeCamera** mod which unlocks camera controls (FOV, rotation, elevation), adapted for **handheld play on devices like the ASUS ROG Ally** via gamepad-friendly bindings (`HandheldMode` in settings).

## Cursor Cloud specific instructions

### Build System

- Projects target `net480` (.NET Framework 4.8) using SDK-style `.csproj` files.
- Build tool: `dotnet build` with .NET SDK 8.0.
- The solution references game DLLs via `$(GamePath)` defined in `solution_private.targets` (gitignored).
- In the cloud environment, stub DLLs are used in place of real game DLLs (located in `GameStubs/`).

### Building the FreeCamera mod

```bash
dotnet build FreeCamera/FreeCamera.csproj -p:SolutionDir=/workspace/
```

- Always pass `-p:SolutionDir=/workspace/` when building individual projects (otherwise `$(SolutionDir)` is empty and imports fail).
- Release build: add `-c Release`.
- Output: `FreeCamera/bin/Debug/net480/FreeCamera.dll` (or `Release/net480/`).
- A zip is also auto-produced at `FreeCamera/bin/FreeCamera.zip`.

### Stub DLLs

- Game DLL stubs live in `GameStubs/Wrath_Data/Managed/` and `GameStubs/Wrath_Data/Managed/UnityModManager/`.
- Stub source is in `tools/stubs/` — each subfolder is a netstandard2.0 project producing one reference DLL.
- To regenerate stubs: `bash tools/build_stubs.sh`
- If you add new game type references (e.g. new `using Kingmaker.*` types), you must add the type signatures to the appropriate stub source file and rebuild stubs.

### Key Files (FreeCamera mod)

| File | Purpose |
|------|---------|
| `FreeCamera/Main.cs` | Harmony patches for camera zoom, rotation, elevation, reset |
| `FreeCamera/Settings.cs` | UMM mod settings (keybinds, FOV range, speed multipliers) |
| `FreeCamera/Info.json` | UMM mod metadata |
| `AedenthornUtils/AedenthornUtils.cs` | Shared utility (key checking, raycasting) — compiled into FreeCamera via linked file |

### Testing Notes

- There are **no automated tests** in this repository (it's a game mod — testing requires the actual game running).
- Validation is limited to compilation: zero errors and zero warnings confirms correctness of the C# code.
- Runtime testing must be done by loading the built DLL in Pathfinder: WotR with Unity Mod Manager installed.

### Gotchas

- `solution_private.targets` is gitignored but **required** for builds. The update script regenerates it.
- The `PostBuild` target in `solution.targets` tries to copy output to `$(GamePath)\Mods\` — this harmlessly fails in CI/cloud (the copy target just creates `GameStubs/Mods/FreeCamera/`).
- Other projects in the solution (QuickSwap, LootPreview, etc.) reference additional game types not present in stubs; they will not build. Only FreeCamera is the focus.
- The `AedenthornUtils.cs` file is included in FreeCamera via `<Compile Include="..\AedenthornUtils\AedenthornUtils.cs" Link="..." />` — it's compiled directly into the mod, not as a separate assembly.

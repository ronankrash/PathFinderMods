# Pathfinder: Wrath of the Righteous — Mods (ROG Ally focus)

Unity Mod Manager (UMM) mods for **Pathfinder: Wrath of the Righteous**, with a focus on making **Free Camera** comfortable on handheld PCs such as the **ASUS ROG Ally**.

## Free Camera on ROG Ally

The [Free Camera](https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/122) mod unlocks zoom, elevation, and tilt. The original controls assume a keyboard and mouse. **Handheld / gamepad mode** adds Xbox-style bindings so you can play with the Ally’s built-in controller.

### Default gamepad layout (Handheld mode ON)

| Action | Control |
|--------|---------|
| Zoom in/out | Right stick up/down |
| Quick zoom | Hold **LB** while zooming |
| Raise / lower camera | Hold **RB** + right stick up/down |
| Tilt camera (X axis) | Hold **LB** + left stick up/down (or Q/E on keyboard) |
| Roll camera (Z axis) | Hold **RB** + left stick left/right (or Q/E on keyboard) |
| Free look (fine aim) | Hold **LB** or **RB** + right stick |
| Reset tilt & height | Hold **LB** + **Y** |

Keyboard shortcuts from the original mod still work (Shift/Ctrl + keys, scroll wheel, middle mouse).

### Install

1. Install [Unity Mod Manager](https://www.nexusmods.com/site/mods/21/) for Wrath of the Righteous.
2. Build or download `FreeCamera.zip` and install via UMM (drag onto UMM or extract to the game `Mods` folder).
3. In game, open UMM (**Ctrl+F10**), enable **Free Camera**, and leave **Handheld / gamepad mode** enabled.
4. If sticks or zoom feel wrong, adjust axis names in the mod settings (Unity [Input Manager](https://docs.unity3d.com/Manual/class-InputManager.html) naming, e.g. `joystick button 4`, `Joystick Axis 6`).

### Build from source (no game install)

```bash
bash tools/setup_cloud_env.sh   # if using cloud/CI stubs
dotnet build FreeCamera/FreeCamera.csproj -p:SolutionDir=/workspace/
```

Output: `FreeCamera/bin/Debug/net480/FreeCamera.dll` and `FreeCamera/bin/FreeCamera.zip`.

See [AGENTS.md](AGENTS.md) for cloud agent and stub details.

## Other mods

This repository contains additional UMM mods (QuickSwap, LootPreview, etc.). Only **FreeCamera** is set up to build against stub DLLs without a full game install.

# SideScroller

A professional 2D platformer built with **MonoGame + MonoGame.Extended** targeting PC (Windows/macOS/Linux) with portability in mind.

## Stack

| Layer | Technology |
|---|---|
| Framework | MonoGame 3.8.x (DesktopGL) |
| Extensions | MonoGame.Extended 4.x |
| Language | C# 13 / .NET 9 |
| Level editor | Tiled (.tmx) — pipeline WIP |
| Sprites | Aseprite → sprite sheets |
| Resolution | 1280×720 virtual (letterboxed) |

## Project Structure

```
SideScroller/
├── Src/
│   ├── Core/           # GameRoot, Constants
│   ├── Screens/        # ScreenManager, GameScreen, GameplayScreen
│   ├── Input/          # InputHandler (keyboard + gamepad)
│   ├── Physics/        # AABB, KinematicBody (swept collision)
│   ├── Player/         # PlayerEntity (movement, dash, coyote time, jump buffer)
│   ├── Camera/         # FollowCamera (dead zone, look-ahead, world clamp)
│   ├── Animation/      # SpriteAnimator, AnimationClip
│   └── World/          # Level (tile data, solid queries)
├── Content/            # MonoGame content pipeline assets
└── SideScroller.csproj
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- MonoGame templates: `dotnet new install MonoGame.Templates.CSharp`

## Running

```bash
dotnet run
```

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | Arrow keys / WASD | Left stick |
| Jump | Space / Z | A |
| Dash | Left Shift / X | X |
| Attack | J / C | B |
| Pause | Escape | Start |

## Mechanics Implemented

- [x] Kinematic AABB swept collision (per-axis resolution)
- [x] Gravity + terminal velocity
- [x] Horizontal movement with ground/air friction
- [x] Variable-height jump (cut on release)
- [x] Coyote time (grace period after ledge)
- [x] Jump buffering (pre-land input window)
- [x] Directional dash with cooldown
- [x] Smooth follow camera with dead zone + look-ahead
- [x] Virtual 1280×720 resolution with letterbox scaling
- [x] Stack-based screen manager
- [x] Frame-based sprite animator (grid layout)
- [ ] Tiled .tmx level loader (placeholder test level active)
- [ ] Sprite assets (placeholder colored rect active)
- [ ] Audio
- [ ] HUD / UI

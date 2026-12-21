# NEON FRONTIER

Original Android-first open-world vehicle driving simulator built around an **offline-first** experience. Unity 6 LTS + URP is the target client stack. An internet connection, online account or remote service is never required for core gameplay.

## Product architecture decision
- **Offline by default:** driving, missions, levels, AI, garage, unlocks and progression run locally.
- **Local save is primary:** player progress and settings are stored on the device using a versioned save system.
- **Optional Google cloud backup:** opt-in enhancement, never a gameplay dependency.
- **No mandatory backend or multiplayer:** no required PlayFab, Supabase, Cloudflare, account service, dedicated server or always-online check.

## Visual and gameplay quality goals
- High-definition, sharp vehicle presentation with detailed original meshes, PBR materials, high-quality textures and carefully tuned lighting.
- Avoid visibly blurry vehicle textures: use appropriate texture resolution, mipmaps, anisotropic filtering, texture compression settings and platform-aware quality profiles.
- An expansive open-world driving environment with wide realistic-feeling highways, connected secondary roads, countryside, hills, off-road routes and varied scenery.
- A live FPS counter in the on-screen top information bar, with additional performance diagnostics available in development builds.
- Customizable Android touch controls: players can move, resize and reposition steering, throttle, brake and other buttons; layouts are saved locally.
- Adjustable graphics settings so players can balance visual quality and performance on different Android hardware.

## Current prototype contents
- Procedural greybox road, vehicle, WheelColliders, chase camera and basic touch UI.
- Unity Editor scene-builder menu command.
- Blender script for four original vehicle blockout FBXs.
- Documentation for scene setup, art import, Android build, offline persistence, architecture and roadmap.

## Quick start
1. Create a Unity 6 LTS **3D (URP)** project.
2. Copy `Game/Assets/NeonFrontier` into the Unity project's `Assets` folder.
3. Select **Neon Frontier → Build 3D Prototype Scene**.
4. Open the generated scene and press Play.
5. See the documentation in `Documentation/`, especially `Visual-Quality-and-World-Design.md`.

## Original vehicle roster
| Vehicle | Class | Intended feel |
|---|---|---|
| Titan 4x4 | Off-road SUV | Stable, high clearance |
| Vex GT | Sports coupe | Responsive road handling |
| Phantom Buggy | Lightweight off-road | Agile, loose surface |
| Solaris X | Supercar | High speed, low ride height |

Names and tuning are fictional/original. No PUBG Mobile assets or proprietary vehicle data are included.

## Save and cloud policy
Local device storage is the source of truth for offline play. Optional cloud backup must use a provider adapter and explicit player consent. Never block the main menu or saved local progress on a network request.

## Status
This repository is an early source prototype, not yet a complete Unity project, compiled game, tested APK or production-ready open world. The current primitive vehicle and fixed-position touch UI are greybox foundations, not the final HD vehicle art or customizable control system. Unity compilation, gameplay validation, local save implementation, Android device testing and optional Google integration remain milestones.

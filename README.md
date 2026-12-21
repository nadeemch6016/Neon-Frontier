# NEON FRONTIER

Original Android-first open-world vehicle driving simulator built around an **offline-first** experience. Unity 6 LTS + URP is the target client stack. An internet connection, online account or remote service is never required for core gameplay.

## Product architecture decision

- **Offline by default:** driving, missions, levels, AI, garage, unlocks and progression run locally.
- **Local save is primary:** player progress and settings are stored on the device using a versioned save system.
- **Optional Google cloud backup:** cloud backup/synchronization is an opt-in enhancement, not a gameplay dependency. The game must remain fully usable if the player never signs in or Google services are unavailable.
- **No mandatory backend:** no required PlayFab, Supabase, Cloudflare, account service, multiplayer server or always-online check.
- **No required multiplayer:** initial release is single-player and offline.

## Current prototype contents
- Procedural greybox road, vehicle, WheelColliders, chase camera and touch UI.
- Unity Editor scene-builder menu command.
- Blender script for four original vehicle blockout FBXs.
- Documentation for scene setup, art import, Android build, offline persistence, architecture and roadmap.

## Quick start
1. Create a Unity 6 LTS **3D (URP)** project.
2. Copy `Game/Assets/NeonFrontier` into the Unity project's `Assets` folder.
3. Select **Neon Frontier → Build 3D Prototype Scene**.
4. Open the generated scene and press Play.
5. See `Documentation/3D-Prototype-Scene.md`, `Documentation/Art-Pipeline.md` and `Documentation/Local-Progress-and-Cloud-Save.md`.

## Original vehicle roster
| Vehicle | Class | Intended feel |
|---|---|---|
| Titan 4x4 | Off-road SUV | Stable, high clearance |
| Vex GT | Sports coupe | Responsive road handling |
| Phantom Buggy | Lightweight off-road | Agile, loose surface |
| Solaris X | Supercar | High speed, low ride height |

Names and tuning are fictional/original. No PUBG Mobile assets or proprietary vehicle data are included.

## Save and cloud policy
Local device storage is the source of truth for offline play. Optional cloud backup must use a provider adapter and explicit player consent. Define conflict handling, account recovery, data privacy and service availability before enabling cloud sync. Never block the main menu or saved local progress on a network request.

## Status
This repository is an early source prototype, not yet a complete Unity project, compiled game, tested APK or production-ready open world. Unity compilation, gameplay validation, local save implementation, Android device testing and any optional Google integration remain explicit milestones.

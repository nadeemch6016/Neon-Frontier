# NEON FRONTIER

Original Android-first open-world vehicle driving simulator. Unity 6 LTS + URP is the target client stack; cloud services are a later hybrid layer.

## Current prototype contents
- Procedural greybox road, vehicle, WheelColliders, chase camera and touch UI.
- Unity Editor scene-builder menu command.
- Blender script for four original vehicle blockout FBXs.
- Documentation for scene setup, art import, Android build, architecture and roadmap.

## Quick start
1. Create a Unity 6 LTS **3D (URP)** project.
2. Copy `Game/Assets/NeonFrontier` into the Unity project's `Assets` folder.
3. Select **Neon Frontier → Build 3D Prototype Scene**.
4. Open the generated scene and press Play.
5. See `Documentation/3D-Prototype-Scene.md` and `Documentation/Art-Pipeline.md`.

## Original vehicle roster
| Vehicle | Class | Intended feel |
|---|---|---|
| Titan 4x4 | Off-road SUV | Stable, high clearance |
| Vex GT | Sports coupe | Responsive road handling |
| Phantom Buggy | Lightweight off-road | Agile, loose surface |
| Solaris X | Supercar | High speed, low ride height |

Names and tuning are fictional/original. No PUBG Mobile assets or proprietary vehicle data are included.

## Status
This repository is an early source prototype. It is not yet a complete Unity project, compiled game, tested APK, deployed cloud backend, or production-ready open world. Unity and Android validation remain explicit milestones.

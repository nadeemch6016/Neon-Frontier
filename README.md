# NEON FRONTIER

An original Android-first open-world 3D vehicle simulator built with Unity 6 LTS + URP.

**Official direction: Hybrid cloud game.** The simulation and rendering run locally on Android for responsive driving. Cloud services provide player identity, synchronized progression, garage inventory, missions, leaderboards and (in a later phase) authoritative multiplayer sessions.

> Repository status: this is a source scaffold and prototype. It is not yet a complete Unity project, compiled Android APK, deployed cloud backend, or finished open world. Unity and Android builds must be compiled and device-tested before they are described as working releases.

## Product pillars
- Responsive local vehicle physics and touch controls.
- Original fictional vehicles: Titan 4x4, Vex GT, Phantom Buggy and Solaris X.
- Open-world driving and progression.
- Cloud-connected player profile, garage, progression and mission data.
- Graceful offline play with queued synchronization where safe.
- Multiplayer is a later milestone, not a prerequisite for the first playable build.

## Architecture
- **Client:** Unity 6 LTS + URP; Android-first; local Rigidbody/WheelCollider simulation.
- **Cloud backend:** PlayFab is the selected candidate for player identity, player data, inventory/progression and server-side functions. No live PlayFab environment is configured yet.
- **Online transport:** Unity Netcode for GameObjects + Unity Transport is the planned Unity networking stack for a later server-authoritative multiplayer milestone.
- **Persistence:** local versioned save/cache first; cloud sync when authenticated and online. Conflict policy and server validation are documented in [Cloud Backend Plan](Documentation/Cloud-Backend-Plan.md).
- **Security:** never ship service secrets, admin keys or privileged credentials in the client.

See [System Architecture](Documentation/Architecture.md), [Development Roadmap](Documentation/Development-Roadmap.md), and [QA Checklist](Documentation/QA-Checklist.md).

## Prototype setup
1. Install Unity 6 LTS with Android Build Support (SDK, NDK and OpenJDK).
2. Create a new 3D (URP) project named NeonFrontier.
3. Copy Game/Assets/NeonFrontier into the project's Assets folder.
4. Follow [Prototype Scene Setup](Documentation/Prototype-Scene-Setup.md) and [Android First Drive Test](Documentation/Android-First-Drive-Test.md).
5. Test the vehicle on device; do not treat the standalone browser driving demo as the Unity 3D build.

## Development status
- [x] Repository scaffold and vehicle prototype source committed.
- [x] Standalone 2D browser driving test added (not the 3D Unity game).
- [x] Hybrid-cloud architecture and implementation roadmap documented.
- [ ] Complete Unity project metadata/package setup and compile validation.
- [ ] Verify 4WD Titan drivetrain, input routing, physics and touch UI in Unity.
- [ ] Android device build and performance baseline.
- [ ] PlayFab development environment and client integration.
- [ ] Local-first save and cloud synchronization.
- [ ] Multiplayer and live operations after the single-player foundation is stable.

## IP and asset policy
All vehicle names, tuning values, models, textures, sounds, UI and environments must be original or properly licensed. PUBG Mobile is an inspiration reference only. Do not extract, copy or redistribute its proprietary assets or game files.

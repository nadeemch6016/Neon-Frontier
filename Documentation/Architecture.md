# NEON FRONTIER — System Architecture

## 1. Architecture decision
Adopt a **hybrid cloud game**. Unity runs rendering, vehicle simulation, camera, input and the core single-player loop locally on Android. Cloud services provide identity, durable player data and online services. This keeps steering and vehicle response independent of network round trips.

## 2. Logical components

    Android app (Unity 6 LTS + URP)
      ├─ Presentation: HUD, menus, garage, touch controls
      ├─ Gameplay: missions, checkpoints, rewards presentation
      ├─ Vehicle simulation: Rigidbody + WheelCollider (local)
      ├─ Local persistence: versioned save/cache + sync queue
      └─ Service interfaces
           ├─ IPlayerIdentity
           ├─ IPlayerDataService
           ├─ IInventoryProgressionService
           └─ ILeaderboardService
                     │ HTTPS / authenticated requests
                     ▼
              Cloud backend (selected: PlayFab)
                ├─ Player identity / account linking
                ├─ Player profile and progression
                ├─ Garage inventory and unlocks
                ├─ Mission state / validated rewards
                └─ Server-side functions and leaderboards

    Later online multiplayer:
    Unity client ⇄ Unity Transport ⇄ authoritative dedicated game server
                 (Netcode for GameObjects; separate milestone)

## 3. Responsibilities and trust boundaries

### Client-authoritative for feel, not value
The client owns input sampling, camera, local vehicle feel and offline single-player simulation. The client may display provisional results but must not be trusted to grant premium currency, exclusive inventory, competitive leaderboard scores or ranked race rewards.

### Backend-authoritative data
The backend validates identity, durable progression, inventory ownership, reward claims, currency balances and competitive results. Use server-side functions for privileged mutations. Never place PlayFab secret keys, service credentials, admin tokens or signing keys in the Unity client or Git repository.

### Offline behavior
- Allow local driving and locally available single-player content without login where product policy permits.
- Store a versioned local snapshot and queue eligible sync operations.
- Show clear states: offline, syncing, synced, conflict, and authentication required.
- Do not queue irreversible purchases or privileged reward grants as trusted client operations.
- On reconnect, authenticate, fetch authoritative state, submit idempotent operations, then reconcile.

## 4. Technology choices
- Unity 6 LTS + URP, Android first.
- Local vehicle physics: Unity Rigidbody and WheelCollider, tuned and profiled on device.
- Cloud backend candidate: PlayFab for player identity/data/inventory/leaderboard/server-side functions. This is an architectural selection only; no title/environment or SDK is configured in this repository yet.
- Multiplayer later: Netcode for GameObjects + Unity Transport, with dedicated server authority for competitive play. Do not implement multiplayer until the local gameplay loop and data model are stable.
- Transport: HTTPS/TLS for backend APIs. Avoid custom cryptography; rely on platform and provider SDK security.

## 5. Code organization target

    Game/Assets/NeonFrontier/
      Scripts/
        Bootstrap/
        Core/
        Gameplay/
        Vehicle/
        UI/
        Persistence/
        Services/
          Contracts/
          PlayFab/
        Networking/          # later milestone
      Data/
        Vehicles/
        Missions/
      Scenes/
        Boot/
        Garage/
        DrivingPrototype/
        World/
    Documentation/
      Architecture.md
      Cloud-Backend-Plan.md
      Development-Roadmap.md
      QA-Checklist.md

Gameplay code should depend on service interfaces, not directly on PlayFab SDK types. Provide a local/mock implementation so offline development and tests do not require a live backend.

## 6. Operational requirements
- Separate development, staging and production environments/titles.
- Keep credentials in CI secrets or a secure backend configuration, never in source.
- Add request timeout, bounded retry with exponential backoff and jitter, and cancellation.
- Use idempotency keys for reward/mission mutations.
- Version all persisted schemas and write migration tests.
- Log operational events without logging access tokens or personal secrets.
- Add crash reporting and privacy-respecting telemetry before public release.

## 7. Performance principles
- Vehicle control and physics never wait on cloud requests.
- Keep network traffic out of FixedUpdate; batch/schedule service operations.
- Cache read-mostly player data; sync at safe checkpoints, menu transitions or explicit user actions.
- Measure mobile CPU, GPU, memory, thermal and network behavior on real devices.

## 8. Current implementation status
This document describes the approved target architecture. It does not mean the PlayFab project, backend functions, authentication, synchronization or multiplayer servers have been deployed. Those are roadmap deliverables with explicit verification gates.

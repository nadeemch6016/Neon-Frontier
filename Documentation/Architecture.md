# NEON FRONTIER — Offline-First System Architecture

## 1. Approved product decision

NEON FRONTIER is an **offline-first, single-player Android game**. No internet connection, online account, cloud backend or multiplayer service is required to install, launch, play, unlock content or save progress.

The device is the primary runtime and persistence environment. Optional Google cloud backup is an enhancement that can be added behind an adapter after the local save system is stable. If Google Play Games or cloud services are unavailable, disabled or never configured, the game must continue to work normally.

## 2. Runtime architecture

    Android device
      └─ Unity 6 LTS + URP
          ├─ Presentation
          │    ├─ Boot / Main Menu
          │    ├─ Garage / Vehicle Selection
          │    ├─ HUD / Touch Controls
          │    └─ Settings / Pause
          ├─ Offline Gameplay
          │    ├─ Vehicle Physics (Rigidbody + WheelCollider)
          │    ├─ Missions / Checkpoints / Time Trials
          │    ├─ Local AI / Traffic (future)
          │    └─ Levels / World Streaming
          ├─ Local Data Layer
          │    ├─ Versioned Save Repository
          │    ├─ Progression / Unlocks
          │    ├─ Settings / Input Preferences
          │    └─ Backup Export / Restore
          └─ Optional Online Adapters (non-blocking)
               └─ Google Play Games / cloud-save provider
                    ├─ Optional sign-in
                    ├─ Optional cloud backup
                    └─ Optional achievements / leaderboards

The online adapters are optional integrations. Core gameplay assemblies must not require their SDKs to compile or run.

## 3. Data ownership

| Data | Primary owner | Offline requirement |
|---|---|---|
| Vehicle input, physics and camera | Local Unity runtime | Fully offline |
| Levels, maps, vehicles, textures and audio | Installed game content / device | Fully offline |
| Mission state and local results | Local save repository | Fully offline |
| Vehicle unlocks and local progression | Local save repository | Fully offline |
| Settings and control preferences | Local save repository | Fully offline |
| Optional backup copy | Google/cloud provider, if enabled | Never required |
| Optional achievements / leaderboards | Google Play Games, if enabled | Feature unavailable offline; gameplay unaffected |

Do not make local unlocks, missions or core content depend on a remote entitlement check.

## 4. Local persistence design

- Implement a single versioned save schema and a repository interface so gameplay systems do not write files directly.
- Save progress locally after meaningful events: mission completion, vehicle unlock, settings changes and safe menu transitions.
- Use atomic writes: write a temporary file, validate it, then replace the previous save. Keep a recoverable previous copy where practical.
- Include a schema version and migration path. Unknown or corrupt data must not silently erase a valid backup.
- Keep save data separate from immutable game assets and configuration.
- Treat local save data as user data, not as a secure authority for competitive online rewards. The initial game has no competitive online economy.
- Handle app pause, quit and low-storage failures safely; do not rely only on an application quit callback.

## 5. Optional Google cloud backup

- Cloud backup is opt-in and must be described clearly to the player.
- Local progress remains playable and saveable before sign-in and when sign-in fails.
- Keep cloud integration behind an interface such as `ICloudSaveProvider`; provide a no-op implementation when the provider is unavailable.
- Do not assume Google Play Games automatically backs up arbitrary game files. Confirm the current supported Google Play Games Services save capability, SDK, platform requirements and policy before selecting the implementation.
- Define backup payload limits, encryption/privacy requirements, account switching, restore UX and conflict resolution before release.
- Show the player which save is local and which backup is being restored. Never silently replace newer local progress with an older cloud snapshot.
- Prefer explicit restore/merge decisions when local and cloud timestamps or revisions disagree. Keep a recoverable local copy before restore.
- Network timeouts, service outages, revoked consent or missing Google Play services must not block gameplay.

## 6. Code organization target

    Game/Assets/NeonFrontier/
      Scripts/
        Bootstrap/
        Core/
        Gameplay/
        Vehicle/
        UI/
        Persistence/
          Contracts/
          Local/
          Migration/
          Backup/
        Integrations/
          GooglePlayGames/       # optional, isolated assembly
        Data/
      Scenes/
        Boot/
        Garage/
        DrivingPrototype/
        World/

Gameplay and progression code should depend on local domain models and repository interfaces, not Google SDK types. Cloud backup is an adapter, not the source of truth.

## 7. Technology decisions

- Engine: Unity 6 LTS + URP.
- Target: Android first; desktop editor play mode remains useful for development.
- Core save: local versioned files or a suitable local database, selected based on data volume and transaction needs.
- Optional cloud: evaluate the currently supported Google Play Games Services capabilities and APIs before implementation. Do not commit to a retired or unsupported API.
- No PlayFab, Supabase or Cloudflare dependency for the initial offline game.
- No dedicated multiplayer server or networking stack in the initial release.

## 8. Privacy and resilience

- Request no account permission or sign-in for core play.
- Explain optional backup and obtain consent before connecting an account or uploading save data.
- Store only the minimum data needed for save restoration.
- Do not put secrets, signing keys or private credentials in the Unity client or repository.
- Test airplane mode, no Google Play services, sign-in cancellation, interrupted upload/download, low storage, app termination during save, corrupted save and account switching.

## 9. Current implementation status

This document defines the approved target architecture. It does not claim that the local save repository, migrations, cloud backup adapter or Google Play Games integration have already been implemented. Those remain roadmap tasks and must be tested independently. The prototype's current vehicle and scene source is not yet a verified Android build.

# Local Progress and Optional Google Cloud Save

## Purpose

This document defines the local-first persistence contract for NEON FRONTIER. The game must be completely playable and save progress without an internet connection, Google account, Google Play Games installation or cloud provider.

## Local save is authoritative for offline play

The local save contains the player's single-player state, for example:
- Save schema version and save revision.
- Selected vehicle and locally unlocked vehicle IDs.
- Completed missions, best local times and earned offline progression.
- Garage and customization selections that are part of the offline game.
- Audio, graphics, language and control preferences.
- Optional local checkpoints or campaign state.

Store stable IDs and values, not serialized Unity object references. Keep large immutable content (maps, meshes, textures, audio) in the installed game or approved downloadable-content system, not in the player save.

## Save repository contract

Implement a domain-facing repository, for example:
- `ILocalSaveRepository.Load()`
- `ILocalSaveRepository.Save(snapshot)`
- `ILocalSaveRepository.Reset()`
- `ILocalSaveRepository.GetSaveStatus()`

The concrete implementation owns serialization, schema validation, atomic writes, backup recovery and migrations. Gameplay systems should request save operations through this repository instead of writing files themselves.

## Reliability requirements

1. Serialize a complete snapshot with a schema version and monotonically increasing local revision.
2. Write to a temporary file first; flush/close and validate it before replacing the primary save.
3. Retain a previous known-good save where practical.
4. On load, validate schema and required fields. Recover from the previous copy if the newest file is corrupt.
5. Add explicit migration functions for every supported schema transition.
6. Never silently reset a corrupt or unsupported save. Preserve the file and present a recoverable error path.
7. Save after meaningful progression events and settings changes, and handle app pause/resume. Do not rely exclusively on application quit.
8. Test low-storage and interrupted-write scenarios.

## Optional cloud backup contract

Use an abstraction such as `ICloudSaveProvider` with operations for availability, upload, download and sign-out/disconnect. Include a no-op implementation that reports unavailable and leaves local save behavior unchanged.

Before choosing a Google API:
- Verify current Google Play Games Services documentation and the currently supported Unity integration.
- Confirm whether a supported cloud-save product/API is available for the intended Android distribution and SDK version.
- Confirm limits, account requirements, restore behavior, policy and test-track requirements.
- Do not assume that Google Play Games automatically stores arbitrary local files or that a legacy Saved Games API remains available.

Cloud sync is opt-in. Ask for consent before uploading. Sign-in cancellation and all network failures must fall back to local play without blocking the player.

## Conflict and restore policy

- Keep a recoverable copy of the current local save before applying a cloud restore.
- Compare schema compatibility, revision and provider metadata; timestamps alone are not a reliable conflict authority.
- If cloud and local saves differ, explain the choices and let the player select local or cloud where safe.
- Never silently replace a newer local save with an older cloud snapshot.
- Validate downloaded data before applying it. Reject unknown schema versions without destroying local progress.
- Account switching must not merge unrelated player profiles automatically.
- Provide a clear result: local only, backup current, restore complete, conflict needs choice, or backup unavailable.

## Test matrix

- Fresh install, no sign-in, airplane mode.
- Play and progress, close/reopen, verify local load.
- App pause/force-stop during save.
- Low storage and interrupted write.
- Corrupt primary save with valid previous copy.
- Unknown schema version and migration from each supported version.
- Google sign-in cancelled or unavailable.
- Cloud upload/download interrupted or duplicated.
- Cloud backup older than local save.
- Account switch and explicit restore.
- Uninstall/reinstall behavior, clearly explaining that device-only data may be lost unless the optional backup has completed.

## Non-goals for initial release

- Mandatory player account.
- Always-online validation.
- Cloud-hosted game levels or required asset streaming.
- Server-authoritative economy.
- Multiplayer, matchmaking or dedicated servers.

# Production Roadmap — Offline-First NEON FRONTIER

## Product rule

The initial release is an offline-first, single-player Android game. Internet, sign-in, cloud services and multiplayer are not required for launching, playing, unlocking content or saving progress. Local device storage is the primary save source. Optional Google cloud backup is a later, non-blocking feature.

## Milestone A — Local drivable vertical slice
- [x] Repository structure and vehicle physics source foundation.
- [x] Runtime greybox scene bootstrap.
- [x] Unity Editor one-click scene-builder source.
- [x] Original four-vehicle Blender blockout generator.
- [x] Art import and world-build pipeline documentation.
- [ ] Create a complete Unity 6 LTS project structure (Packages manifest and ProjectSettings).
- [ ] Import into Unity 6 LTS and resolve compile errors.
- [ ] Verify throttle, braking, reverse, steering, suspension and camera on desktop.
- [ ] Verify touch controls and performance on Android hardware.
- [ ] Tune four archetypes independently and create prefabs.

## Milestone B — Offline driving game foundation
- [ ] Production vehicle meshes, PBR materials, interiors and wheel assemblies.
- [ ] Modular 1–2 km² test district with asphalt and off-road routes.
- [ ] Vehicle garage and archetype selection.
- [ ] HUD: speed, gear/direction, objective and pause.
- [ ] Audio: engine layers, tire, collision, UI and environment.
- [ ] Checkpoint/time-trial mission loop and restart flow.
- [ ] Implement local save repository and versioned save schema.
- [ ] Save settings, mission progress, vehicle unlocks and local progression.
- [ ] Implement safe/atomic writes, backup recovery and schema migrations.
- [ ] Verify full gameplay and save/load in airplane mode.

## Milestone C — Android release candidate
- [ ] Landscape UI layout and safe-area support.
- [ ] URP quality tiers and device performance profiles.
- [ ] Address memory, loading, shader warm-up and thermal throttling.
- [ ] Android ARM64 IL2CPP build, signed test APK and crash reporting.
- [ ] Device QA matrix, accessibility and privacy review.
- [ ] Verify app pause/resume, low-storage behavior and interrupted-save recovery.

## Milestone D — Optional Google integration
- [ ] Research and verify current supported Google Play Games Services cloud-save capability and Unity SDK; do not assume legacy Saved Games API availability.
- [ ] Define player consent, sign-in optionality, account linking and restore UX.
- [ ] Implement cloud provider behind `ICloudSaveProvider`; no-op provider must preserve full offline functionality.
- [ ] Define revision/conflict rules and recoverable restore flow.
- [ ] Test sign-in cancellation, offline mode, service outage, duplicate sync, account switching and restore conflict.
- [ ] Optionally evaluate achievements/leaderboards as separate non-essential features.

## Milestone E — Future online expansion (not required for initial release)
- [ ] Reassess product demand and operating costs before adding online features.
- [ ] If multiplayer is approved, design a dedicated authoritative server architecture.
- [ ] Add session lifecycle, matchmaking, reconnect, prediction/interpolation and abuse controls.
- [ ] Load, latency, security and abuse testing.

## Current delivery boundary

Repository code and documentation can be authored here. Unity compilation, Blender FBX export, physics validation, device profiling, Google developer configuration and signed APK creation require external toolchains/accounts and are not claimed complete until their outputs are verified. No cloud backend is currently required or represented as deployed.

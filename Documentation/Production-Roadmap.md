# Production Roadmap — Offline-First NEON FRONTIER

## Product rule
The initial release is an offline-first, single-player Android game. Internet, sign-in, cloud services and multiplayer are not required for launching, playing, unlocking content or saving progress. Local device storage is the primary save source. Optional Google cloud backup is a later, non-blocking feature.

## Experience direction
- Phone gameplay is **landscape-only** (landscape left/right); no portrait gameplay mode.
- Target a grounded, responsive mobile vehicle-driving experience comparable in broad feel to PUBG Mobile's driving, without copying its assets, code, maps, proprietary data or exact tuning.
- Physics, not scripted animation, must drive acceleration, steering, braking, suspension, tire grip, traction loss and collisions.
- Keep focus on driving; avoid unnecessary character/cinematic/decorative animation. Mechanical vehicle movement remains physics-driven.
- Original IP only: vehicles, art, world, sound and interface are designed for NEON FRONTIER.

## Quality pillars
1. **Driving feel:** believable vehicle weight, stable chase camera, responsive input, convincing suspension, grip and braking.
2. **High-definition vehicles:** original detailed models, PBR materials and sharp textures with correct filtering, mipmaps and platform compression.
3. **Expansive open world:** wide realistic-feeling highways, connected regional roads, off-road routes, varied landscapes and streamed world regions.
4. **Custom mobile controls:** moveable and resizable touch buttons with edit mode, reset, opacity and locally saved layouts.
5. **Performance transparency:** compact FPS counter in the top HUD, plus proper frame-time, memory and thermal profiling.
6. **Offline reliability:** local gameplay and local saves always work without an account or internet.

## Milestone A — Local drivable vertical slice
- [x] Repository structure and vehicle physics source foundation.
- [x] Runtime greybox scene bootstrap.
- [x] Unity Editor one-click scene-builder source.
- [x] Original four-vehicle Blender blockout generator.
- [x] Art import and world-build documentation foundation.
- [ ] Create a complete Unity 6 LTS project structure (Packages manifest and ProjectSettings).
- [ ] Set Android player orientation to landscape left/right and verify no portrait gameplay layout.
- [ ] Import into Unity 6 LTS and resolve compile errors.
- [ ] Verify throttle, braking, reverse, steering, suspension and camera on desktop.
- [ ] Tune steering response, tire friction, braking, drivetrain and suspension for each archetype.
- [ ] Verify touch controls and performance on Android hardware.
- [ ] Tune four archetypes independently and create prefabs.

## Milestone B — HD vehicle and driving presentation
- [ ] Replace primitive blockout with production-quality original vehicle meshes.
- [ ] Create detailed PBR materials, sharp texture sets, glass, lights, interiors, tires and wheel assemblies.
- [ ] Add LODs, mipmap and anisotropic filtering validation, texture compression review and vehicle reflection probes.
- [ ] Implement graphics quality tiers and a player-facing quality selector.
- [ ] Add compact top-bar FPS counter with development/player visibility settings.
- [ ] Implement touch-control edit mode: drag, resize, opacity, reset and local layout persistence.
- [ ] Add landscape HUD: speed, gear/direction, objective, pause and performance indicator.
- [ ] Validate the driving feel with a repeatable route and consistent input/physics measurements.

## Milestone C — Open-world driving environment
- [ ] Build a polished first district as the vertical slice, not as the final world.
- [ ] Expand to a large connected world using modular terrain chunks/additive scenes.
- [ ] Add wide multi-lane highways, shoulders, medians, junctions and long scenic routes.
- [ ] Add secondary roads, off-road routes, hills, countryside, settlements and roadside infrastructure.
- [ ] Add environment LODs, terrain streaming, occlusion/instancing where useful and collision optimization.
- [ ] Validate road readability, draw distance, streaming hitches and world performance on Android.

## Milestone D — Offline game systems and persistence
- [ ] Vehicle garage and archetype selection.
- [ ] Checkpoint/time-trial missions and restart flow.
- [ ] Offline AI/traffic where performance budget allows.
- [ ] Implement local save repository and versioned save schema.
- [ ] Save settings, control layouts, mission progress and vehicle unlocks.
- [ ] Implement safe/atomic writes, backup recovery and schema migrations.
- [ ] Verify full gameplay and save/load in airplane mode.

## Milestone E — Android release candidate
- [ ] Profile quality tiers on low-, mid- and high-tier devices.
- [ ] Measure FPS, frame time, CPU/GPU, memory, loading, battery and thermal throttling.
- [ ] Android ARM64 IL2CPP build, signed test APK and crash reporting.
- [ ] Device QA matrix, accessibility and privacy review.
- [ ] Verify landscape orientation lock, app pause/resume, low-storage behavior and interrupted-save recovery.

## Milestone F — Optional Google integration
- [ ] Verify current supported Google Play Games Services cloud-save capability and Unity SDK.
- [ ] Define player consent, optional sign-in and restore UX.
- [ ] Implement cloud provider behind `ICloudSaveProvider`; no-op provider preserves offline play.
- [ ] Define revision/conflict rules and recoverable restore flow.
- [ ] Test sign-in cancellation, outage, account switching and restore conflict.
- [ ] Optionally evaluate achievements/leaderboards as non-essential features.

## Milestone G — Future online expansion (not required for initial release)
- [ ] Reassess product demand and operating costs before adding online features.
- [ ] If multiplayer is approved, design a dedicated authoritative server architecture.
- [ ] Add session lifecycle, matchmaking, reconnect, prediction/interpolation and abuse controls.
- [ ] Load, latency, security and abuse testing.

## Current delivery boundary
Repository code and documentation can be authored here. Unity compilation, Blender FBX export, physics validation, device profiling, Google developer configuration and signed APK creation require external toolchains/accounts and are not claimed complete until their outputs are verified. The current prototype's primitive geometry and fixed-position mobile buttons are not yet the requested final HD art or customizable control system.

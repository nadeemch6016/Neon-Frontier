# Production Roadmap — Updated 3D Milestone

## Milestone A — Local drivable vertical slice
- [x] Repository structure and vehicle physics source foundation.
- [x] Runtime greybox scene bootstrap.
- [x] Unity Editor one-click scene-builder source.
- [x] Original four-vehicle Blender blockout generator.
- [x] Art import and world-build pipeline documentation.
- [ ] Unity 6 LTS project import and compile.
- [ ] Verify throttle, braking, reverse, steering, suspension and camera on desktop.
- [ ] Verify touch controls and thermal/performance behavior on Android hardware.
- [ ] Tune four archetypes independently and create prefabs.

## Milestone B — Driving game foundation
- [ ] Production vehicle meshes, PBR materials, interiors and wheel assemblies.
- [ ] Modular 1–2 km² test district with asphalt and off-road routes.
- [ ] Vehicle garage and archetype selection.
- [ ] HUD: speed, gear/direction, objective and pause.
- [ ] Audio: engine layers, tire, collision, UI and environment.
- [ ] Checkpoint/time-trial loop and restart flow.
- [ ] Save settings and local progress.

## Milestone C — Android release candidate
- [ ] Landscape UI layout and safe-area support.
- [ ] URP quality tiers and device performance profiles.
- [ ] Address memory, loading, shader warm-up and thermal throttling.
- [ ] Android ARM64 IL2CPP build, signed test APK and crash reporting.
- [ ] Device QA matrix and accessibility pass.

## Milestone D — Hybrid cloud services
- [ ] Configure development backend title and secure environments.
- [ ] Identity, account linking and profile.
- [ ] Server-authoritative garage ownership and progression.
- [ ] Offline cache and safe idempotent sync.
- [ ] Validated leaderboards and server-side reward functions.
- [ ] Privacy, account deletion, retention and abuse review.

## Milestone E — Online features
- [ ] Dedicated server architecture and authoritative simulation.
- [ ] Session lifecycle, matchmaking and reconnect.
- [ ] Network prediction/interpolation and anti-cheat threat model.
- [ ] Load, latency, security and abuse testing.

## Current delivery boundary
Repository code and documentation can be authored here. Unity compilation, Blender FBX export, physics validation, device profiling, cloud account configuration and signed APK creation require external toolchains/accounts and are not claimed complete until their outputs are verified.

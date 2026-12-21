# Development roadmap — Hybrid Cloud Game

## Product direction
NEON FRONTIER is an Android-first open-world driving game with a **hybrid cloud architecture**. The game renders and simulates locally on the phone; cloud services provide identity, durable player data and online features. A stable driving loop must not depend on network round trips.

## Delivery phases and gates

### Phase 0 — Engineering foundation (current)
- [x] Establish Unity 6 LTS + URP direction and repository scaffold.
- [x] Add standalone browser driving test as a separate input/handling concept demo.
- [x] Document hybrid-cloud architecture, backend boundaries and data ownership.
- [ ] Convert the source scaffold into a reproducible Unity project (ProjectSettings, Packages/manifest.json, scenes and input configuration).
- [ ] Compile in the selected Unity 6 LTS editor; fix all compiler errors.
- [ ] Resolve prototype issues: Titan 4x4 drivetrain must be true 4WD; verify controller input-source wiring; validate wheel placement, suspension, camera and mobile controls.

**Exit gate:** Unity Editor Play Mode passes a documented smoke test; no claims of Android readiness before a device build.

### Phase 1 — First Android driving vertical slice
- [ ] Build a small greybox test track and one fully drivable Titan 4x4.
- [ ] Validate throttle, steering, brake, reverse, handbrake, camera and touch controls.
- [ ] Add pause, settings and basic HUD.
- [ ] Produce development APK and test on at least one physical Android device.
- [ ] Record frame time, memory, thermal behavior and device/build details.

**Exit gate:** repeatable Android test build with no blocking control or physics defects.

### Phase 2 — Local game foundation
- [ ] Data-driven vehicle definitions and tuning.
- [ ] Garage, vehicle selection and upgrade preview.
- [ ] Checkpoints, missions, rewards and local progression.
- [ ] Versioned local save data, corruption handling and reset/export test.
- [ ] Add the four original vehicle classes: Titan 4x4, Vex GT, Phantom Buggy, Solaris X.

**Exit gate:** core single-player loop works offline and saves locally.

### Phase 3 — Cloud identity and player data
- [ ] Create separate PlayFab development and production titles/environments.
- [ ] Configure platform-appropriate player authentication; never embed privileged secrets in the app.
- [ ] Add a backend adapter boundary so gameplay systems do not depend directly on vendor SDK calls.
- [ ] Define versioned profile, progression, garage and mission schemas.
- [ ] Implement authenticated cloud reads/writes, retries, backoff and request timeouts.
- [ ] Implement local-first queue and explicit conflict policy; server validates rewards and currency.
- [ ] Add account linking, sign-out, data reset and failure-state UX.
- [ ] Test offline → online, duplicate requests, interrupted writes, stale cache and account switching.

**Exit gate:** cloud data synchronizes safely without blocking local driving or duplicating rewards.

### Phase 4 — Open-world content and optimization
- [ ] Build original terrain, roads, landmarks and activities.
- [ ] Use additive scene/asset streaming, LODs, occlusion and texture budgets.
- [ ] Add traffic, weather, audio, lighting and environmental effects.
- [ ] Profile low-, mid- and high-tier Android devices; establish quality tiers and frame-rate targets.

**Exit gate:** measured performance and memory budgets on a documented device matrix.

### Phase 5 — Online features and multiplayer
- [ ] Add leaderboards and asynchronous challenges first.
- [ ] Prototype Unity Netcode for GameObjects + Unity Transport in a separate test scene.
- [ ] Use server-authoritative validation for competitive state, rewards and race results.
- [ ] Evaluate dedicated server hosting, matchmaking, region selection, abuse controls and operating cost.
- [ ] Add live events only after telemetry, moderation and support processes exist.

**Exit gate:** load, latency, reconnect, cheating and server-cost tests pass.

### Phase 6 — Release readiness
- [ ] Privacy policy, terms, data retention and account deletion flows.
- [ ] Secure signing and release pipeline; secrets stored outside source control.
- [ ] Crash reporting, opt-in analytics and operational alerts.
- [ ] Closed Android test, staged rollout and rollback plan.

## Non-goals for the first release
- No mandatory cloud rendering/video streaming.
- No multiplayer dependency for the first playable build.
- No client-trusted currency/reward grants.
- No proprietary PUBG Mobile assets or extracted game data.

## Definition of done
A feature is not complete merely because source code is committed. Record separately whether it is authored, compiled, editor-tested, device-tested, backend-deployed and production-verified.

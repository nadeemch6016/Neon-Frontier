# Android Build and Performance Preparation

## Project target
- Unity 6 LTS, 3D (URP) template.
- Android, **Landscape Left / Landscape Right only**. Disable portrait orientations for the phone gameplay application.
- Design the HUD, camera framing, touch zones and safe areas for landscape aspect ratios; do not simply rotate a portrait layout.
- Minimum API level: choose based on target devices and verify required Unity 6 support; do not set an arbitrary minimum without device-market research.
- Scripting backend: IL2CPP for release candidate.
- Target architectures: ARM64 for release; ARMv7 only if there is a deliberate legacy-device requirement.
- Development build: APK for direct device installation. Store delivery: AAB.
- Use a unique application identifier before the first public build.

## Driving experience and physics
- Target a responsive, grounded vehicle-driving feel comparable in broad experience quality to PUBG Mobile's driving, while using original implementation and content.
- Use Rigidbody and WheelCollider-based simulation as the current foundation; tune suspension, spring/damper, tire forward/sideways friction, steering, braking, drivetrain, differential behavior and center of mass per vehicle class.
- Apply throttle, brake and steering through physics inputs; do not translate the vehicle transform directly to fake driving.
- Use fixed-step physics and interpolate the visual Rigidbody presentation where appropriate.
- The chase camera should follow smoothly without excessive lag, clipping, shake or cinematic swoops.
- Wheel rotation, steering angle and suspension travel should reflect simulated vehicle state. Avoid unrelated character or decorative animations.
- Validate on multiple surfaces (asphalt, dirt, grass) with different grip and braking behavior; keep arcade accessibility without making vehicles feel weightless or frictionless.
- This is a target specification. The current prototype has not yet been tuned or validated to this standard.

## Orientation and input
- Lock phone gameplay to landscape left/right; support safe areas and notches in both orientations.
- Use landscape-first two-thumb control placement: steering on the left, throttle/brake on the right as a sensible default.
- Provide optional repositioning, resizing, opacity and reset controls through a dedicated HUD edit mode.
- Avoid control overlap with speed/gear indicators, pause and mission information.

## Graphics quality policy
The visual target is high-definition and sharp, especially for the player vehicle and road surface. Do not achieve performance by making all textures blurry or globally rendering at a visibly low resolution. Use configurable quality tiers and test them on real devices.

| Setting | Performance | Balanced | High |
|---|---:|---:|---:|
| Render scale | 0.75–0.85 | 0.9–1.0 | 1.0 |
| Shadow distance | 25 m | 45 m | 65 m |
| Main light shadows | Low | Medium | High |
| MSAA | 2x | 2x | 4x |
| Additional lights | Disabled | Limited | Limited |
| Post-processing | Minimal | Selected effects | Selected effects |
| Terrain detail | Reduced | Standard | Full |
| Vehicle reflection | Probe/cubemap | Probe/cubemap | Probe + selected realtime |
| Texture quality | Platform-appropriate; preserve hero vehicle detail | High | Highest validated |

These are starting targets, not guaranteed performance settings. The final profiles must be measured and tuned against actual device capabilities and memory limits.

### Sharpness checks
- Use appropriate texture resolutions, mipmaps and anisotropic filtering.
- Validate Android texture compression formats and platform overrides.
- Avoid excessive render-scale reduction and overly aggressive texture compression.
- Use LODs for geometry without prematurely downgrading the close-up player vehicle.
- Check the result at the phone's native resolution and normal gameplay camera distance.

## On-screen performance information
- Add a compact FPS counter to the top HUD information bar.
- FPS display should be toggleable in settings; show it by default in development builds and make the player-facing default a product decision.
- Smooth the displayed value over a short sampling window to prevent distracting flicker.
- Keep detailed profiling tools out of release builds unless deliberately enabled.
- FPS is a diagnostic, not a substitute for frame-time, memory and thermal profiling.

## Build workflow
1. Install Unity 6 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
2. Open the project and resolve all Console errors.
3. Add the generated prototype scene to Build Profiles / Build Settings.
4. Switch platform to Android; set landscape-only orientation and package identifier.
5. Select Development Build and build an APK for internal testing.
6. Install on a physical Android device. Test driving physics, controls, frame pacing, heat, battery use, loading, memory and app pause/resume.
7. After release checks, disable Development Build, enable IL2CPP + ARM64, configure signing securely, and build an AAB.

## Signing and secrets
- Keep keystore files and passwords outside Git.
- Store CI signing values in protected repository/environment secrets only.
- Never commit provider admin credentials or backend secrets into the client.

## Device matrix
Test at least one lower-end supported Android device, one mid-range device and one higher-end device. Record model, Android version, GPU, average/1% low frame rate, frame-time, peak memory, temperature trend and battery drain for a repeatable drive route.

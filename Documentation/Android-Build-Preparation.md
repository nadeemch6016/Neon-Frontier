# Android Build and Performance Preparation

## Project target
- Unity 6 LTS, 3D (URP) template.
- Android, Landscape Left/Right.
- Minimum API level: choose based on target devices and verify required Unity 6 support; do not set an arbitrary minimum without device-market research.
- Scripting backend: IL2CPP for release candidate.
- Target architectures: ARM64 for release; ARMv7 only if there is a deliberate legacy-device requirement.
- Development build: APK for direct device installation. Store delivery: AAB.
- Use a unique application identifier before the first public build.

## Recommended quality tiers
| Setting | Low | Medium | High |
|---|---:|---:|---:|
| Render scale | 0.75 | 0.9 | 1.0 |
| Shadow distance | 25 m | 45 m | 65 m |
| Main light shadows | Hard/low | Soft/medium | Soft/high |
| MSAA | 2x | 2x | 4x |
| Additional lights | Disabled | Limited | Limited |
| Post-processing | Minimal | Selected effects | Selected effects |
| Terrain detail | Reduced | Standard | Full |
| Vehicle reflection | Probe/cubemap | Probe/cubemap | Probe + selected realtime |

Values are starting targets, not guaranteed performance settings. Profile actual devices and thermals before shipping.

## Build workflow
1. Install Unity 6 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
2. Open the project and resolve all Console errors.
3. Add the generated prototype scene to Build Profiles / Build Settings.
4. Switch platform to Android; set landscape orientation and package identifier.
5. Select Development Build and build an APK for internal testing.
6. Install on a physical Android device. Test controls, frame pacing, heat, battery use, loading, memory and app pause/resume.
7. After release checks, disable Development Build, enable IL2CPP + ARM64, configure signing securely, and build an AAB.

## Signing and secrets
- Keep keystore files and passwords outside Git.
- Store CI signing values in protected repository/environment secrets only.
- Never commit provider admin credentials or backend secrets into the client.

## Device matrix
Test at least one lower-end supported Android device, one mid-range device and one higher-end device. Record model, Android version, GPU, average/1% low frame rate, peak memory, temperature trend and battery drain for a repeatable drive route.

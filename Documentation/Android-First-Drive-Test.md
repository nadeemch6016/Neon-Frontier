# NEON FRONTIER — First Android Drive Test

## What this milestone creates
A runtime-generated greybox scene with a primitive Titan 4x4, Rigidbody, four WheelColliders, a flat test road, chase camera and on-screen hold controls. The scene is intentionally an engineering prototype, not final art or an open world.

## Unity setup
1. Install a current Unity 6 LTS editor with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Create a **3D (URP)** project named `NeonFrontier`.
3. Copy this repository's `Game/Assets/NeonFrontier` folder into the new project's `Assets` folder.
4. In a new empty scene, create an empty GameObject named `Prototype Scene`.
5. Add the `PrototypeSceneBootstrap` component to it.
6. Save the scene as `Assets/NeonFrontier/Scenes/FirstDrive.unity`.
7. Press Play. The bootstrap creates the road, car, camera and touch controls at runtime.

## Controls
- DRIVE: hold to accelerate.
- REVERSE: hold to reverse.
- LEFT / RIGHT: hold to steer.
- BRAKE: hold to brake.
- HANDBRAKE: hold for rear-wheel lock / slide.
- Editor fallback: disable mobile controls in the bootstrap and add the existing `VehicleInput` component to the car after building, or use a keyboard-input scene variant.

## Android build
1. Open **File > Build Profiles** (or Build Settings in older editor layouts).
2. Select Android and switch platform.
3. Set orientation to Landscape Left / Right.
4. For a local test APK, use Development Build and Script Debugging only when needed; choose ARM64 for device testing.
5. Build an APK, install it on a physical Android phone, and test with touch controls.
6. For Google Play distribution later, configure a signing keystore securely and build an Android App Bundle (AAB). Never commit keystore files or passwords.

## Required QA before calling it playable
- [ ] Unity compiles with no errors.
- [ ] Car spawns upright with all four wheels contacting the road.
- [ ] DRIVE moves the car forward from rest.
- [ ] REVERSE moves the car backward.
- [ ] BRAKE reliably stops the car.
- [ ] LEFT and RIGHT steer in the expected direction.
- [ ] HANDBRAKE causes controlled rear slip without flipping immediately.
- [ ] Camera follows smoothly and does not clip into the road.
- [ ] All six touch controls respond on a physical Android device.
- [ ] Test at a stable frame rate on a low/mid-range Android device.

## Known prototype limits
The scene is generated when Play starts; it is not a pre-authored Unity scene asset. The greybox uses Unity primitive meshes and has no final vehicle model, sound, traffic, terrain streaming, garage, save system, or online features. The repository source has not been compiled in Unity or tested on a physical Android device by this commit. Record test device, Android version, frame rate and any issues before moving to the next milestone.

# 3D Prototype Scene — Unity 6

## What this milestone adds
- A one-click Unity Editor scene builder.
- A saved scene at `Assets/NeonFrontier/Scenes/NeonFrontier_3D_Prototype.unity`.
- Runtime spawning of the Titan 4x4 greybox vehicle, four WheelColliders, wheel visuals, test road, chase camera, and mobile driving UI using the existing `PrototypeSceneBootstrap`.
- The scene is enabled in Build Settings automatically.

## Import
1. Create a Unity 6 LTS project using the **3D (URP)** template.
2. Copy the repository folder `Game/Assets/NeonFrontier` into your Unity project's `Assets/NeonFrontier`.
3. Wait for Unity to compile. Resolve any Console errors before continuing.
4. Select **Neon Frontier → Build 3D Prototype Scene** from the top menu.
5. Open `Assets/NeonFrontier/Scenes/NeonFrontier_3D_Prototype.unity` and press Play.

## Controls
- Android: hold LEFT / RIGHT to steer; DRIVE to accelerate; BRAKE to slow; REVERSE to reverse; HANDBRAKE for a slide.
- Editor/desktop: the current bootstrap defaults to mobile UI. For keyboard testing, edit the bootstrap component's `createMobileControls` to false and `createKeyboardInput` to true, then use WASD or arrow keys as defined in VehicleInput.

## Important technical note
This is a procedural greybox prototype, not final realistic art. It creates primitive geometry at runtime so the first vehicle loop can be tested before investing in bespoke vehicle meshes, terrain, sound, and lighting. It does not contain PUBG assets or game data.

## Validation status
The source and scene-builder instructions are committed to GitHub. This environment cannot launch Unity Editor or an Android device, so compilation, physics tuning, and APK testing remain to be performed in Unity 6 LTS. Do not treat the prototype as device-tested until the QA checklist is completed on hardware.
